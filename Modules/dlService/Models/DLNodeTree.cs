using System.Text.Json.Serialization;

namespace aiDlBot.Modules.dlService.Models
{
    public class DLNodeTree
    {
        [JsonPropertyName("tree")]
        public List<TreeNodeModel> Tree { get; set; } = [];
    }

    public class TreeNodeModel
    {
        [JsonPropertyName("nodeId")]
        public int NodeId { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [JsonPropertyName("isFolder")]
        public bool IsFolder { get; set; }

        [JsonPropertyName("children")]
        public List<TreeNodeModel> Children { get; set; } = [];
    }
}
