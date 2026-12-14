//Objekt u chunk sceni koji ovisi o stanju svijeta.
//Streamer ga zove nakon ucitavanja chunka - zato se stanje cita u Init, a NE u Start
//(u Startu WorldState jos nije predan).
public interface IChunkObject
{
    void Init(WorldState world);
}
