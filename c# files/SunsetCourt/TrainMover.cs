// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
public class TrainMover : MonoBehaviour // TypeDefIndex: 2650
{
	// Fields
	public float from; // 0x20
	public float to; // 0x24
	public float speed; // 0x28
	[Tooltip("Seconds the line is empty between trains.")]
	public float gap; // 0x2C
	private float t; // 0x30

	// Methods

	private void Update()
	{
		UnityEngine_Transform_o *pUVar1;
		long lVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;

		fVar5 = this.gap;
		fVar7 = this.from;
		fVar6 = this.to;
		fVar8 = this.t;
		fVar4 = 0.1;
		if (0.1 <= this.speed) {
			fVar4 = this.speed;
		}
		fVar3 = UnityEngine_Time.get_deltaTime();
		fVar4 = (float)func_0x05c33ab0(fVar8 + fVar3,fVar5 + (fVar6 - fVar7) / fVar4);
		this.t = fVar4;
		pUVar1 = UnityEngine_Component.get_transform(this);
		if (pUVar1 != null) {
			UnityEngine_Transform.get_localPosition(pUVar1);
			pUVar1 = UnityEngine_Component.get_transform(this);
			if (pUVar1 != null) {
				if (pUVar1 == null) {
					ThrowNullReferenceException(0,0);
				}
				lVar2 = pUVar1.m_CachedPtr;
				if (lVar2 == 0) {
					FUN_05931ee8(pUVar1,0);
				}
				if (pcRam00000000063ba308 == (code *)0x0) {
					pcRam00000000063ba308 = (code *)func_0x02614fa0(&UNK_0117efef /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */);
				}
				(*pcRam00000000063ba308)(lVar2,&stack0xffffffffffffffd4);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		this.speed = 16.0;
		this.gap = 6.0;
		this.from = -400.0;
		this.to = 300.0;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}
}

