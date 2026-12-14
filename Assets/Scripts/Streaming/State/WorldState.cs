using System;
using System.Collections.Generic;

//Model stanja svijeta; zivi u CORE sceni, stvara ga composition root (GameBootstrap).
//Pamti samo razliku u odnosu na scene: ID-jeve otvorenog, ubijenog, pokupljenog.
//Bez MonoBehavioura i bez scene - moze se testirati i spremati bez Unityja.
public class WorldState
{
    readonly HashSet<string> _done = new();   // otvoreno, ubijeno, pokupljeno...

    public event Action<string> Changed;      // npr. za spremanje ili UI

    public int Count => _done.Count;

    public bool IsDone(string id) => _done.Contains(id);

    public void MarkDone(string id)
    {
        if (_done.Add(id)) Changed?.Invoke(id);
    }

    // za spremanje igre (JsonUtility ne zna HashSet, zna List)
    public List<string> ToList() => new(_done);

    public void Load(IEnumerable<string> ids)
    {
        _done.Clear();
        _done.UnionWith(ids);
    }
}
