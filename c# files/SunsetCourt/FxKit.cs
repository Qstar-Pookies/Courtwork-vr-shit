// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class FxKit.<>c // TypeDefIndex: 2447
{
	// Fields
	public static readonly FxKit.<>c <>9; // 0x0
	public static Func<float, float, float> <>9__14_0; // 0x8
	public static Func<float, float, float> <>9__16_0; // 0x10
	public static Func<float, float, float> <>9__18_0; // 0x18
	public static Func<float, float, float> <>9__20_0; // 0x20
	public static Func<float, float, float> <>9__22_0; // 0x28
	public static Func<float, float, float> <>9__25_0; // 0x30
	public static Func<float, float, float> <>9__27_0; // 0x38
	public static Func<float, float, float> <>9__29_0; // 0x40
	public static Func<float, float, float> <>9__31_0; // 0x48
	public static Func<float, float, float> <>9__33_0; // 0x50
	public static Func<float, float, float> <>9__35_0; // 0x58

	// Methods

	private static void .cctor()
	{
		Il2CppClass *this;

		this = func_0x02615454(SunsetCourt_FxKit_<>c_TypeInfo);
		System_Object.ctor(this);
		SunsetCourt_FxKit_<>c_TypeInfo.interfaceOffsets.interfaceType = this;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)SunsetCourt_FxKit_<>c_TypeInfo.interfaceOffsets >> 0xc & 0x3f), ((ulong)SunsetCourt_FxKit_<>c_TypeInfo.interfaceOffsets >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	public void .ctor()
	{
		return;
	}

	internal float <get_Pad>b__14_0(float u, float v)
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;

		fVar6 = u + -0.5 + u + -0.5;
		fVar7 = v + -0.5 + v + -0.5;
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088(System_Math_TypeInfo,method);
		}
		fVar8 = SQRT(fVar6 * fVar6 + fVar7 * fVar7);
		fVar7 = (float)func_0x05c33a40(fVar7,fVar6);
		fVar6 = 0.0;
		if (fVar8 < 0.92) {
			fVar6 = 1.0;
			if (fVar8 / 0.92 <= 1.0) {
				fVar6 = fVar8 / 0.92;
			}
			fVar6 = fVar6 * -0.22 + 0.38;
		}
		fVar2 = (fVar7 / 6.2831855) * 24.0;
		fVar2 = fVar2 - (float)(int)fVar2;
		fVar7 = 0.0;
		if ((0.0 <= fVar2) && (fVar7 = fVar2, 1.0 < fVar2)) {
			fVar7 = 1.0;
		}
		fVar3 = ABS(fVar8 + -0.6) / 0.012;
		fVar4 = ABS(fVar8 + -0.94) / 0.035;
		fVar2 = 1.0;
		if (fVar3 <= 1.0) {
			fVar2 = fVar3;
		}
		fVar5 = ABS(fVar8 + -0.12) / 0.02;
		fVar3 = 1.0;
		if (fVar4 <= 1.0) {
			fVar3 = fVar4;
		}
		fVar4 = 0.9;
		bVar1 = false;
		if ((fVar7 < 0.32) && (bVar1 = false, !NAN(fVar8))) {
			bVar1 = fVar8 < 0.83;
		}
		if (!(bool)(bVar1 & 0.72 < fVar8)) {
			fVar4 = 0.0;
		}
		fVar7 = 1.0;
		if (fVar5 <= 1.0) {
			fVar7 = fVar5;
		}
		fVar8 = (1.0 - fVar7 * fVar7 * (3.0 - (fVar7 + fVar7))) * 0.6;
		fVar7 = (1.0 - fVar2 * fVar2 * (3.0 - (fVar2 + fVar2))) * 0.85;
		if (fVar4 <= fVar8) {
			fVar4 = fVar8;
		}
		fVar8 = 1.0 - fVar3 * fVar3 * (3.0 - (fVar3 + fVar3));
		if (fVar7 <= fVar4) {
			fVar7 = fVar4;
		}
		if (fVar8 <= fVar7) {
			fVar8 = fVar7;
		}
		if (fVar6 <= fVar8) {
			fVar6 = fVar8;
		}
		return fVar6;
	}

	internal float <get_SpotFill>b__16_0(float u, float v)
	{
		MethodInfo *extraout_x1;
		float fVar1;
		float fVar2;
		float fVar3;

		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088(System_Math_TypeInfo,method);
		}
		fVar1 = SQRT((u + -0.5) * (u + -0.5) + (v + -0.5) * (v + -0.5));
		fVar1 = fVar1 + fVar1;
		fVar3 = (fVar1 + -0.8) / 0.014999986;
		fVar2 = 0.0;
		if ((0.0 <= fVar3) && (fVar2 = fVar3, 1.0 < fVar3)) {
			fVar2 = 1.0;
		}
		fVar1 = fVar1 / 0.8;
		fVar3 = 0.0;
		if ((0.0 <= fVar1) && (fVar3 = fVar1, 1.0 < fVar1)) {
			fVar3 = 1.0;
		}
		return (1.0 - fVar2 * fVar2 * (3.0 - (fVar2 + fVar2))) * (fVar3 * -0.17000002 + 0.95);
	}

	internal float <get_SpotRim>b__18_0(float u, float v)
	{
		MethodInfo *extraout_x1;
		float fVar1;
		float fVar2;
		undefined8 uVar3;
		float fVar4;

		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088(System_Math_TypeInfo,method);
		}
		fVar1 = SQRT((u + -0.5) * (u + -0.5) + (v + -0.5) * (v + -0.5));
		fVar1 = fVar1 + fVar1;
		fVar4 = (fVar1 + -0.845) / 0.014999986;
		fVar2 = 0.0;
		if ((0.0 <= fVar4) && (fVar2 = fVar4, 1.0 < fVar4)) {
			fVar2 = 1.0;
		}
		fVar4 = (fVar1 + -0.975) / 0.014999986;
		fVar1 = 0.0;
		if ((0.0 <= fVar4) && (fVar1 = fVar4, 1.0 < fVar4)) {
			fVar1 = 1.0;
		}
		uVar3 = NEON_fmov(0x40400000,4);
		return (1.0 - fVar1 * fVar1 * ((float)((ulong)uVar3 >> 0x20) - (fVar1 + fVar1))) * fVar2 * fVar2 * ((float)uVar3 - (fVar2 + fVar2));
	}

	internal float <get_Dash>b__20_0(float u, float v)
	{
		MethodInfo *extraout_x1;
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;

		fVar3 = u + -0.5 + u + -0.5;
		fVar4 = v + -0.5 + v + -0.5;
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088(System_Math_TypeInfo,method);
		}
		fVar1 = (float)func_0x05c33a40(fVar4,fVar3);
		fVar2 = (fVar1 / 6.2831855) * 16.0;
		fVar2 = fVar2 - (float)(int)fVar2;
		fVar1 = 0.0;
		if ((0.0 <= fVar2) && (fVar1 = fVar2, 1.0 < fVar2)) {
			fVar1 = 1.0;
		}
		fVar4 = ABS(SQRT(fVar3 * fVar3 + fVar4 * fVar4) + -0.93) / 0.03;
		fVar3 = 1.0;
		if (0.55 <= fVar1) {
			fVar3 = 0.0;
		}
		fVar1 = 1.0;
		if (fVar4 <= 1.0) {
			fVar1 = fVar4;
		}
		return (1.0 - fVar1 * fVar1 * (3.0 - (fVar1 + fVar1))) * fVar3;
	}

	internal float <get_Beam>b__22_0(float u, float v)
	{
		float fVar1;
		float fVar2;

		fVar2 = (ABS(u + u + -1.0) + -1.0) / -0.85;
		fVar1 = 0.0;
		if ((0.0 <= fVar2) && (fVar1 = fVar2, 1.0 < fVar2)) {
			fVar1 = 1.0;
		}
		fVar2 = (float)func_0x05c33a90(1.0 - v,0x3fcccccd);
		return fVar2 * fVar1 * fVar1 * (3.0 - (fVar1 + fVar1)) * 0.8;
	}

	internal float <get_Line>b__25_0(float u, float v)
	{
		float fVar1;
		float fVar2;
		float fVar3;

		fVar2 = ABS(v + v + -1.0);
		fVar3 = 1.0 - fVar2;
		fVar1 = 0.0;
		if ((0.0 <= fVar3) && (fVar1 = fVar3, 1.0 < fVar3)) {
			fVar1 = 1.0;
		}
		fVar3 = (0.42 - fVar2) * 6.0;
		fVar2 = 0.0;
		if ((0.0 <= fVar3) && (fVar2 = fVar3, 1.0 < fVar3)) {
			fVar2 = 1.0;
		}
		return fVar1 * fVar1 * 0.55 + fVar2 * 0.45;
	}

	internal float <get_Ring>b__27_0(float u, float v)
	{
		MethodInfo *extraout_x1;
		float fVar1;
		float fVar2;
		float fVar3;

		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088(System_Math_TypeInfo,method);
		}
		fVar1 = SQRT((u + -0.5) * (u + -0.5) + (v + -0.5) * (v + -0.5));
		fVar2 = ABS(fVar1 + fVar1 + -0.86) / 0.14;
		fVar3 = 1.0 - fVar2;
		fVar1 = 0.0;
		if ((0.0 <= fVar3) && (fVar1 = fVar3, 1.0 < fVar3)) {
			fVar1 = 1.0;
		}
		fVar3 = (0.42 - fVar2) * 6.0;
		fVar2 = 0.0;
		if ((0.0 <= fVar3) && (fVar2 = fVar3, 1.0 < fVar3)) {
			fVar2 = 1.0;
		}
		return fVar1 * fVar1 * 0.55 + fVar2 * 0.45;
	}

	internal float <get_Disc>b__29_0(float u, float v)
	{
		MethodInfo *extraout_x1;
		float fVar1;
		float fVar2;
		float fVar3;

		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088(System_Math_TypeInfo,method);
		}
		fVar1 = SQRT((u + -0.5) * (u + -0.5) + (v + -0.5) * (v + -0.5));
		fVar1 = fVar1 + fVar1;
		fVar3 = 1.0 - fVar1;
		fVar2 = 0.0;
		if ((0.0 <= fVar3) && (fVar2 = fVar3, 1.0 < fVar3)) {
			fVar2 = 1.0;
		}
		fVar3 = (0.98 - fVar1) * 40.0;
		fVar1 = 0.0;
		if ((0.0 <= fVar3) && (fVar1 = fVar3, 1.0 < fVar3)) {
			fVar1 = 1.0;
		}
		return fVar2 * fVar2 * 0.9 + fVar1 * 0.1;
	}

	internal float <get_Glow>b__31_0(float u, float v)
	{
		MethodInfo *extraout_x1;
		float fVar1;
		float fVar2;

		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088(System_Math_TypeInfo,method);
		}
		fVar1 = SQRT((u + -0.5) * (u + -0.5) + (v + -0.5) * (v + -0.5));
		fVar2 = 1.0 - (fVar1 + fVar1);
		fVar1 = 0.0;
		if ((0.0 <= fVar2) && (fVar1 = fVar2, 1.0 < fVar2)) {
			fVar1 = 1.0;
		}
		return fVar1 * fVar1 * fVar1;
	}

	internal float <get_Bar>b__33_0(float u, float v)
	{
		float fVar1;
		float fVar2;
		undefined8 uVar3;
		float fVar4;

		fVar4 = (ABS(u + u + -1.0) + -1.0) / -0.45;
		fVar1 = 0.0;
		if ((0.0 <= fVar4) && (fVar1 = fVar4, 1.0 < fVar4)) {
			fVar1 = 1.0;
		}
		fVar2 = (ABS(v + v + -1.0) + -1.0) / -0.39999998;
		fVar4 = 0.0;
		if ((0.0 <= fVar2) && (fVar4 = fVar2, 1.0 < fVar2)) {
			fVar4 = 1.0;
		}
		uVar3 = NEON_fmov(0x40400000,4);
		return fVar1 * fVar1 * ((float)uVar3 - (fVar1 + fVar1)) * fVar4 * fVar4 * ((float)((ulong)uVar3 >> 0x20) - (fVar4 + fVar4));
	}

	internal float <get_Grid>b__35_0(float u, float v)
	{
		float fVar1;
		float fVar2;
		undefined8 uVar3;
		float fVar4;

		fVar1 = (float)(int)(u * 4.0);
		fVar4 = u * 4.0 - fVar1;
		fVar2 = 0.0;
		if ((0.0 <= fVar4) && (fVar2 = fVar4, 1.0 < fVar4)) {
			fVar2 = 1.0;
		}
		fVar1 = (float)func_0x05c33ab0(fVar1,0x40000000);
		fVar4 = v * 4.0 + fVar1 * 0.5;
		fVar4 = fVar4 - (float)(int)fVar4;
		fVar1 = 0.0;
		if ((0.0 <= fVar4) && (fVar1 = fVar4, 1.0 < fVar4)) {
			fVar1 = 1.0;
		}
		fVar4 = (ABS(fVar2 + -0.5) + -0.44) / 0.060000002;
		fVar2 = 0.0;
		if ((0.0 <= fVar4) && (fVar2 = fVar4, 1.0 < fVar4)) {
			fVar2 = 1.0;
		}
		fVar4 = (ABS(fVar1 + -0.5) + -0.44) / 0.060000002;
		fVar1 = 0.0;
		if ((0.0 <= fVar4) && (fVar1 = fVar4, 1.0 < fVar4)) {
			fVar1 = 1.0;
		}
		uVar3 = NEON_fmov(0x40400000,4);
		fVar2 = fVar2 * fVar2 * ((float)uVar3 - (fVar2 + fVar2));
		fVar1 = fVar1 * fVar1 * ((float)((ulong)uVar3 >> 0x20) - (fVar1 + fVar1));
		if (fVar2 <= fVar1) {
			fVar2 = fVar1;
		}
		return fVar2 * 0.9 + 0.08;
	}
}

