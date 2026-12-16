// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
public struct BallSnap // TypeDefIndex: 2356
{
	// Fields
	public uint id; // 0x0
	public uint seq; // 0x4
	public double t; // 0x8
	public Vector3 pos; // 0x10
	public Vector3 vel; // 0x1C
	public Vector3 angVel; // 0x28
	public Quaternion rot; // 0x34
	public byte state; // 0x44
	public int look; // 0x48

	// Methods

	public void NetworkSerialize(NetBuf s)
	{
		int *method_00;
		int iVar1;
		uint uVar2;
		System_Byte_array *pSVar3;

		SunsetCourt_NetBuf.SerializeValue(s,&this.id,method);
		SunsetCourt_NetBuf.SerializeValue(s,&this.seq,method);
		SunsetCourt_NetBuf.SerializeValue(s,&this.t,method);
		SunsetCourt_NetBuf.SerializeValue(s,&this.pos,method);
		SunsetCourt_NetPack.Rot(s,&this.rot,method);
		SunsetCourt_NetPack.Vec(s,&this.vel,1000.0,method);
		SunsetCourt_NetPack.Vec(s,&this.angVel,500.0,method);
		SunsetCourt_NetBuf.SerializeValue(s,&this.state,method);
		method_00 = &this.look;
		if (s._IsWriter_k__BackingField == false) {
			uVar2 = SunsetCourt_NetBuf.R32(s,method_00);
			*method_00 = uVar2;
			return;
		}
		iVar1 = *method_00;
		SunsetCourt_NetBuf.Room(s,4,method);
		uVar2 = s.pos;
		pSVar3 = s.buf;
		s.pos = uVar2 + 1;
		if (pSVar3 != null) {
			if (uVar2 < (uint)pSVar3.Length) {
				pSVar3[(int)uVar2] = (byte)iVar1;
				uVar2 = s.pos;
				pSVar3 = s.buf;
				s.pos = uVar2 + 1;
				if (pSVar3 == null) goto LAB_02849930;
				if (uVar2 < (uint)pSVar3.Length) {
					pSVar3[(int)uVar2] = (byte)((uint)iVar1 >> 8);
					uVar2 = s.pos;
					pSVar3 = s.buf;
					s.pos = uVar2 + 1;
					if (pSVar3 == null) goto LAB_02849930;
					if (uVar2 < (uint)pSVar3.Length) {
						pSVar3[(int)uVar2] = (byte)((uint)iVar1 >> 0x10);
						uVar2 = s.pos;
						pSVar3 = s.buf;
						s.pos = uVar2 + 1;
						if (pSVar3 == null) goto LAB_02849930;
						if (uVar2 < (uint)pSVar3.Length) {
							pSVar3[(int)uVar2] = (byte)((uint)iVar1 >> 0x18);
							return;
						}
					}
				}
			}
			ThrowIndexOutOfRangeException();
		}
		LAB_02849930:
		ThrowNullReferenceException();
	}
}

