using aiDlBot.Modules.dlService.Models;

namespace aiDlBot.Modules.dlService
{
    public static class DLTreeParse
    {

        public static List<int> Parse(DLNodeTree dlNodeTree)
        {
            List<int> output = new List<int>();

            RecursiveParse(dlNodeTree.Tree, output);

            return output;
        }

        private static void RecursiveParse(List<TreeNodeModel> dlNode, List<int> output)
        {
            if (dlNode == null)
                return;


            foreach (TreeNodeModel node in dlNode)
            {
                if (node.IsFolder)
                {
                    RecursiveParse(node.Children, output);
                }
                else
                {
                    output.Add(node.NodeId);
                }
            }
        }

    }
}
