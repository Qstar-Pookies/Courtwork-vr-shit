// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class GunFx.<>c // TypeDefIndex: 2147
{
	// Fields
	public static readonly GunFx.<>c <>9; // 0x0
	public static Func<float, float, Color> <>9__11_0; // 0x8
	public static Func<float, float, Color> <>9__13_0; // 0x10
	public static Func<float, float, Color> <>9__16_0; // 0x18
	public static Func<float, float, Color> <>9__18_0; // 0x20
	public static Func<float, float, Color> <>9__20_0; // 0x28
	public static Func<float, float, Color> <>9__54_0; // 0x30
	public static Func<float, float, Color> <>9__56_0; // 0x38
	public static Func<float, float, Color> <>9__58_0; // 0x40
	public static Func<float, float, Color> <>9__60_0; // 0x48
	public static Func<float, float, Color> <>9__62_0; // 0x50
	public static Func<float, float, Color> <>9__64_0; // 0x58
	public static Func<float, float, Color> <>9__66_0; // 0x60
	public static Predicate<AudioSource> <>9__111_0; // 0x68

	// Methods

	private static void .cctor()
	{
		Il2CppClass *this;

		this = func_0x02615454(SunsetCourt_GunFx_<>c_TypeInfo);
		System_Object.ctor(this);
		SunsetCourt_GunFx_<>c_TypeInfo.interfaceOffsets.interfaceType = this;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)SunsetCourt_GunFx_<>c_TypeInfo.interfaceOffsets >> 0xc & 0x3f), ((ulong)SunsetCourt_GunFx_<>c_TypeInfo.interfaceOffsets >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	public void .ctor()
	{
		return;
	}

	internal Color <get_Drop>b__11_0(float u, float v)
	{
		MethodInfo *extraout_x1;
		float fVar1;
		float fVar2;
		float fVar3;
		UnityEngine_Color_o UVar4;

		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088(System_Math_TypeInfo,method);
		}
		fVar1 = SQRT((u + -0.5) * (u + -0.5) + (v + -0.5) * (v + -0.5));
		fVar3 = 1.0 - (fVar1 + fVar1);
		fVar1 = 0.0;
		if ((0.0 <= fVar3) && (fVar1 = fVar3, 1.0 < fVar3)) {
			fVar1 = 1.0;
		}
		fVar3 = fVar3 * 6.0;
		fVar2 = 0.0;
		if ((0.0 <= fVar3) && (fVar2 = fVar3, 1.0 < fVar3)) {
			fVar2 = 1.0;
		}
		UVar4.a = SQRT(fVar1) * fVar2;
		UVar4.g = 1.0;
		UVar4.r = 1.0;
		UVar4.b = 1.0;
		return UVar4;
	}

	internal Color <get_Mist>b__13_0(float u, float v)
	{
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		float fVar1;
		float fVar2;
		float fVar3;
		UnityEngine_Color_o UVar4;

		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method = extraout_x1_01;
		}
		fVar1 = SQRT((u + -0.5) * (u + -0.5) + (v + -0.5) * (v + -0.5));
		if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method = extraout_x1_02;
		}
		fVar2 = SunsetCourt_GunFx.Fbm(u * 5.0,v * 5.0,3,method);
		fVar3 = 1.0 - (fVar1 + fVar1);
		fVar1 = 0.0;
		if ((0.0 <= fVar3) && (fVar1 = fVar3, 1.0 < fVar3)) {
			fVar1 = 1.0;
		}
		fVar3 = 0.0;
		if ((0.0 <= fVar2) && (fVar3 = fVar2, 1.0 < fVar2)) {
			fVar3 = 1.0;
		}
		fVar1 = fVar1 * (fVar3 * 0.59999996 + 0.55);
		fVar1 = fVar1 * fVar1;
		fVar2 = 1.0;
		if (fVar1 <= 1.0) {
			fVar2 = fVar1;
		}
		UVar4.g = 1.0;
		UVar4.r = 1.0;
		UVar4.a = fVar2;
		UVar4.b = 1.0;
		return UVar4;
	}

	internal Color <get_Wound>b__16_0(float u, float v)
	{
		bool bVar1;
		bool bVar2;
		bool bVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *pMVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		UnityEngine_Color_o UVar14;
		undefined1 auVar15 [16];
		float fStack_18;
		float fStack_14;

		auVar15._8_8_ = method;
		auVar15._0_8_ = this;
		fVar10 = u + -0.5 + u + -0.5;
		fVar11 = v + -0.5 + v + -0.5;
		func_0x05c33a40(fVar11,fVar10,auVar15._0_8_,auVar15._8_8_);
		func_0x05c33a10(&fStack_14,&fStack_18);
		pMVar4 = extraout_x1;
		if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			pMVar4 = extraout_x1_00;
		}
		fVar5 = SunsetCourt_GunFx.Fbm(fStack_18 * 1.6 + 3.0,fStack_14 * 1.6 + 3.0,5,pMVar4);
		fVar13 = 0.16;
		fVar5 = (fVar5 + -0.5) * 0.16;
		pMVar4 = extraout_x1_01;
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			pMVar4 = extraout_x1_03;
		}
		fVar12 = SQRT(fVar10 * fVar10 + fVar11 * fVar11) / (fVar5 + fVar5 + 1.0);
		fVar5 = SunsetCourt_GunFx.Fbm(u * 8.0,v * 8.0,0x11,pMVar4);
		if (0.2 <= fVar12) {
			if (0.34 <= fVar12) {
				if (0.62 <= fVar12) {
					fVar9 = (fVar12 + -0.62) / 0.38;
					fVar6 = 0.0;
					if ((0.0 <= fVar9) && (fVar6 = fVar9, 1.0 < fVar9)) {
						fVar6 = 1.0;
					}
					fVar8 = 0.33;
					fVar9 = 0.08;
					fVar5 = (fVar5 * 0.9 + 0.5) * (1.0 - fVar6) * 0.55;
				}
				else {
					fVar6 = (fVar12 + -0.34) / 0.28;
					fVar13 = 0.0;
					if ((0.0 <= fVar6) && (fVar13 = fVar6, 1.0 < fVar6)) {
						fVar13 = 1.0;
					}
					fVar9 = fVar13 * fVar13 * 3.0 - fVar13 * fVar13 * (fVar13 + fVar13);
					fVar9 = fVar9 + (1.0 - fVar9) * 0.0;
					fVar13 = 0.0;
					if ((0.0 <= fVar9) && (fVar13 = fVar9, 1.0 < fVar9)) {
						fVar13 = 1.0;
					}
					fVar8 = 0.45 - fVar13 * 0.14999998;
					fVar9 = fVar13 * 0.0 + 0.02;
					fVar7 = 0.0;
					if ((0.0 <= fVar6) && (fVar7 = fVar6, 1.0 < fVar6)) {
						fVar7 = 1.0;
					}
					fVar13 = fVar13 * 0.0 + 0.03;
					fVar5 = ((fVar5 * 0.7 + 0.6) * 0.95 + -1.0) * fVar7 + 1.0;
				}
			}
			else {
				fVar13 = (fVar12 + -0.2) / 0.14;
				fVar6 = 0.0;
				if ((0.0 <= fVar13) && (fVar6 = fVar13, 1.0 < fVar13)) {
					fVar6 = 1.0;
				}
				fVar13 = 0.0;
				if ((0.0 <= fVar5) && (fVar13 = fVar5, 1.0 < fVar5)) {
					fVar13 = 1.0;
				}
				fVar5 = 1.0;
				fVar13 = fVar13 * 0.3 + 0.8;
				fVar8 = (fVar6 * 0.11250001 + 0.33749998) * fVar13;
				fVar9 = (fVar6 * 0.005 + 0.015) * fVar13;
				fVar13 = (fVar6 * 0.0075000003 + 0.022499999) * fVar13;
			}
		}
		else {
			fVar13 = fVar12 / 0.2;
			fVar5 = 0.0;
			if ((0.0 <= fVar13) && (fVar5 = fVar13, 1.0 < fVar13)) {
				fVar5 = 1.0;
			}
			fVar5 = fVar5 * 0.35;
			fVar13 = 0.0;
			if ((0.0 <= fVar5) && (fVar13 = fVar5, 1.0 < fVar5)) {
				fVar13 = 1.0;
			}
			fVar5 = 1.0;
			fVar8 = fVar13 * 0.21 + 0.015;
			fVar9 = fVar13 * 0.01 + 0.0;
			fVar13 = fVar13 * 0.015 + 0.0;
		}
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		fVar6 = 1.0;
		fVar11 = (SQRT((fVar10 + 0.12) * (fVar10 + 0.12) + (fVar11 + -0.14) * (fVar11 + -0.14)) + -0.27) / -0.04 + 1.0;
		fVar10 = 0.0;
		if ((0.0 <= fVar11) && (fVar10 = fVar11, 1.0 < fVar11)) {
			fVar10 = 1.0;
		}
		bVar1 = false;
		bVar2 = true;
		bVar3 = false;
		if (fVar12 < 0.36) {
			bVar1 = false;
			bVar2 = false;
			bVar3 = true;
			if (!NAN(fVar12)) {
				bVar1 = fVar12 < 0.2;
				bVar2 = fVar12 == 0.2;
				bVar3 = false;
			}
		}
		if (bVar2 || bVar1 != bVar3) {
			fVar6 = 0.0;
		}
		fVar11 = fVar6 * fVar10 * 0.32;
		fVar10 = 0.0;
		if ((0.0 <= fVar11) && (fVar10 = fVar11, 1.0 < fVar11)) {
			fVar10 = 1.0;
		}
		fVar11 = 0.0;
		if ((0.0 <= fVar5) && (fVar11 = fVar5, 1.0 < fVar5)) {
			fVar11 = 1.0;
		}
		UVar14.r = fVar8 + (0.95 - fVar8) * fVar10;
		UVar14.b = fVar13 + (0.5 - fVar13) * fVar10;
		UVar14.g = fVar9 + (0.55 - fVar9) * fVar10;
		UVar14.a = fVar11;
		return UVar14;
	}

	internal Color <get_Cavity>b__18_0(float u, float v)
	{
		MethodInfo *extraout_x1;
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		UnityEngine_Color_o UVar5;

		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088(System_Math_TypeInfo,method);
		}
		fVar1 = SQRT((u + -0.5) * (u + -0.5) + (v + -0.5) * (v + -0.5));
		fVar1 = fVar1 + fVar1;
		fVar4 = 0.0;
		fVar3 = 0.0;
		if (0.0 <= fVar1) {
			fVar2 = 1.0;
			fVar4 = 1.0;
			fVar3 = fVar2;
			if (fVar1 <= 1.0) {
				fVar4 = fVar1;
				if (0.0 <= fVar1) {
					fVar3 = fVar1;
					if (fVar1 <= 1.0) goto LAB_02aab560;
				}
				else {
					fVar2 = 0.0;
				}
				fVar3 = fVar2;
			}
		}
		LAB_02aab560:
		fVar1 = 1.0;
		if (fVar4 * fVar4 <= 1.0) {
			fVar1 = fVar4 * fVar4;
		}
		UVar5.r = fVar1 * 0.19 + 0.01;
		UVar5.b = fVar3 * 0.015 + 0.0;
		UVar5.g = 0.0;
		UVar5.a = 1.0;
		return UVar5;
	}

	internal Color <get_Streak>b__20_0(float u, float v)
	{
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		UnityEngine_Color_o UVar8;
		undefined1 auVar9 [16];

		auVar9._8_8_ = method;
		auVar9._0_8_ = this;
		fVar7 = 1.0 - v;
		fVar1 = (float)func_0x05c33a30(fVar7 * 17.0,auVar9._0_8_,auVar9._8_8_);
		method_00 = extraout_x1;
		if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method_00 = extraout_x1_00;
		}
		fVar2 = SunsetCourt_GunFx.Noise(fVar7 * 6.0,2.0,9,method_00);
		fVar2 = fVar1 * 0.06 + 0.5 + (fVar2 + -0.5) * 0.05;
		fVar1 = 0.0;
		if ((0.0 <= fVar7) && (fVar1 = fVar7, 1.0 < fVar7)) {
			fVar1 = 1.0;
		}
		fVar3 = SunsetCourt_GunFx.Noise(fVar7 * 9.0,1.0,4,method_01);
		fVar3 = (fVar1 * -0.13999999 + 0.44) * (fVar3 * 0.3 + 0.85);
		fVar5 = (fVar3 - ABS(u - fVar2)) / 0.06;
		fVar1 = 0.0;
		if ((0.0 <= fVar5) && (fVar1 = fVar5, 1.0 < fVar5)) {
			fVar1 = 1.0;
		}
		fVar6 = (1.0 - fVar7) / 0.08;
		fVar5 = 0.0;
		if ((0.0 <= fVar6) && (fVar5 = fVar6, 1.0 < fVar6)) {
			fVar5 = 1.0;
		}
		fVar6 = 0.0;
		if ((0.0 <= fVar7) && (fVar6 = fVar7, 1.0 < fVar7)) {
			fVar6 = 1.0;
		}
		fVar3 = ABS((u - fVar2) + fVar3 * 0.38) / (fVar3 * -0.16) + 1.0;
		fVar2 = 0.0;
		if ((0.0 <= fVar3) && (fVar2 = fVar3, 1.0 < fVar3)) {
			fVar2 = 1.0;
		}
		fVar4 = SunsetCourt_GunFx.Noise(u * 4.0,fVar7 * 10.0,6,method_02);
		fVar3 = 0.0;
		if ((0.0 <= fVar4) && (fVar3 = fVar4, 1.0 < fVar4)) {
			fVar3 = 1.0;
		}
		fVar4 = fVar7 * -0.7 + 1.0;
		fVar7 = 0.0;
		if ((0.0 <= fVar4) && (fVar7 = fVar4, 1.0 < fVar4)) {
			fVar7 = 1.0;
		}
		fVar7 = fVar2 * 0.5 * fVar7;
		fVar2 = 0.0;
		if ((0.0 <= fVar7) && (fVar2 = fVar7, 1.0 < fVar7)) {
			fVar2 = 1.0;
		}
		fVar7 = fVar3 * 0.16999999 + 0.33;
		fVar4 = fVar3 * 0.027999999 + 0.012;
		fVar3 = fVar3 * 0.030000001 + 0.02;
		UVar8.r = fVar7 + (0.92 - fVar7) * fVar2;
		UVar8.a = fVar1 * fVar5 * (fVar6 * -0.18 + 1.0);
		UVar8.b = fVar3 + (0.45 - fVar3) * fVar2;
		UVar8.g = fVar4 + (0.5 - fVar4) * fVar2;
		return UVar8;
	}

	internal Color <get_Flash>b__54_0(float u, float v)
	{
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		UnityEngine_Color_o UVar5;

		fVar2 = u + -0.5 + u + -0.5;
		fVar3 = v + -0.5 + v + -0.5;
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		fVar4 = SQRT(fVar2 * fVar2 + fVar3 * fVar3);
		fVar2 = (float)func_0x05c33a40(fVar3,fVar2);
		fVar3 = (float)func_0x05c33a80(fVar2 * 3.0 + 0.4);
		fVar3 = (float)func_0x05c33a90(ABS(fVar3),0x40400000);
		method_00 = extraout_x1_00;
		if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method_00 = extraout_x1_01;
		}
		fVar2 = SunsetCourt_GunFx.Noise(fVar2 * 3.0,1.0,7,method_00);
		fVar1 = (float)func_0x05c33a20(fVar4 * fVar4 * -9.0);
		fVar3 = 1.0 - fVar4 / (fVar3 * 0.55 * (fVar2 * 0.4 + 0.6) + 0.45);
		fVar2 = 0.0;
		if ((0.0 <= fVar3) && (fVar2 = fVar3, 1.0 < fVar3)) {
			fVar2 = 1.0;
		}
		fVar3 = fVar1 * 1.4 + fVar2 * fVar2 * fVar2 * 0.9;
		fVar2 = 0.0;
		if ((0.0 <= fVar3) && (fVar2 = fVar3, 1.0 < fVar3)) {
			fVar2 = 1.0;
		}
		fVar1 = fVar1 * 1.6;
		fVar3 = 0.0;
		if ((0.0 <= fVar1) && (fVar3 = 1.0, fVar1 <= 1.0)) {
			fVar3 = fVar1;
		}
		UVar5.r = fVar3 * 0.0 + 1.0;
		UVar5.g = fVar3 * 0.40999997 + 0.55;
		UVar5.b = fVar3 * 0.65 + 0.15;
		UVar5.a = fVar2;
		return UVar5;
	}

	internal Color <get_Hole>b__56_0(float u, float v)
	{
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *pMVar1;
		MethodInfo *method_00;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		UnityEngine_Color_o UVar9;
		undefined1 auVar10 [16];

		auVar10._8_8_ = method;
		auVar10._0_8_ = this;
		fVar7 = u + -0.5 + u + -0.5;
		fVar8 = v + -0.5 + v + -0.5;
		fVar2 = (float)func_0x05c33a40(fVar8,fVar7,auVar10._0_8_,auVar10._8_8_);
		pMVar1 = extraout_x1;
		if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			pMVar1 = extraout_x1_00;
		}
		fVar3 = SunsetCourt_GunFx.Noise(fVar2 + fVar2 + 4.0,0.3,8,pMVar1);
		pMVar1 = extraout_x1_01;
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			pMVar1 = extraout_x1_03;
		}
		fVar3 = SQRT(fVar7 * fVar7 + fVar8 * fVar8) / ((fVar3 + -0.5) * 0.22 + 1.0);
		fVar8 = (0.2 - fVar3) / 0.05;
		fVar7 = 0.0;
		if ((0.0 <= fVar8) && (fVar7 = fVar8, 1.0 < fVar8)) {
			fVar7 = 1.0;
		}
		fVar4 = ABS(fVar3 + -0.36) / -0.2 + 1.0;
		fVar8 = 0.0;
		if ((0.0 <= fVar4) && (fVar8 = fVar4, 1.0 < fVar4)) {
			fVar8 = 1.0;
		}
		fVar4 = SunsetCourt_GunFx.Noise(u * 12.0,v * 12.0,2,pMVar1);
		fVar8 = fVar8 * (fVar4 * 0.55 + 0.45);
		fVar4 = SunsetCourt_GunFx.Noise(fVar3 * 7.0,fVar2,1,method_00);
		fVar2 = (float)func_0x05c33a30(fVar2 * 5.0 + fVar4 * 2.4);
		fVar4 = (float)func_0x05c33a90(ABS(fVar2),0x41e00000);
		fVar5 = 1.0 - fVar3;
		fVar2 = 0.0;
		if (0.0 <= fVar5) {
			fVar6 = 0.0;
			if (0.2 < fVar3) {
				fVar6 = 1.0;
			}
			fVar2 = 1.0;
			if (fVar5 <= 1.0) {
				fVar2 = fVar5;
			}
			fVar6 = fVar6 * fVar4 * fVar2;
		}
		else {
			fVar6 = 0.0;
			if (0.2 < fVar3) {
				fVar6 = 1.0;
			}
			fVar6 = fVar6 * fVar4 * 0.0;
		}
		fVar4 = fVar8 * 0.8;
		fVar3 = 0.0;
		if ((0.0 <= fVar4) && (fVar3 = 1.0, fVar4 <= 1.0)) {
			fVar3 = fVar4;
		}
		fVar5 = fVar7 + fVar6 * 0.6;
		fVar4 = 0.0;
		if ((0.0 <= fVar5) && (fVar4 = 1.0, fVar5 <= 1.0)) {
			fVar4 = fVar5;
		}
		fVar7 = fVar7 + fVar8 * 0.85 + fVar6 * 0.6 + fVar2 * 0.28 * 0.4;
		fVar2 = 0.0;
		if ((0.0 <= fVar7) && (fVar2 = fVar7, 1.0 < fVar7)) {
			fVar2 = 1.0;
		}
		fVar7 = fVar3 * 0.57 + 0.05;
		fVar8 = fVar3 * 0.555 + 0.045;
		fVar3 = fVar3 * 0.515 + 0.045;
		UVar9.r = fVar7 + (0.02 - fVar7) * fVar4;
		UVar9.b = fVar3 + (0.02 - fVar3) * fVar4;
		UVar9.g = fVar8 + (0.02 - fVar8) * fVar4;
		UVar9.a = fVar2;
		return UVar9;
	}

	internal Color <get_Fire>b__58_0(float u, float v)
	{
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		UnityEngine_Color_o UVar5;

		if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method = extraout_x1_00;
		}
		fVar1 = SunsetCourt_GunFx.Fbm(u * 4.0,v * 4.0,0x29,method);
		fVar3 = u + -0.5 + u + -0.5;
		fVar4 = v + -0.5 + v + -0.5;
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		fVar2 = 0.0;
		if ((0.0 <= fVar1) && (fVar2 = fVar1, 1.0 < fVar1)) {
			fVar2 = 1.0;
		}
		fVar4 = 1.0 - SQRT(fVar3 * fVar3 + fVar4 * fVar4) / (fVar2 * 0.45 + 0.7);
		fVar3 = 0.0;
		if ((0.0 <= fVar4) && (fVar3 = fVar4, 1.0 < fVar4)) {
			fVar3 = 1.0;
		}
		fVar4 = 0.0;
		if ((0.0 <= fVar1) && (fVar4 = fVar1, 1.0 < fVar1)) {
			fVar4 = 1.0;
		}
		UVar5.a = fVar3 * fVar3 * (3.0 - (fVar3 + fVar3)) * (fVar4 * 0.39999998 + 0.6);
		UVar5.g = 1.0;
		UVar5.r = 1.0;
		UVar5.b = 1.0;
		return UVar5;
	}

	internal Color <get_Smoke>b__60_0(float u, float v)
	{
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_00;
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		UnityEngine_Color_o UVar5;

		if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method = extraout_x1_00;
		}
		fVar1 = SunsetCourt_GunFx.Fbm(u * 3.2 + 7.0,v * 3.2,0x39,method);
		method_00 = extraout_x1_01;
		fVar3 = u + -0.5 + u + -0.5;
		fVar4 = v + -0.5 + v + -0.5;
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method_00 = extraout_x1_03;
		}
		fVar2 = 0.0;
		if ((0.0 <= fVar1) && (fVar2 = fVar1, 1.0 < fVar1)) {
			fVar2 = 1.0;
		}
		fVar4 = 1.0 - SQRT(fVar3 * fVar3 + fVar4 * fVar4) / (fVar2 * 0.45000005 + 0.65);
		fVar3 = 0.0;
		if ((0.0 <= fVar4) && (fVar3 = fVar4, 1.0 < fVar4)) {
			fVar3 = 1.0;
		}
		fVar2 = SunsetCourt_GunFx.Fbm(u * 6.0,v * 6.0,0x3a,method_00);
		fVar4 = 0.0;
		if ((0.0 <= fVar2) && (fVar4 = fVar2, 1.0 < fVar2)) {
			fVar4 = 1.0;
		}
		fVar2 = 0.0;
		if ((0.0 <= fVar1) && (fVar2 = fVar1, 1.0 < fVar1)) {
			fVar2 = 1.0;
		}
		UVar5.r = fVar4 * 0.3 + 0.7;
		UVar5.a = fVar3 * fVar3 * (fVar2 * 0.3 + 0.7);
		UVar5.g = UVar5.r;
		UVar5.b = UVar5.r;
		return UVar5;
	}

	internal Color <get_Spark>b__62_0(float u, float v)
	{
		MethodInfo *extraout_x1;
		float fVar1;
		float fVar2;
		UnityEngine_Color_o UVar3;

		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088(System_Math_TypeInfo,method);
		}
		fVar1 = SQRT((u + -0.5) * (u + -0.5) + (v + -0.5) * (v + -0.5));
		fVar2 = 1.0 - (fVar1 + fVar1);
		fVar1 = 0.0;
		if ((0.0 <= fVar2) && (fVar1 = fVar2, 1.0 < fVar2)) {
			fVar1 = 1.0;
		}
		UVar3.a = fVar1 * fVar1;
		UVar3.g = 1.0;
		UVar3.r = 1.0;
		UVar3.b = 1.0;
		return UVar3;
	}

	internal Color <get_Scorch>b__64_0(float u, float v)
	{
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		UnityEngine_Color_o UVar5;
		undefined1 auVar6 [16];

		auVar6._8_8_ = method;
		auVar6._0_8_ = this;
		fVar3 = u + -0.5 + u + -0.5;
		fVar4 = v + -0.5 + v + -0.5;
		fVar1 = (float)func_0x05c33a40(fVar4,fVar3,auVar6._0_8_,auVar6._8_8_);
		method_00 = extraout_x1;
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method_00 = extraout_x1_01;
		}
		fVar3 = SQRT(fVar3 * fVar3 + fVar4 * fVar4);
		if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method_00 = extraout_x1_02;
		}
		fVar4 = SunsetCourt_GunFx.Noise(fVar1 * 4.0,0.5,0x4d,method_00);
		fVar1 = SunsetCourt_GunFx.Noise(fVar1 * 13.0,2.0,0x4e,method_01);
		fVar4 = 1.0 - fVar3 / (fVar4 * 0.45 + 0.55 + fVar1 * 0.25);
		fVar1 = 0.0;
		if ((0.0 <= fVar4) && (fVar1 = fVar4, 1.0 < fVar4)) {
			fVar1 = 1.0;
		}
		fVar2 = (float)func_0x05c33a90(fVar1,0x3f333333);
		fVar4 = SunsetCourt_GunFx.Fbm(u * 6.0,v * 6.0,0x4f,method_02);
		fVar3 = fVar3 * 1.5;
		fVar1 = 0.0;
		if ((0.0 <= fVar3) && (fVar1 = fVar3, 1.0 < fVar3)) {
			fVar1 = 1.0;
		}
		fVar1 = fVar4 * fVar1;
		fVar3 = 0.0;
		if ((0.0 <= fVar1) && (fVar3 = fVar1, 1.0 < fVar1)) {
			fVar3 = 1.0;
		}
		fVar2 = fVar2 * (fVar4 * 0.35 + 0.75);
		fVar1 = 0.0;
		if ((0.0 <= fVar2) && (fVar1 = fVar2, 1.0 < fVar2)) {
			fVar1 = 1.0;
		}
		UVar5.r = fVar3 * 0.099999994 + 0.02;
		UVar5.g = UVar5.r * 0.9;
		UVar5.b = UVar5.r * 0.8;
		UVar5.a = fVar1;
		return UVar5;
	}

	internal Color <get_Splat>b__66_0(float u, float v)
	{
		bool bVar1;
		bool bVar2;
		bool bVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		UnityEngine_Color_o UVar8;
		undefined1 auVar9 [16];

		auVar9._8_8_ = method;
		auVar9._0_8_ = this;
		fVar5 = u + -0.5 + u + -0.5;
		fVar6 = v + -0.5 + v + -0.5;
		fVar4 = (float)func_0x05c33a40(fVar6,fVar5,auVar9._0_8_,auVar9._8_8_);
		method_00 = extraout_x1;
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method_00 = extraout_x1_01;
		}
		fVar5 = SQRT(fVar5 * fVar5 + fVar6 * fVar6);
		if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method_00 = extraout_x1_02;
		}
		fVar6 = SunsetCourt_GunFx.Noise(fVar4 * 2.5,1.0,0x5b,method_00);
		fVar6 = (fVar6 + -0.5) * 0.12;
		fVar7 = fVar6 + fVar6 + 0.32;
		fVar4 = SunsetCourt_GunFx.Noise(fVar4 * 9.0,3.0,0x5c,method_01);
		fVar4 = (float)func_0x05c33a90(fVar4,0x40c00000);
		fVar6 = ((fVar4 * 0.75 + fVar7) - fVar5) / 0.03;
		fVar4 = 0.0;
		if ((0.0 <= fVar6) && (fVar4 = fVar6, 1.0 < fVar6)) {
			fVar4 = 1.0;
		}
		fVar6 = SunsetCourt_GunFx.Noise(u * 26.0,v * 26.0,0x5d,method_02);
		bVar1 = false;
		bVar2 = true;
		bVar3 = false;
		if (fVar5 < 0.95) {
			bVar1 = false;
			bVar2 = false;
			bVar3 = true;
			if (!NAN(fVar5) && !NAN(fVar7)) {
				bVar1 = fVar5 < fVar7;
				bVar2 = fVar5 == fVar7;
				bVar3 = false;
			}
		}
		if ((!bVar2 && bVar1 == bVar3) && (0.78 < fVar6)) {
			fVar6 = (fVar6 + -0.78) / 0.04;
			fVar5 = 0.0;
			if ((0.0 <= fVar6) && (fVar5 = fVar6, 1.0 < fVar6)) {
				fVar5 = 1.0;
			}
			if (fVar4 <= fVar5) {
				fVar4 = fVar5;
			}
		}
		fVar6 = SunsetCourt_GunFx.Noise(u * 10.0,v * 10.0,0x5e,method_03);
		fVar5 = 0.0;
		if ((0.0 <= fVar6) && (fVar5 = fVar6, 1.0 < fVar6)) {
			fVar5 = 1.0;
		}
		fVar5 = fVar5 * 0.39999998 + 0.6;
		UVar8.a = fVar4 * 0.97;
		UVar8.r = fVar5 * 0.4;
		UVar8.b = fVar5 * 0.02;
		UVar8.g = 0.012;
		return UVar8;
	}

	internal bool <PlayAt>b__111_0(AudioSource s)
	{
		bool bVar1;

		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (s == null) {
			bVar1 = true;
		}
		else {
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar1 = s.m_CachedPtr == 0;
		}
		return bVar1;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class GunFx.<>c__DisplayClass14_0 // TypeDefIndex: 2148
{
	// Fields
	public int variant; // 0x10
	public int seed; // 0x14
	public List<Vector3> sats; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}

	internal Color <Stain>b__0(float u, float v)
	{
		int seed;
		float fVar1;
		bool bVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		float fVar3;
		float fVar4;
		int iVar5;
		float fVar6;
		float fVar7;
		UnityEngine_Color_o UVar8;
		undefined1 auVar9 [16];
		undefined1 auStack_b0 [8];
		undefined8 uStack_a8;
		char cStack_a0;
		undefined7 uStack_9f;
		int iStack_98;
		int iStack_94;
		undefined1 auStack_90 [16];
		undefined8 uStack_80;
		float fStack_78;
		int iStack_74;

		auVar9._8_8_ = method;
		auVar9._0_8_ = this;
		fVar6 = u + -0.5;
		fVar7 = v + -0.5;
		fVar3 = (float)func_0x05c33a40(fVar7,fVar6,auVar9._0_8_,auVar9._8_8_);
		iVar5 = this.variant;
		seed = this.seed;
		method_00 = extraout_x1;
		if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method_00 = extraout_x1_00;
		}
		fVar4 = SunsetCourt_GunFx.Noise(fVar3 * 2.2 + 5.0,(float)iVar5,seed,method_00);
		fVar3 = (float)func_0x05c33a30(fVar3 * (float)(this.variant + 3));
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		fVar6 = (((fVar4 + -0.5) * 0.07 * 4.0 + 0.17 + ABS(fVar3) * 0.05) - SQRT(fVar6 * fVar6 + fVar7 * fVar7)) / 0.025;
		fVar3 = 0.0;
		if ((0.0 <= fVar6) && (fVar3 = fVar6, 1.0 < fVar6)) {
			fVar3 = 1.0;
		}
		System_Collections_Generic_List<Vector3>.GetEnumerator(auStack_b0,this.sats, 0x0);
		auStack_90._8_8_ = uStack_a8;
		uStack_80 = CONCAT71(uStack_9f,cStack_a0);
		uStack_a8._0_4_ = 0;
		uStack_a8._4_4_ = 0;
		auStack_90._0_8_ = auStack_b0;
		fStack_78 = (float)iStack_98;
		iStack_74 = iStack_94;
		cStack_a0 = '\0';
		fVar6 = 0.0;
		auStack_b0 = (undefined1  [8])auStack_90;
		while (bVar2 = System_Collections_Generic_List_Enumerator<Vector3>.MoveNext(auStack_90, 0x0), bVar2) {
			fVar7 = (float)uStack_80;
			fVar4 = uStack_80._4_4_;
			fVar1 = fStack_78;
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fVar4 = (fVar1 - SQRT((u - fVar7) * (u - fVar7) + (v - fVar4) * (v - fVar4))) / 0.008;
			fVar7 = 0.0;
			if ((0.0 <= fVar4) && (fVar7 = fVar4, 1.0 < fVar4)) {
				fVar7 = 1.0;
			}
			if (fVar6 <= fVar7) {
				fVar6 = fVar7;
			}
		}
		System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_b0,null);
		if (cStack_a0 == '\0') {
			fVar4 = SunsetCourt_GunFx.Noise(u * 9.0,v * 9.0,this.seed + 9,method_01);
			fVar7 = 0.0;
			if ((0.0 <= fVar4) && (fVar7 = fVar4, 1.0 < fVar4)) {
				fVar7 = 1.0;
			}
			if (fVar3 <= fVar6) {
				fVar3 = fVar6;
			}
			fVar6 = fVar7 * 0.45 + 0.55;
			UVar8.r = fVar6 * 0.42;
			UVar8.b = fVar6 * 0.02;
			UVar8.g = 0.015;
			UVar8.a = fVar3;
			return UVar8;
		}
		FUN_0264fc44();
	}
}