// Namespace: SunsetCourt
public static class FxKit // TypeDefIndex: 2448
{
	// Fields
	public const HideFlags Temp = 20;
	private static Shader shader; // 0x0
	private static Texture2D line; // 0x8
	private static Texture2D ring; // 0x10
	private static Texture2D disc; // 0x18
	private static Texture2D glow; // 0x20
	private static Texture2D grid; // 0x28
	private static Texture2D bar; // 0x30
	private static Texture2D pad; // 0x38
	private static Texture2D dash; // 0x40
	private static Texture2D beam; // 0x48
	private static Texture2D spotFill; // 0x50
	private static Texture2D spotRim; // 0x58

	// Properties
	public static Texture2D Pad { get; }
	public static Texture2D SpotFill { get; }
	public static Texture2D SpotRim { get; }
	public static Texture2D Dash { get; }
	public static Texture2D Beam { get; }
	public static Texture2D Line { get; }
	public static Texture2D Ring { get; }
	public static Texture2D Disc { get; }
	public static Texture2D Glow { get; }
	public static Texture2D Bar { get; }
	public static Texture2D Grid { get; }

	// Methods

	public static Texture2D get_Pad()
	{
		SunsetCourt_FxKit_c *pSVar1;
		SunsetCourt_FxKit___c_c *pSVar2;
		bool bVar3;
		MethodInfo *in_x4;
		UnityEngine_Object_o *x;
		UnityEngine_Texture2D_o *pUVar4;
		System_Func_float__float__float__o *this;
		Il2CppClass *object;

		x = *(UnityEngine_Object_o **)&SunsetCourt_FxKit_TypeInfo.interfaceOffsets[3].offset;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar3 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar3) {
			pUVar4 = *(UnityEngine_Texture2D_o **)&SunsetCourt_FxKit_TypeInfo.interfaceOffsets[3].offset;
		}
		else {
			if (*(int *)&SunsetCourt_FxKit_<>c_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			this = *(System_Func_float__float__float__o **) &SunsetCourt_FxKit_<>c_TypeInfo.interfaceOffsets.offset;
			if (this == null) {
				object = SunsetCourt_FxKit_<>c_TypeInfo.interfaceOffsets.interfaceType;
				this =  func_0x02615454(System_Func<float,_float,_float>_TypeInfo);
				System_Func<float,_float,_float>.ctor(this,object, (longlong)Method_SunsetCourt_FxKit_<>c_<get_Pad>b__14_0__,null);
				pSVar2 = SunsetCourt_FxKit_<>c_TypeInfo;
				*(System_Func_float__float__float__o **) &SunsetCourt_FxKit_<>c_TypeInfo.interfaceOffsets.offset = this;
				func_0x02614f88(&pSVar2.interfaceOffsets.offset,this);
			}
			pUVar4 = SunsetCourt_FxKit.Make(0x100,0x100,this,false,in_x4);
			pSVar1 = SunsetCourt_FxKit_TypeInfo;
			*(UnityEngine_Texture2D_o **)&SunsetCourt_FxKit_TypeInfo.interfaceOffsets[3].offset = pUVar4;
			func_0x02614f88(&pSVar1.interfaceOffsets[3].offset,pUVar4);
		}
		return pUVar4;
	}

	public static Texture2D get_SpotFill()
	{
		SunsetCourt_FxKit_c *pSVar1;
		SunsetCourt_FxKit___c_c *pSVar2;
		bool bVar3;
		MethodInfo *in_x4;
		Il2CppClass *pIVar4;
		Il2CppClass *object;

		pIVar4 = SunsetCourt_FxKit_TypeInfo.interfaceOffsets[5].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pIVar4,null);
		if (bVar3) {
			pIVar4 = SunsetCourt_FxKit_TypeInfo.interfaceOffsets[5].interfaceType;
		}
		else {
			if (*(int *)&SunsetCourt_FxKit_<>c_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pIVar4 = SunsetCourt_FxKit_<>c_TypeInfo.interfaceOffsets[1].interfaceType;
			if (pIVar4 == null) {
				object = SunsetCourt_FxKit_<>c_TypeInfo.interfaceOffsets.interfaceType;
				pIVar4 = func_0x02615454(System_Func<float,_float,_float>_TypeInfo);
				System_Func<float,_float,_float>.ctor(pIVar4,object, (longlong)Method_SunsetCourt_FxKit_<>c_<get_SpotFill>b__16_0__, 0x0);
				pSVar2 = SunsetCourt_FxKit_<>c_TypeInfo;
				SunsetCourt_FxKit_<>c_TypeInfo.interfaceOffsets[1].interfaceType = pIVar4;
				func_0x02614f88(pSVar2.interfaceOffsets + 1,pIVar4);
			}
			pIVar4 =  SunsetCourt_FxKit.Make(0x100,0x100,pIVar4,false,in_x4);
			pSVar1 = SunsetCourt_FxKit_TypeInfo;
			SunsetCourt_FxKit_TypeInfo.interfaceOffsets[5].interfaceType = pIVar4;
			func_0x02614f88(pSVar1.interfaceOffsets + 5,pIVar4);
		}
		return pIVar4;
	}

