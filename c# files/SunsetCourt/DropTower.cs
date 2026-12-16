// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
public class DropTower : MonoBehaviour // TypeDefIndex: 1994
{
	// Fields
	public float height; // 0x20
	public float climbTime; // 0x24
	public float holdTop; // 0x28
	public float dropTime; // 0x2C
	public float holdBottom; // 0x30
	private Vector3 p0; // 0x34
	private float t; // 0x40

	// Methods

	private void Start()
	{
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Vector3_o UVar1;

		__this_00 = UnityEngine_Component.get_transform(this);
		if (__this_00 != null) {
			UVar1 = UnityEngine_Transform.get_localPosition(__this_00);
			(this.p0).x = UVar1.x;
			(this.p0).y = UVar1.y;
			(this.p0).z = UVar1.z;
			return;
		}
		ThrowNullReferenceException();
	}

	private void Update()
	{
		UnityEngine_Transform_o *pUVar1;
		long lVar2;
		float fVar3;
		undefined8 uVar4;
		undefined4 uVar5;
		undefined4 uVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fStack_2c;
		float fStack_28;
		float fStack_24;

		fVar9 = this.t;
		fVar8 = this.climbTime + this.holdTop + this.dropTime + this.holdBottom;
		fVar3 = UnityEngine_Time.get_deltaTime();
		fVar9 = fVar9 + fVar3;
		fVar9 = fVar9 - fVar8 * (float)(int)(fVar9 / fVar8);
		fVar3 = 0.0;
		if ((0.0 <= fVar9) && (fVar3 = fVar9, fVar8 < fVar9)) {
			fVar3 = fVar8;
		}
		fVar9 = this.climbTime;
		this.t = fVar3;
		if (fVar9 <= fVar3) {
			fVar8 = 1.0;
			fVar7 = fVar9 + this.holdTop;
			if (fVar7 <= fVar3) {
				fVar8 = 0.0;
				if (fVar3 < fVar7 + this.dropTime) {
					fVar3 = ((fVar3 - fVar9) - this.holdTop) / this.dropTime;
					fVar8 = 1.0 - fVar3 * fVar3;
				}
			}
		}
		else {
			fVar3 = fVar3 / fVar9;
			fVar9 = 0.0;
			if ((0.0 <= fVar3) && (fVar9 = fVar3, 1.0 < fVar3)) {
				fVar9 = 1.0;
			}
			fVar8 = fVar9 * fVar9 * 3.0 - fVar9 * fVar9 * (fVar9 + fVar9);
			fVar8 = fVar8 + (1.0 - fVar8) * 0.0;
		}
		pUVar1 = UnityEngine_Component.get_transform(this);
		uVar5 = (this.p0).x;
		uVar6 = (this.p0).y;
		fVar8 = fVar8 * this.height;
		uVar4 = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[1].offset;
		fStack_2c = (float)uVar5 + (float)uVar4 * fVar8;
		fStack_28 = (float)uVar6 + (float)((ulong)uVar4 >> 0x20) * fVar8;
		fStack_24 = (this.p0).z + *(float *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2].interfaceType * fVar8;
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
		(*pcRam00000000063ba308)(lVar2,&fStack_2c);
		return;
	}

	public void .ctor()
	{
		this.holdBottom = 4.0;
		this.holdTop = 2.5;
		this.dropTime = 1.6;
		this.height = 18.0;
		this.climbTime = 9.0;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}
}

