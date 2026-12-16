// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
public static class UITheme // TypeDefIndex: 2662
{
	// Fields
	public static readonly Color Panel; // 0x0
	public static readonly Color PanelEdge; // 0x10
	public static readonly Color Card; // 0x20
	public static readonly Color CardEdge; // 0x30
	public static readonly Color Control; // 0x40
	public static readonly Color ControlHover; // 0x50
	public static readonly Color ControlPress; // 0x60
	public static readonly Color Well; // 0x70
	public static readonly Color Divider; // 0x80
	public static readonly Color Text; // 0x90
	public static readonly Color TextMuted; // 0xA0
	public static readonly Color TextFaint; // 0xB0
	public static readonly Color TextOnBrand; // 0xC0
	public static readonly Color TextOnLight; // 0xD0
	public static readonly Color Brand; // 0xE0
	public static readonly Color BrandHover; // 0xF0
	public static readonly Color BrandPress; // 0x100
	public static readonly Color BrandSoft; // 0x110
	public static readonly Color Success; // 0x120
	public static readonly Color Warning; // 0x130
	public static readonly Color Danger; // 0x140
	public static readonly Color Info; // 0x150
	public static readonly Color Gold; // 0x160
	public static readonly Color Squad; // 0x170
	public const float TypeDisplay = 52;
	public const float TypeTitle = 34;
	public const float TypeHeading = 24;
	public const float TypeLabel = 17;
	public const float TypeBody = 16;
	public const float TypeCaption = 14;
	public const float RadiusPanel = 10;
	public const float RadiusCard = 7;
	public const float RadiusControl = 5;
	public const float RadiusChip = 4;
	public const float RadiusSmall = 3;
	public const float Space1 = 4;
	public const float Space2 = 8;
	public const float Space3 = 12;
	public const float Space4 = 16;
	public const float Space5 = 24;
	public const float Space6 = 32;
	public const float HitMin = 44;
	public const float ControlH = 52;
	public const float ControlHLarge = 60;
	public const float MotionFast = 0.12;
	public const float MotionBase = 0.2;
	public const float MotionSlow = 0.3;

	// Methods

	public static Color WithAlpha(Color c, float a)
	{
		UnityEngine_Color_o UVar1;

		UVar1.b = c.b;
		UVar1.a = a;
		UVar1.r = (float)(int)c._0_8_;
		UVar1.g = (float)(int)((ulong)c._0_8_ >> 0x20);
		return UVar1;
	}

	public static float Rate(float seconds)
	{
		float fVar1;

		fVar1 = 0.01;
		if (0.01 <= seconds) {
			fVar1 = seconds;
		}
		return 3.0 / fVar1;
	}

	public static float Travel(float units)
	{
		bool bVar1;
		SunsetCourt_GameSettings_c *method_00;
		float fVar2;

		method_00 = SunsetCourt_GameSettings_TypeInfo;
		if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		bVar1 = SunsetCourt_GameSettings.get_ReduceMotion(method_00);
		fVar2 = 0.0;
		if (!bVar1) {
			fVar2 = units;
		}
		return fVar2;
	}

	public static float EaseOut(float t)
	{
		float fVar1;

		fVar1 = 0.0;
		if ((0.0 <= t) && (fVar1 = t, 1.0 < t)) {
			fVar1 = 1.0;
		}
		fVar1 = 1.0 - fVar1;
		return 1.0 - fVar1 * fVar1 * fVar1;
	}

	public static float EaseInOut(float t)
	{
		float fVar1;

		fVar1 = 0.0;
		if ((t < 0.0) || ((fVar1 = 1.0, t <= 1.0 && (fVar1 = t, t < 0.5)))) {
			fVar1 = fVar1 * fVar1 * fVar1 * 4.0;
		}
		else {
			fVar1 = (float)func_0x05c33a90(2.0 - (fVar1 + fVar1),0x40400000);
			fVar1 = fVar1 * -0.5 + 1.0;
		}
		return fVar1;
	}