	public static Texture2D get_SpotRim()
	{
		SunsetCourt_FxKit_c *pSVar1;
		SunsetCourt_FxKit___c_c *pSVar2;
		bool bVar3;
		MethodInfo *in_x4;
		UnityEngine_Object_o *x;
		UnityEngine_Texture2D_o *pUVar4;
		System_Func_float__float__float__o *this;
		Il2CppClass *object;

		x = *(UnityEngine_Object_o **)&SunsetCourt_FxKit_TypeInfo.interfaceOffsets[5].offset;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar3 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar3) {
			pUVar4 = *(UnityEngine_Texture2D_o **)&SunsetCourt_FxKit_TypeInfo.interfaceOffsets[5].offset;
		}
		else {
			if (*(int *)&SunsetCourt_FxKit_<>c_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			this = *(System_Func_float__float__float__o **) &SunsetCourt_FxKit_<>c_TypeInfo.interfaceOffsets[1].offset;
			if (this == null) {
				object = SunsetCourt_FxKit_<>c_TypeInfo.interfaceOffsets.interfaceType;
				this =  func_0x02615454(System_Func<float,_float,_float>_TypeInfo);
				System_Func<float,_float,_float>.ctor(this,object, (longlong)Method_SunsetCourt_FxKit_<>c_<get_SpotRim>b__18_0__, 0x0);
				pSVar2 = SunsetCourt_FxKit_<>c_TypeInfo;
				*(System_Func_float__float__float__o **) &SunsetCourt_FxKit_<>c_TypeInfo.interfaceOffsets[1].offset = this;
				func_0x02614f88(&pSVar2.interfaceOffsets[1].offset,this);
			}
			pUVar4 = SunsetCourt_FxKit.Make(0x100,0x100,this,false,in_x4);
			pSVar1 = SunsetCourt_FxKit_TypeInfo;
			*(UnityEngine_Texture2D_o **)&SunsetCourt_FxKit_TypeInfo.interfaceOffsets[5].offset = pUVar4;
			func_0x02614f88(&pSVar1.interfaceOffsets[5].offset,pUVar4);
		}
		return pUVar4;
	}

	public static Texture2D get_Dash()
	{
		SunsetCourt_FxKit_c *pSVar1;
		SunsetCourt_FxKit___c_c *pSVar2;
		bool bVar3;
		MethodInfo *in_x4;
		Il2CppClass *pIVar4;
		Il2CppClass *object;

		pIVar4 = SunsetCourt_FxKit_TypeInfo.interfaceOffsets[4].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pIVar4,null);
		if (bVar3) {
			pIVar4 = SunsetCourt_FxKit_TypeInfo.interfaceOffsets[4].interfaceType;
		}
		else {
			if (*(int *)&SunsetCourt_FxKit_<>c_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pIVar4 = SunsetCourt_FxKit_<>c_TypeInfo.interfaceOffsets[2].interfaceType;
			if (pIVar4 == null) {
				object = SunsetCourt_FxKit_<>c_TypeInfo.interfaceOffsets.interfaceType;
				pIVar4 = func_0x02615454(System_Func<float,_float,_float>_TypeInfo);
				System_Func<float,_float,_float>.ctor(pIVar4,object, (longlong)Method_SunsetCourt_FxKit_<>c_<get_Dash>b__20_0__, 0x0);
				pSVar2 = SunsetCourt_FxKit_<>c_TypeInfo;
				SunsetCourt_FxKit_<>c_TypeInfo.interfaceOffsets[2].interfaceType = pIVar4;
				func_0x02614f88(pSVar2.interfaceOffsets + 2,pIVar4);
			}
			pIVar4 =  SunsetCourt_FxKit.Make(0x100,0x100,pIVar4,false,in_x4);
			pSVar1 = SunsetCourt_FxKit_TypeInfo;
			SunsetCourt_FxKit_TypeInfo.interfaceOffsets[4].interfaceType = pIVar4;
			func_0x02614f88(pSVar1.interfaceOffsets + 4,pIVar4);
		}
		return pIVar4;
	}

	public static Texture2D get_Beam()
	{
		SunsetCourt_FxKit_c *pSVar1;
		SunsetCourt_FxKit___c_c *pSVar2;
		bool bVar3;
		MethodInfo *in_x4;
		UnityEngine_Object_o *x;
		UnityEngine_Texture2D_o *pUVar4;
		System_Func_float__float__float__o *this;
		Il2CppClass *object;

		x = *(UnityEngine_Object_o **)&SunsetCourt_FxKit_TypeInfo.interfaceOffsets[4].offset;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar3 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar3) {
			pUVar4 = *(UnityEngine_Texture2D_o **)&SunsetCourt_FxKit_TypeInfo.interfaceOffsets[4].offset;
		}
		else {
			if (*(int *)&SunsetCourt_FxKit_<>c_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			this = *(System_Func_float__float__float__o **) &SunsetCourt_FxKit_<>c_TypeInfo.interfaceOffsets[2].offset;
			if (this == null) {
				object = SunsetCourt_FxKit_<>c_TypeInfo.interfaceOffsets.interfaceType;
				this =  func_0x02615454(System_Func<float,_float,_float>_TypeInfo);
				System_Func<float,_float,_float>.ctor(this,object, (longlong)Method_SunsetCourt_FxKit_<>c_<get_Beam>b__22_0__, 0x0);
				pSVar2 = SunsetCourt_FxKit_<>c_TypeInfo;
				*(System_Func_float__float__float__o **) &SunsetCourt_FxKit_<>c_TypeInfo.interfaceOffsets[2].offset = this;
				func_0x02614f88(&pSVar2.interfaceOffsets[2].offset,this);
			}
			pUVar4 = SunsetCourt_FxKit.Make(0x40,0x80,this,false,in_x4);
			pSVar1 = SunsetCourt_FxKit_TypeInfo;
			*(UnityEngine_Texture2D_o **)&SunsetCourt_FxKit_TypeInfo.interfaceOffsets[4].offset = pUVar4;
			func_0x02614f88(&pSVar1.interfaceOffsets[4].offset,pUVar4);
		}
		return pUVar4;
	}

