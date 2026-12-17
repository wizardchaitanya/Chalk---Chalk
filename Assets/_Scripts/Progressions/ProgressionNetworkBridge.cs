
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class ProgressionNetworkBridge : NetworkBehaviour
{
    public static ProgressionNetworkBridge Instance;

    private ProgressionManager progressionManager;

    private Dictionary<ulong, PlayerProgressionData> playerData =
        new Dictionary<ulong, PlayerProgressionData>();

    private bool matchProcessed;

    private void Awake()
    {
        Instance = this;
        progressionManager = FindObjectOfType<ProgressionManager>();
    }

    public override void OnNetworkSpawn()
    {
        if (progressionManager == null)
            progressionManager = FindObjectOfType<ProgressionManager>();

        if (progressionManager == null)
        {
            Debug.LogError("ProgressionManager not found!");
            return;
        }

        if (progressionManager.RankedConfig == null)
        {
            Debug.LogError("RankedSystemConfig missing!");
            return;
        }

        PlayerProgressionData localData =
            progressionManager.GetLocalPlayerData();

        if (localData == null)
        {
            Debug.LogError("Local progression data missing!");
            return;
        }

        if (IsServer)
        {
            playerData[NetworkManager.Singleton.LocalClientId] =
                CreateSnapshot(localData);

            Debug.Log("Host progression loaded.");
        }
        else
        {
            SubmitProgressionRpc(
                localData.CurrentRP,
                localData.RankedMatchesPlayed
            );
        }
    }

    // CLIENT -> HOST
    [Rpc(SendTo.Server)]
    private void SubmitProgressionRpc(
        float currentRP,
        int rankedMatchesPlayed,
        RpcParams rpcParams = default)
    {
        ulong senderId = rpcParams.Receive.SenderClientId;

        if (senderId == NetworkManager.ServerClientId)
            return;

        if (float.IsNaN(currentRP) ||
            float.IsInfinity(currentRP) ||
            currentRP < 0f ||
            currentRP > 100000f ||
            rankedMatchesPlayed < 0)
        {
            Debug.LogWarning("Invalid progression data received.");
            return;
        }

        if (!NetworkManager.Singleton.ConnectedClients.ContainsKey(senderId))
            return;

        PlayerProgressionData snapshot = new PlayerProgressionData();

        snapshot.CurrentRP = currentRP;
        snapshot.RankedMatchesPlayed = rankedMatchesPlayed;

        playerData[senderId] = snapshot;

        Debug.Log("Client progression received: " + senderId);
    }

    // HOST calculates and processes the confirmed winner.
    public void ProcessMatchResult(ulong winnerClientId)
    {
        if (!IsServer || matchProcessed)
            return;

        if (progressionManager == null)
            return;

        RankedSystemConfig config = progressionManager.RankedConfig;

        if (config == null)
        {
            Debug.LogError("Ranked configuration missing. Reward cancelled.");
            return;
        }

        if (NetworkManager.Singleton.ConnectedClientsIds.Count != 2)
        {
            Debug.LogWarning("Ranked reward requires two connected players.");
            return;
        }

        ulong player1Id = NetworkManager.Singleton.ConnectedClientsIds[0];
        ulong player2Id = NetworkManager.Singleton.ConnectedClientsIds[1];

        if (winnerClientId != player1Id &&
            winnerClientId != player2Id)
        {
            Debug.LogWarning("Invalid winner ID.");
            return;
        }

        if (!playerData.ContainsKey(player1Id) ||
            !playerData.ContainsKey(player2Id))
        {
            Debug.LogWarning("Both players' progression data is not ready.");
            return;
        }

        PlayerProgressionData hostLocalData =
            progressionManager.GetLocalPlayerData();

        if (hostLocalData == null)
            return;

        PlayerProgressionData p1 =
            player1Id == NetworkManager.ServerClientId
                ? hostLocalData
                : playerData[player1Id];

        PlayerProgressionData p2 =
            player2Id == NetworkManager.ServerClientId
                ? hostLocalData
                : playerData[player2Id];

        bool player1Won = winnerClientId == player1Id;

        // STEP 1: Read configured minimum RP.
        float minimumRP = config.minimumRP;

        float player1OldRP = Mathf.Max(minimumRP, p1.CurrentRP);
        float player2OldRP = Mathf.Max(minimumRP, p2.CurrentRP);

        // STEP 2: Read configured Elo settings.
        bool provisional =
            p1.RankedMatchesPlayed < config.provisionalMatches ||
            p2.RankedMatchesPlayed < config.provisionalMatches;

        int kFactor = provisional
            ? config.provisionalKFactor
            : config.normalKFactor;

        float actualScore = player1Won ? 1f : 0f;

        // STEP 3: Calculate expected score.
        float expectedScore = 1f /
            (1f + Mathf.Pow(
                10f,
                (player2OldRP - player1OldRP) / config.eloDivisor
            ));

        int calculatedChange = Mathf.RoundToInt(
            kFactor * (actualScore - expectedScore)
        );

        // STEP 4: Calculate zero-sum RP transfer.
        float availableRP = calculatedChange >= 0
            ? player2OldRP - minimumRP
            : player1OldRP - minimumRP;

        float changeMagnitude = Mathf.Min(
            Mathf.Abs(calculatedChange),
            Mathf.Max(0f, availableRP)
        );

        float player1Change =
            Mathf.Sign(calculatedChange) * changeMagnitude;

        float player2Change = -player1Change;

        float player1NewRP = Mathf.Max(
            minimumRP,
            player1OldRP + player1Change
        );

        float player2NewRP = Mathf.Max(
            minimumRP,
            player2OldRP + player2Change
        );

        // STEP 5: Update match counts.
        int player1NewMatches = p1.RankedMatchesPlayed + 1;
        int player2NewMatches = p2.RankedMatchesPlayed + 1;

        RankedMatchOutcome player1Outcome =
            player1Won
                ? RankedMatchOutcome.Win
                : RankedMatchOutcome.Loss;

        RankedMatchOutcome player2Outcome =
            player1Won
                ? RankedMatchOutcome.Loss
                : RankedMatchOutcome.Win;

        // STEP 6: Send individual progression updates.
        SendProgressionUpdateRpc(
            player1Id,
            player1NewRP,
            player1NewMatches,
            player1Outcome,
            winnerClientId
        );

        SendProgressionUpdateRpc(
            player2Id,
            player2NewRP,
            player2NewMatches,
            player2Outcome,
            winnerClientId
        );

        // STEP 7: Update host-side snapshots.
        PlayerProgressionData updatedP1 = CreateSnapshot(p1);
        updatedP1.CurrentRP = player1NewRP;
        updatedP1.RankedMatchesPlayed = player1NewMatches;

        PlayerProgressionData updatedP2 = CreateSnapshot(p2);
        updatedP2.CurrentRP = player2NewRP;
        updatedP2.RankedMatchesPlayed = player2NewMatches;

        playerData[player1Id] = updatedP1;
        playerData[player2Id] = updatedP2;

        matchProcessed = true;

        Debug.Log(
            $"Ranked result processed | " +
            $"P1: {player1Change:+0.00;-0.00;0.00} RP | " +
            $"P2: {player2Change:+0.00;-0.00;0.00} RP"
        );
    }

    // HOST -> EVERYONE
    [Rpc(SendTo.Everyone)]
    private void SendProgressionUpdateRpc(
        ulong targetClientId,
        float newRP,
        int newMatchesPlayed,
        RankedMatchOutcome outcome,
        ulong winnerClientId)
    {
        if (NetworkManager.Singleton.LocalClientId != targetClientId)
            return;

        if (progressionManager == null)
            progressionManager = FindObjectOfType<ProgressionManager>();

        if (progressionManager == null)
        {
            Debug.LogError("ProgressionManager not found!");
            return;
        }

        PlayerProgressionData data =
            progressionManager.GetLocalPlayerData();

        if (data == null)
        {
            Debug.LogError("Local progression data missing!");
            return;
        }

        // Capture previous RP before applying the update.
        if (RankedWinScreenUI.Instance != null)
        {
            RankedWinScreenUI.Instance.SetPreviousRP(data.CurrentRP);
        }

        // Apply and save progression.
        progressionManager.ApplyAuthoritativeMatchResult(
            newRP,
            newMatchesPlayed,
            outcome
        );

        // Refresh result UI after progression update.
        if (RankedWinScreenUI.Instance != null)
        {
            RankedWinScreenUI.Instance.ShowResult(winnerClientId);
        }
    }

    private PlayerProgressionData CreateSnapshot(
        PlayerProgressionData source)
    {
        PlayerProgressionData snapshot = new PlayerProgressionData();

        snapshot.CurrentRP = source.CurrentRP;
        snapshot.HighestRP = source.HighestRP;
        snapshot.HighestRank = source.HighestRank;
        snapshot.RankedMatchesPlayed = source.RankedMatchesPlayed;

        return snapshot;
    }

    public void ResetMatchReward()
    {
        if (!IsServer)
            return;

        matchProcessed = false;
    }

    public override void OnNetworkDespawn()
    {
        if (Instance == this)
            Instance = null;
    }
}
