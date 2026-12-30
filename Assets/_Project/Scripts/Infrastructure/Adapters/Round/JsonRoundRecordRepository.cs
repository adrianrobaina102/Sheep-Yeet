using System;
using System.Collections.Generic;
using System.IO;
using SheepYeet.Architecture.Model;
using SheepYeet.Architecture.Ports.Round;
using UnityEngine;

namespace SheepYeet.Infrastructure.Adapters.Round
{
    public sealed class JsonRoundRecordRepository : IRoundRecordRepository
    {
        private readonly string filePath;

        public JsonRoundRecordRepository(string fileName = "records.json")
        {
            filePath = Path.Combine(Application.persistentDataPath, fileName);
        }

        public RoundRecordData Load(string boardKey)
        {
            RecordStoreDto store = ReadStore();
            if (store.boards == null)
                return null;

            for (int i = 0; i < store.boards.Count; i++)
            {
                BoardRecordDto entry = store.boards[i];
                if (entry.boardKey == boardKey)
                    return new RoundRecordData(entry.boardKey, entry.topScores, entry.versusP1Wins, entry.versusP2Wins);
            }

            return null;
        }

        public void Save(RoundRecordData data)
        {
            if (data == null)
                return;

            try
            {
                RecordStoreDto store = ReadStore();
                if (store.boards == null)
                    store.boards = new List<BoardRecordDto>();

                BoardRecordDto dto = new BoardRecordDto
                {
                    boardKey = data.BoardKey,
                    topScores = new List<int>(data.TopScores),
                    versusP1Wins = data.VersusP1Wins,
                    versusP2Wins = data.VersusP2Wins
                };

                UpsertBoard(store.boards, dto);
                File.WriteAllText(filePath, JsonUtility.ToJson(store, true));
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"Failed to save round records to '{filePath}': {ex.Message}");
            }
        }

        private RecordStoreDto ReadStore()
        {
            if (!File.Exists(filePath))
                return new RecordStoreDto();

            try
            {
                string json = File.ReadAllText(filePath);
                if (string.IsNullOrWhiteSpace(json))
                    return new RecordStoreDto();

                RecordStoreDto parsed = JsonUtility.FromJson<RecordStoreDto>(json);
                return parsed ?? new RecordStoreDto();
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"Failed to read round records from '{filePath}': {ex.Message}");
                return new RecordStoreDto();
            }
        }

        private static void UpsertBoard(List<BoardRecordDto> boards, BoardRecordDto entry)
        {
            for (int i = 0; i < boards.Count; i++)
            {
                if (boards[i].boardKey == entry.boardKey)
                {
                    boards[i] = entry;
                    return;
                }
            }

            boards.Add(entry);
        }

        [Serializable]
        private sealed class RecordStoreDto
        {
            public List<BoardRecordDto> boards = new List<BoardRecordDto>();
        }

        [Serializable]
        private sealed class BoardRecordDto
        {
            public string boardKey;
            public List<int> topScores = new List<int>();
            public int versusP1Wins;
            public int versusP2Wins;
        }
    }
}