	public static MeshRenderer Column(string name, Transform parent, Material m, float w, float h)
	{
		uint uVar1;
		UnityEngine_GameObject_o *this;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Object_o *__this_01;
		UnityEngine_Vector3_array *value;
		UnityEngine_Vector2_array *value_00;
		System_Int32_array *value_01;
		UnityEngine_MeshFilter_o *__this_02;
		UnityEngine_Renderer_o *__this_03;
		undefined8 uVar2;
		MethodInfo *method_00;
		float fVar3;
		float fVar4;
		UnityEngine_Vector2_o UVar5;

		this = func_0x02615454(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(this,name);
		if ((this != null) && (__this_00 = UnityEngine_GameObject.get_transform(this), __this_00 != null)) {
			UnityEngine_Transform.SetParent(__this_00,parent,false);
			__this_01 = func_0x02615454(UnityEngine_Mesh_TypeInfo);
			UnityEngine_Mesh.ctor(__this_01);
			if (__this_01 != null) {
				UnityEngine_Object.set_name(__this_01,name);
				UnityEngine_Object.set_hideFlags(__this_01,0x14);
				value = func_0x02614ff8(UnityEngine_Vector3___TypeInfo,8);
				if (value != null) {
					uVar1 = (uint)value.Length;
					if (uVar1 != 0) {
						value[0].y = 0.0;
						value[0].z = 0.0;
						fVar3 = -(w * 0.5);
						value[0].x = fVar3;
						if (uVar1 != 1) {
							fVar4 = w * 0.5;
							value[1].y = 0.0;
							value[1].z = 0.0;
							value[1].x = fVar4;
							if (2 < uVar1) {
								value[2].x = fVar4;
								value[2].y = h;
								value[2].z = 0.0;
								if (uVar1 != 3) {
									value[3].x = fVar3;
									value[3].y = h;
									value[3].z = 0.0;
									if (4 < uVar1) {
										value[4].x = 0.0;
										value[4].y = 0.0;
										value[4].z = fVar3;
										if (uVar1 != 5) {
											value[5].x = 0.0;
											value[5].y = 0.0;
											value[5].z = fVar4;
											if (6 < uVar1) {
												value[6].x = 0.0;
												value[6].y = h;
												value[6].z = fVar4;
												if (uVar1 != 7) {
													value[7].x = 0.0;
													value[7].y = h;
													value[7].z = fVar3;
													UnityEngine_Mesh.set_vertices(__this_01,value);
													value_00 =  func_0x02614ff8(UnityEngine_Vector2___TypeInfo,8);
													if (value_00 == null) goto LAB_028cb390;
													uVar1 = (uint)value_00.Length;
													if ((uVar1 != 0) && (value_00[0].x = 0.0, value_00[0].y = 0.0, uVar1 != 1))
													{
														value_00[1].x = 1.0;
														value_00[1].y = 0.0;
														if (2 < uVar1) {
															UVar5 = (UnityEngine_Vector2_o)NEON_fmov(0x3f800000,4);
															value_00[2] = UVar5;
															if (uVar1 != 3) {
																value_00[3].x = 0.0;
																value_00[3].y = 1.0;
																if ((((4 < uVar1) && (value_00[4].x = 0.0, value_00[4].y = 0.0, uVar1 != 5)) && (value_00[5].x = 1.0, value_00[5].y = 0.0, 6 < uVar1)) && (value_00[6] = UVar5, uVar1 != 7)) {
																	value_00[7].x = 0.0;
																	value_00[7].y = 1.0;
																	UnityEngine_Mesh.set_uv(__this_01,value_00);
																	value_01 =  func_0x02614ff8(int___TypeInfo,0x18);
																	if (value_01 == null) {
																		uVar2 = func_0x02615498(&UNK_0118a677 /* constant table: int[] {1634890337, 1699151993, 1751336308, 1718960751} */);
																	}
																	else {
																		if (value_01.Length * (ulong)*(uint *)&((value_01.obj).klass).field_0xfc < 0x61) {
																			func_0x05c33a00(value_01.m_Items,_DAT_06081bb0);
																			UnityEngine_Mesh.set_triangles(__this_01,value_01);
																			UnityEngine_Mesh.RecalculateBounds(__this_01);
																			__this_02 =  UnityEngine_GameObject.AddComponent<__Canon>(this,

																										Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
																			if (__this_02 != null) {
																				UnityEngine_MeshFilter.set_sharedMesh(__this_02,__this_01);
																				__this_03 =  UnityEngine_GameObject.AddComponent<__Canon>(this,

																										Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
																				if (__this_03 != null) {
																					UnityEngine_Renderer.set_sharedMaterial(__this_03,m);
																					SunsetCourt_FxKit.Plain(__this_03,method_00);
																					return __this_03;
																				}
																			}
																			goto LAB_028cb390;
																		}
																		uVar2 = func_0x02615494(&UNK_011247a7 /* constant table: int[] {1818585446, 1634230116, 1701602414, 1851867904} */,&UNK_0111ef14 /* constant table: int[] {1818585414, 1869488228, 1634476148, 543516530} */);
																	}
																	FUN_02615078(uVar2,0);
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
					ThrowIndexOutOfRangeException();
				}
			}
		}
		LAB_028cb390:
		ThrowNullReferenceException();
	}

	public static Texture2D get_Line()
	{
		SunsetCourt_FxKit_c *pSVar1;
		SunsetCourt_FxKit___c_c *pSVar2;
		bool bVar3;
		MethodInfo *in_x4;
		UnityEngine_Object_o *x;
		UnityEngine_Texture2D_o *pUVar4;
		Il2CppClass *this;
		Il2CppClass *object;

		x = *(UnityEngine_Object_o **)&SunsetCourt_FxKit_TypeInfo.interfaceOffsets.offset;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar3 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar3) {
			pUVar4 = *(UnityEngine_Texture2D_o **)&SunsetCourt_FxKit_TypeInfo.interfaceOffsets.offset;
		}
		else {
			if (*(int *)&SunsetCourt_FxKit_<>c_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			this = SunsetCourt_FxKit_<>c_TypeInfo.interfaceOffsets[3].interfaceType;
			if (this == null) {
				object = SunsetCourt_FxKit_<>c_TypeInfo.interfaceOffsets.interfaceType;
				this = func_0x02615454(System_Func<float,_float,_float>_TypeInfo);
				System_Func<float,_float,_float>.ctor(this,object, (longlong)Method_SunsetCourt_FxKit_<>c_<get_Line>b__25_0__, 0x0);
				pSVar2 = SunsetCourt_FxKit_<>c_TypeInfo;
				SunsetCourt_FxKit_<>c_TypeInfo.interfaceOffsets[3].interfaceType = this;
				func_0x02614f88(pSVar2.interfaceOffsets + 3,this);
			}
			pUVar4 = SunsetCourt_FxKit.Make(0x10,0x40,this,false,in_x4);
			pSVar1 = SunsetCourt_FxKit_TypeInfo;
			*(UnityEngine_Texture2D_o **)&SunsetCourt_FxKit_TypeInfo.interfaceOffsets.offset = pUVar4;
			func_0x02614f88(&pSVar1.interfaceOffsets.offset,pUVar4);
		}
		return pUVar4;
	}

	public static Texture2D get_Ring()
	{
		SunsetCourt_FxKit_c *pSVar1;
		SunsetCourt_FxKit___c_c *pSVar2;
		bool bVar3;
		MethodInfo *in_x4;
		Il2CppClass *pIVar4;
		System_Func_float__float__float__o *this;

		pIVar4 = SunsetCourt_FxKit_TypeInfo.interfaceOffsets[1].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pIVar4,null);
		if (bVar3) {
			pIVar4 = SunsetCourt_FxKit_TypeInfo.interfaceOffsets[1].interfaceType;
		}
		else {
			if (*(int *)&SunsetCourt_FxKit_<>c_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			this = *(System_Func_float__float__float__o **) &SunsetCourt_FxKit_<>c_TypeInfo.interfaceOffsets[3].offset;
			if (this == null) {
				pIVar4 = SunsetCourt_FxKit_<>c_TypeInfo.interfaceOffsets.interfaceType;
				this =  func_0x02615454(System_Func<float,_float,_float>_TypeInfo);
				System_Func<float,_float,_float>.ctor(this,pIVar4, (longlong)Method_SunsetCourt_FxKit_<>c_<get_Ring>b__27_0__, 0x0);
				pSVar2 = SunsetCourt_FxKit_<>c_TypeInfo;
				*(System_Func_float__float__float__o **) &SunsetCourt_FxKit_<>c_TypeInfo.interfaceOffsets[3].offset = this;
				func_0x02614f88(&pSVar2.interfaceOffsets[3].offset,this);
			}
			pIVar4 = SunsetCourt_FxKit.Make(0x80,0x80,this,false,in_x4);
			pSVar1 = SunsetCourt_FxKit_TypeInfo;
			SunsetCourt_FxKit_TypeInfo.interfaceOffsets[1].interfaceType = pIVar4;
			func_0x02614f88(pSVar1.interfaceOffsets + 1,pIVar4);
		}
		return pIVar4;
	}

	public static Texture2D get_Disc()
	{
		SunsetCourt_FxKit_c *pSVar1;
		SunsetCourt_FxKit___c_c *pSVar2;
		bool bVar3;
		MethodInfo *in_x4;
		UnityEngine_Object_o *x;
		UnityEngine_Texture2D_o *pUVar4;
		Il2CppClass *this;
		Il2CppClass *object;

		x = *(UnityEngine_Object_o **)&SunsetCourt_FxKit_TypeInfo.interfaceOffsets[1].offset;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar3 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar3) {
			pUVar4 = *(UnityEngine_Texture2D_o **)&SunsetCourt_FxKit_TypeInfo.interfaceOffsets[1].offset;
		}
		else {
			if (*(int *)&SunsetCourt_FxKit_<>c_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			this = SunsetCourt_FxKit_<>c_TypeInfo.interfaceOffsets[4].interfaceType;
			if (this == null) {
				object = SunsetCourt_FxKit_<>c_TypeInfo.interfaceOffsets.interfaceType;
				this = func_0x02615454(System_Func<float,_float,_float>_TypeInfo);
				System_Func<float,_float,_float>.ctor(this,object, (longlong)Method_SunsetCourt_FxKit_<>c_<get_Disc>b__29_0__, 0x0);
				pSVar2 = SunsetCourt_FxKit_<>c_TypeInfo;
				SunsetCourt_FxKit_<>c_TypeInfo.interfaceOffsets[4].interfaceType = this;
				func_0x02614f88(pSVar2.interfaceOffsets + 4,this);
			}
			pUVar4 = SunsetCourt_FxKit.Make(0x40,0x40,this,false,in_x4);
			pSVar1 = SunsetCourt_FxKit_TypeInfo;
			*(UnityEngine_Texture2D_o **)&SunsetCourt_FxKit_TypeInfo.interfaceOffsets[1].offset = pUVar4;
			func_0x02614f88(&pSVar1.interfaceOffsets[1].offset,pUVar4);
		}
		return pUVar4;
	}

	public static Texture2D get_Glow()
	{
		SunsetCourt_FxKit_c *pSVar1;
		SunsetCourt_FxKit___c_c *pSVar2;
		bool bVar3;
		MethodInfo *in_x4;
		Il2CppClass *pIVar4;
		System_Func_float__float__float__o *this;

		pIVar4 = SunsetCourt_FxKit_TypeInfo.interfaceOffsets[2].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pIVar4,null);
		if (bVar3) {
			pIVar4 = SunsetCourt_FxKit_TypeInfo.interfaceOffsets[2].interfaceType;
		}
		else {
			if (*(int *)&SunsetCourt_FxKit_<>c_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			this = *(System_Func_float__float__float__o **) &SunsetCourt_FxKit_<>c_TypeInfo.interfaceOffsets[4].offset;
			if (this == null) {
				pIVar4 = SunsetCourt_FxKit_<>c_TypeInfo.interfaceOffsets.interfaceType;
				this =  func_0x02615454(System_Func<float,_float,_float>_TypeInfo);
				System_Func<float,_float,_float>.ctor(this,pIVar4, (longlong)Method_SunsetCourt_FxKit_<>c_<get_Glow>b__31_0__, 0x0);
				pSVar2 = SunsetCourt_FxKit_<>c_TypeInfo;
				*(System_Func_float__float__float__o **) &SunsetCourt_FxKit_<>c_TypeInfo.interfaceOffsets[4].offset = this;
				func_0x02614f88(&pSVar2.interfaceOffsets[4].offset,this);
			}
			pIVar4 = SunsetCourt_FxKit.Make(0x40,0x40,this,false,in_x4);
			pSVar1 = SunsetCourt_FxKit_TypeInfo;
			SunsetCourt_FxKit_TypeInfo.interfaceOffsets[2].interfaceType = pIVar4;
			func_0x02614f88(pSVar1.interfaceOffsets + 2,pIVar4);
		}
		return pIVar4;
	}

	public static Texture2D get_Bar()
	{
		SunsetCourt_FxKit_c *pSVar1;
		SunsetCourt_FxKit___c_c *pSVar2;
		bool bVar3;
		MethodInfo *in_x4;
		Il2CppClass *pIVar4;
		Il2CppClass *object;

		pIVar4 = SunsetCourt_FxKit_TypeInfo.interfaceOffsets[3].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pIVar4,null);
		if (bVar3) {
			pIVar4 = SunsetCourt_FxKit_TypeInfo.interfaceOffsets[3].interfaceType;
		}
		else {
			if (*(int *)&SunsetCourt_FxKit_<>c_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pIVar4 = SunsetCourt_FxKit_<>c_TypeInfo.interfaceOffsets[5].interfaceType;
			if (pIVar4 == null) {
				object = SunsetCourt_FxKit_<>c_TypeInfo.interfaceOffsets.interfaceType;
				pIVar4 = func_0x02615454(System_Func<float,_float,_float>_TypeInfo);
				System_Func<float,_float,_float>.ctor(pIVar4,object, (longlong)Method_SunsetCourt_FxKit_<>c_<get_Bar>b__33_0__,null);
				pSVar2 = SunsetCourt_FxKit_<>c_TypeInfo;
				SunsetCourt_FxKit_<>c_TypeInfo.interfaceOffsets[5].interfaceType = pIVar4;
				func_0x02614f88(pSVar2.interfaceOffsets + 5,pIVar4);
			}
			pIVar4 =  SunsetCourt_FxKit.Make(0x80,0x20,pIVar4,false,in_x4);
			pSVar1 = SunsetCourt_FxKit_TypeInfo;
			SunsetCourt_FxKit_TypeInfo.interfaceOffsets[3].interfaceType = pIVar4;
			func_0x02614f88(pSVar1.interfaceOffsets + 3,pIVar4);
		}
		return pIVar4;
	}

	public static Texture2D get_Grid()
	{
		SunsetCourt_FxKit_c *pSVar1;
		SunsetCourt_FxKit___c_c *pSVar2;
		bool bVar3;
		MethodInfo *in_x4;
		UnityEngine_Object_o *x;
		UnityEngine_Texture2D_o *pUVar4;
		System_Func_float__float__float__o *this;
		Il2CppClass *object;

		x = *(UnityEngine_Object_o **)&SunsetCourt_FxKit_TypeInfo.interfaceOffsets[2].offset;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar3 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar3) {
			pUVar4 = *(UnityEngine_Texture2D_o **)&SunsetCourt_FxKit_TypeInfo.interfaceOffsets[2].offset;
		}
		else {
			if (*(int *)&SunsetCourt_FxKit_<>c_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			this = *(System_Func_float__float__float__o **) &SunsetCourt_FxKit_<>c_TypeInfo.interfaceOffsets[5].offset;
			if (this == null) {
				object = SunsetCourt_FxKit_<>c_TypeInfo.interfaceOffsets.interfaceType;
				this =  func_0x02615454(System_Func<float,_float,_float>_TypeInfo);
				System_Func<float,_float,_float>.ctor(this,object, (longlong)Method_SunsetCourt_FxKit_<>c_<get_Grid>b__35_0__, 0x0);
				pSVar2 = SunsetCourt_FxKit_<>c_TypeInfo;
				*(System_Func_float__float__float__o **) &SunsetCourt_FxKit_<>c_TypeInfo.interfaceOffsets[5].offset = this;
				func_0x02614f88(&pSVar2.interfaceOffsets[5].offset,this);
			}
			pUVar4 = SunsetCourt_FxKit.Make(0x80,0x80,this,true,in_x4);
			pSVar1 = SunsetCourt_FxKit_TypeInfo;
			*(UnityEngine_Texture2D_o **)&SunsetCourt_FxKit_TypeInfo.interfaceOffsets[2].offset = pUVar4;
			func_0x02614f88(&pSVar1.interfaceOffsets[2].offset,pUVar4);
		}
		return pUVar4;
	}

	private static float Ss(float a, float b, float x)
	{
		float fVar1;
		float fVar2;

		fVar2 = (x - a) / (b - a);
		fVar1 = 0.0;
		if ((0.0 <= fVar2) && (fVar1 = fVar2, 1.0 < fVar2)) {
			fVar1 = 1.0;
		}
		return fVar1 * fVar1 * (3.0 - (fVar1 + fVar1));
	}

	private static float Profile(float d)
	{
		float fVar1;
		float fVar2;
		float fVar3;

		fVar3 = 1.0 - d;
		fVar2 = 0.0;
		if ((0.0 <= fVar3) && (fVar2 = fVar3, 1.0 < fVar3)) {
			fVar2 = 1.0;
		}
		fVar1 = (0.42 - d) * 6.0;
		fVar3 = 0.0;
		if ((0.0 <= fVar1) && (fVar3 = fVar1, 1.0 < fVar1)) {
			fVar3 = 1.0;
		}
		return fVar2 * fVar2 * 0.55 + fVar3 * 0.45;
	}

	private static Texture2D Make(int w, int h, Func<float, float, float> a, bool repeat = False)
	{
		long lVar1;
		undefined4 uVar2;
		UnityEngine_Texture_o *this;
		UnityEngine_Color32_array *colors;
		uint uVar3;
		ulong uVar4;
		long lVar5;
		ulong uVar6;
		float fVar7;
		float fVar8;

		this = func_0x02615454(UnityEngine_Texture2D_TypeInfo);
		UnityEngine_Texture2D.ctor(this,w,h,4,true);
		if (this != null) {
			UnityEngine_Texture.set_wrapMode(this,(repeat ^ 0xffffffff) & 1);
			UnityEngine_Texture.set_filterMode(this,2);
			UnityEngine_Object.set_hideFlags(this,0x34);
			colors = func_0x02614ff8(UnityEngine_Color32___TypeInfo,h * w);
			if (0 < h) {
				uVar3 = 0;
				uVar4 = 0;
				do {
					if (0 < w) {
						if (a == null) goto LAB_028caaa8;
						lVar5 = (ulong)uVar3 << 0x20;
						uVar6 = 0;
						do {
							fVar7 = (float)(*(code *)a.invoke_impl) (((float)(int)uVar6 + 0.5) / (float)w, ((float)(int)uVar4 + 0.5) / (float)h,a.method_code,a.method);
							fVar8 = 0.0;
							if ((0.0 <= fVar7) && (fVar8 = fVar7, 1.0 < fVar7)) {
								fVar8 = 1.0;
							}
							uVar2 = func_0x02793148(0x3f800000,0x3f800000,0x3f800000,fVar8,0);
							if (colors == null) goto LAB_028caaa8;
							lVar1 = lVar5 >> 0x1e;
							uVar6 = uVar6 + 1;
							lVar5 = lVar5 + 0x100000000;
							*(undefined4 *)((long)&colors[0].rgba + lVar1) = uVar2;
						} while ((uint)w != uVar6);
					}
					uVar4 = uVar4 + 1;
					uVar3 = uVar3 + w;
				} while (uVar4 != (uint)h);
			}
			UnityEngine_Texture2D.SetPixels32(this,colors);
			UnityEngine_Texture2D.Apply(this,true,true);
			return this;
		}
		LAB_028caaa8:
		ThrowNullReferenceException();
	}

	public static Material Mat(Texture tex, Color col, bool solid = False, bool onTop = False)
	{
		bool bVar1;
		UnityEngine_Material_o *this;
		int value;
		Il2CppClass *pIVar2;
		float fVar3;

		pIVar2 = SunsetCourt_FxKit_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Equality(pIVar2,null);
		if (bVar1) {
			pIVar2 =  UnityEngine_Resources.Load<__Canon>("Shaders/GameFx", Method_UnityEngine_Resources_Load<Shader>__);
			SunsetCourt_FxKit_TypeInfo.interfaceOffsets.interfaceType = pIVar2;
			func_0x02614f88(SunsetCourt_FxKit_TypeInfo.interfaceOffsets,pIVar2);
		}
		pIVar2 = SunsetCourt_FxKit_TypeInfo.interfaceOffsets.interfaceType;
		this = func_0x02615454(UnityEngine_Material_TypeInfo);
		UnityEngine_Material.ctor(this,pIVar2);
		if (this != null) {
			UnityEngine_Object.set_hideFlags(this,0x14);
			UnityEngine_Material.SetTexture(this,"_MainTex",tex);
			UnityEngine_Material.SetColor(this,"_Color",col);
			UnityEngine_Material.SetFloat(this,"_Src",1.0);
			fVar3 = 10.0;
			if (!solid) {
				fVar3 = 1.0;
			}
			UnityEngine_Material.SetFloat(this,"_Dst",fVar3);
			value = 0xc1c;
			if (!onTop) {
				value = 3000;
			}
			fVar3 = 8.0;
			if (!onTop) {
				fVar3 = 4.0;
			}
			UnityEngine_Material.SetFloat(this,"_ZTest",fVar3);
			UnityEngine_Material.set_renderQueue(this,value);
			return this;
		}
		ThrowNullReferenceException();
	}

	public static MeshRenderer Quad(string name, Transform parent, Material m, float w, float h)
	{
		uint uVar1;
		UnityEngine_GameObject_o *this;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Object_o *__this_01;
		UnityEngine_Vector3_array *value;
		UnityEngine_Vector2_array *value_00;
		System_Int32_array *value_01;
		UnityEngine_MeshFilter_o *__this_02;
		UnityEngine_Renderer_o *__this_03;
		undefined8 uVar2;
		MethodInfo *method_00;
		UnityEngine_Vector2_o UVar3;

		this = func_0x02615454(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(this,name);
		if ((this != null) && (__this_00 = UnityEngine_GameObject.get_transform(this), __this_00 != null)) {
			UnityEngine_Transform.SetParent(__this_00,parent,false);
			__this_01 = func_0x02615454(UnityEngine_Mesh_TypeInfo);
			UnityEngine_Mesh.ctor(__this_01);
			if (__this_01 != null) {
				UnityEngine_Object.set_name(__this_01,name);
				UnityEngine_Object.set_hideFlags(__this_01,0x14);
				value = func_0x02614ff8(UnityEngine_Vector3___TypeInfo,4);
				if (value != null) {
					uVar1 = (uint)value.Length;
					if (uVar1 != 0) {
						value[0].z = 0.0;
						value[0].x = w * -0.5;
						value[0].y = h * -0.5;
						if (uVar1 != 1) {
							value[1].z = 0.0;
							value[1].x = w * 0.5;
							value[1].y = h * -0.5;
							if (2 < uVar1) {
								value[2].z = 0.0;
								value[2].x = w * 0.5;
								value[2].y = h * 0.5;
								if (uVar1 != 3) {
									value[3].x = w * -0.5;
									value[3].y = h * 0.5;
									value[3].z = 0.0;
									UnityEngine_Mesh.set_vertices(__this_01,value);
									value_00 =  func_0x02614ff8(UnityEngine_Vector2___TypeInfo,4);
									if (value_00 == null) goto LAB_028cc290;
									uVar1 = (uint)value_00.Length;
									if ((uVar1 != 0) && (value_00[0].x = 0.0, value_00[0].y = 0.0, uVar1 != 1)) {
										value_00[1].x = 1.0;
										value_00[1].y = 0.0;
										if (2 < uVar1) {
											UVar3 = (UnityEngine_Vector2_o)NEON_fmov(0x3f800000,4);
											value_00[2] = UVar3;
											if (uVar1 != 3) {
												value_00[3].x = 0.0;
												value_00[3].y = 1.0;
												UnityEngine_Mesh.set_uv(__this_01,value_00);
												value_01 = func_0x02614ff8(int___TypeInfo,6);
												if (value_01 == null) {
													uVar2 = func_0x02615498(&UNK_0118a677 /* constant table: int[] {1634890337, 1699151993, 1751336308, 1718960751} */);
												}
												else {
													if (value_01.Length * (ulong)*(uint *)&((value_01.obj).klass).field_0xfc < 0x19) {
														func_0x05c33a00(value_01.m_Items,_DAT_06081928);
														UnityEngine_Mesh.set_triangles(__this_01,value_01);
														UnityEngine_Mesh.RecalculateBounds(__this_01);
														__this_02 =  UnityEngine_GameObject.AddComponent<__Canon>(this,

																										Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
														if (__this_02 != null) {
															UnityEngine_MeshFilter.set_sharedMesh(__this_02,__this_01);
															__this_03 =  UnityEngine_GameObject.AddComponent<__Canon>(this,

																										Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
															if (__this_03 != null) {
																UnityEngine_Renderer.set_sharedMaterial(__this_03,m);
																SunsetCourt_FxKit.Plain(__this_03,method_00);
																return __this_03;
															}
														}
														goto LAB_028cc290;
													}
													uVar2 = func_0x02615494(&UNK_011247a7 /* constant table: int[] {1818585446, 1634230116, 1701602414, 1851867904} */,&UNK_0111ef14 /* constant table: int[] {1818585414, 1869488228, 1634476148, 543516530} */);
												}
												FUN_02615078(uVar2,0);
											}
										}
									}
								}
							}
						}
					}
					ThrowIndexOutOfRangeException();
				}
			}
		}
		LAB_028cc290:
		ThrowNullReferenceException();
	}

	public static MeshRenderer FloorQuad(string name, Transform parent, Material m, float size)
	{
		UnityEngine_MeshRenderer_o *this;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Quaternion_o value;
		UnityEngine_Vector3_o UStack_30;

		this = SunsetCourt_FxKit.Quad(name,parent,m,size,size,method);
		if (this != null) {
			__this_00 = UnityEngine_Component.get_transform(this);
			UStack_30.z = 0.0;
			UStack_30.x = 1.5707964;
			UStack_30.y = 0.0;
			value = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_30);
			if (__this_00 != null) {
				UnityEngine_Transform.set_localRotation(__this_00,value);
				return this;
			}
		}
		ThrowNullReferenceException();
	}

	public static Mesh Strip(IList<Vector3> pts, float w)
	{
		bool bVar1;
		uint uVar2;
		ulonglong uVar3;
		int iVar4;
		int iVar5;
		MethodInfo **ppMVar6;
		UnityEngine_Vector3_array *value;
		UnityEngine_Vector2_array *value_00;
		System_Int32_array *value_01;
		UnityEngine_Object_o *this;
		System_Collections_Generic_IList_Vector3__c *pSVar7;
		Il2CppRuntimeInterfaceOffsetPair *pIVar8;
		ulong uVar9;
		ulong uVar10;
		ulong uVar11;
		ulong uVar12;
		int *piVar13;
		int iVar14;
		ulong uVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float in_s2;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;

		if (pts == null) {
		LAB_028ccc18:
			ThrowNullReferenceException();
		}
		pSVar7 = pts.klass;
		uVar9 = (ulong)*(ushort *)&pSVar7.field_0x126;
		if (uVar9 != 0) {
			piVar13 = (int *)(*(long *)&pSVar7.field_0x90 + 8);
			do {
				if (*(System_Collections_Generic_ICollection_Vector3__c **)(piVar13 + -2) == System_Collections_Generic_ICollection<Vector3>_TypeInfo) {
					ppMVar6 = &pSVar7.vtable[(long)*piVar13 + -1].method;
					goto LAB_028cc41c;
				}
				uVar9 = uVar9 - 1;
				piVar13 = piVar13 + 4;
			} while (uVar9 != 0);
		}
		ppMVar6 = (MethodInfo **) func_0x0265150c(pts,System_Collections_Generic_ICollection<Vector3>_TypeInfo,0);
		LAB_028cc41c:
		iVar4 = (*(code *)*ppMVar6)(pts,ppMVar6[1]);
		value = func_0x02614ff8(UnityEngine_Vector3___TypeInfo,iVar4 << 1);
		pSVar7 = pts.klass;
		uVar9 = (ulong)*(ushort *)&pSVar7.field_0x126;
		if (uVar9 != 0) {
			piVar13 = (int *)(*(long *)&pSVar7.field_0x90 + 8);
			do {
				if (*(System_Collections_Generic_ICollection_Vector3__c **)(piVar13 + -2) == System_Collections_Generic_ICollection<Vector3>_TypeInfo) {
					ppMVar6 = &pSVar7.vtable[(long)*piVar13 + -1].method;
					goto LAB_028cc490;
				}
				uVar9 = uVar9 - 1;
				piVar13 = piVar13 + 4;
			} while (uVar9 != 0);
		}
		ppMVar6 = (MethodInfo **) func_0x0265150c(pts,System_Collections_Generic_ICollection<Vector3>_TypeInfo,0);
		LAB_028cc490:
		iVar4 = (*(code *)*ppMVar6)(pts,ppMVar6[1]);
		value_00 = func_0x02614ff8(UnityEngine_Vector2___TypeInfo,iVar4 << 1);
		pSVar7 = pts.klass;
		uVar9 = (ulong)*(ushort *)&pSVar7.field_0x126;
		if (uVar9 != 0) {
			piVar13 = (int *)(*(long *)&pSVar7.field_0x90 + 8);
			do {
				if (*(System_Collections_Generic_ICollection_Vector3__c **)(piVar13 + -2) == System_Collections_Generic_ICollection<Vector3>_TypeInfo) {
					ppMVar6 = &pSVar7.vtable[(long)*piVar13 + -1].method;
					goto LAB_028cc504;
				}
				uVar9 = uVar9 - 1;
				piVar13 = piVar13 + 4;
			} while (uVar9 != 0);
		}
		ppMVar6 = (MethodInfo **) func_0x0265150c(pts,System_Collections_Generic_ICollection<Vector3>_TypeInfo,0);
		LAB_028cc504:
		iVar4 = (*(code *)*ppMVar6)(pts,ppMVar6[1]);
		value_01 = func_0x02614ff8(int___TypeInfo,iVar4 * 6 + -6);
		fVar26 = 0.0;
		fVar16 = w * 0.5;
		uVar9 = 0;
		do {
			pSVar7 = pts.klass;
			uVar10 = (ulong)*(ushort *)&pSVar7.field_0x126;
			if (uVar10 != 0) {
				piVar13 = (int *)(*(long *)&pSVar7.field_0x90 + 8);
				do {
					if (*(System_Collections_Generic_ICollection_Vector3__c **)(piVar13 + -2) == System_Collections_Generic_ICollection<Vector3>_TypeInfo) {
						ppMVar6 = &pSVar7.vtable[(long)*piVar13 + -1].method;
						goto LAB_028cc5a0;
					}
					uVar10 = uVar10 - 1;
					piVar13 = piVar13 + 4;
				} while (uVar10 != 0);
			}
			ppMVar6 = (MethodInfo **) func_0x0265150c(pts,System_Collections_Generic_ICollection<Vector3>_TypeInfo,0);
		LAB_028cc5a0:
			iVar4 = (*(code *)*ppMVar6)(pts,ppMVar6[1]);
			if ((long)iVar4 <= (long)uVar9) {
				this = func_0x02615454(UnityEngine_Mesh_TypeInfo);
				UnityEngine_Mesh.ctor(this);
				if (this != null) {
					UnityEngine_Object.set_hideFlags(this,0x14);
					UnityEngine_Mesh.set_vertices(this,value);
					UnityEngine_Mesh.set_uv(this,value_00);
					UnityEngine_Mesh.set_triangles(this,value_01);
					UnityEngine_Mesh.RecalculateBounds(this);
					return this;
				}
				goto LAB_028ccc18;
			}
			pSVar7 = pts.klass;
			uVar10 = (ulong)*(ushort *)&pSVar7.field_0x126;
			if (uVar10 != 0) {
				piVar13 = (int *)(*(long *)&pSVar7.field_0x90 + 8);
				do {
					if (*(System_Collections_Generic_IList_Vector3__c **)(piVar13 + -2) == System_Collections_Generic_IList<Vector3>_TypeInfo) {
						ppMVar6 = &pSVar7.vtable[(long)*piVar13 + -1].method;
						goto LAB_028cc608;
					}
					uVar10 = uVar10 - 1;
					piVar13 = piVar13 + 4;
				} while (uVar10 != 0);
			}
			ppMVar6 = (MethodInfo **) func_0x0265150c(pts,System_Collections_Generic_IList<Vector3>_TypeInfo,0);
		LAB_028cc608:
			iVar4 = (int)uVar9;
			uVar2 = iVar4 - 1;
			fVar17 = (float)(*(code *)*ppMVar6)(pts,uVar2 & ((int)uVar2 >> 0x1f ^ 0xffffffffU),ppMVar6[1]);
			pSVar7 = pts.klass;
			uVar10 = (ulong)*(ushort *)&pSVar7.field_0x126;
			fVar19 = in_s2;
			if (uVar10 != 0) {
				piVar13 = (int *)(*(long *)&pSVar7.field_0x90 + 8);
				do {
					if (*(System_Collections_Generic_ICollection_Vector3__c **)(piVar13 + -2) == System_Collections_Generic_ICollection<Vector3>_TypeInfo) {
						ppMVar6 = &pSVar7.vtable[(long)*piVar13 + -1].method;
						goto LAB_028cc670;
					}
					uVar10 = uVar10 - 1;
					piVar13 = piVar13 + 4;
				} while (uVar10 != 0);
			}
			ppMVar6 = (MethodInfo **) func_0x0265150c(pts,System_Collections_Generic_ICollection<Vector3>_TypeInfo,0);
		LAB_028cc670:
			iVar5 = (*(code *)*ppMVar6)(pts,ppMVar6[1]);
			pSVar7 = pts.klass;
			uVar10 = uVar9 + 1;
			uVar11 = (ulong)*(ushort *)&pSVar7.field_0x126;
			iVar14 = iVar5 + -1;
			if ((int)uVar10 <= iVar5 + -1) {
				iVar14 = (int)uVar10;
			}
			if (uVar11 != 0) {
				piVar13 = (int *)(*(long *)&pSVar7.field_0x90 + 8);
				do {
					if (*(System_Collections_Generic_IList_Vector3__c **)(piVar13 + -2) == System_Collections_Generic_IList<Vector3>_TypeInfo) {
						ppMVar6 = &pSVar7.vtable[(long)*piVar13 + -1].method;
						goto LAB_028cc6d8;
					}
					uVar11 = uVar11 - 1;
					piVar13 = piVar13 + 4;
				} while (uVar11 != 0);
			}
			ppMVar6 = (MethodInfo **) func_0x0265150c(pts,System_Collections_Generic_IList<Vector3>_TypeInfo,0);
		LAB_028cc6d8:
			fVar18 = (float)(*(code *)*ppMVar6)(pts,iVar14,ppMVar6[1]);
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fVar18 = fVar18 - fVar17;
			fVar19 = fVar19 - in_s2;
			fVar29 = 0.0;
			fVar27 = 0.0;
			fVar24 = 0.0;
			fVar17 = SQRT(fVar18 * fVar18 + fVar19 * fVar19);
			if (1e-05 < fVar17) {
				fVar29 = fVar18 / fVar17;
				fVar18 = 0.0;
				fVar27 = 0.0 / fVar17;
				fVar24 = fVar19 / fVar17;
			}
			pIVar8 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
			fVar19 = (float)pIVar8[1].offset;
			fVar25 = *(float *)&pIVar8[1].field_0xc;
			fVar28 = *(float *)&pIVar8[2].interfaceType;
			if (uVar9 != 0) {
				pSVar7 = pts.klass;
				uVar11 = (ulong)*(ushort *)&pSVar7.field_0x126;
				if (uVar11 != 0) {
					piVar13 = (int *)(*(long *)&pSVar7.field_0x90 + 8);
					do {
						if (*(System_Collections_Generic_IList_Vector3__c **)(piVar13 + -2) == System_Collections_Generic_IList<Vector3>_TypeInfo) {
							ppMVar6 = &pSVar7.vtable[(long)*piVar13 + -1].method;
							goto LAB_028cc7c0;
						}
						uVar11 = uVar11 - 1;
						piVar13 = piVar13 + 4;
					} while (uVar11 != 0);
				}
				ppMVar6 = (MethodInfo **) func_0x0265150c(pts,System_Collections_Generic_IList<Vector3>_TypeInfo,0);
		LAB_028cc7c0:
				fVar20 = (float)(*(code *)*ppMVar6)(pts,uVar9 & 0xffffffff,ppMVar6[1]);
				pSVar7 = pts.klass;
				uVar11 = (ulong)*(ushort *)&pSVar7.field_0x126;
				fVar22 = fVar17;
				fVar23 = fVar18;
				if (uVar11 != 0) {
					piVar13 = (int *)(*(long *)&pSVar7.field_0x90 + 8);
					do {
						if (*(System_Collections_Generic_IList_Vector3__c **)(piVar13 + -2) == System_Collections_Generic_IList<Vector3>_TypeInfo) {
							ppMVar6 = &pSVar7.vtable[(long)*piVar13 + -1].method;
							goto LAB_028cc840;
						}
						uVar11 = uVar11 - 1;
						piVar13 = piVar13 + 4;
					} while (uVar11 != 0);
				}
				ppMVar6 = (MethodInfo **) func_0x0265150c(pts,System_Collections_Generic_IList<Vector3>_TypeInfo,0);
		LAB_028cc840:
				fVar21 = (float)(*(code *)*ppMVar6)(pts,uVar2,ppMVar6[1]);
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				fVar17 = fVar17 - fVar22;
				fVar23 = fVar18 - fVar23;
				fVar18 = fVar17 * fVar17;
				fVar26 = fVar26 + SQRT(fVar18 + (fVar20 - fVar21) * (fVar20 - fVar21) + fVar23 * fVar23);
			}
			pSVar7 = pts.klass;
			uVar11 = (ulong)*(ushort *)&pSVar7.field_0x126;
			if (uVar11 != 0) {
				piVar13 = (int *)(*(long *)&pSVar7.field_0x90 + 8);
				do {
					if (*(System_Collections_Generic_IList_Vector3__c **)(piVar13 + -2) == System_Collections_Generic_IList<Vector3>_TypeInfo) {
						ppMVar6 = &pSVar7.vtable[(long)*piVar13 + -1].method;
						goto LAB_028cc910;
					}
					uVar11 = uVar11 - 1;
					piVar13 = piVar13 + 4;
				} while (uVar11 != 0);
			}
			ppMVar6 = (MethodInfo **) func_0x0265150c(pts,System_Collections_Generic_IList<Vector3>_TypeInfo,0);
		LAB_028cc910:
			fVar22 = (float)(*(code *)*ppMVar6)(pts,uVar9 & 0xffffffff,ppMVar6[1]);
			if (value == null) goto LAB_028ccc18;
			uVar11 = uVar9 << 1;
			if ((uint)value.Length <= uVar11) {
		LAB_028ccc14:
				ThrowIndexOutOfRangeException();
			}
			uVar12 = (uVar9 & 0x7fffffff) << 1;
			uVar15 = -(uVar9 >> 0x1e & 1) & 0xffffffff00000000 | uVar12;
			iVar14 = (int)uVar12;
			fVar23 = fVar16 * (fVar24 * fVar25 - fVar27 * fVar28);
			fVar24 = fVar16 * (fVar29 * fVar28 - fVar24 * fVar19);
			in_s2 = fVar16 * (fVar27 * fVar19 - fVar29 * fVar25);
			fVar18 = fVar18 - fVar24;
			fVar17 = fVar17 - in_s2;
			value[iVar14].x = fVar22 - fVar23;
			value[iVar14].y = fVar18;
			value[iVar14].z = fVar17;
			pSVar7 = pts.klass;
			uVar12 = (ulong)*(ushort *)&pSVar7.field_0x126;
			if (uVar12 != 0) {
				piVar13 = (int *)(*(long *)&pSVar7.field_0x90 + 8);
				do {
					if (*(System_Collections_Generic_IList_Vector3__c **)(piVar13 + -2) == System_Collections_Generic_IList<Vector3>_TypeInfo) {
						ppMVar6 = &pSVar7.vtable[(long)*piVar13 + -1].method;
						goto LAB_028cc9dc;
					}
					uVar12 = uVar12 - 1;
					piVar13 = piVar13 + 4;
				} while (uVar12 != 0);
			}
			ppMVar6 = (MethodInfo **) func_0x0265150c(pts,System_Collections_Generic_IList<Vector3>_TypeInfo,0);
		LAB_028cc9dc:
			fVar19 = (float)(*(code *)*ppMVar6)(pts,uVar9 & 0xffffffff,ppMVar6[1]);
			uVar12 = uVar11 | 1;
			if ((uint)value.Length <= uVar12) goto LAB_028ccc14;
			iVar14 = (int)uVar12;
			in_s2 = in_s2 + fVar17;
			value[iVar14].x = fVar23 + fVar19;
			value[iVar14].y = fVar24 + fVar18;
			value[iVar14].z = in_s2;
			if (value_00 == null) goto LAB_028ccc18;
			if ((uint)value_00.Length <= uVar11) goto LAB_028ccc14;
			value_00[uVar15].x = fVar26;
			uVar3 = value_00.Length;
			value_00[uVar15].y = 0.0;
			if ((uint)uVar3 <= uVar12) goto LAB_028ccc14;
			value_00[iVar14].x = fVar26;
			value_00[iVar14].y = 1.0;
			pSVar7 = pts.klass;
			uVar12 = (ulong)*(ushort *)&pSVar7.field_0x126;
			if (uVar12 != 0) {
				piVar13 = (int *)(*(long *)&pSVar7.field_0x90 + 8);
				do {
					if (*(System_Collections_Generic_ICollection_Vector3__c **)(piVar13 + -2) == System_Collections_Generic_ICollection<Vector3>_TypeInfo) {
						ppMVar6 = &pSVar7.vtable[(long)*piVar13 + -1].method;
						goto LAB_028ccaac;
					}
					uVar12 = uVar12 - 1;
					piVar13 = piVar13 + 4;
				} while (uVar12 != 0);
			}
			ppMVar6 = (MethodInfo **) func_0x0265150c(pts,System_Collections_Generic_ICollection<Vector3>_TypeInfo,0);
		LAB_028ccaac:
			iVar5 = (*(code *)*ppMVar6)(pts,ppMVar6[1]);
			bVar1 = (long)uVar9 < (long)(iVar5 + -1);
			uVar9 = uVar10;
			if (bVar1) {
				if (value_01 == null) goto LAB_028ccc18;
				uVar2 = iVar4 * 6;
				if ((uint)value_01.Length <= uVar2) goto LAB_028ccc14;
				iVar4 = (int)uVar11;
				value_01[(int)uVar2] = iVar4;
				if ((uint)value_01.Length <= (uint)((long)(int)uVar2 | 1U)) goto LAB_028ccc14;
				value_01[(long)(int)uVar2 | 1U] = iVar14;
				if ((uint)value_01.Length <= uVar2 + 2) goto LAB_028ccc14;
				value_01[(int)(uVar2 + 2)] = iVar4 + 2;
				if ((uint)value_01.Length <= uVar2 + 3) goto LAB_028ccc14;
				value_01[(int)(uVar2 + 3)] = iVar14;
				if ((uint)value_01.Length <= uVar2 + 4) goto LAB_028ccc14;
				value_01[(int)(uVar2 + 4)] = iVar4 + 3;
				if ((uint)value_01.Length <= uVar2 + 5) goto LAB_028ccc14;
				value_01[(int)(uVar2 + 5)] = iVar4 + 2;
			}
		} while( true );
	}

	public static void Plain(Renderer r)
	{
		long lVar1;

		UnityEngine_Renderer.set_shadowCastingMode(r,0);
		UnityEngine_Renderer.set_receiveShadows(r,false);
		UnityEngine_Renderer.set_lightProbeUsage(r,0);
		if (r != null) {
			lVar1 = r.m_CachedPtr;
			if (lVar1 == 0) {
				FUN_05931ee8(r,0);
			}
			if (pcRam00000000063b8d00 == (code *)0x0) {
				pcRam00000000063b8d00 = (code *)func_0x02614fa0(&UNK_011ab1ac /* constant table: int[] {1953066581, 1735279993, 778399337, 1684956498} */);
			}
			(*pcRam00000000063b8d00)(lVar1,0);
			return;
		}
		ThrowNullReferenceException(0,0,0);
	}

	public static TextMeshPro Text(string name, Transform parent, string text, float size, Color col, bool heavy = True, float spacing = 2)
	{
		UnityEngine_GameObject_o *this;
		UnityEngine_Transform_o *__this_00;
		TMPro_TextMeshPro_o *__this_01;
		TMPro_TMP_FontAsset_o *value;
		UnityEngine_RectTransform_o *__this_02;
		UnityEngine_Renderer_o *r;
		MethodInfo *method_00;

		this = func_0x02615454(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(this,name);
		if ((this != null) && (__this_00 = UnityEngine_GameObject.get_transform(this), __this_00 != null)) {
			UnityEngine_Transform.SetParent(__this_00,parent,false);
			__this_01 =  UnityEngine_GameObject.AddComponent<__Canon>(this, Method_UnityEngine_GameObject_AddComponent<TextMeshPro>__);
			if (heavy) {
				if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
					func_0x02615088(SunsetCourt_UIKit_TypeInfo);
				}
				value = SunsetCourt_UIKit.get_Heavy();
			}
			else {
				if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
					func_0x02615088(SunsetCourt_UIKit_TypeInfo);
				}
				value = SunsetCourt_UIKit.get_Font();
			}
			if (__this_01 != null) {
				TMPro_TMP_Text.set_font(__this_01,value);
				(*(code *)(__this_01.klass.vtable)._63_get_text.method) (__this_01,text,(__this_01.klass.vtable)._64_set_text.methodPtr);
				TMPro_TMP_Text.set_fontSize(__this_01,size);
				(*(code *)(__this_01.klass.vtable)._22_get_color.method) (col.r,col.g,col.b,col.a,__this_01, (__this_01.klass.vtable)._23_set_color.methodPtr);
				TMPro_TMP_Text.set_characterSpacing(__this_01,spacing);
				TMPro_TMP_Text.set_alignment(__this_01,0x202);
				TMPro_TMP_Text.set_textWrappingMode(__this_01,0);
				__this_02 = TMPro_TMP_Text.get_rectTransform(__this_01);
				if (__this_02 != null) {
					UnityEngine_RectTransform.set_sizeDelta(__this_02,(UnityEngine_Vector2_o)0x4000000041000000);
					r =  UnityEngine_GameObject.GetComponent<__Canon>(this, Method_UnityEngine_GameObject_GetComponent<MeshRenderer>__);
					SunsetCourt_FxKit.Plain(r,method_00);
					return __this_01;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static void FaceYaw(Transform t, Vector3 viewer)
	{
		Il2CppRuntimeInterfaceOffsetPair *pIVar1;
		UnityEngine_Vector3_o UVar2;
		UnityEngine_Quaternion_o value;
		UnityEngine_Vector3_o UStack_38;
		UnityEngine_Vector3_o UStack_2c;

		if (t != null) {
			UVar2 = UnityEngine_Transform.get_position(t);
			UStack_2c.x = UVar2.x - viewer.x;
			UStack_2c.z = UVar2.z - viewer.z;
			if (0.0001 < UStack_2c.x * UStack_2c.x + UStack_2c.z * UStack_2c.z) {
				UStack_2c.y = 0.0;
				pIVar1 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
				UStack_38.x = (float)pIVar1[1].offset;
				UStack_38.y = *(float *)&pIVar1[1].field_0xc;
				UStack_38.z = *(float *)&pIVar1[2].interfaceType;
				value = UnityEngine_Quaternion.Internal_LookRotation(&UStack_2c,&UStack_38);
				UnityEngine_Transform.set_rotation(t,value);
			}
			return;
		}
		ThrowNullReferenceException(viewer.x,viewer.y);
	}

	public static float EaseOutBack(float x)
	{
		float fVar1;
		float fVar2;

		fVar2 = 0.0;
		if ((0.0 <= x) && (fVar2 = x, 1.0 < x)) {
			fVar2 = 1.0;
		}
		fVar2 = fVar2 + -1.0;
		fVar1 = (float)func_0x05c33a90(fVar2,0x40400000);
		return fVar2 * fVar2 * 1.70158 + fVar1 * 2.70158 + 1.0;
	}
}