// Namespace: SunsetCourt
public static class GunFx // TypeDefIndex: 2149
{
	// Fields
	private static Texture2D dropTex; // 0x0
	private static Texture2D mistTex; // 0x8
	private static Texture2D woundTex; // 0x10
	private static Texture2D streakTex; // 0x18
	private static Texture2D cavityTex; // 0x20
	private static readonly Texture2D[] stainTex; // 0x28
	private static Shader particleShader; // 0x30
	private const int SR = 44100;
	private static AudioClip[] pops; // 0x38
	private static AudioClip click; // 0x40
	private static AudioClip tok; // 0x48
	private static AudioClip boop; // 0x50
	private static AudioClip whoosh; // 0x58
	private static Texture2D flashTex; // 0x60
	private static Texture2D holeTex; // 0x68
	private static Texture2D fireTex; // 0x70
	private static Texture2D smokeTex; // 0x78
	private static Texture2D scorchTex; // 0x80
	private static Texture2D sparkTex; // 0x88
	private static Texture2D splatTex; // 0x90
	private static Material flesh; // 0x98
	private static Material bone; // 0xA0
	private static AudioClip[] shots; // 0xA8
	private static AudioClip[] rifles; // 0xB0
	private static AudioClip thud; // 0xB8
	private static AudioClip tick; // 0xC0
	private static AudioClip splat; // 0xC8
	private static AudioClip boom; // 0xD0
	private static AudioClip launch; // 0xD8
	private static AudioClip motor; // 0xE0
	private static AudioClip crack; // 0xE8
	private static readonly List<AudioSource> pool; // 0xF0
	private static int next; // 0xF8
	private static Transform root; // 0x100

	// Properties
	public static Texture2D Drop { get; }
	public static Texture2D Mist { get; }
	public static Texture2D Wound { get; }
	public static Texture2D Cavity { get; }
	public static Texture2D Streak { get; }
	public static AudioClip Whoosh { get; }
	public static AudioClip Tok { get; }
	public static AudioClip Boop { get; }
	public static AudioClip Click { get; }
	public static Texture2D Flash { get; }
	public static Texture2D Hole { get; }
	public static Texture2D Fire { get; }
	public static Texture2D Smoke { get; }
	public static Texture2D Spark { get; }
	public static Texture2D Scorch { get; }
	public static Texture2D Splat { get; }
	public static Material Flesh { get; }
	public static Material Bone { get; }
	public static AudioClip Crack { get; }
	public static AudioClip Thud { get; }
	public static AudioClip Tick { get; }
	public static AudioClip SplatSound { get; }
	public static AudioClip Launch { get; }
	public static AudioClip Motor { get; }
	public static AudioClip Boom { get; }
	public static Transform Root { get; }

	// Methods

	private static float Hash(int x, int y, int seed)
	{
		uint uVar1;

		uVar1 = x * 0x165667b1 + y * 0x27d4eb2f + seed * 0x7fffffff;
		uVar1 = (uVar1 ^ uVar1 >> 0xd) * 0x4bf19f61;
		return (float)(uVar1 & 0xffffff ^ uVar1 >> 0x10) / 16777216.0;
	}