	private static void .cctor()
	{
		SunsetCourt_UITheme_c *pSVar1;
		Il2CppRuntimeInterfaceOffsetPair *pIVar2;

		pIVar2 = SunsetCourt_UITheme_TypeInfo.interfaceOffsets;
		*(undefined8 *)&pIVar2.offset = 0x3f8000003e20a0a1;
		pIVar2.interfaceType = 0x3d8080813d109091;
		pSVar1 = SunsetCourt_UITheme_TypeInfo;
		pIVar2 = SunsetCourt_UITheme_TypeInfo.interfaceOffsets;
		*(undefined8 *)&pIVar2[1].offset = 0x3eae147b3e75c28f;
		pIVar2[1].interfaceType = 0x3f4ccccd3f800000;
		pIVar2 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar2[2].offset = 0x3f8000003e70f0f1;
		pIVar2[2].interfaceType = 0x3dd0d0d13d70f0f1;
		pIVar2 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar2[3].offset = 0x3dcccccd3f400000;
		pIVar2[3].interfaceType = 0x3f6e147b3f800000;
		pIVar2 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar2[4].offset = 0x3f8000003ea4a4a5;
		pIVar2[4].interfaceType = 0x3e1898993db8b8b9;
		pIVar2 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar2[5].offset = 0x3f8000003edcdcdd;
		pIVar2[5].interfaceType = 0x3e58d8d93e088889;
		pIVar2 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar2[6].offset = 0x3f8000003e808081;
		pIVar2[6].interfaceType = 0x3de8e8e93d888889;
		pIVar2 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar2[7].offset = 0x3f8000003dd0d0d1;
		pIVar2[7].interfaceType = 0x3d20a0a13ca0a0a1;
		pIVar2 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar2[8].offset = 0x3de147ae3f1eb852;
		pIVar2[8].interfaceType = 0x3f6666663f800000;
		pIVar2 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar2[9].offset = 0x3f8000003f54d4d5;
		pIVar2[9].interfaceType = 0x3f6eeeef3f77f7f8;
		pIVar2 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar2[10].offset = 0x3f8000003f4ccccd;
		pIVar2[10].interfaceType = 0x3f3ababb3f36b6b7;
		pIVar2 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar2[0xb].offset = 0x3f8000003f20a0a1;
		pIVar2[0xb].interfaceType = 0x3f0080813eececed;
		pIVar2 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar2[0xc].offset = 0x3f8000003e20a0a1;
		pIVar2[0xc].interfaceType = 0x3d8888893d40c0c1;
		pIVar2 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar2[0xd].offset = 0x3f8000003db0b0b1;
		pIVar2[0xd].interfaceType = 0x3d8888893d808081;
		pIVar2 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar2[0xe].offset = 0x3f8000003e20a0a1;
		pIVar2[0xe].interfaceType = 0x3f48c8c93f800000;
		pIVar2 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar2[0xf].offset = 0x3f8000003ec0c0c1;
		pIVar2[0xf].interfaceType = 0x3f58d8d93f800000;
		pIVar2 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar2[0x10].offset = 0x3f8000003d909091;
		pIVar2[0x10].interfaceType = 0x3f24a4a53f5ededf;
		pIVar2 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar2[0x11].offset = 0x3e4ccccd3e20c49c;
		pIVar2[0x11].interfaceType = 0x3f48b4393f800000;
		pIVar2 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar2[0x12].offset = 0x3f8000003f0c8c8d;
		pIVar2[0x12].interfaceType = 0x3f56d6d73e74f4f5;
		pIVar2 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar2[0x13].offset = 0x3f8000003e8e8e8f;
		pIVar2[0x13].interfaceType = 0x3f35b5b63f800000;
		pIVar2 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar2[0x14].offset = 0x3f8000003eb8b8b9;
		pIVar2[0x14].interfaceType = 0x3eb8b8b93f800000;
		pIVar2 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar2[0x15].offset = 0x3f8000003f800000;
		pIVar2[0x15].interfaceType = 0x3f29a9aa3eb4b4b5;
		pIVar2 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar2[0x16].offset = 0x3f8000003e9a9a9b;
		pIVar2[0x16].interfaceType = 0x3f49c9ca3f800000;
		pIVar2 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar2[0x17].offset = 0x3f8000003f800000;
		pIVar2[0x17].interfaceType = 0x3f2aaaab3eb8b8b9;
		return;
	}
}

