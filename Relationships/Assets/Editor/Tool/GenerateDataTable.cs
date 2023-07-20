using UnityEditor;

namespace EditorTool
{
    public class GenerateDataTable
    {
        [MenuItem("Game Framework/GenerateDataTable", false, 0)]
        public static void Generate()
        {
            CasualFramework.Editor.DataTableTools.DataTableGenerator.GenerateDataTables();
        }
    }
}