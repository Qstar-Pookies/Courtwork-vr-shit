// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
public class Swing : MonoBehaviour // TypeDefIndex: 2639
{
	// Fields
	public Vector3 axis; // 0x20
	public float amplitude; // 0x2C
	public float period; // 0x30
	private Quaternion rot0; // 0x34

	// Methods

	private void Start()
	{
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Quaternion_o UVar1;

		__this_00 = UnityEngine_Component.get_transform(this);
		if (__this_00 != null) {
			UVar1 = UnityEngine_Transform.get_localRotation(__this_00);
			(this.rot0).x = UVar1.x;
			(this.rot0).y = UVar1.y;
			(this.rot0).z = UVar1.z;
			(this.rot0).w = UVar1.w;
			return;
		}
		ThrowNullReferenceException();
	}

	private void Update()
	{
		UnityEngine_Transform_o *__this_00;
		float fVar1;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		UnityEngine_Quaternion_o UVar9;
		UnityEngine_Vector3_o UStack_50;
		float fVar2;
		float fVar3;

		fVar4 = this.amplitude;
		fVar1 = UnityEngine_Time.get_time();
		fVar1 = (float)func_0x05c33a30((fVar1 * 3.1415927 + fVar1 * 3.1415927) / this.period);
		__this_00 = UnityEngine_Component.get_transform(this);
		UStack_50.x = (this.axis).x;
		UStack_50.y = (this.axis).y;
		fVar5 = (this.rot0).x;
		fVar7 = (this.rot0).y;
		UStack_50.z = (this.axis).z;
		fVar6 = (this.rot0).z;
		fVar8 = (this.rot0).w;
		UVar9 = UnityEngine_Quaternion.Internal_AngleAxis(fVar4 * fVar1,&UStack_50);
		fVar3 = UVar9.w;
		fVar2 = UVar9.z;
		fVar4 = UVar9.y;
		fVar1 = UVar9.x;
		if (__this_00 != null) {
			UVar9.w = ((fVar8 * fVar3 - fVar5 * fVar1) - fVar7 * fVar4) - fVar6 * fVar2;
			UVar9.z = (fVar5 * fVar4 + fVar8 * fVar2 + fVar6 * fVar3) - fVar7 * fVar1;
			UVar9.y = (fVar6 * fVar1 + fVar8 * fVar4 + fVar7 * fVar3) - fVar5 * fVar2;
			UVar9.x = (fVar7 * fVar2 + fVar8 * fVar1 + fVar5 * fVar3) - fVar6 * fVar4;
			UnityEngine_Transform.set_localRotation(__this_00,UVar9);
			return;
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		undefined8 uVar1;
		float fVar2;

		uVar1 = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[3].field_0xc;
		fVar2 = *(float *)((long)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[4].interfaceType + 4);
		this.amplitude = 55.0;
		this.period = 7.0;
		(this.axis).x = (float)(int)uVar1;
		(this.axis).y = (float)(int)((ulong)uVar1 >> 0x20);
		(this.axis).z = fVar2;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}
}

