using UnityEngine;

//Stabilan ID objekta u chunk sceni - isti pri svakom ucitavanju i u buildu.
//Komponenta ide na objekt U SCENI, ne na prefab (inace sve instance dijele ID).
public class PersistentId : MonoBehaviour
{
    [SerializeField] string _id;

    public string Id => _id;

#if UNITY_EDITOR
    //Unity ovo zove kad se komponenta doda u Editoru - ID se generira jednom, ne u igri
    void Reset() => _id = System.Guid.NewGuid().ToString("N");

    //Ctrl+D kopira i ID: na kopiji desni klik na komponentu -> Novi ID
    [ContextMenu("Novi ID")]
    void NewId()
    {
        UnityEditor.Undo.RecordObject(this, "Novi ID");
        _id = System.Guid.NewGuid().ToString("N");
        UnityEditor.EditorUtility.SetDirty(this);
    }
#endif
}
