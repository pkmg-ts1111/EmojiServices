using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using EmojiServices.Models;

namespace EmojiServices.Services
{
    public class EmojiDataService
    {
        public async Task<Dictionary<string, List<EmojiGroup>>> LoadEmojiDataAsync(string version)
        {
            string url = $"https://www.unicode.org/Public/emoji/{version}/emoji-test.txt";

            using (HttpClient client = new HttpClient())
            {
                string content = await client.GetStringAsync(url);
                return ParseEmojiData(content);
            }
        }

        private Dictionary<string, List<EmojiGroup>> ParseEmojiData(string content)
        {
            var emojiData = new Dictionary<string, List<EmojiGroup>>();
            string[] lines = content.Split('\n');

            string currentGroup = "";
            string currentSubgroup = "";
            List<EmojiItem> currentItems = new();

            foreach (string line in lines)
            {
                string trimmedLine = line.Trim();

                if (trimmedLine.StartsWith("# group:"))
                {
                    if (!string.IsNullOrEmpty(currentGroup) && !string.IsNullOrEmpty(currentSubgroup))
                    {
                        SaveCurrentSubgroup(emojiData, currentGroup, currentSubgroup, currentItems);
                    }

                    currentGroup = trimmedLine.Substring(9).Trim();
                    if (!emojiData.ContainsKey(currentGroup))
                    {
                        emojiData[currentGroup] = new List<EmojiGroup>();
                    }
                    currentItems = new();
                }
                else if (trimmedLine.StartsWith("# subgroup:"))
                {
                    if (!string.IsNullOrEmpty(currentSubgroup))
                    {
                        SaveCurrentSubgroup(emojiData, currentGroup, currentSubgroup, currentItems);
                    }

                    currentSubgroup = trimmedLine.Substring(12).Trim();
                    currentItems = new();
                }
                else if (!string.IsNullOrEmpty(trimmedLine) && !trimmedLine.StartsWith("#"))
                {
                    var emojiItem = ParseEmojiLine(trimmedLine);
                    if (emojiItem != null && (emojiItem.Status == "fully-qualified" || emojiItem.Status == "component"))
                    {
                        currentItems.Add(emojiItem);
                    }
                }
            }

            if (!string.IsNullOrEmpty(currentGroup) && !string.IsNullOrEmpty(currentSubgroup))
            {
                SaveCurrentSubgroup(emojiData, currentGroup, currentSubgroup, currentItems);
            }

            return emojiData;
        }

        private void SaveCurrentSubgroup(Dictionary<string, List<EmojiGroup>> emojiData, string group, string subgroup, List<EmojiItem> items)
        {
            if (items.Count > 0 && emojiData.ContainsKey(group))
            {
                var emojiGroup = emojiData[group].FirstOrDefault(g => g.Subgroup == subgroup);
                if (emojiGroup == null)
                {
                    emojiGroup = new EmojiGroup { Subgroup = subgroup };
                    emojiData[group].Add(emojiGroup);
                }
                emojiGroup.Items.AddRange(items);
            }
        }

        private EmojiItem? ParseEmojiLine(string line)
        {
            try
            {
                var match = Regex.Match(line, @"^([0-9A-F ]+)\s*;\s*(\S+)\s*#\s*(\S+)\s+E\d+\.\d+\s+(.+)$");
                if (match.Success)
                {
                    return new EmojiItem
                    {
                        CodePoint = match.Groups[1].Value.Trim(),
                        Status = match.Groups[2].Value.Trim(),
                        EmojiChar = match.Groups[3].Value.Trim(),
                        Name = match.Groups[4].Value.Trim()
                    };
                }
            }
            catch { }

            return null;
        }
    }
}