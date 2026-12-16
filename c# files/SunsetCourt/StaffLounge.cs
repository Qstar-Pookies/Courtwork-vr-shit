// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
[ExecuteAlways]
public sealed class StaffLounge : MonoBehaviour // TypeDefIndex: 2627
{
	// Fields
	public Texture2D reflection; // 0x20
	public Volume look; // 0x28
	public Transform exitSlab; // 0x30

	// Methods

	private void OnEnable()
	{
		System_String_o *name;
		bool bVar1;
		int iVar2;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *extraout_x1;
		UnityEngine_Texture_o *value;
		UnityEngine_Texture2D_o *x;

		x = this.reflection;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		name = "_LoungeEnv";
		if (bVar1) {
			value = this.reflection;
		}
		else {
			value = UnityEngine_Texture2D.get_blackTexture();
		}
		UnityEngine_Shader.SetGlobalTexture(name,value);
		__this_00 = UnityEngine_Component.get_transform(this);
		if (__this_00 != null) {
			UnityEngine_Transform.get_position(__this_00);
			iVar2 = UnityEngine_Shader.PropertyToID("_LoungeOrigin");
			if (pcRam00000000063b8e40 == (code *)0x0) {
				pcRam00000000063b8e40 = (code *)func_0x02614fa0(&UNK_0111d32f /* constant table: int[] {1953066581, 1735279993, 778399337, 1684105299} */);
			}
			(*pcRam00000000063b8e40)(iVar2,&stack0xffffffffffffffd0);
			return;
		}
		ThrowNullReferenceException();
	}

	public void Apply()
	{
		System_String_o *name;
		bool bVar1;
		int iVar2;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *extraout_x1;
		UnityEngine_Texture_o *value;
		UnityEngine_Texture2D_o *x;

		x = this.reflection;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		name = "_LoungeEnv";
		if (bVar1) {
			value = this.reflection;
		}
		else {
			value = UnityEngine_Texture2D.get_blackTexture();
		}
		UnityEngine_Shader.SetGlobalTexture(name,value);
		__this_00 = UnityEngine_Component.get_transform(this);
		if (__this_00 != null) {
			UnityEngine_Transform.get_position(__this_00);
			iVar2 = UnityEngine_Shader.PropertyToID("_LoungeOrigin");
			if (pcRam00000000063b8e40 == (code *)0x0) {
				pcRam00000000063b8e40 = (code *)func_0x02614fa0(&UNK_0111d32f /* constant table: int[] {1953066581, 1735279993, 778399337, 1684105299} */);
			}
			(*pcRam00000000063b8e40)(iVar2,&stack0xffffffffffffffd0);
			return;
		}
		ThrowNullReferenceException();
	}

	public void SetInside(bool inside)
	{
		bool bVar1;
		UnityEngine_Rendering_Volume_o *pUVar2;
		float fVar3;

		pUVar2 = this.look;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar2,null);
		if (!bVar1) {
			pUVar2 = this.look;
			fVar3 = 1.0;
			if (!inside) {
				fVar3 = 0.0;
			}
			if (pUVar2.weight != fVar3) {
				pUVar2.weight = fVar3;
			}
		}
		return;
	}

	public void .ctor()
	{
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}
}