	public static float Noise(float x, float y, int seed)
	{
		uint uVar1;
		int iVar2;
		uint uVar3;
		MethodInfo *extraout_x1;
		int iVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;

		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			iVar4 = (int)(float)(int)x;
		}
		else {
			iVar4 = (int)(float)(int)x;
		}
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		fVar5 = x - (float)iVar4;
		fVar6 = y - (float)(int)(float)(int)y;
		fVar5 = fVar5 * fVar5 * (3.0 - (fVar5 + fVar5));
		if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		fVar9 = fVar6 * fVar6 * (3.0 - (fVar6 + fVar6));
		iVar4 = seed * 0x7fffffff + iVar4 * 0x165667b1;
		iVar2 = (int)(float)(int)y * 0x27d4eb2f;
		uVar1 = iVar4 + 0x165667b1 + iVar2;
		uVar3 = (iVar4 + iVar2 ^ (uint)(iVar4 + iVar2) >> 0xd) * 0x4bf19f61;
		uVar1 = (uVar1 ^ uVar1 >> 0xd) * 0x4bf19f61;
		fVar6 = (float)(uVar3 & 0xffffff ^ uVar3 >> 0x10) / 16777216.0;
		fVar8 = (float)(uVar1 & 0xffffff ^ uVar1 >> 0x10) / 16777216.0;
		if (0.0 <= fVar5) {
			fVar7 = 1.0;
			if (fVar5 <= 1.0) {
				fVar7 = fVar5;
			}
			fVar5 = fVar7 * (fVar8 - fVar6);
		}
		else {
			fVar7 = 0.0;
			fVar5 = (fVar8 - fVar6) * 0.0;
		}
		fVar8 = 0.0;
		if ((0.0 <= fVar9) && (fVar8 = fVar9, 1.0 < fVar9)) {
			fVar8 = 1.0;
		}
		uVar1 = iVar4 + 0x165667b1 + iVar2 + 0x27d4eb2f;
		uVar3 = iVar4 + iVar2 + 0x27d4eb2f;
		uVar1 = (uVar1 ^ uVar1 >> 0xd) * 0x4bf19f61;
		uVar3 = (uVar3 ^ uVar3 >> 0xd) * 0x4bf19f61;
		fVar9 = (float)(uVar3 & 0xffffff ^ uVar3 >> 0x10) / 16777216.0;
		return fVar6 + fVar5 + ((fVar9 + ((float)(uVar1 & 0xffffff ^ uVar1 >> 0x10) / 16777216.0 - fVar9) * fVar7) - (fVar6 + fVar5)) * fVar8;
	}

	public static float Fbm(float x, float y, int seed)
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		int iVar2;
		float fVar3;
		float fVar4;
		float fVar5;

		fVar4 = 0.0;
		fVar5 = 0.5;
		iVar2 = 0;
		bVar1 = false;
		do {
			if (!bVar1) {
				if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
					method = extraout_x1_00;
				}
				bVar1 = true;
			}
			fVar3 = SunsetCourt_GunFx.Noise(x,y,seed + iVar2,method);
			fVar3 = fVar5 * fVar3;
			x = x * 2.03;
			iVar2 = iVar2 + 0x1f;
			y = y * 2.03;
			fVar5 = fVar5 * 0.5;
			fVar4 = fVar4 + fVar3;
			method = extraout_x1_01;
		} while (iVar2 != 0x7c);
		return fVar4 / 0.9375;
	}

	public static Texture2D Tex(int w, int h, Func<float, float, Color> f)
	{
		long lVar1;
		undefined4 uVar2;
		UnityEngine_Texture_o *this;
		UnityEngine_Color32_array *colors;
		uint uVar3;
		ulong uVar4;
		long lVar5;
		ulong uVar6;

		this = func_0x02615454(UnityEngine_Texture2D_TypeInfo);
		UnityEngine_Texture2D.ctor(this,w,h,4,true,false);
		if (this != null) {
			UnityEngine_Texture.set_wrapMode(this,1);
			UnityEngine_Texture.set_filterMode(this,1);
			colors = func_0x02614ff8(UnityEngine_Color32___TypeInfo,h * w);
			if (0 < h) {
				uVar3 = 0;
				uVar4 = 0;
				do {
					if (0 < w) {
						if (f == null) goto LAB_02aa67ec;
						lVar5 = (ulong)uVar3 << 0x20;
						uVar6 = 0;
						do {
							(*(code *)f.invoke_impl) (((float)(int)uVar6 + 0.5) / (float)w,((float)(int)uVar4 + 0.5) / (float)h, f.method_code,f.method);
							uVar2 = func_0x02793148(0);
							if (colors == null) goto LAB_02aa67ec;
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
		LAB_02aa67ec:
		ThrowNullReferenceException();
	}

	public static Texture2D get_Drop()
	{
		SunsetCourt_GunFx___c_c *pSVar1;
		bool bVar2;
		MethodInfo *in_x3;
		Il2CppClass *pIVar3;
		System_Func_float__float__Color__o *this;

		if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar3 = SunsetCourt_GunFx_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pIVar3,null);
		if (bVar2) {
			pIVar3 = SunsetCourt_GunFx_TypeInfo.interfaceOffsets.interfaceType;
		}
		else {
			if (*(int *)&SunsetCourt_GunFx_<>c_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			this = *(System_Func_float__float__Color__o **) &SunsetCourt_GunFx_<>c_TypeInfo.interfaceOffsets.offset;
			if (this == null) {
				pIVar3 = SunsetCourt_GunFx_<>c_TypeInfo.interfaceOffsets.interfaceType;
				this =  func_0x02615454(System_Func<float,_float,_Color>_TypeInfo);
				in_x3 = 0x0;
				System_Func<float,_float,_Color>.ctor(this,pIVar3, (longlong)Method_SunsetCourt_GunFx_<>c_<get_Drop>b__11_0__, 0x0);
				pSVar1 = SunsetCourt_GunFx_<>c_TypeInfo;
				*(System_Func_float__float__Color__o **) &SunsetCourt_GunFx_<>c_TypeInfo.interfaceOffsets.offset = this;
				func_0x02614f88(&pSVar1.interfaceOffsets.offset,this);
			}
			pIVar3 = SunsetCourt_GunFx.Tex(0x20,0x20,this,in_x3);
			SunsetCourt_GunFx_TypeInfo.interfaceOffsets.interfaceType = pIVar3;
			func_0x02614f88(SunsetCourt_GunFx_TypeInfo.interfaceOffsets,pIVar3);
		}
		return pIVar3;
	}

	public static Texture2D get_Mist()
	{
		SunsetCourt_GunFx_c *pSVar1;
		SunsetCourt_GunFx___c_c *pSVar2;
		bool bVar3;
		MethodInfo *in_x3;
		UnityEngine_Object_o *x;
		UnityEngine_Texture2D_o *pUVar4;
		Il2CppClass *this;
		Il2CppClass *object;

		if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		x = *(UnityEngine_Object_o **)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets.offset;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar3) {
			pUVar4 = *(UnityEngine_Texture2D_o **)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets.offset;
		}
		else {
			if (*(int *)&SunsetCourt_GunFx_<>c_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			this = SunsetCourt_GunFx_<>c_TypeInfo.interfaceOffsets[1].interfaceType;
			if (this == null) {
				object = SunsetCourt_GunFx_<>c_TypeInfo.interfaceOffsets.interfaceType;
				this = func_0x02615454(System_Func<float,_float,_Color>_TypeInfo);
				in_x3 = 0x0;
				System_Func<float,_float,_Color>.ctor(this,object, (longlong)Method_SunsetCourt_GunFx_<>c_<get_Mist>b__13_0__, 0x0);
				pSVar2 = SunsetCourt_GunFx_<>c_TypeInfo;
				SunsetCourt_GunFx_<>c_TypeInfo.interfaceOffsets[1].interfaceType = this;
				func_0x02614f88(pSVar2.interfaceOffsets + 1,this);
			}
			pUVar4 = SunsetCourt_GunFx.Tex(0x40,0x40,this,in_x3);
			pSVar1 = SunsetCourt_GunFx_TypeInfo;
			*(UnityEngine_Texture2D_o **)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets.offset = pUVar4;
			func_0x02614f88(&pSVar1.interfaceOffsets.offset,pUVar4);
		}
		return pUVar4;
	}

	public static Texture2D Stain(int variant)
	{
		uint uVar1;
		uint uVar2;
		int iVar3;
		System_Collections_Generic_List_Vector3__c *pSVar4;
		SunsetCourt_GunFx_c *pSVar5;
		bool bVar6;
		Il2CppObject *this;
		System_Collections_Generic_List_Vector3__o *pSVar7;
		System_Func_float__float__Color__o *__this_00;
		UnityEngine_Texture2D_o *pUVar8;
		undefined8 *puVar9;
		MethodInfo *extraout_x1;
		MethodInfo *pMVar10;
		long lVar11;
		UnityEngine_Vector3_array *pUVar12;
		UnityEngine_Object_o *x;
		int iVar13;
		int iVar14;
		int iVar15;
		int iVar16;
		float fVar17;
		UnityEngine_Vector3_o item;
		float fStack_98;
		float fStack_94;

		this = func_0x02615454(SunsetCourt_GunFx_<>c__DisplayClass14_0_TypeInfo,method);
		System_Object.ctor(this);
		if (this != null) {
			*(int *)&this[1].klass = variant;
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			iVar13 = -variant;
			if (-1 < variant) {
				iVar13 = variant;
			}
			if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pSVar5 = SunsetCourt_GunFx_TypeInfo;
			lVar11 = *(long *)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets[2].offset;
			if (lVar11 != 0) {
				iVar14 = *(int *)(lVar11 + 0x18);
				iVar15 = 0;
				if (iVar14 != 0) {
					iVar15 = iVar13 / iVar14;
				}
				uVar1 = iVar13 - iVar15 * iVar14;
				*(uint *)&this[1].klass = uVar1;
				lVar11 = *(long *)&pSVar5.interfaceOffsets[2].offset;
				if (lVar11 != 0) {
					if (*(uint *)(lVar11 + 0x18) <= uVar1) {
		LAB_02aa1690:
						ThrowIndexOutOfRangeException();
					}
					x = *(UnityEngine_Object_o **)(lVar11 + (long)(int)uVar1 * 8 + 0x20);
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar6 = UnityEngine_Object.op_Inequality(x,null);
					pSVar4 = System_Collections_Generic_List<Vector3>_TypeInfo;
					if (bVar6) {
						lVar11 = *(long *)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets[2].offset;
						if (lVar11 != 0) {
							if (*(uint *)&this[1].klass < *(uint *)(lVar11 + 0x18)) {
								return *(UnityEngine_Texture2D_o **) (lVar11 + (long)(int)*(uint *)&this[1].klass * 8 + 0x20);
							}
							goto LAB_02aa1690;
						}
					}
					else {
						*(int *)((long)&this[1].klass + 4) = *(int *)&this[1].klass * 0x11 + 0xb;
						pSVar7 = func_0x02615454(pSVar4);
						System_Collections_Generic_List<Vector3>.ctor(pSVar7, Method_System_Collections_Generic_List<Vector3>__ctor__);
						this[1].monitor = pSVar7;
						func_0x02614f88(&this[1].monitor,pSVar7);
						iVar13 = 0x777ec18d;
						iVar14 = 0x4fa9d65e;
						iVar15 = 0x27d4eb2f;
						iVar16 = 9;
						do {
							pSVar7 = this[1].monitor;
							iVar3 = *(int *)((long)&this[1].klass + 4) * 0x7fffffff;
							uVar1 = (iVar15 + iVar3 ^ (uint)(iVar15 + iVar3) >> 0xd) * 0x4bf19f61;
							fVar17 = ((float)(uVar1 & 0xffffff ^ uVar1 >> 0x10) / 16777216.0) * 3.1415927;
							func_0x05c33a10(fVar17 + fVar17,&fStack_94,&fStack_98);
							pMVar10 = Method_System_Collections_Generic_List<Vector3>_Add__;
							if (pSVar7 == null) goto LAB_02aa168c;
							pUVar12 = pSVar7._items;
							pSVar7._version = pSVar7._version + 1;
							if (pUVar12 == null) goto LAB_02aa168c;
							uVar1 = (iVar14 + iVar3 ^ (uint)(iVar14 + iVar3) >> 0xd) * 0x4bf19f61;
							uVar2 = (iVar13 + iVar3 ^ (uint)(iVar13 + iVar3) >> 0xd) * 0x4bf19f61;
							fVar17 = ((float)(uVar1 & 0xffffff ^ uVar1 >> 0x10) / 16777216.0) * 0.62 + 0.28;
							uVar1 = pSVar7._size;
							item.x = fStack_98 * fVar17 * 0.5 + 0.5;
							fVar17 = fStack_94 * fVar17 * 0.5 + 0.5;
							item.z = ((float)(uVar2 & 0xffffff ^ uVar2 >> 0x10) / 16777216.0) * 0.03 + 0.012;
							if (uVar1 < (uint)pUVar12.Length) {
								pSVar7._size = uVar1 + 1;
								if ((uint)pUVar12.Length <= uVar1) goto LAB_02aa1690;
								pUVar12[(int)uVar1].x = item.x;
								pUVar12[(int)uVar1].y = fVar17;
								pUVar12[(int)uVar1].z = item.z;
							}
							else {
								item.y = fVar17;
								System_Collections_Generic_List<Vector3>.AddWithResize(pSVar7,item,*(MethodInfo_35C4B08 **)(*(long *)(pMVar10 + 0x38) + 0x58));
							}
							iVar16 = iVar16 + -1;
							iVar13 = iVar13 + 0x165667b1;
							iVar14 = iVar14 + 0x165667b1;
							iVar15 = iVar15 + 0x165667b1;
						} while (iVar16 != 0);
						uVar1 = *(uint *)&this[1].klass;
						lVar11 = *(long *)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets[2].offset;
						__this_00 =  func_0x02615454(System_Func<float,_float,_Color>_TypeInfo);
						pMVar10 = 0x0;
						System_Func<float,_float,_Color>.ctor(__this_00,this, (longlong)Method_SunsetCourt_GunFx_<>c__DisplayClass14_0_<Stain>b__0__, 0x0);
						pUVar8 = SunsetCourt_GunFx.Tex(0x40,0x40,__this_00,pMVar10);
						if (lVar11 != 0) {
							if (uVar1 < *(uint *)(lVar11 + 0x18)) {
								puVar9 = (undefined8 *)(lVar11 + (long)(int)uVar1 * 8 + 0x20);
								*puVar9 = pUVar8;
								func_0x02614f88(puVar9,pUVar8);
								return pUVar8;
							}
							goto LAB_02aa1690;
						}
					}
				}
			}
		}
		LAB_02aa168c:
		ThrowNullReferenceException();
	}

	public static Texture2D get_Wound()
	{
		SunsetCourt_GunFx_c *pSVar1;
		SunsetCourt_GunFx___c_c *pSVar2;
		bool bVar3;
		MethodInfo *in_x3;
		Il2CppClass *pIVar4;
		System_Func_float__float__Color__o *this;

		if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar4 = SunsetCourt_GunFx_TypeInfo.interfaceOffsets[1].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(pIVar4,null);
		if (bVar3) {
			pIVar4 = SunsetCourt_GunFx_TypeInfo.interfaceOffsets[1].interfaceType;
		}
		else {
			if (*(int *)&SunsetCourt_GunFx_<>c_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			this = *(System_Func_float__float__Color__o **) &SunsetCourt_GunFx_<>c_TypeInfo.interfaceOffsets[1].offset;
			if (this == null) {
				pIVar4 = SunsetCourt_GunFx_<>c_TypeInfo.interfaceOffsets.interfaceType;
				this =  func_0x02615454(System_Func<float,_float,_Color>_TypeInfo);
				in_x3 = 0x0;
				System_Func<float,_float,_Color>.ctor(this,pIVar4, (longlong)Method_SunsetCourt_GunFx_<>c_<get_Wound>b__16_0__, 0x0);
				pSVar2 = SunsetCourt_GunFx_<>c_TypeInfo;
				*(System_Func_float__float__Color__o **) &SunsetCourt_GunFx_<>c_TypeInfo.interfaceOffsets[1].offset = this;
				func_0x02614f88(&pSVar2.interfaceOffsets[1].offset,this);
			}
			pIVar4 = SunsetCourt_GunFx.Tex(0x80,0x80,this,in_x3);
			pSVar1 = SunsetCourt_GunFx_TypeInfo;
			SunsetCourt_GunFx_TypeInfo.interfaceOffsets[1].interfaceType = pIVar4;
			func_0x02614f88(pSVar1.interfaceOffsets + 1,pIVar4);
		}
		return pIVar4;
	}

	public static Texture2D get_Cavity()
	{
		SunsetCourt_GunFx_c *pSVar1;
		SunsetCourt_GunFx___c_c *pSVar2;
		bool bVar3;
		MethodInfo *in_x3;
		Il2CppClass *pIVar4;
		Il2CppClass *object;

		if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar4 = SunsetCourt_GunFx_TypeInfo.interfaceOffsets[2].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(pIVar4,null);
		if (bVar3) {
			pIVar4 = SunsetCourt_GunFx_TypeInfo.interfaceOffsets[2].interfaceType;
		}
		else {
			if (*(int *)&SunsetCourt_GunFx_<>c_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pIVar4 = SunsetCourt_GunFx_<>c_TypeInfo.interfaceOffsets[2].interfaceType;
			if (pIVar4 == null) {
				object = SunsetCourt_GunFx_<>c_TypeInfo.interfaceOffsets.interfaceType;
				pIVar4 = func_0x02615454(System_Func<float,_float,_Color>_TypeInfo);
				in_x3 = 0x0;
				System_Func<float,_float,_Color>.ctor(pIVar4,object, (longlong)Method_SunsetCourt_GunFx_<>c_<get_Cavity>b__18_0__, 0x0);
				pSVar2 = SunsetCourt_GunFx_<>c_TypeInfo;
				SunsetCourt_GunFx_<>c_TypeInfo.interfaceOffsets[2].interfaceType = pIVar4;
				func_0x02614f88(pSVar2.interfaceOffsets + 2,pIVar4);
			}
			pIVar4 =  SunsetCourt_GunFx.Tex(0x20,0x20,pIVar4,in_x3);
			pSVar1 = SunsetCourt_GunFx_TypeInfo;
			SunsetCourt_GunFx_TypeInfo.interfaceOffsets[2].interfaceType = pIVar4;
			func_0x02614f88(pSVar1.interfaceOffsets + 2,pIVar4);
		}
		return pIVar4;
	}

	public static Texture2D get_Streak()
	{
		SunsetCourt_GunFx_c *pSVar1;
		SunsetCourt_GunFx___c_c *pSVar2;
		bool bVar3;
		MethodInfo *in_x3;
		UnityEngine_Object_o *x;
		UnityEngine_Texture2D_o *pUVar4;
		System_Func_float__float__Color__o *this;
		Il2CppClass *object;

		if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		x = *(UnityEngine_Object_o **)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets[1].offset;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar3) {
			pUVar4 = *(UnityEngine_Texture2D_o **)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets[1].offset;
		}
		else {
			if (*(int *)&SunsetCourt_GunFx_<>c_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			this = *(System_Func_float__float__Color__o **) &SunsetCourt_GunFx_<>c_TypeInfo.interfaceOffsets[2].offset;
			if (this == null) {
				object = SunsetCourt_GunFx_<>c_TypeInfo.interfaceOffsets.interfaceType;
				this =  func_0x02615454(System_Func<float,_float,_Color>_TypeInfo);
				in_x3 = 0x0;
				System_Func<float,_float,_Color>.ctor(this,object, (longlong)Method_SunsetCourt_GunFx_<>c_<get_Streak>b__20_0__, 0x0);
				pSVar2 = SunsetCourt_GunFx_<>c_TypeInfo;
				*(System_Func_float__float__Color__o **) &SunsetCourt_GunFx_<>c_TypeInfo.interfaceOffsets[2].offset = this;
				func_0x02614f88(&pSVar2.interfaceOffsets[2].offset,this);
			}
			pUVar4 = SunsetCourt_GunFx.Tex(0x20,0x80,this,in_x3);
			pSVar1 = SunsetCourt_GunFx_TypeInfo;
			*(UnityEngine_Texture2D_o **)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets[1].offset = pUVar4;
			func_0x02614f88(&pSVar1.interfaceOffsets[1].offset,pUVar4);
		}
		return pUVar4;
	}

	public static Material Mat(Texture tex, bool additive = False, bool doubleSided = True, int queue = 3000)
	{
		SunsetCourt_GunFx_c *pSVar1;
		bool bVar2;
		UnityEngine_Material_o *this;
		Il2CppClass *pIVar3;
		float value;
		float value_00;
		UnityEngine_Color_o value_01;

		if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar3 = SunsetCourt_GunFx_TypeInfo.interfaceOffsets[3].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(pIVar3,null);
		if (bVar2) {
			pIVar3 = UnityEngine_Shader.Find("Universal Render Pipeline/Particles/Unlit");
			pSVar1 = SunsetCourt_GunFx_TypeInfo;
			SunsetCourt_GunFx_TypeInfo.interfaceOffsets[3].interfaceType = pIVar3;
			func_0x02614f88(pSVar1.interfaceOffsets + 3,pIVar3);
		}
		pIVar3 = SunsetCourt_GunFx_TypeInfo.interfaceOffsets[3].interfaceType;
		this = func_0x02615454(UnityEngine_Material_TypeInfo);
		UnityEngine_Material.ctor(this,pIVar3);
		UnityEngine_Object.set_name(this,"GunFx");
		UnityEngine_Material.SetTexture(this,"_BaseMap",tex);
		value_00 = 1.0;
		value_01.b = 1.0;
		value_01.a = 1.0;
		value_01.r = 1.0;
		value_01.g = 1.0;
		UnityEngine_Material.SetColor(this,"_BaseColor",value_01);
		UnityEngine_Material.SetFloat(this,"_Surface",1.0);
		value = 2.0;
		if (!additive) {
			value = 0.0;
			value_00 = 10.0;
		}
		UnityEngine_Material.SetFloat(this,"_Blend",value);
		UnityEngine_Material.SetFloat(this,"_SrcBlend",5.0);
		UnityEngine_Material.SetFloat(this,"_DstBlend",value_00);
		UnityEngine_Material.SetFloat(this,"_ZWrite",0.0);
		if (doubleSided) {
			UnityEngine_Material.SetFloat(this,"_Cull",0.0);
		}
		UnityEngine_Material.EnableKeyword(this,"_SURFACE_TYPE_TRANSPARENT");
		UnityEngine_Material.set_renderQueue(this,queue);
		return this;
	}

	public static Material Wet(Color c, float smooth)
	{
		bool bVar1;
		UnityEngine_Shader_o *shader;
		UnityEngine_Material_o *this;

		shader = UnityEngine_Shader.Find("Universal Render Pipeline/Lit");
		if ((shader == null) && (shader = UnityEngine_Shader.Find("Universal Render Pipeline/Simple Lit"), shader == null)) {
			shader = UnityEngine_Shader.Find("Universal Render Pipeline/Particles/Unlit");
		}
		this = func_0x02615454(UnityEngine_Material_TypeInfo);
		UnityEngine_Material.ctor(this,shader);
		if (this != null) {
			UnityEngine_Object.set_name(this,"GunWet");
			UnityEngine_Material.SetColor(this,"_BaseColor",c);
			UnityEngine_Material.set_color(this,c);
			bVar1 = UnityEngine_Material.HasProperty(this,"_Smoothness");
			if (bVar1) {
				UnityEngine_Material.SetFloat(this,"_Smoothness",smooth);
			}
			bVar1 = UnityEngine_Material.HasProperty(this,"_Metallic");
			if (bVar1) {
				UnityEngine_Material.SetFloat(this,"_Metallic",0.0);
			}
			bVar1 = UnityEngine_Material.HasProperty(this,"_Cull");
			if (bVar1) {
				UnityEngine_Material.SetFloat(this,"_Cull",0.0);
			}
			return this;
		}
		ThrowNullReferenceException();
	}

	private static AudioClip Clip(string name, float[] d)
	{
		UnityEngine_AudioClip_o *this;

		if ((d != null) && (this = UnityEngine_AudioClip.Create(name,(int)d.Length,1,0xac44,false), this != null)) {
			UnityEngine_AudioClip.SetData(this,d,0);
			return this;
		}
		ThrowNullReferenceException();
	}

	private static void Normalise(float[] d, float peak, float drive)
	{
		MethodInfo *extraout_x1;
		ulong uVar1;
		uint uVar2;
		ulong uVar3;
		float *pfVar4;
		ulong uVar5;
		float fVar6;
		double dVar7;
		double dVar8;

		if (drive <= 0.0) {
			if (d == null) goto LAB_02aa7050;
		}
		else {
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088(System_Math_TypeInfo,method);
			}
			dVar7 = (double)FUN_05c33b00((double)drive);
			if (d == null) {
		LAB_02aa7050:
				ThrowNullReferenceException();
			}
			if (0 < (int)d.Length) {
				uVar5 = 0;
				uVar1 = d.Length & 0xffffffff;
				do {
					if (uVar1 <= uVar5) goto LAB_02aa704c;
					dVar8 = (double)FUN_05c33b00((double)(d[uVar5] * drive));
					uVar2 = (uint)d.Length;
					uVar1 = (ulong)uVar2;
					d[uVar5] = (1.0 / (float)dVar7) * (float)dVar8;
					uVar5 = uVar5 + 1;
				} while ((long)uVar5 < (long)(int)uVar2);
			}
		}
		uVar2 = (uint)d.Length;
		uVar5 = d.Length & 0xffffffff;
		if ((int)uVar2 < 1) {
			fVar6 = 1e-06;
		}
		else {
			uVar3 = (ulong)(uVar2 & ((int)uVar2 >> 0x1f ^ 0xffffffffU));
			fVar6 = 1e-06;
			pfVar4 = d.m_Items;
			uVar1 = uVar5;
			do {
				if (uVar1 == 0) goto LAB_02aa704c;
				uVar3 = uVar3 - 1;
				uVar1 = uVar1 - 1;
				if (fVar6 <= ABS(*pfVar4)) {
					fVar6 = ABS(*pfVar4);
				}
				pfVar4 = pfVar4 + 1;
			} while (uVar3 != 0);
		}
		if (0 < (int)uVar2) {
			uVar1 = 0;
			do {
				if (uVar5 <= uVar1) {
		LAB_02aa704c:
					ThrowIndexOutOfRangeException();
				}
				uVar2 = (uint)d.Length;
				uVar5 = (ulong)uVar2;
				d[uVar1] = (peak / fVar6) * d[uVar1];
				uVar1 = uVar1 + 1;
			} while ((long)uVar1 < (long)(int)uVar2);
		}
		return;
	}

	private static AudioClip MakePop(int seed)
	{
		ulong uVar1;
		double dVar2;
		System_Random_o *this;
		System_Single_array *d;
		System_String_o *pSVar3;
		UnityEngine_AudioClip_o *pUVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *pMVar5;
		int iVar6;
		long lVar7;
		long lVar8;
		ulong uVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		int iStack_34;

		iStack_34 = seed;
		this = func_0x02615454(System_Random_TypeInfo,method);
		System_Random.ctor(this,seed);
		d = func_0x02614ff8(float___TypeInfo,0x25e6);
		if (this != null) {
			fVar21 = 0.0;
			fVar19 = 0.0;
			fVar20 = 0.0;
			uVar9 = 0;
			while( true ) {
				fVar18 = (float)(int)uVar9 / 44100.0;
				dVar2 = (double)(*(code *)(this.klass.vtable)._7_Next.method) (this,(this.klass.vtable)._8_NextDouble.methodPtr);
				fVar10 = (float)func_0x05c33a20(fVar18 / -0.0025);
				fVar11 = (float)func_0x05c33a30(fVar18 * 11938.053);
				fVar12 = (float)func_0x05c33a20(fVar18 / -0.006);
				fVar13 = (float)func_0x05c33a20(fVar18 / -0.018);
				fVar20 = fVar20 + (((float)(seed % 3) * 0.06 + 0.94) * (fVar13 * 330.0 + 170.0) * 6.2831855) / 44100.0;
				fVar14 = (float)func_0x05c33a30(fVar20);
				fVar15 = (float)func_0x05c33a20(fVar18 / -0.038);
				fVar17 = fVar18 / 0.0015;
				fVar13 = 0.0;
				if ((0.0 <= fVar17) && (fVar13 = fVar17, 1.0 < fVar17)) {
					fVar13 = 1.0;
				}
				fVar16 = (float)func_0x05c33a20(fVar18 / -0.05);
				fVar18 = fVar18 / 0.006;
				fVar17 = 0.0;
				if ((0.0 <= fVar18) && (fVar17 = fVar18, 1.0 < fVar18)) {
					fVar17 = 1.0;
				}
				if (d == null) break;
				if ((uint)d.Length <= uVar9) goto LAB_02aa7488;
				uVar1 = uVar9 + 1;
				fVar18 = (float)(dVar2 + dVar2 + -1.0);
				fVar21 = fVar21 + (fVar18 - fVar21) * 0.45;
				fVar19 = fVar19 + (fVar18 - fVar19) * 0.16;
				d[uVar9] = fVar11 * fVar12 * 0.35 + fVar10 * (fVar18 - fVar21) * 0.8 + fVar15 * fVar14 * fVar13 * 1.2 + fVar16 * fVar19 * fVar17 * 1.5;
				uVar9 = uVar1;
				if (uVar1 == 0x25e6) {
					lVar7 = 0;
					lVar8 = 0x25ed;
					while (lVar8 - 8U < (ulong)(uint)d.Length) {
						iVar6 = (int)lVar7;
						lVar7 = lVar7 + 1;
						d[lVar8 + -8] = ((float)iVar6 / 128.0) * d[lVar8 + -8];
						lVar8 = lVar8 + -1;
						if (lVar7 == 0x80) {
							pMVar5 = extraout_x1_00;
							if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
								pMVar5 = extraout_x1_01;
							}
							SunsetCourt_GunFx.Normalise(d,0.85,1.1,pMVar5);
							pSVar3 = System_Int32.ToString((int)&iStack_34);
							pMVar5 = 0x0;
							pSVar3 = System_String.Concat("blaster_pop",pSVar3);
							pUVar4 = SunsetCourt_GunFx.Clip(pSVar3,d,pMVar5);
							return pUVar4;
						}
					}
		LAB_02aa7488:
					ThrowIndexOutOfRangeException();
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static AudioClip Pop(int i)
	{
		int iVar1;
		uint uVar2;
		SunsetCourt_GunFx_c *pSVar3;
		bool bVar4;
		undefined8 uVar5;
		UnityEngine_AudioClip_o *pUVar6;
		undefined8 *puVar7;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		long lVar8;
		UnityEngine_Object_o *x;
		long lVar9;

		if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_GunFx_TypeInfo,method);
			method = extraout_x1_00;
		}
		if (*(long *)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets[3].offset == 0) {
			uVar5 = func_0x02614ff8(UnityEngine_AudioClip___TypeInfo,3);
			pSVar3 = SunsetCourt_GunFx_TypeInfo;
			*(undefined8 *)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets[3].offset = uVar5;
			func_0x02614f88(&pSVar3.interfaceOffsets[3].offset,uVar5);
			method = extraout_x1_01;
		}
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088(System_Math_TypeInfo,method);
		}
		iVar1 = -i;
		if (-1 < i) {
			iVar1 = i;
		}
		lVar8 = *(long *)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets[3].offset;
		if (lVar8 == 0) goto LAB_02aa764c;
		uVar2 = iVar1 % 3;
		if (uVar2 < *(uint *)(lVar8 + 0x18)) {
			lVar9 = (long)(int)uVar2;
			x = *(UnityEngine_Object_o **)(lVar8 + lVar9 * 8 + 0x20);
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar4 = UnityEngine_Object.op_Inequality(x,null);
			lVar8 = *(long *)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets[3].offset;
			if (bVar4) {
				if (lVar8 == 0) {
		LAB_02aa764c:
					ThrowNullReferenceException();
				}
				if (uVar2 < *(uint *)(lVar8 + 0x18)) {
					return *(UnityEngine_AudioClip_o **)(lVar8 + lVar9 * 8 + 0x20);
				}
			}
			else {
				pUVar6 = SunsetCourt_GunFx.MakePop(uVar2 + 0x65,method_00);
				if (lVar8 == 0) goto LAB_02aa764c;
				if (uVar2 < *(uint *)(lVar8 + 0x18)) {
					puVar7 = (undefined8 *)(lVar8 + lVar9 * 8 + 0x20);
					*puVar7 = pUVar6;
					func_0x02614f88(puVar7,pUVar6);
					return pUVar6;
				}
			}
		}
		ThrowIndexOutOfRangeException();
	}

	public static AudioClip get_Whoosh()
	{
		SunsetCourt_GunFx_c *pSVar1;
		bool bVar2;
		UnityEngine_Object_o *x;
		UnityEngine_AudioClip_o *pUVar3;

		if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		x = *(UnityEngine_Object_o **)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets[5].offset;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar2) {
			pUVar3 = *(UnityEngine_AudioClip_o **)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets[5].offset;
		}
		else {
			pUVar3 = SunsetCourt_GunFx.MakeWhoosh((ulong)bVar2);
			pSVar1 = SunsetCourt_GunFx_TypeInfo;
			*(UnityEngine_AudioClip_o **)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets[5].offset = pUVar3;
			func_0x02614f88(&pSVar1.interfaceOffsets[5].offset,pUVar3);
		}
		return pUVar3;
	}

	private static AudioClip MakeWhoosh()
	{
		ulong uVar1;
		UnityEngine_AudioClip_o *this;
		System_Random_o *__this_00;
		System_Single_array *d;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		int iVar2;
		long lVar3;
		long lVar4;
		ulong uVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		double dVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;

		__this_00 = func_0x02615454(System_Random_TypeInfo);
		System_Random.ctor(__this_00,0x15);
		d = func_0x02614ff8(float___TypeInfo,0x926d);
		if (__this_00 != null) {
			fVar13 = 0.0;
			fVar14 = 0.0;
			fVar15 = 0.0;
			uVar5 = 0;
			while( true ) {
				fVar16 = (float)(int)uVar5 / 44100.0;
				dVar11 = (double)(*(code *)(__this_00.klass.vtable)._7_Next.method) (__this_00,(__this_00.klass.vtable)._8_NextDouble.methodPtr);
				fVar6 = (float)func_0x05c33a20(fVar16 / -0.04);
				fVar15 = fVar15 + ((fVar6 * 190.0 + 75.0) * 6.2831855) / 44100.0;
				fVar7 = (float)func_0x05c33a30(fVar15);
				fVar8 = (float)func_0x05c33a20(fVar16 / -0.09);
				fVar12 = fVar16 / 0.003;
				fVar6 = 0.0;
				if ((0.0 <= fVar12) && (fVar6 = fVar12, 1.0 < fVar12)) {
					fVar6 = 1.0;
				}
				fVar9 = (float)func_0x05c33a20(fVar16 / -0.22);
				fVar10 = (float)func_0x05c33a20(fVar16 / -0.26);
				fVar16 = fVar16 / 0.035;
				fVar12 = 0.0;
				if ((0.0 <= fVar16) && (fVar12 = fVar16, 1.0 < fVar16)) {
					fVar12 = 1.0;
				}
				if (d == null) break;
				if ((uint)d.Length <= uVar5) goto LAB_02aa7a84;
				uVar1 = uVar5 + 1;
				fVar16 = (float)(dVar11 + dVar11 + -1.0);
				fVar13 = fVar13 + (fVar16 - fVar13) * (fVar9 * 0.22 + 0.05);
				fVar14 = fVar14 + (fVar16 - fVar14) * 0.02;
				d[uVar5] = fVar8 * fVar7 * fVar6 * 1.4 + fVar10 * (fVar13 - fVar14) * fVar12 * 1.8;
				uVar5 = uVar1;
				if (uVar1 == 0x926d) {
					lVar3 = 0;
					lVar4 = 0x9274;
					while (lVar4 - 8U < (ulong)(uint)d.Length) {
						iVar2 = (int)lVar3;
						lVar3 = lVar3 + 1;
						d[lVar4 + -8] = ((float)iVar2 / 512.0) * d[lVar4 + -8];
						lVar4 = lVar4 + -1;
						if (lVar3 == 0x200) {
							method_00 = extraout_x1;
							if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
								method_00 = extraout_x1_00;
							}
							SunsetCourt_GunFx.Normalise(d,0.9,1.2,method_00);
							if ((d != null) && (this = UnityEngine_AudioClip.Create("blaster_whoosh",(int)d.Length,1,0xac44,false), this != null)) {
								UnityEngine_AudioClip.SetData(this,d,0);
								return this;
							}
							ThrowNullReferenceException();
						}
					}
		LAB_02aa7a84:
					ThrowIndexOutOfRangeException();
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static AudioClip get_Tok()
	{
		SunsetCourt_GunFx_c *pSVar1;
		bool bVar2;
		UnityEngine_Object_o *x;
		UnityEngine_AudioClip_o *pUVar3;

		if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		x = *(UnityEngine_Object_o **)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets[4].offset;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar2) {
			pUVar3 = *(UnityEngine_AudioClip_o **)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets[4].offset;
		}
		else {
			pUVar3 = SunsetCourt_GunFx.MakeTok((ulong)bVar2);
			pSVar1 = SunsetCourt_GunFx_TypeInfo;
			*(UnityEngine_AudioClip_o **)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets[4].offset = pUVar3;
			func_0x02614f88(&pSVar1.interfaceOffsets[4].offset,pUVar3);
		}
		return pUVar3;
	}

	private static AudioClip MakeTok()
	{
		ulong uVar1;
		UnityEngine_AudioClip_o *this;
		System_Random_o *__this_00;
		System_Single_array *d;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		ulong uVar2;
		float fVar3;
		float fVar4;
		double dVar5;
		float fVar6;
		float fVar7;

		__this_00 = func_0x02615454(System_Random_TypeInfo);
		System_Random.ctor(__this_00,9);
		d = func_0x02614ff8(float___TypeInfo,0xf81);
		if (__this_00 != null) {
			fVar6 = 0.0;
			uVar2 = 0;
			while( true ) {
				dVar5 = (double)(*(code *)(__this_00.klass.vtable)._7_Next.method) (__this_00,(__this_00.klass.vtable)._8_NextDouble.methodPtr);
				if (d == null) break;
				fVar7 = (float)(int)uVar2 / 44100.0;
				fVar6 = fVar6 + ((float)(dVar5 + dVar5 + -1.0) - fVar6) * 0.2;
				fVar3 = (float)func_0x05c33a30(fVar7 * 3895.575);
				fVar4 = (float)func_0x05c33a20(fVar7 / -0.014);
				fVar7 = (float)func_0x05c33a20(fVar7 / -0.006);
				uVar1 = uVar2 + 1;
				d[uVar2] = fVar3 * fVar4 + fVar7 * fVar6 * 1.4;
				uVar2 = uVar1;
				if (uVar1 == 0xf81) {
					method_00 = extraout_x1;
					if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
						method_00 = extraout_x1_00;
					}
					SunsetCourt_GunFx.Normalise(d,0.6,0.0,method_00);
					if ((d != null) && (this = UnityEngine_AudioClip.Create("blaster_tok",(int)d.Length,1,0xac44,false), this != null)) {
						UnityEngine_AudioClip.SetData(this,d,0);
						return this;
					}
					ThrowNullReferenceException();
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static AudioClip get_Boop()
	{
		SunsetCourt_GunFx_c *pSVar1;
		bool bVar2;
		Il2CppClass *pIVar3;

		if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar3 = SunsetCourt_GunFx_TypeInfo.interfaceOffsets[5].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pIVar3,null);
		if (bVar2) {
			pIVar3 = SunsetCourt_GunFx_TypeInfo.interfaceOffsets[5].interfaceType;
		}
		else {
			pIVar3 = SunsetCourt_GunFx.MakeBoop((ulong)bVar2);
			pSVar1 = SunsetCourt_GunFx_TypeInfo;
			SunsetCourt_GunFx_TypeInfo.interfaceOffsets[5].interfaceType = pIVar3;
			func_0x02614f88(pSVar1.interfaceOffsets + 5,pIVar3);
		}
		return pIVar3;
	}

	private static AudioClip MakeBoop()
	{
		ulong uVar1;
		UnityEngine_AudioClip_o *this;
		System_Single_array *d;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		int iVar2;
		long lVar3;
		long lVar4;
		ulong uVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;

		d = func_0x02614ff8(float___TypeInfo,0x1d49);
		fVar10 = 0.0;
		uVar5 = 0;
		do {
			fVar11 = (float)(int)uVar5 / 44100.0;
			fVar9 = fVar11 / 0.11;
			fVar6 = 0.0;
			if ((0.0 <= fVar9) && (fVar6 = fVar9, 1.0 < fVar9)) {
				fVar6 = 1.0;
			}
			fVar6 = (float)func_0x05c33a30(fVar6 * 3.1415927 * 0.5);
			fVar10 = fVar10 + ((fVar6 * 240.0 + 290.0) * 6.2831855) / 44100.0;
			fVar9 = (float)func_0x05c33a30(fVar10);
			fVar7 = (float)func_0x05c33a30(fVar10 + fVar10);
			fVar8 = (float)func_0x05c33a20(fVar11 / -0.05);
			fVar11 = fVar11 / 0.004;
			fVar6 = 0.0;
			if ((0.0 <= fVar11) && (fVar6 = fVar11, 1.0 < fVar11)) {
				fVar6 = 1.0;
			}
			if ((uint)d.Length <= uVar5) goto LAB_02aa8048;
			uVar1 = uVar5 + 1;
			d[uVar5] = fVar8 * (fVar9 + fVar7 * 0.22) * fVar6;
			uVar5 = uVar1;
		} while (uVar1 != 0x1d49);
		lVar3 = 0;
		lVar4 = 0x1d50;
		while (lVar4 - 8U < (ulong)(uint)d.Length) {
			iVar2 = (int)lVar3;
			lVar3 = lVar3 + 1;
			d[lVar4 + -8] = ((float)iVar2 / 128.0) * d[lVar4 + -8];
			lVar4 = lVar4 + -1;
			if (lVar3 == 0x80) {
				method_00 = extraout_x1;
				if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
					method_00 = extraout_x1_00;
				}
				SunsetCourt_GunFx.Normalise(d,0.75,0.0,method_00);
				if ((d != null) && (this = UnityEngine_AudioClip.Create("blaster_boop",(int)d.Length,1,0xac44,false), this != null)) {
					UnityEngine_AudioClip.SetData(this,d,0);
					return this;
				}
				ThrowNullReferenceException();
			}
		}
		LAB_02aa8048:
		ThrowIndexOutOfRangeException();
	}

	public static AudioClip get_Click()
	{
		SunsetCourt_GunFx_c *pSVar1;
		bool bVar2;
		Il2CppClass *pIVar3;

		if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar3 = SunsetCourt_GunFx_TypeInfo.interfaceOffsets[4].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pIVar3,null);
		if (bVar2) {
			pIVar3 = SunsetCourt_GunFx_TypeInfo.interfaceOffsets[4].interfaceType;
		}
		else {
			pIVar3 = SunsetCourt_GunFx.MakeClick((ulong)bVar2);
			pSVar1 = SunsetCourt_GunFx_TypeInfo;
			SunsetCourt_GunFx_TypeInfo.interfaceOffsets[4].interfaceType = pIVar3;
			func_0x02614f88(pSVar1.interfaceOffsets + 4,pIVar3);
		}
		return pIVar3;
	}

	private static AudioClip MakeClick()
	{
		ulong uVar1;
		UnityEngine_AudioClip_o *this;
		System_Random_o *__this_00;
		System_Single_array *d;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		ulong uVar2;
		float fVar3;
		float fVar4;
		double dVar5;
		float fVar6;
		float fVar7;
		float fVar8;

		__this_00 = func_0x02615454(System_Random_TypeInfo);
		System_Random.ctor(__this_00,0xd);
		d = func_0x02614ff8(float___TypeInfo,0xc0f);
		if (__this_00 != null) {
			fVar8 = 0.0;
			uVar2 = 0;
			while( true ) {
				dVar5 = (double)(*(code *)(__this_00.klass.vtable)._7_Next.method) (__this_00,(__this_00.klass.vtable)._8_NextDouble.methodPtr);
				if (d == null) break;
				fVar7 = (float)(int)uVar2 / 44100.0;
				fVar6 = (float)(dVar5 + dVar5 + -1.0);
				fVar8 = fVar8 + (fVar6 - fVar8) * 0.4;
				fVar3 = (float)func_0x05c33a20(fVar7 / -0.004);
				fVar4 = (float)func_0x05c33a30(fVar7 * 15079.6455);
				fVar7 = (float)func_0x05c33a20(fVar7 / -0.012);
				uVar1 = uVar2 + 1;
				d[uVar2] = fVar4 * fVar7 * 0.4 + fVar3 * (fVar6 - fVar8) * 0.9;
				uVar2 = uVar1;
				if (uVar1 == 0xc0f) {
					method_00 = extraout_x1;
					if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
						method_00 = extraout_x1_00;
					}
					SunsetCourt_GunFx.Normalise(d,0.5,0.0,method_00);
					if ((d != null) && (this = UnityEngine_AudioClip.Create("gun_click",(int)d.Length,1,0xac44,false), this != null)) {
						UnityEngine_AudioClip.SetData(this,d,0);
						return this;
					}
					ThrowNullReferenceException();
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static Texture2D get_Flash()
	{
		SunsetCourt_GunFx_c *pSVar1;
		SunsetCourt_GunFx___c_c *pSVar2;
		bool bVar3;
		MethodInfo *in_x3;
		Il2CppClass *pIVar4;
		Il2CppClass *object;

		if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar4 = SunsetCourt_GunFx_TypeInfo.interfaceOffsets[6].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(pIVar4,null);
		if (bVar3) {
			pIVar4 = SunsetCourt_GunFx_TypeInfo.interfaceOffsets[6].interfaceType;
		}
		else {
			if (*(int *)&SunsetCourt_GunFx_<>c_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pIVar4 = SunsetCourt_GunFx_<>c_TypeInfo.interfaceOffsets[3].interfaceType;
			if (pIVar4 == null) {
				object = SunsetCourt_GunFx_<>c_TypeInfo.interfaceOffsets.interfaceType;
				pIVar4 = func_0x02615454(System_Func<float,_float,_Color>_TypeInfo);
				in_x3 = 0x0;
				System_Func<float,_float,_Color>.ctor(pIVar4,object, (longlong)Method_SunsetCourt_GunFx_<>c_<get_Flash>b__54_0__, 0x0);
				pSVar2 = SunsetCourt_GunFx_<>c_TypeInfo;
				SunsetCourt_GunFx_<>c_TypeInfo.interfaceOffsets[3].interfaceType = pIVar4;
				func_0x02614f88(pSVar2.interfaceOffsets + 3,pIVar4);
			}
			pIVar4 =  SunsetCourt_GunFx.Tex(0x80,0x80,pIVar4,in_x3);
			pSVar1 = SunsetCourt_GunFx_TypeInfo;
			SunsetCourt_GunFx_TypeInfo.interfaceOffsets[6].interfaceType = pIVar4;
			func_0x02614f88(pSVar1.interfaceOffsets + 6,pIVar4);
		}
		return pIVar4;
	}

	public static Texture2D get_Hole()
	{
		SunsetCourt_GunFx_c *pSVar1;
		SunsetCourt_GunFx___c_c *pSVar2;
		bool bVar3;
		MethodInfo *in_x3;
		UnityEngine_Object_o *x;
		UnityEngine_Texture2D_o *pUVar4;
		System_Func_float__float__Color__o *this;
		Il2CppClass *object;

		if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		x = *(UnityEngine_Object_o **)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets[6].offset;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar3) {
			pUVar4 = *(UnityEngine_Texture2D_o **)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets[6].offset;
		}
		else {
			if (*(int *)&SunsetCourt_GunFx_<>c_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			this = *(System_Func_float__float__Color__o **) &SunsetCourt_GunFx_<>c_TypeInfo.interfaceOffsets[3].offset;
			if (this == null) {
				object = SunsetCourt_GunFx_<>c_TypeInfo.interfaceOffsets.interfaceType;
				this =  func_0x02615454(System_Func<float,_float,_Color>_TypeInfo);
				in_x3 = 0x0;
				System_Func<float,_float,_Color>.ctor(this,object, (longlong)Method_SunsetCourt_GunFx_<>c_<get_Hole>b__56_0__, 0x0);
				pSVar2 = SunsetCourt_GunFx_<>c_TypeInfo;
				*(System_Func_float__float__Color__o **) &SunsetCourt_GunFx_<>c_TypeInfo.interfaceOffsets[3].offset = this;
				func_0x02614f88(&pSVar2.interfaceOffsets[3].offset,this);
			}
			pUVar4 = SunsetCourt_GunFx.Tex(0x40,0x40,this,in_x3);
			pSVar1 = SunsetCourt_GunFx_TypeInfo;
			*(UnityEngine_Texture2D_o **)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets[6].offset = pUVar4;
			func_0x02614f88(&pSVar1.interfaceOffsets[6].offset,pUVar4);
		}
		return pUVar4;
	}

	public static Texture2D get_Fire()
	{
		SunsetCourt_GunFx_c *pSVar1;
		SunsetCourt_GunFx___c_c *pSVar2;
		bool bVar3;
		MethodInfo *in_x3;
		Il2CppClass *pIVar4;
		Il2CppClass *object;

		if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar4 = SunsetCourt_GunFx_TypeInfo.interfaceOffsets[7].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(pIVar4,null);
		if (bVar3) {
			pIVar4 = SunsetCourt_GunFx_TypeInfo.interfaceOffsets[7].interfaceType;
		}
		else {
			if (*(int *)&SunsetCourt_GunFx_<>c_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pIVar4 = SunsetCourt_GunFx_<>c_TypeInfo.interfaceOffsets[4].interfaceType;
			if (pIVar4 == null) {
				object = SunsetCourt_GunFx_<>c_TypeInfo.interfaceOffsets.interfaceType;
				pIVar4 = func_0x02615454(System_Func<float,_float,_Color>_TypeInfo);
				in_x3 = 0x0;
				System_Func<float,_float,_Color>.ctor(pIVar4,object, (longlong)Method_SunsetCourt_GunFx_<>c_<get_Fire>b__58_0__, 0x0);
				pSVar2 = SunsetCourt_GunFx_<>c_TypeInfo;
				SunsetCourt_GunFx_<>c_TypeInfo.interfaceOffsets[4].interfaceType = pIVar4;
				func_0x02614f88(pSVar2.interfaceOffsets + 4,pIVar4);
			}
			pIVar4 =  SunsetCourt_GunFx.Tex(0x40,0x40,pIVar4,in_x3);
			pSVar1 = SunsetCourt_GunFx_TypeInfo;
			SunsetCourt_GunFx_TypeInfo.interfaceOffsets[7].interfaceType = pIVar4;
			func_0x02614f88(pSVar1.interfaceOffsets + 7,pIVar4);
		}
		return pIVar4;
	}

	public static Texture2D get_Smoke()
	{
		SunsetCourt_GunFx_c *pSVar1;
		SunsetCourt_GunFx___c_c *pSVar2;
		bool bVar3;
		MethodInfo *in_x3;
		UnityEngine_Object_o *x;
		UnityEngine_Texture2D_o *pUVar4;
		System_Func_float__float__Color__o *this;
		Il2CppClass *object;

		if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		x = *(UnityEngine_Object_o **)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets[7].offset;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar3) {
			pUVar4 = *(UnityEngine_Texture2D_o **)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets[7].offset;
		}
		else {
			if (*(int *)&SunsetCourt_GunFx_<>c_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			this = *(System_Func_float__float__Color__o **) &SunsetCourt_GunFx_<>c_TypeInfo.interfaceOffsets[4].offset;
			if (this == null) {
				object = SunsetCourt_GunFx_<>c_TypeInfo.interfaceOffsets.interfaceType;
				this =  func_0x02615454(System_Func<float,_float,_Color>_TypeInfo);
				in_x3 = 0x0;
				System_Func<float,_float,_Color>.ctor(this,object, (longlong)Method_SunsetCourt_GunFx_<>c_<get_Smoke>b__60_0__, 0x0);
				pSVar2 = SunsetCourt_GunFx_<>c_TypeInfo;
				*(System_Func_float__float__Color__o **) &SunsetCourt_GunFx_<>c_TypeInfo.interfaceOffsets[4].offset = this;
				func_0x02614f88(&pSVar2.interfaceOffsets[4].offset,this);
			}
			pUVar4 = SunsetCourt_GunFx.Tex(0x40,0x40,this,in_x3);
			pSVar1 = SunsetCourt_GunFx_TypeInfo;
			*(UnityEngine_Texture2D_o **)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets[7].offset = pUVar4;
			func_0x02614f88(&pSVar1.interfaceOffsets[7].offset,pUVar4);
		}
		return pUVar4;
	}

	public static Texture2D get_Spark()
	{
		SunsetCourt_GunFx_c *pSVar1;
		SunsetCourt_GunFx___c_c *pSVar2;
		bool bVar3;
		MethodInfo *in_x3;
		UnityEngine_Object_o *x;
		UnityEngine_Texture2D_o *pUVar4;
		Il2CppClass *this;
		Il2CppClass *object;

		if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		x = *(UnityEngine_Object_o **)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets[8].offset;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar3) {
			pUVar4 = *(UnityEngine_Texture2D_o **)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets[8].offset;
		}
		else {
			if (*(int *)&SunsetCourt_GunFx_<>c_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			this = SunsetCourt_GunFx_<>c_TypeInfo.interfaceOffsets[5].interfaceType;
			if (this == null) {
				object = SunsetCourt_GunFx_<>c_TypeInfo.interfaceOffsets.interfaceType;
				this = func_0x02615454(System_Func<float,_float,_Color>_TypeInfo);
				in_x3 = 0x0;
				System_Func<float,_float,_Color>.ctor(this,object, (longlong)Method_SunsetCourt_GunFx_<>c_<get_Spark>b__62_0__, 0x0);
				pSVar2 = SunsetCourt_GunFx_<>c_TypeInfo;
				SunsetCourt_GunFx_<>c_TypeInfo.interfaceOffsets[5].interfaceType = this;
				func_0x02614f88(pSVar2.interfaceOffsets + 5,this);
			}
			pUVar4 = SunsetCourt_GunFx.Tex(0x10,0x10,this,in_x3);
			pSVar1 = SunsetCourt_GunFx_TypeInfo;
			*(UnityEngine_Texture2D_o **)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets[8].offset = pUVar4;
			func_0x02614f88(&pSVar1.interfaceOffsets[8].offset,pUVar4);
		}
		return pUVar4;
	}

	public static Texture2D get_Scorch()
	{
		SunsetCourt_GunFx_c *pSVar1;
		SunsetCourt_GunFx___c_c *pSVar2;
		bool bVar3;
		MethodInfo *in_x3;
		Il2CppClass *pIVar4;
		System_Func_float__float__Color__o *this;

		if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar4 = SunsetCourt_GunFx_TypeInfo.interfaceOffsets[8].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(pIVar4,null);
		if (bVar3) {
			pIVar4 = SunsetCourt_GunFx_TypeInfo.interfaceOffsets[8].interfaceType;
		}
		else {
			if (*(int *)&SunsetCourt_GunFx_<>c_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			this = *(System_Func_float__float__Color__o **) &SunsetCourt_GunFx_<>c_TypeInfo.interfaceOffsets[5].offset;
			if (this == null) {
				pIVar4 = SunsetCourt_GunFx_<>c_TypeInfo.interfaceOffsets.interfaceType;
				this =  func_0x02615454(System_Func<float,_float,_Color>_TypeInfo);
				in_x3 = 0x0;
				System_Func<float,_float,_Color>.ctor(this,pIVar4, (longlong)Method_SunsetCourt_GunFx_<>c_<get_Scorch>b__64_0__, 0x0);
				pSVar2 = SunsetCourt_GunFx_<>c_TypeInfo;
				*(System_Func_float__float__Color__o **) &SunsetCourt_GunFx_<>c_TypeInfo.interfaceOffsets[5].offset = this;
				func_0x02614f88(&pSVar2.interfaceOffsets[5].offset,this);
			}
			pIVar4 = SunsetCourt_GunFx.Tex(0x80,0x80,this,in_x3);
			pSVar1 = SunsetCourt_GunFx_TypeInfo;
			SunsetCourt_GunFx_TypeInfo.interfaceOffsets[8].interfaceType = pIVar4;
			func_0x02614f88(pSVar1.interfaceOffsets + 8,pIVar4);
		}
		return pIVar4;
	}

	public static Texture2D get_Splat()
	{
		SunsetCourt_GunFx_c *pSVar1;
		SunsetCourt_GunFx___c_c *pSVar2;
		bool bVar3;
		MethodInfo *in_x3;
		Il2CppClass *pIVar4;
		Il2CppClass *object;

		if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar4 = SunsetCourt_GunFx_TypeInfo.interfaceOffsets[9].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Inequality(pIVar4,null);
		if (bVar3) {
			pIVar4 = SunsetCourt_GunFx_TypeInfo.interfaceOffsets[9].interfaceType;
		}
		else {
			if (*(int *)&SunsetCourt_GunFx_<>c_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pIVar4 = SunsetCourt_GunFx_<>c_TypeInfo.interfaceOffsets[6].interfaceType;
			if (pIVar4 == null) {
				object = SunsetCourt_GunFx_<>c_TypeInfo.interfaceOffsets.interfaceType;
				pIVar4 = func_0x02615454(System_Func<float,_float,_Color>_TypeInfo);
				in_x3 = 0x0;
				System_Func<float,_float,_Color>.ctor(pIVar4,object, (longlong)Method_SunsetCourt_GunFx_<>c_<get_Splat>b__66_0__, 0x0);
				pSVar2 = SunsetCourt_GunFx_<>c_TypeInfo;
				SunsetCourt_GunFx_<>c_TypeInfo.interfaceOffsets[6].interfaceType = pIVar4;
				func_0x02614f88(pSVar2.interfaceOffsets + 6,pIVar4);
			}
			pIVar4 =  SunsetCourt_GunFx.Tex(0x80,0x80,pIVar4,in_x3);
			pSVar1 = SunsetCourt_GunFx_TypeInfo;
			SunsetCourt_GunFx_TypeInfo.interfaceOffsets[9].interfaceType = pIVar4;
			func_0x02614f88(pSVar1.interfaceOffsets + 9,pIVar4);
		}
		return pIVar4;
	}

	public static Material get_Flesh()
	{
		SunsetCourt_GunFx_c *pSVar1;
		bool bVar2;
		UnityEngine_Object_o *x;
		UnityEngine_Material_o *pUVar3;
		UnityEngine_Color_o c;

		if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		x = *(UnityEngine_Object_o **)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets[9].offset;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar2) {
			pUVar3 = *(UnityEngine_Material_o **)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets[9].offset;
		}
		else {
			c.b = 0.03;
			c.a = 1.0;
			c.r = 0.32;
			c.g = 0.02;
			pUVar3 = SunsetCourt_GunFx.Wet(c,0.78,(ulong)bVar2);
			pSVar1 = SunsetCourt_GunFx_TypeInfo;
			*(UnityEngine_Material_o **)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets[9].offset = pUVar3;
			func_0x02614f88(&pSVar1.interfaceOffsets[9].offset,pUVar3);
		}
		return pUVar3;
	}

	public static Material get_Bone()
	{
		SunsetCourt_GunFx_c *pSVar1;
		bool bVar2;
		Il2CppClass *pIVar3;
		UnityEngine_Color_o c;

		if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar3 = SunsetCourt_GunFx_TypeInfo.interfaceOffsets[10].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pIVar3,null);
		if (bVar2) {
			pIVar3 = SunsetCourt_GunFx_TypeInfo.interfaceOffsets[10].interfaceType;
		}
		else {
			c.b = 0.6;
			c.a = 1.0;
			c.r = 0.78;
			c.g = 0.72;
			pIVar3 = SunsetCourt_GunFx.Wet(c,0.35,(ulong)bVar2);
			pSVar1 = SunsetCourt_GunFx_TypeInfo;
			SunsetCourt_GunFx_TypeInfo.interfaceOffsets[10].interfaceType = pIVar3;
			func_0x02614f88(pSVar1.interfaceOffsets + 10,pIVar3);
		}
		return pIVar3;
	}

	private static AudioClip MakeShot(int seed, bool rifle)
	{
		System_String_o **ppSVar1;
		double dVar2;
		Il2CppClass *pIVar3;
		System_Random_o *this;
		System_Array_o *__this_00;
		Il2CppObject *pIVar4;
		System_Single_array *d;
		long *plVar5;
		long *plVar6;
		System_String_o *pSVar7;
		UnityEngine_AudioClip_o *pUVar8;
		undefined8 uVar9;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar10;
		float fVar11;
		int iVar12;
		uint uVar13;
		ulong uVar14;
		long lVar15;
		System_String_o *str0;
		uint uVar16;
		ulong uVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar28;
		float fVar29;
		float fVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		int iStack_94;

		iStack_94 = seed;
		this = func_0x02615454(System_Random_TypeInfo);
		System_Random.ctor(this,seed);
		fVar28 = 74970.0;
		if (!rifle) {
			fVar28 = 66150.0;
		}
		uVar16 = (uint)fVar28;
		__this_00 = func_0x02614ff8(float_.TypeInfo,(ulong)uVar16);
		if ((int)uVar16 < 1) {
			if (__this_00 == null) goto LAB_02aa8f48;
		}
		else {
			fVar28 = 0.38;
			if (!rifle) {
				fVar28 = 0.3;
			}
			if (this == null) goto LAB_02aa8f48;
			fVar18 = -0.0045;
			if (!rifle) {
				fVar18 = -0.0034;
			}
			fVar25 = 1.4;
			if (!rifle) {
				fVar25 = 1.1;
			}
			fVar26 = 1.4;
			if (!rifle) {
				fVar26 = 1.15;
			}
			fVar11 = 40.0;
			fVar34 = 0.0;
			fVar33 = 0.0;
			fVar19 = 0.03;
			if (!rifle) {
				fVar19 = 0.022;
			}
			fVar29 = 0.0;
			fVar27 = 0.11;
			if (!rifle) {
				fVar27 = 0.085;
			}
			fVar31 = 0.0;
			uVar17 = 0;
			if (!rifle) {
				fVar11 = 48.0;
			}
			do {
				fVar30 = (float)(int)uVar17 / 44100.0;
				dVar2 = (double)(*(code *)(this.klass.vtable)._7_Next.method) (this,(this.klass.vtable)._8_NextDouble.methodPtr);
				fVar32 = -fVar30;
				fVar20 = (float)func_0x05c33a20(fVar30 / fVar18);
				fVar21 = (float)func_0x05c33a20(fVar32 / fVar19);
				fVar22 = (float)func_0x05c33a20(fVar30 / -0.035);
				fVar31 = fVar31 + ((fVar22 * 120.0 + fVar11) * 6.2831855) / 44100.0;
				fVar23 = (float)func_0x05c33a30(fVar31);
				fVar24 = (float)func_0x05c33a20(fVar32 / fVar27);
				fVar32 = (float)func_0x05c33a20(fVar32 / fVar28);
				fVar30 = fVar30 / 0.01;
				fVar22 = 0.0;
				if ((0.0 <= fVar30) && (fVar22 = fVar30, 1.0 < fVar30)) {
					fVar22 = 1.0;
				}
				if (__this_00 == null) goto LAB_02aa8f48;
				if (*(uint *)(__this_00 + 0x18) <= uVar17) goto LAB_02aa8f44;
				fVar30 = (float)(dVar2 + dVar2 + -1.0);
				fVar34 = fVar34 + (fVar30 - fVar34) * 0.32;
				fVar33 = fVar33 + (fVar30 - fVar33) * 0.1;
				fVar29 = fVar29 + (fVar30 - fVar29) * 0.035;
				*(float *)(__this_00 + uVar17 * 4 + 0x20) = fVar25 * fVar20 * (fVar30 - fVar34) + fVar33 * fVar21 * 2.4 + fVar26 * fVar24 * fVar23 + fVar32 * fVar29 * fVar22 * 1.3;
				uVar17 = uVar17 + 1;
			} while (uVar16 != uVar17);
		}
		pIVar4 = System_Array.Clone(__this_00);
		pIVar3 = float___TypeInfo;
		if (pIVar4 == null) {
			d = 0x0;
		}
		else {
			d = func_0x0261508c(pIVar4,float___TypeInfo);
			if (d == null) {
				FUN_026156ac(pIVar4,pIVar3);
			}
		}
		plVar5 = (long *)func_0x02614ff8(float___TypeInfo,7);
		if (plVar5 == (long *)0x0) {
		LAB_02aa8f4c:
			uVar9 = func_0x02615498(&UNK_0118a677 /* constant table: int[] {1634890337, 1699151993, 1751336308, 1718960751} */);
		}
		else {
			if (plVar5[3] * (ulong)*(uint *)(*plVar5 + 0xfc) < 0x1d) {
				func_0x05c33a00(plVar5 + 4,_DAT_06081f08);
				plVar6 = (long *)func_0x02614ff8(float___TypeInfo,7);
				if (plVar6 == (long *)0x0) goto LAB_02aa8f4c;
				if (plVar6[3] * (ulong)*(uint *)(*plVar6 + 0xfc) < 0x1d) {
					func_0x05c33a00(plVar6 + 4,_DAT_06081a98);
					if (0 < (int)plVar5[3]) {
						uVar17 = 0;
						uVar14 = plVar5[3] & 0xffffffff;
						do {
							if (uVar14 <= uVar17) goto LAB_02aa8f44;
							iVar12 = (int)(*(float *)((long)plVar5 + uVar17 * 4 + 0x20) * 44100.0);
							if (iVar12 < (int)uVar16) {
								fVar28 = 0.0;
								lVar15 = 0;
								do {
									uVar13 = (uint)lVar15;
									if (*(uint *)(__this_00 + 0x18) <= uVar13) goto LAB_02aa8f44;
									if (d == null) goto LAB_02aa8f48;
									if (((uint)d.Length <= iVar12 + uVar13) || (*(uint *)(plVar6 + 3) <= uVar17)) goto LAB_02aa8f44;
									fVar28 = fVar28 + (*(float *)(__this_00 + (long)(int)uVar13 * 4 + 0x20) - fVar28) * 0.22;
									d[iVar12 + lVar15] = d[iVar12 + lVar15] + fVar28 * *(float *)((long)plVar6 + uVar17 * 4 + 0x20);
									lVar15 = lVar15 + 1;
								} while ((long)(int)uVar16 - (long)iVar12 != lVar15);
								uVar14 = (ulong)*(uint *)(plVar5 + 3);
							}
							uVar17 = uVar17 + 1;
						} while ((long)uVar17 < (long)(int)uVar14);
					}
					if (d != null) {
						lVar15 = 0;
						while (uVar16 = uVar16 - 1, uVar16 < (uint)d.Length) {
							iVar12 = (int)lVar15;
							lVar15 = lVar15 + 1;
							d[(int)uVar16] = ((float)iVar12 / 64.0) * d[(int)uVar16];
							if (lVar15 == 0x40) {
								pMVar10 = extraout_x1;
								if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
									func_0x02615088();
									pMVar10 = extraout_x1_00;
								}
								SunsetCourt_GunFx.Normalise(d,0.95,1.5,pMVar10);
								ppSVar1 = &"gun_rifle";
								if (!rifle) {
									ppSVar1 = &"gun_shot";
								}
								str0 = *ppSVar1;
								pSVar7 = System_Int32.ToString((int)&iStack_94);
								pMVar10 = 0x0;
								pSVar7 = System_String.Concat(str0,pSVar7);
								pUVar8 = SunsetCourt_GunFx.Clip(pSVar7,d,pMVar10);
								return pUVar8;
							}
						}
		LAB_02aa8f44:
						ThrowIndexOutOfRangeException();
					}
		LAB_02aa8f48:
					ThrowNullReferenceException();
				}
			}
			uVar9 = func_0x02615494(&UNK_011247a7 /* constant table: int[] {1818585446, 1634230116, 1701602414, 1851867904} */,&UNK_0111ef14 /* constant table: int[] {1818585414, 1869488228, 1634476148, 543516530} */);
		}
		FUN_02615078(uVar9,0);
	}

	public static AudioClip Shot(int i)
	{
		int iVar1;
		uint uVar2;
		SunsetCourt_GunFx_c *pSVar3;
		bool bVar4;
		undefined8 uVar5;
		UnityEngine_AudioClip_o *pUVar6;
		undefined8 *puVar7;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		long lVar8;
		UnityEngine_Object_o *x;
		long lVar9;

		if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_GunFx_TypeInfo,method);
			method = extraout_x1_00;
		}
		if (*(long *)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets[10].offset == 0) {
			uVar5 = func_0x02614ff8(UnityEngine_AudioClip___TypeInfo,3);
			pSVar3 = SunsetCourt_GunFx_TypeInfo;
			*(undefined8 *)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets[10].offset = uVar5;
			func_0x02614f88(&pSVar3.interfaceOffsets[10].offset,uVar5);
			method = extraout_x1_01;
		}
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088(System_Math_TypeInfo,method);
		}
		iVar1 = -i;
		if (-1 < i) {
			iVar1 = i;
		}
		lVar8 = *(long *)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets[10].offset;
		if (lVar8 == 0) goto LAB_02aa914c;
		uVar2 = iVar1 % 3;
		if (uVar2 < *(uint *)(lVar8 + 0x18)) {
			lVar9 = (long)(int)uVar2;
			x = *(UnityEngine_Object_o **)(lVar8 + lVar9 * 8 + 0x20);
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			method_00 = 0x0;
			bVar4 = UnityEngine_Object.op_Inequality(x,null);
			lVar8 = *(long *)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets[10].offset;
			if (bVar4) {
				if (lVar8 == 0) {
		LAB_02aa914c:
					ThrowNullReferenceException();
				}
				if (uVar2 < *(uint *)(lVar8 + 0x18)) {
					return *(UnityEngine_AudioClip_o **)(lVar8 + lVar9 * 8 + 0x20);
				}
			}
			else {
				pUVar6 = SunsetCourt_GunFx.MakeShot(uVar2 * 0x25 + 0x65,false,method_00);
				if (lVar8 == 0) goto LAB_02aa914c;
				if (uVar2 < *(uint *)(lVar8 + 0x18)) {
					puVar7 = (undefined8 *)(lVar8 + lVar9 * 8 + 0x20);
					*puVar7 = pUVar6;
					func_0x02614f88(puVar7,pUVar6);
					return pUVar6;
				}
			}
		}
		ThrowIndexOutOfRangeException();
	}

	public static AudioClip Rifle(int i)
	{
		int iVar1;
		uint uVar2;
		SunsetCourt_GunFx_c *pSVar3;
		bool bVar4;
		Il2CppClass *pIVar5;
		UnityEngine_AudioClip_o *pUVar6;
		void **ppvVar7;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		UnityEngine_Object_o *x;

		if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_GunFx_TypeInfo,method);
			method = extraout_x1_00;
		}
		if (SunsetCourt_GunFx_TypeInfo.interfaceOffsets[0xb].interfaceType == null) {
			pIVar5 = func_0x02614ff8(UnityEngine_AudioClip___TypeInfo,3);
			pSVar3 = SunsetCourt_GunFx_TypeInfo;
			SunsetCourt_GunFx_TypeInfo.interfaceOffsets[0xb].interfaceType = pIVar5;
			func_0x02614f88(pSVar3.interfaceOffsets + 0xb,pIVar5);
			method = extraout_x1_01;
		}
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088(System_Math_TypeInfo,method);
		}
		iVar1 = -i;
		if (-1 < i) {
			iVar1 = i;
		}
		pIVar5 = SunsetCourt_GunFx_TypeInfo.interfaceOffsets[0xb].interfaceType;
		if (pIVar5 == null) goto LAB_02aa931c;
		uVar2 = iVar1 % 3;
		if (uVar2 < *(uint *)&pIVar5.namespaze) {
			x = (&(pIVar5.byval_arg).data)[(int)uVar2];
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			method_00 = 0x0;
			bVar4 = UnityEngine_Object.op_Inequality(x,null);
			pIVar5 = SunsetCourt_GunFx_TypeInfo.interfaceOffsets[0xb].interfaceType;
			if (bVar4) {
				if (pIVar5 == null) {
		LAB_02aa931c:
					ThrowNullReferenceException();
				}
				if (uVar2 < *(uint *)&pIVar5.namespaze) {
					return (&(pIVar5.byval_arg).data)[(int)uVar2];
				}
			}
			else {
				pUVar6 = SunsetCourt_GunFx.MakeShot(uVar2 * 0x35 + 0x12d,true,method_00);
				if (pIVar5 == null) goto LAB_02aa931c;
				if (uVar2 < *(uint *)&pIVar5.namespaze) {
					ppvVar7 = &(pIVar5.byval_arg).data + (int)uVar2;
					*ppvVar7 = pUVar6;
					func_0x02614f88(ppvVar7,pUVar6);
					return pUVar6;
				}
			}
		}
		ThrowIndexOutOfRangeException();
	}

	public static AudioClip get_Crack()
	{
		SunsetCourt_GunFx_c *pSVar1;
		bool bVar2;
		UnityEngine_Object_o *x;
		UnityEngine_AudioClip_o *pUVar3;

		if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		x = *(UnityEngine_Object_o **)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets[0xe].offset;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar2) {
			pUVar3 = *(UnityEngine_AudioClip_o **)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets[0xe].offset;
		}
		else {
			pUVar3 = SunsetCourt_GunFx.MakeCrack((ulong)bVar2);
			pSVar1 = SunsetCourt_GunFx_TypeInfo;
			*(UnityEngine_AudioClip_o **)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets[0xe].offset = pUVar3;
			func_0x02614f88(&pSVar1.interfaceOffsets[0xe].offset,pUVar3);
		}
		return pUVar3;
	}

	private static AudioClip MakeCrack()
	{
		ulong uVar1;
		UnityEngine_AudioClip_o *this;
		System_Random_o *__this_00;
		System_Single_array *d;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		int iVar2;
		long lVar3;
		long lVar4;
		ulong uVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		double dVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;

		__this_00 = func_0x02615454(System_Random_TypeInfo);
		System_Random.ctor(__this_00,0x4d);
		d = func_0x02614ff8(float___TypeInfo,0x1b90);
		if (__this_00 != null) {
			fVar11 = 0.0;
			fVar12 = 0.0;
			fVar13 = 0.0;
			uVar5 = 0;
			while( true ) {
				dVar9 = (double)(*(code *)(__this_00.klass.vtable)._7_Next.method) (__this_00,(__this_00.klass.vtable)._8_NextDouble.methodPtr);
				fVar14 = (float)(int)uVar5 / -44100.0;
				fVar6 = (float)func_0x05c33a20(fVar14 / 0.02);
				if (d == null) break;
				if ((uint)d.Length <= uVar5) goto LAB_02aa96bc;
				fVar10 = (float)(dVar9 + dVar9 + -1.0);
				fVar11 = fVar11 + (fVar10 - fVar11) * 0.3;
				fVar12 = fVar12 + (fVar10 - fVar12) * 0.08;
				fVar13 = fVar13 + ((fVar6 * 90.0 + 55.0) * 6.2831855) / 44100.0;
				fVar6 = (float)func_0x05c33a20(fVar14 / 0.004);
				fVar7 = (float)func_0x05c33a20(fVar14 / 0.025);
				fVar8 = (float)func_0x05c33a30(fVar13);
				fVar14 = (float)func_0x05c33a20(fVar14 / 0.04);
				uVar1 = uVar5 + 1;
				d[uVar5] = fVar14 * fVar8 + fVar7 * fVar12 * 2.2 + fVar6 * (fVar10 - fVar11) * 1.2;
				uVar5 = uVar1;
				if (uVar1 == 0x1b90) {
					lVar3 = 0;
					lVar4 = 0x1b97;
					while (lVar4 - 8U < (ulong)(uint)d.Length) {
						iVar2 = (int)lVar3;
						lVar3 = lVar3 + 1;
						d[lVar4 + -8] = ((float)iVar2 / 64.0) * d[lVar4 + -8];
						lVar4 = lVar4 + -1;
						if (lVar3 == 0x40) {
							method_00 = extraout_x1;
							if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
								method_00 = extraout_x1_00;
							}
							SunsetCourt_GunFx.Normalise(d,0.9,1.6,method_00);
							if ((d != null) && (this = UnityEngine_AudioClip.Create("gun_crack",(int)d.Length,1,0xac44,false), this != null)) {
								UnityEngine_AudioClip.SetData(this,d,0);
								return this;
							}
							ThrowNullReferenceException();
						}
					}
		LAB_02aa96bc:
					ThrowIndexOutOfRangeException();
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static AudioClip get_Thud()
	{
		SunsetCourt_GunFx_c *pSVar1;
		bool bVar2;
		UnityEngine_Object_o *x;
		UnityEngine_AudioClip_o *pUVar3;

		if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		x = *(UnityEngine_Object_o **)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets[0xb].offset;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar2) {
			pUVar3 = *(UnityEngine_AudioClip_o **)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets[0xb].offset;
		}
		else {
			pUVar3 = SunsetCourt_GunFx.MakeThud((ulong)bVar2);
			pSVar1 = SunsetCourt_GunFx_TypeInfo;
			*(UnityEngine_AudioClip_o **)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets[0xb].offset = pUVar3;
			func_0x02614f88(&pSVar1.interfaceOffsets[0xb].offset,pUVar3);
		}
		return pUVar3;
	}

	private static AudioClip MakeThud()
	{
		ulong uVar1;
		double dVar2;
		UnityEngine_AudioClip_o *this;
		System_Random_o *__this_00;
		System_Single_array *d;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		ulong uVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;

		__this_00 = func_0x02615454(System_Random_TypeInfo);
		System_Random.ctor(__this_00,5);
		d = func_0x02614ff8(float___TypeInfo,0x3a92);
		if (__this_00 != null) {
			fVar13 = 0.0;
			fVar10 = 0.0;
			fVar11 = 0.0;
			uVar3 = 0;
			while( true ) {
				fVar12 = (float)(int)uVar3 / 44100.0;
				dVar2 = (double)(*(code *)(__this_00.klass.vtable)._7_Next.method) (__this_00,(__this_00.klass.vtable)._8_NextDouble.methodPtr);
				fVar4 = (float)func_0x05c33a20(fVar12 / -0.05);
				fVar9 = fVar12 / 0.12;
				fVar8 = 0.0;
				if ((0.0 <= fVar9) && (fVar8 = fVar9, 1.0 < fVar9)) {
					fVar8 = 1.0;
				}
				fVar11 = fVar11 + ((fVar8 * -40.0 + 105.0) * 6.2831855) / 44100.0;
				fVar9 = (float)func_0x05c33a30(fVar11);
				fVar5 = (float)func_0x05c33a20(fVar12 / -0.07);
				fVar6 = (float)func_0x05c33a30(fVar12 * 520.0);
				fVar7 = (float)func_0x05c33a20(fVar12 / -0.045);
				fVar12 = (fVar12 + -0.012) / 0.02;
				fVar8 = 0.0;
				if ((0.0 <= fVar12) && (fVar8 = fVar12, 1.0 < fVar12)) {
					fVar8 = 1.0;
				}
				if (d == null) break;
				uVar1 = uVar3 + 1;
				fVar12 = (float)(dVar2 + dVar2 + -1.0);
				fVar10 = fVar10 + (fVar12 - fVar10) * 0.25;
				fVar13 = fVar13 + (fVar12 - fVar13) * 0.07;
				d[uVar3] = fVar4 * fVar13 * 3.2 + fVar5 * fVar9 * 1.2 + fVar7 * fVar6 * (fVar12 - fVar10) * fVar8 * 0.45;
				uVar3 = uVar1;
				if (uVar1 == 0x3a92) {
					method_00 = extraout_x1;
					if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
						method_00 = extraout_x1_00;
					}
					SunsetCourt_GunFx.Normalise(d,0.85,1.2,method_00);
					if ((d != null) && (this = UnityEngine_AudioClip.Create("gun_thud",(int)d.Length,1,0xac44,false), this != null)) {
						UnityEngine_AudioClip.SetData(this,d,0);
						return this;
					}
					ThrowNullReferenceException();
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static AudioClip get_Tick()
	{
		SunsetCourt_GunFx_c *pSVar1;
		bool bVar2;
		Il2CppClass *pIVar3;

		if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar3 = SunsetCourt_GunFx_TypeInfo.interfaceOffsets[0xc].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pIVar3,null);
		if (bVar2) {
			pIVar3 = SunsetCourt_GunFx_TypeInfo.interfaceOffsets[0xc].interfaceType;
		}
		else {
			pIVar3 = SunsetCourt_GunFx.MakeTick((ulong)bVar2);
			pSVar1 = SunsetCourt_GunFx_TypeInfo;
			SunsetCourt_GunFx_TypeInfo.interfaceOffsets[0xc].interfaceType = pIVar3;
			func_0x02614f88(pSVar1.interfaceOffsets + 0xc,pIVar3);
		}
		return pIVar3;
	}

	private static AudioClip MakeTick()
	{
		ulong uVar1;
		UnityEngine_AudioClip_o *this;
		System_Random_o *__this_00;
		System_Single_array *d;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		ulong uVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		double dVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;

		__this_00 = func_0x02615454(System_Random_TypeInfo);
		System_Random.ctor(__this_00,9);
		d = func_0x02614ff8(float___TypeInfo,0x25e6);
		if (__this_00 != null) {
			fVar8 = 0.0;
			fVar9 = 0.0;
			uVar2 = 0;
			while( true ) {
				dVar6 = (double)(*(code *)(__this_00.klass.vtable)._7_Next.method) (__this_00,(__this_00.klass.vtable)._8_NextDouble.methodPtr);
				if (d == null) break;
				fVar10 = (float)(int)uVar2 / 44100.0;
				fVar7 = (float)(dVar6 + dVar6 + -1.0);
				fVar8 = fVar8 + (fVar7 - fVar8) * 0.3;
				fVar9 = fVar9 + (fVar7 - fVar9) * 0.06;
				fVar3 = (float)func_0x05c33a20(fVar10 / -0.006);
				fVar4 = (float)func_0x05c33a20(fVar10 / -0.04);
				fVar5 = (float)func_0x05c33a30(fVar10 * 10367.256);
				fVar10 = (float)func_0x05c33a20(fVar10 / -0.02);
				uVar1 = uVar2 + 1;
				d[uVar2] = fVar5 * fVar10 * 0.25 + fVar3 * (fVar7 - fVar8) + fVar4 * fVar9 * 1.6;
				uVar2 = uVar1;
				if (uVar1 == 0x25e6) {
					method_00 = extraout_x1;
					if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
						method_00 = extraout_x1_00;
					}
					SunsetCourt_GunFx.Normalise(d,0.7,1.4,method_00);
					if ((d != null) && (this = UnityEngine_AudioClip.Create("gun_tick",(int)d.Length,1,0xac44,false), this != null)) {
						UnityEngine_AudioClip.SetData(this,d,0);
						return this;
					}
					ThrowNullReferenceException();
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static AudioClip get_SplatSound()
	{
		SunsetCourt_GunFx_c *pSVar1;
		bool bVar2;
		UnityEngine_Object_o *x;
		UnityEngine_AudioClip_o *pUVar3;

		if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		x = *(UnityEngine_Object_o **)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets[0xc].offset;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar2) {
			pUVar3 = *(UnityEngine_AudioClip_o **)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets[0xc].offset;
		}
		else {
			pUVar3 = SunsetCourt_GunFx.MakeSplat((ulong)bVar2);
			pSVar1 = SunsetCourt_GunFx_TypeInfo;
			*(UnityEngine_AudioClip_o **)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets[0xc].offset = pUVar3;
			func_0x02614f88(&pSVar1.interfaceOffsets[0xc].offset,pUVar3);
		}
		return pUVar3;
	}

	private static AudioClip MakeSplat()
	{
		ulong uVar1;
		UnityEngine_AudioClip_o *this;
		System_Random_o *__this_00;
		System_Single_array *d;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		ulong uVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		double dVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;

		__this_00 = func_0x02615454(System_Random_TypeInfo);
		System_Random.ctor(__this_00,0x13);
		d = func_0x02614ff8(float___TypeInfo,0x33ae);
		if (__this_00 != null) {
			fVar8 = 0.0;
			fVar9 = 0.0;
			fVar10 = 0.0;
			uVar2 = 0;
			while( true ) {
				fVar11 = (float)(int)uVar2 / 44100.0;
				dVar6 = (double)(*(code *)(__this_00.klass.vtable)._7_Next.method) (__this_00,(__this_00.klass.vtable)._8_NextDouble.methodPtr);
				fVar7 = fVar11 / 0.1;
				fVar3 = 0.0;
				if ((0.0 <= fVar7) && (fVar3 = fVar7, 1.0 < fVar7)) {
					fVar3 = 1.0;
				}
				if (d == null) break;
				fVar7 = (float)(dVar6 + dVar6 + -1.0);
				fVar10 = fVar10 + ((fVar3 * -30.0 + 80.0) * 6.2831855) / 44100.0;
				fVar8 = fVar8 + (fVar7 - fVar8) * 0.12;
				fVar9 = fVar9 + (fVar7 - fVar9) * 0.45;
				fVar3 = (float)func_0x05c33a20(fVar11 / -0.06);
				fVar7 = (float)func_0x05c33a30(fVar10);
				fVar4 = (float)func_0x05c33a20(fVar11 / -0.05);
				fVar5 = (float)func_0x05c33a20(fVar11 / -0.03);
				fVar11 = (float)func_0x05c33a30(fVar11 * 900.0);
				uVar1 = uVar2 + 1;
				d[uVar2] = (fVar11 * 0.4 + 0.6) * fVar5 * (fVar9 - fVar8) * 1.3 + fVar3 * fVar8 * 2.5 + fVar4 * fVar7;
				uVar2 = uVar1;
				if (uVar1 == 0x33ae) {
					method_00 = extraout_x1;
					if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
						method_00 = extraout_x1_00;
					}
					SunsetCourt_GunFx.Normalise(d,0.8,1.3,method_00);
					if ((d != null) && (this = UnityEngine_AudioClip.Create("gun_splat",(int)d.Length,1,0xac44,false), this != null)) {
						UnityEngine_AudioClip.SetData(this,d,0);
						return this;
					}
					ThrowNullReferenceException();
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static AudioClip get_Launch()
	{
		SunsetCourt_GunFx_c *pSVar1;
		bool bVar2;
		UnityEngine_Object_o *x;
		UnityEngine_AudioClip_o *pUVar3;

		if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		x = *(UnityEngine_Object_o **)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets[0xd].offset;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar2) {
			pUVar3 = *(UnityEngine_AudioClip_o **)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets[0xd].offset;
		}
		else {
			pUVar3 = SunsetCourt_GunFx.MakeLaunch((ulong)bVar2);
			pSVar1 = SunsetCourt_GunFx_TypeInfo;
			*(UnityEngine_AudioClip_o **)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets[0xd].offset = pUVar3;
			func_0x02614f88(&pSVar1.interfaceOffsets[0xd].offset,pUVar3);
		}
		return pUVar3;
	}

	private static AudioClip MakeLaunch()
	{
		ulong uVar1;
		double dVar2;
		UnityEngine_AudioClip_o *this;
		System_Random_o *__this_00;
		System_Single_array *d;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		int iVar3;
		long lVar4;
		long lVar5;
		ulong uVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;

		__this_00 = func_0x02615454(System_Random_TypeInfo);
		System_Random.ctor(__this_00,0x17);
		d = func_0x02614ff8(float___TypeInfo,0x113a0);
		if (__this_00 != null) {
			fVar17 = 0.0;
			fVar13 = 0.0;
			fVar14 = 0.0;
			fVar16 = 0.0;
			uVar6 = 0;
			while( true ) {
				fVar15 = (float)(int)uVar6 / 44100.0;
				dVar2 = (double)(*(code *)(__this_00.klass.vtable)._7_Next.method) (__this_00,(__this_00.klass.vtable)._8_NextDouble.methodPtr);
				fVar7 = (float)func_0x05c33a20(fVar15 / -0.05);
				fVar16 = fVar16 + ((fVar7 * 80.0 + 38.0) * 6.2831855) / 44100.0;
				fVar8 = (float)func_0x05c33a20(fVar15 / -0.006);
				fVar9 = (float)func_0x05c33a30(fVar16);
				fVar10 = (float)func_0x05c33a20(fVar15 / -0.14);
				fVar11 = (float)func_0x05c33a20(fVar15 * -2.0);
				fVar15 = fVar15 / 0.03;
				fVar12 = 0.0;
				if ((0.0 <= fVar15) && (fVar12 = fVar15, 1.0 < fVar15)) {
					fVar12 = 1.0;
				}
				if (d == null) break;
				if ((uint)d.Length <= uVar6) goto LAB_02aaa3f4;
				uVar1 = uVar6 + 1;
				fVar15 = (float)(dVar2 + dVar2 + -1.0);
				fVar17 = fVar17 + (fVar15 - fVar17) * 0.3;
				fVar13 = fVar13 + (fVar15 - fVar13) * 0.06;
				fVar14 = fVar14 + (fVar15 - fVar14) * 0.02;
				d[uVar6] = fVar10 * fVar9 * 1.6 + fVar7 * fVar13 * 3.0 + fVar8 * (fVar15 - fVar17) * 1.4 + fVar11 * fVar14 * fVar12 * 4.0;
				uVar6 = uVar1;
				if (uVar1 == 0x113a0) {
					lVar4 = 0;
					lVar5 = 0x113a7;
					while (lVar5 - 8U < (ulong)(uint)d.Length) {
						iVar3 = (int)lVar4;
						lVar4 = lVar4 + 1;
						d[lVar5 + -8] = ((float)iVar3 / 512.0) * d[lVar5 + -8];
						lVar5 = lVar5 + -1;
						if (lVar4 == 0x200) {
							method_00 = extraout_x1;
							if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
								method_00 = extraout_x1_00;
							}
							SunsetCourt_GunFx.Normalise(d,0.98,1.6,method_00);
							if ((d != null) && (this = UnityEngine_AudioClip.Create("gun_launch",(int)d.Length,1,0xac44,false), this != null)) {
								UnityEngine_AudioClip.SetData(this,d,0);
								return this;
							}
							ThrowNullReferenceException();
						}
					}
		LAB_02aaa3f4:
					ThrowIndexOutOfRangeException();
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static AudioClip get_Motor()
	{
		SunsetCourt_GunFx_c *pSVar1;
		bool bVar2;
		Il2CppClass *pIVar3;

		if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar3 = SunsetCourt_GunFx_TypeInfo.interfaceOffsets[0xe].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pIVar3,null);
		if (bVar2) {
			pIVar3 = SunsetCourt_GunFx_TypeInfo.interfaceOffsets[0xe].interfaceType;
		}
		else {
			pIVar3 = SunsetCourt_GunFx.MakeMotor((ulong)bVar2);
			pSVar1 = SunsetCourt_GunFx_TypeInfo;
			SunsetCourt_GunFx_TypeInfo.interfaceOffsets[0xe].interfaceType = pIVar3;
			func_0x02614f88(pSVar1.interfaceOffsets + 0xe,pIVar3);
		}
		return pIVar3;
	}

	private static AudioClip MakeMotor()
	{
		System_Random_o *this;
		System_Single_array *pSVar1;
		UnityEngine_AudioClip_o *pUVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		ulong uVar3;
		ulong uVar4;
		float fVar5;
		double dVar6;
		float fVar7;
		float fVar8;
		System_Single_array *pSStack_48;

		this = func_0x02615454(System_Random_TypeInfo);
		System_Random.ctor(this,0x1d);
		pSVar1 = func_0x02614ff8(float___TypeInfo,0xac44);
		pSStack_48 = pSVar1;
		if (this != null) {
			fVar7 = 0.0;
			fVar8 = 0.0;
			uVar4 = 0;
			while( true ) {
				dVar6 = (double)(*(code *)(this.klass.vtable)._7_Next.method) (this,(this.klass.vtable)._8_NextDouble.methodPtr);
				if (pSVar1 == null) break;
				if ((uint)pSVar1.Length <= uVar4) goto LAB_02aaa6cc;
				fVar5 = (float)(dVar6 + dVar6 + -1.0);
				fVar7 = fVar7 + (fVar5 - fVar7) * 0.25;
				fVar8 = fVar8 + (fVar5 - fVar8) * 0.04;
				pSVar1[uVar4] = fVar7 * 0.8 + fVar8 * 2.4;
				uVar4 = uVar4 + 1;
				if (uVar4 == 0xac44) {
					uVar4 = 0;
					while ((uVar3 = (ulong)(uint)pSVar1.Length, uVar4 < uVar3 && (uVar4 + 0xa444 < uVar3)))
					{
						fVar7 = (float)(int)uVar4 / 2048.0;
						pSVar1[uVar4] = fVar7 * pSVar1[uVar4] + (1.0 - fVar7) * pSVar1[uVar4 + 0xa444];
						uVar4 = uVar4 + 1;
						if (uVar4 == 0x800) {
							method_01 = Method_System_Array_Resize<float>__;
							System_Array.Resize<float>(&pSStack_48,0xa444,Method_System_Array_Resize<float>__);
							pSVar1 = pSStack_48;
							method_00 = extraout_x1;
							if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
								method_00 = extraout_x1_00;
							}
							SunsetCourt_GunFx.Normalise(pSVar1,0.7,1.2,method_00);
							pUVar2 = SunsetCourt_GunFx.Clip("gun_motor",pSStack_48,method_01);
							return pUVar2;
						}
					}
		LAB_02aaa6cc:
					ThrowIndexOutOfRangeException();
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static AudioClip get_Boom()
	{
		SunsetCourt_GunFx_c *pSVar1;
		bool bVar2;
		Il2CppClass *pIVar3;

		if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar3 = SunsetCourt_GunFx_TypeInfo.interfaceOffsets[0xd].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pIVar3,null);
		if (bVar2) {
			pIVar3 = SunsetCourt_GunFx_TypeInfo.interfaceOffsets[0xd].interfaceType;
		}
		else {
			pIVar3 = SunsetCourt_GunFx.MakeBoom((ulong)bVar2);
			pSVar1 = SunsetCourt_GunFx_TypeInfo;
			SunsetCourt_GunFx_TypeInfo.interfaceOffsets[0xd].interfaceType = pIVar3;
			func_0x02614f88(pSVar1.interfaceOffsets + 0xd,pIVar3);
		}
		return pIVar3;
	}

	private static AudioClip MakeBoom()
	{
		ulong uVar1;
		bool bVar2;
		UnityEngine_AudioClip_o *this;
		System_Random_o *__this_00;
		System_Single_array *d;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		int iVar3;
		long lVar4;
		long lVar5;
		ulong uVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		double dVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;

		__this_00 = func_0x02615454(System_Random_TypeInfo);
		System_Random.ctor(__this_00,0x1f);
		d = func_0x02614ff8(float___TypeInfo,0x26c28);
		if (__this_00 != null) {
			fVar17 = 0.0;
			fVar18 = 0.0;
			fVar19 = 0.0;
			fVar20 = 0.0;
			fVar22 = 0.0;
			bVar2 = false;
			uVar6 = 0;
			while( true ) {
				fVar21 = (float)(int)uVar6 / 44100.0;
				dVar14 = (double)(*(code *)(__this_00.klass.vtable)._7_Next.method) (__this_00,(__this_00.klass.vtable)._8_NextDouble.methodPtr);
				fVar7 = (float)func_0x05c33a20(fVar21 / -0.08);
				fVar22 = fVar22 + ((fVar7 * 70.0 + 28.0) * 6.2831855) / 44100.0;
				fVar8 = (float)func_0x05c33a20(fVar21 / -0.012);
				fVar9 = (float)func_0x05c33a20(fVar21 / -0.12);
				fVar10 = (float)func_0x05c33a30(fVar22);
				fVar11 = (float)func_0x05c33a20(fVar21 / -0.35);
				fVar12 = (float)func_0x05c33a20(fVar21 / -1.3);
				fVar15 = fVar21 / 0.05;
				fVar7 = 0.0;
				if ((0.0 <= fVar15) && (fVar7 = fVar15, 1.0 < fVar15)) {
					fVar7 = 1.0;
				}
				fVar15 = (float)func_0x05c33a20(fVar21 / -0.7);
				method_00 = extraout_x1;
				if (!bVar2) {
					if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
						method_00 = extraout_x1_00;
					}
					bVar2 = true;
				}
				fVar13 = SunsetCourt_GunFx.Noise(fVar21 * 60.0,1.0,5,method_00);
				fVar23 = 0.0;
				if (0.82 < fVar13) {
					fVar23 = 1.0;
				}
				fVar13 = (float)func_0x05c33a20(fVar21 / -0.9);
				fVar16 = (fVar21 + -0.15) / 0.1;
				fVar21 = 0.0;
				if ((0.0 <= fVar16) && (fVar21 = fVar16, 1.0 < fVar16)) {
					fVar21 = 1.0;
				}
				if (d == null) break;
				if ((uint)d.Length <= uVar6) goto LAB_02aaabe0;
				uVar1 = uVar6 + 1;
				fVar16 = (float)(dVar14 + dVar14 + -1.0);
				fVar17 = fVar17 + (fVar16 - fVar17) * 0.35;
				fVar18 = fVar18 + (fVar16 - fVar18) * 0.05;
				fVar19 = fVar19 + (fVar16 - fVar19) * 0.012;
				fVar20 = fVar20 + (fVar16 - fVar20) * 0.004;
				d[uVar6] = fVar11 * fVar10 * 2.2 + fVar9 * fVar18 * 4.0 + fVar8 * (fVar16 - fVar17) * 1.6 + fVar15 * fVar19 * 3.0 + fVar12 * fVar20 * fVar7 * 14.0 + fVar13 * (fVar16 - fVar17) * fVar23 * fVar21 * 0.5;
				uVar6 = uVar1;
				if (uVar1 == 0x26c28) {
					lVar4 = 0;
					lVar5 = 0x26c2f;
					while (lVar5 - 8U < (ulong)(uint)d.Length) {
						iVar3 = (int)lVar4;
						lVar4 = lVar4 + 1;
						d[lVar5 + -8] = ((float)iVar3 / 2048.0) * d[lVar5 + -8];
						lVar5 = lVar5 + -1;
						if (lVar4 == 0x800) {
							SunsetCourt_GunFx.Normalise(d,1.0,1.8,method_01);
							if ((d != null) && (this = UnityEngine_AudioClip.Create("gun_boom",(int)d.Length,1,0xac44,false), this != null)) {
								UnityEngine_AudioClip.SetData(this,d,0);
								return this;
							}
							ThrowNullReferenceException();
						}
					}
		LAB_02aaabe0:
					ThrowIndexOutOfRangeException();
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static Transform get_Root()
	{
		SunsetCourt_GunFx_c *pSVar1;
		bool bVar2;
		UnityEngine_Object_o *target;
		Il2CppClass *pIVar3;

		if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar3 = SunsetCourt_GunFx_TypeInfo.interfaceOffsets[0x10].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(pIVar3,null);
		if (bVar2) {
			target = func_0x02615454(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(target,"GunFx");
			UnityEngine_Object.DontDestroyOnLoad(target);
			pIVar3 =  UnityEngine_GameObject.get_transform(target);
			pSVar1 = SunsetCourt_GunFx_TypeInfo;
			SunsetCourt_GunFx_TypeInfo.interfaceOffsets[0x10].interfaceType = pIVar3;
			func_0x02614f88(pSVar1.interfaceOffsets + 0x10,pIVar3);
		}
		return SunsetCourt_GunFx_TypeInfo.interfaceOffsets[0x10].interfaceType;
	}

	public static void PlayAt(AudioClip clip, Vector3 pos, float volume, float pitch = 1, float max = 140)
	{
		int iVar1;
		uint uVar2;
		int iVar3;
		SunsetCourt_GunFx___c_c *pSVar4;
		MethodInfo *pMVar5;
		bool bVar6;
		bool bVar7;
		Il2CppClass *pIVar8;
		UnityEngine_Object_o *pUVar9;
		UnityEngine_AudioSource_o *this;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *pUVar10;
		UnityEngine_Transform_o *parent;
		MethodInfo *extraout_x1;
		char *pcVar11;
		int iVar12;
		long lVar13;
		System_Predicate_T__o *__this_01;
		Il2CppClass *object;
		float fVar14;
		float fVar15;
		float fVar16;

		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar6 = UnityEngine_Object.op_Equality(clip,null);
		if (bVar6) {
			return;
		}
		bVar6 = false;
		iVar12 = 0;
		do {
			if (!bVar6) {
				if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar6 = true;
			}
			pIVar8 = SunsetCourt_GunFx_TypeInfo.interfaceOffsets[0xf].interfaceType;
			if (pIVar8 == null) goto LAB_02aa3c70;
			if (*(int *)&pIVar8.namespaze <= iVar12) {
				pUVar9 = 0x0;
				goto LAB_02aa38fc;
			}
			pUVar9 =  System_Collections_Generic_List<__Canon>.get_Item(pIVar8,iVar12, 0x0);
			bVar7 = UnityEngine_Object.op_Inequality(pUVar9,null);
			if (bVar7) {
				pIVar8 = SunsetCourt_GunFx_TypeInfo.interfaceOffsets[0xf].interfaceType;
				if ((pIVar8 == null) || (this =  System_Collections_Generic_List<__Canon>.get_Item(pIVar8,iVar12, 0x0), this == null)) goto LAB_02aa3c70;
				bVar7 = UnityEngine_AudioSource.get_isPlaying(this);
				if (!bVar7) break;
			}
			iVar12 = iVar12 + 1;
		} while( true );
		pIVar8 = SunsetCourt_GunFx_TypeInfo.interfaceOffsets[0xf].interfaceType;
		if (pIVar8 == null) goto LAB_02aa3c70;
		pUVar9 =  System_Collections_Generic_List<__Canon>.get_Item(pIVar8,iVar12, 0x0);
		LAB_02aa38fc:
		bVar6 = UnityEngine_Object.op_Equality(pUVar9,null);
		if (bVar6) {
			pIVar8 = SunsetCourt_GunFx_TypeInfo.interfaceOffsets[0xf].interfaceType;
			if (pIVar8 == null) goto LAB_02aa3c70;
			if (0x17 < *(int *)&pIVar8.namespaze) {
				if (*(int *)&SunsetCourt_GunFx_<>c_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				__this_01 = *(System_Predicate_T__o **) &SunsetCourt_GunFx_<>c_TypeInfo.interfaceOffsets[6].offset;
				if (__this_01 == null) {
					object = SunsetCourt_GunFx_<>c_TypeInfo.interfaceOffsets.interfaceType;
					__this_01 = func_0x02615454(System_Predicate<AudioSource>_TypeInfo);
					System_Predicate<__Canon>.ctor(__this_01,object, (longlong)Method_SunsetCourt_GunFx_<>c_<PlayAt>b__111_0__, 0x0);
					pSVar4 = SunsetCourt_GunFx_<>c_TypeInfo;
					*(System_Predicate_T__o **)&SunsetCourt_GunFx_<>c_TypeInfo.interfaceOffsets[6].offset = __this_01;
					func_0x02614f88(&pSVar4.interfaceOffsets[6].offset,__this_01);
				}
				System_Collections_Generic_List<__Canon>.RemoveAll(pIVar8,__this_01,null);
				pIVar8 = SunsetCourt_GunFx_TypeInfo.interfaceOffsets[0xf].interfaceType;
				if (pIVar8 == null) goto LAB_02aa3c70;
				iVar12 = *(int *)&pIVar8.namespaze;
				if (0x17 < iVar12) {
					iVar1 = SunsetCourt_GunFx_TypeInfo.interfaceOffsets[0xf].offset;
					iVar3 = 0;
					if (iVar12 != 0) {
						iVar3 = iVar1 / iVar12;
					}
					pUVar9 =  System_Collections_Generic_List<__Canon>.get_Item(pIVar8,iVar1 - iVar3 * iVar12, 0x0);
					SunsetCourt_GunFx_TypeInfo.interfaceOffsets[0xf].offset = SunsetCourt_GunFx_TypeInfo.interfaceOffsets[0xf].offset + 1;
				}
			}
			bVar6 = UnityEngine_Object.op_Equality(pUVar9,null);
			if (!bVar6) goto LAB_02aa3b48;
			__this_00 = func_0x02615454(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(__this_00,"GunAudio");
			if (__this_00 == null) goto LAB_02aa3c70;
			pUVar10 = UnityEngine_GameObject.get_transform(__this_00);
			parent = SunsetCourt_GunFx.get_Root(pUVar10);
			if (pUVar10 == null) goto LAB_02aa3c70;
			UnityEngine_Transform.SetParent(pUVar10,parent,false);
			pUVar9 =  UnityEngine_GameObject.AddComponent<__Canon>(__this_00,  Method_UnityEngine_GameObject_AddComponent<AudioSource>__);
			if (pUVar9 == null) goto LAB_02aa3c70;
			UnityEngine_AudioSource.set_playOnAwake(pUVar9,false);
			UnityEngine_AudioSource.set_spatialBlend(pUVar9,1.0);
			UnityEngine_AudioSource.set_rolloffMode(pUVar9,0);
			UnityEngine_AudioSource.set_minDistance(pUVar9,2.5);
			UnityEngine_AudioSource.set_dopplerLevel(pUVar9,0.0);
			UnityEngine_AudioSource.set_spread(pUVar9,40.0);
			pMVar5 = Method_System_Collections_Generic_List<AudioSource>_Add__;
			pIVar8 = SunsetCourt_GunFx_TypeInfo.interfaceOffsets[0xf].interfaceType;
			if (pIVar8 == null) goto LAB_02aa3c70;
			pcVar11 = pIVar8.name;
			*(int *)((long)&pIVar8.namespaze + 4) = *(int *)((long)&pIVar8.namespaze + 4) + 1;
			if (pcVar11 == (char *)0x0) goto LAB_02aa3c70;
			uVar2 = *(uint *)&pIVar8.namespaze;
			if (uVar2 < *(uint *)(pcVar11 + 0x18)) {
				*(uint *)&pIVar8.namespaze = uVar2 + 1;
				*(UnityEngine_Object_o **)(pcVar11 + (long)(int)uVar2 * 8 + 0x20) = pUVar9;
				func_0x02614f88(pcVar11 + (long)(int)uVar2 * 8 + 0x20,pUVar9);
			}
			else {
				System_Collections_Generic_List<__Canon>.AddWithResize(pIVar8,pUVar9, *(MethodInfo_35D41F4 **)(*(long *)(pMVar5 + 0x38) + 0x58));
			}
		}
		else {
		LAB_02aa3b48:
			if (pUVar9 == null) goto LAB_02aa3c70;
		}
		UnityEngine_AudioSource.set_maxDistance(pUVar9,max);
		pUVar10 = UnityEngine_Component.get_transform(pUVar9);
		if (pUVar10 != null) {
			UnityEngine_Transform.set_position(pUVar10,pos);
			UnityEngine_AudioSource.set_clip(pUVar9,clip);
			UnityEngine_AudioSource.set_pitch(pUVar9,pitch);
			fVar16 = 0.0;
			if ((0.0 <= volume) && (fVar16 = volume, 1.0 < volume)) {
				fVar16 = 1.0;
			}
			if (*(int *)&SunsetCourt_Sfx_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (*(int *)&SunsetCourt_Sfx_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fVar14 = *(float *)&SunsetCourt_Sfx_TypeInfo.interfaceOffsets[2].field_0xc;
			fVar15 = 0.2;
			if (0.2 <= fVar14) {
				fVar15 = fVar14;
			}
			UnityEngine_AudioSource.set_volume(pUVar9,fVar16 * fVar15);
			if (pUVar9 != null) {
				lVar13 = pUVar9.m_CachedPtr;
				if (lVar13 == 0) {
					FUN_05931e58(pUVar9,"source",0);
				}
				if (pcRam00000000063b7a40 == (code *)0x0) {
					pcRam00000000063b7a40 = (code *)func_0x02614fa0(&UNK_011966dd /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
				}
				(*pcRam00000000063b7a40)(lVar13,0);
				return;
			}
			FUN_059c2a60(0,"source",0);
			ThrowNullReferenceException();
		}
		LAB_02aa3c70:
		ThrowNullReferenceException();
	}

	private static void .cctor()
	{
		int *piVar1;
		SunsetCourt_GunFx_c *pSVar2;
		undefined8 uVar3;

		uVar3 = func_0x02614ff8(UnityEngine_Texture2D___TypeInfo,3);
		pSVar2 = SunsetCourt_GunFx_TypeInfo;
		*(undefined8 *)&SunsetCourt_GunFx_TypeInfo.interfaceOffsets[2].offset = uVar3;
		piVar1 = &pSVar2.interfaceOffsets[2].offset;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)piVar1 >> 0xc & 0x3f), ((ulong)piVar1 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}
}

