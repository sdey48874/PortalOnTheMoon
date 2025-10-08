//using UnityEditor;
//using UnityEngine.UIElements;

//[CustomEditor(typeof(Trigger))]
//public class TriggerTypeSelector : Editor
//{
//    public VisualTreeAsset m_InspectorXML;

//    public override VisualElement CreateInspectorGUI()
//    {
//        // Create a new VisualElement to be the root of our Inspector UI.
//        VisualElement myInspector = new();

//        // Load the UXML file.
//        m_InspectorXML = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/Triggers/Trigger_Inspector.uxml");

//        // Instantiate the UXML.
//        myInspector = m_InspectorXML.Instantiate();

//        // Return the finished Inspector UI.
//        return myInspector;
//    }

//}
