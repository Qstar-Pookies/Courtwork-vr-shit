// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public enum BoardCallout.Fx // TypeDefIndex: 2564
{
	// Fields
	public int value__; // 0x0
	public const BoardCallout.Fx None = 0;
	public const BoardCallout.Fx Burst = 1;
	public const BoardCallout.Fx BigBurst = 2;
	public const BoardCallout.Fx Warning = 3;
	public const BoardCallout.Fx Confetti = 4;
}

// Namespace: 
public struct BoardCallout.Spec // TypeDefIndex: 2565
{
	// Fields
	public string kicker; // 0x0
	public string title; // 0x8
	public string sub; // 0x10
	public string mark; // 0x18
	public Color color; // 0x20
	public float length; // 0x30
	public BoardCallout.Fx fx; // 0x34
}

// Namespace: 
[CompilerGenerated]
private struct BoardCallout.<>c__DisplayClass63_0 // TypeDefIndex: 2566
{
	// Fields
	public Random rnd; // 0x0
}

// Namespace: SunsetCourt
internal class BoardCallout // TypeDefIndex: 2567
{
	// Fields
	private const float W = 2048;
	private const float H = 1024;
	private const float StripY = 842;
	private const int Bits = 34;
	private readonly RectTransform root; // 0x10
	private readonly RectTransform slide; // 0x18
	private readonly RectTransform content; // 0x20
	private readonly RectTransform strip; // 0x28
	private readonly Image back; // 0x30
	private readonly Image leadEdge; // 0x38
	private readonly Image tailEdge; // 0x40
	private readonly Image rays; // 0x48
	private readonly Image ring; // 0x50
	private readonly Image glow; // 0x58
	private readonly RawImage stripesTop; // 0x60
	private readonly RawImage stripesBottom; // 0x68
	private readonly TextMeshProUGUI kicker; // 0x70
	private readonly TextMeshProUGUI title; // 0x78
	private readonly TextMeshProUGUI titleShadow; // 0x80
	private readonly TextMeshProUGUI sub; // 0x88
	private readonly TextMeshProUGUI mark; // 0x90
	private readonly TextMeshProUGUI clockText; // 0x98
	private readonly TextMeshProUGUI name0; // 0xA0
	private readonly TextMeshProUGUI name1; // 0xA8
	private readonly CanvasGroup kickerFade; // 0xB0
	private readonly CanvasGroup titleFade; // 0xB8
	private readonly CanvasGroup subFade; // 0xC0
	private readonly CanvasGroup markFade; // 0xC8
	private readonly RollNumber score0; // 0xD0
	private readonly RollNumber score1; // 0xD8
	private readonly Image[] bits; // 0xE0
	private readonly Vector2[] bitDir; // 0xE8
	private readonly float[] bitSpeed; // 0xF0
	private readonly float[] bitSpin; // 0xF8
	private readonly List<BoardCallout.Spec> waiting; // 0x100
	private readonly float titleX; // 0x108
	private readonly float titleY; // 0x10C
	private readonly float shadowX; // 0x110
	private readonly float shadowY; // 0x114
	private readonly float subX; // 0x118
	private readonly float subY; // 0x11C
	private readonly float kickerX; // 0x120
	private readonly float kickerY; // 0x124
	private readonly float stripBaseY; // 0x128
	private readonly float slideX; // 0x12C
	private BoardCallout.Spec spec; // 0x130
	private float start; // 0x168
	private bool scoreShown; // 0x16C
	private int next0; // 0x170
	private int next1; // 0x174

	// Properties
	public bool Playing { get; }
	public float EndsAt { get; }

	// Methods

	public bool get_Playing()
	{
		return 0.0 <= this.start;
	}

	public float get_EndsAt()
	{
		bool bVar1;
		float fVar2;
		System_Collections_Generic_List_Enumerator_T__o SStack_70;
		undefined8 uStack_58;
		undefined8 uStack_50;
		undefined8 uStack_48;
		undefined8 uStack_40;
		undefined8 uStack_38;
		undefined8 uStack_30;

		fVar2 = 0.0;
		uStack_30 = 0;
		SStack_70._index = 0;
		SStack_70._version = 0;
		SStack_70._list = 0x0;
		uStack_58 = 0;
		SStack_70._current = 0x0;
		uStack_48 = 0;
		uStack_50 = 0;
		uStack_38 = 0;
		uStack_40 = 0;
		if (0.0 <= this.start) {
			fVar2 = this.start + (this.spec).length;
			System_Collections_Generic_List<BoardCallout_Spec>.GetEnumerator(&SStack_70,this.waiting,null);
			while (bVar1 = System_Collections_Generic_List_Enumerator<BoardCallout_Spec>.MoveNext(&SStack_70,null), bVar1) {
				fVar2 = fVar2 + (float)uStack_30;
			}
			System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(&SStack_70,null);
		}
		return fVar2;
	}

	public void .ctor(Transform page)
	{
		UnityEngine_Color_o c;
		UnityEngine_Color_o c_00;
		bool bVar1;
		Il2CppClass *pIVar2;
		SunsetCourt_BoardArt_c *pSVar3;
		bool bVar4;
		UnityEngine_UI_Image_array *pUVar5;
		UnityEngine_Vector2_array *pUVar6;
		System_Single_array *pSVar7;
		System_Collections_Generic_List_BoardCallout_Spec__o *__this_00;
		UnityEngine_RectTransform_o *pUVar8;
		UnityEngine_GameObject_o *pUVar9;
		UnityEngine_UI_Image_o *pUVar10;
		MethodInfo *pMVar11;
		UnityEngine_Sprite_o *pUVar12;
		TMPro_TMP_FontAsset_o *pTVar13;
		TMPro_TextMeshProUGUI_o *pTVar14;
		UnityEngine_CanvasGroup_o *pUVar15;
		UnityEngine_UI_RawImage_o *pUVar16;
		long lVar17;
		UnityEngine_Component_o *__this_01;
		SunsetCourt_RollNumber_o *pSVar18;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		MethodInfo *in_x4;
		Il2CppRuntimeInterfaceOffsetPair *pIVar19;
		UnityEngine_UI_Image_array **ppUVar20;
		UnityEngine_RectTransform_o **ppUVar21;
		TMPro_TextMeshProUGUI_o **ppTVar22;
		UnityEngine_UI_Image_o **ppUVar23;
		undefined8 uVar24;
		long lVar25;
		long lVar26;
		float fVar27;
		UnityEngine_Color_o c_01;
		UnityEngine_Color_o c_02;
		UnityEngine_Color_o c_03;
		UnityEngine_Quaternion_o UVar28;
		UnityEngine_Color_o c_04;
		UnityEngine_Vector2_o UVar29;
		UnityEngine_Color_o c_05;
		UnityEngine_Color_o c_06;
		UnityEngine_Vector3_o UStack_a0;

		pUVar5 = func_0x02614ff8(UnityEngine_UI_Image___TypeInfo,0x22);
		ppUVar20 = &this.bits;
		*ppUVar20 = pUVar5;
		func_0x02614f88(ppUVar20,pUVar5);
		pUVar6 = func_0x02614ff8(UnityEngine_Vector2___TypeInfo,0x22);
		this.bitDir = pUVar6;
		func_0x02614f88();
		pSVar7 = func_0x02614ff8(float___TypeInfo,0x22);
		this.bitSpeed = pSVar7;
		func_0x02614f88();
		pSVar7 = func_0x02614ff8(float___TypeInfo,0x22);
		this.bitSpin = pSVar7;
		func_0x02614f88();
		__this_00 =  func_0x02615454(System_Collections_Generic_List<BoardCallout_Spec>_TypeInfo);
		System_Collections_Generic_List<BoardCallout_Spec>.ctor(__this_00, Method_System_Collections_Generic_List<BoardCallout_Spec>__ctor__);
		this.waiting = __this_00;
		func_0x02614f88(&this.waiting,__this_00);
		this.start = -1.0;
		System_Object.ctor(this);
		if (*(int *)&SunsetCourt_BoardArt_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pUVar8 = SunsetCourt_BoardArt.Group("Callout",page,0.0,0.0,2048.0,1024.0,method);
		ppUVar21 = &this.root;
		*ppUVar21 = pUVar8;
		func_0x02614f88(ppUVar21,pUVar8);
		if ((*ppUVar21 != null) && (pUVar9 = UnityEngine_Component.get_gameObject(*ppUVar21), pUVar9 != null)) {
			UnityEngine_GameObject.AddComponent<__Canon>(pUVar9,Method_UnityEngine_GameObject_AddComponent<RectMask2D>__);
			pUVar8 = SunsetCourt_BoardArt.Group("Slide",this.root,0.0,0.0,2048.0,1024.0,method);
			ppUVar21 = &this.slide;
			*ppUVar21 = pUVar8;
			func_0x02614f88(ppUVar21,pUVar8);
			if (*ppUVar21 != null) {
				UVar29 = UnityEngine_RectTransform.get_anchoredPosition(*ppUVar21);
				pSVar3 = SunsetCourt_BoardArt_TypeInfo;
				this.slideX = UVar29.x;
				pUVar10 = SunsetCourt_BoardArt.Box(this.slide,"Back", *(pSVar3.interfaceOffsets + 1),-60.0,0.0,2168.0, 1024.0,0.0,0x0,in_x3);
				this.back = pUVar10;
				pMVar11 = func_0x02614f88();
				pUVar8 = this.slide;
				pUVar12 = SunsetCourt_BoardArt.get_Glow(pMVar11);
				c_01.b = 1.0;
				c_01.a = 1.0;
				c_01.r = 1.0;
				c_01.g = 1.0;
				pUVar10 = SunsetCourt_BoardArt.Box(pUVar8,"Glow",c_01,224.0,-260.0,1600.0,1360.0,0.0,pUVar12,in_x3);
				this.glow = pUVar10;
				pMVar11 = func_0x02614f88();
				pUVar8 = this.slide;
				pUVar12 = SunsetCourt_BoardArt.get_Rays(pMVar11);
				c_02.b = 1.0;
				c_02.a = 1.0;
				c_02.r = 1.0;
				c_02.g = 1.0;
				pUVar10 = SunsetCourt_BoardArt.Box(pUVar8,"Rays",c_02,-76.0,-690.0,2200.0,2200.0,0.0,pUVar12,in_x3);
				this.rays = pUVar10;
				pMVar11 = func_0x02614f88();
				pUVar8 = this.slide;
				pUVar12 = SunsetCourt_BoardArt.get_Ring(pMVar11);
				c_03.b = 1.0;
				c_03.a = 1.0;
				c_03.r = 1.0;
				c_03.g = 1.0;
				pUVar10 = SunsetCourt_BoardArt.Box(pUVar8,"Ring",c_03,574.0,-40.0, 900.0,900.0,0.0,pUVar12,in_x3);
				this.ring = pUVar10;
				pMVar11 = func_0x02614f88();
				pUVar8 = this.slide;
				pTVar13 = SunsetCourt_BoardArt.get_Big(pMVar11);
				pMVar11 = 0x202;
				c_05.b = 1.0;
				c_05.a = 1.0;
				c_05.r = 1.0;
				c_05.g = 1.0;
				pTVar14 = SunsetCourt_BoardArt.Txt(pUVar8,"Mark",pTVar13,1000.0, c_05,324.0,-80.0,1400.0,1000.0,0x202,0.0,in_x4);
				ppTVar22 = &this.mark;
				*ppTVar22 = pTVar14;
				func_0x02614f88(ppTVar22,pTVar14);
				if ((*ppTVar22 != null) && (pUVar9 = UnityEngine_Component.get_gameObject(*ppTVar22), pUVar9 != null)) {
					pUVar15 =  UnityEngine_GameObject.AddComponent<__Canon>(pUVar9, Method_UnityEngine_GameObject_AddComponent<CanvasGroup>__);
					this.markFade = pUVar15;
					func_0x02614f88();
					pUVar16 = SunsetCourt_BoardCallout.Stripes(this,"StripesTop",0.0,pTVar13);
					this.stripesTop = pUVar16;
					func_0x02614f88();
					pUVar16 = SunsetCourt_BoardCallout.Stripes(this,"StripesBottom",772.0,pTVar13);
					this.stripesBottom = pUVar16;
					func_0x02614f88();
					pUVar10 = SunsetCourt_BoardArt.Box(this.slide,"Lead edge", * (SunsetCourt_BoardArt_TypeInfo.interfaceOffsets + 6),2058.0,-100.0, 64.0,1224.0,0.0,0x0,pMVar11);
					ppUVar23 = &this.leadEdge;
					*ppUVar23 = pUVar10;
					func_0x02614f88(ppUVar23,pUVar10);
					if (*ppUVar23 != null) {
						pUVar8 = UnityEngine_UI_Graphic.get_rectTransform(*ppUVar23);
						UStack_a0.x = 0.0;
						UStack_a0.y = 0.0;
						UStack_a0.z = -0.15707964;
						UVar28 = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_a0);
						if (pUVar8 != null) {
							UnityEngine_Transform.set_localRotation(pUVar8,UVar28);
							pUVar10 = SunsetCourt_BoardArt.Box(this.slide,"Tail edge", * (SunsetCourt_BoardArt_TypeInfo.interfaceOffsets + 4),-74.0,-100.0,64.0,1224.0,0.0,0x0,pMVar11);
							ppUVar23 = &this.tailEdge;
							*ppUVar23 = pUVar10;
							func_0x02614f88(ppUVar23,pUVar10);
							if (*ppUVar23 != null) {
								pUVar8 = UnityEngine_UI_Graphic.get_rectTransform(*ppUVar23);
								UStack_a0.x = 0.0;
								UStack_a0.y = 0.0;
								UStack_a0.z = -0.15707964;
								UVar28 = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_a0);
								if (pUVar8 != null) {
									UnityEngine_Transform.set_localRotation(pUVar8,UVar28);
									bVar1 = false;
									lVar25 = -0x22;
									lVar26 = 0x20;
									do {
										pUVar5 = *ppUVar20;
										pUVar8 = *ppUVar21;
										if (!bVar1) {
											if (*(int *)&SunsetCourt_UIRetro_TypeInfo.field_0xdc == 0) {
												func_0x02615088();
											}
											bVar1 = true;
										}
										pUVar12 = SunsetCourt_UIRetro.get_SolidStar();
										c_04.b = 1.0;
										c_04.a = 1.0;
										c_04.r = 1.0;
										c_04.g = 1.0;
										pUVar10 = SunsetCourt_BoardArt.Box(pUVar8,"Bit",c_04, 1004.0,390.0,44.0,44.0,0.0,pUVar12,pMVar11);
										if (pUVar5 == null) goto LAB_02921244;
										if ((ulong)(uint)pUVar5.Length <= lVar25 + 0x22U) {
		LAB_02921248:
											ThrowIndexOutOfRangeException();
										}
										*(UnityEngine_UI_Image_o **)((long)pUVar5.m_Items + lVar26 + -0x20) = pUVar10;
										func_0x02614f88((long)pUVar5.m_Items + lVar26 + -0x20,pUVar10);
										pUVar5 = *ppUVar20;
										if (pUVar5 == null) goto LAB_02921244;
										if ((ulong)(uint)pUVar5.Length <= lVar25 + 0x22U) goto LAB_02921248;
										__this_01 = *(UnityEngine_Component_o **)((long)pUVar5.m_Items + lVar26 + -0x20);
										if ((__this_01 == null) || (pUVar9 = UnityEngine_Component.get_gameObject(__this_01), pUVar9 == null)) goto LAB_02921244;
										method_00 = 0x0;
										UnityEngine_GameObject.SetActive(pUVar9,false);
										bVar4 = lVar25 != -1;
										lVar25 = lVar25 + 1;
										lVar26 = lVar26 + 8;
									} while (bVar4);
									pUVar8 = SunsetCourt_BoardArt.Group("Content",this.slide, 0.0,0.0,2048.0,1024.0,method_00);
									ppUVar21 = &this.content;
									*ppUVar21 = pUVar8;
									pMVar11 = func_0x02614f88(ppUVar21,pUVar8);
									pUVar8 = *ppUVar21;
									pTVar13 = SunsetCourt_BoardArt.get_Small(pMVar11);
									pTVar14 = SunsetCourt_BoardArt.Txt(pUVar8,"Kicker",pTVar13,82.0,* (SunsetCourt_BoardArt_TypeInfo.interfaceOffsets + 4), 100.0,74.0,1848.0,110.0,0x202,12.0,in_x4);
									ppTVar22 = &this.kicker;
									*ppTVar22 = pTVar14;
									func_0x02614f88(ppTVar22,pTVar14);
									if (*ppTVar22 != null) {
										pUVar9 = UnityEngine_Component.get_gameObject(*ppTVar22);
										if (pUVar9 != null) {
											pUVar15 =  UnityEngine_GameObject.AddComponent<__Canon>(pUVar9, Method_UnityEngine_GameObject_AddComponent<CanvasGroup>__);
											this.kickerFade = pUVar15;
											pMVar11 = func_0x02614f88();
											pUVar8 = this.content;
											pTVar13 = SunsetCourt_BoardArt.get_Big(pMVar11);
											c_06.b = 0.07;
											c_06.a = 0.72;
											c_06.r = 0.01;
											c_06.g = 0.02;
											pTVar14 = SunsetCourt_BoardArt.Txt(pUVar8,"Title shadow", pTVar13,390.0,c_06,70.0,212.0,1908.0,420.0,0x202,2.0,in_x4);
											this.titleShadow = pTVar14;
											pMVar11 = func_0x02614f88();
											pUVar8 = this.content;
											pTVar13 = SunsetCourt_BoardArt.get_Big(pMVar11);
											pTVar14 = SunsetCourt_BoardArt.Txt(pUVar8,"Title", pTVar13,390.0, * (SunsetCourt_BoardArt_TypeInfo.interfaceOffsets + 4),60.0,198.0,1928.0,420.0,0x202,2.0,in_x4);
											ppTVar22 = &this.title;
											*ppTVar22 = pTVar14;
											func_0x02614f88(ppTVar22,pTVar14);
											if ((*ppTVar22 != null) && (pUVar9 = UnityEngine_Component.get_gameObject(*ppTVar22), pUVar9 != null)) {
												pUVar15 =  UnityEngine_GameObject.AddComponent<__Canon>(pUVar9, Method_UnityEngine_GameObject_AddComponent<CanvasGroup>__);
												this.titleFade = pUVar15;
												pMVar11 = func_0x02614f88();
												pUVar8 = this.content;
												pTVar13 = SunsetCourt_BoardArt.get_Big(pMVar11);
												pMVar11 = 0x202;
												pTVar14 = SunsetCourt_BoardArt.Txt(pUVar8,"Sub", pTVar13,108.0, * (SunsetCourt_BoardArt_TypeInfo.interfaceOffsets + 4), 100.0,640.0,1848.0,130.0,0x202,3.0,in_x4);
												ppTVar22 = &this.sub;
												*ppTVar22 = pTVar14;
												func_0x02614f88(ppTVar22,pTVar14);
												if ((*ppTVar22 != null) && (pUVar9 = UnityEngine_Component.get_gameObject(*ppTVar22), pUVar9 != null)) {
													pUVar15 =  UnityEngine_GameObject.AddComponent<__Canon>(pUVar9,

																										Method_UnityEngine_GameObject_AddComponent<CanvasGroup>__);
													this.subFade = pUVar15;
													func_0x02614f88();
													pUVar8 = SunsetCourt_BoardArt.Group("Strip", this.slide,-60.0,842.0, 2168.0,182.0,pTVar13);
													ppUVar21 = &this.strip;
													*ppUVar21 = pUVar8;
													func_0x02614f88(ppUVar21,pUVar8);
													SunsetCourt_BoardArt.Box(*ppUVar21,"Strip back", * SunsetCourt_BoardArt_TypeInfo.interfaceOffsets,0.0,0.0,2168.0, 182.0,0.0,0x0,pMVar11);
													SunsetCourt_BoardArt.Box(*ppUVar21,"Strip rule", * (SunsetCourt_BoardArt_TypeInfo.interfaceOffsets + 6),0.0,0.0, 2168.0,6.0,0.0,0x0,pMVar11);
													pUVar8 = *ppUVar21;
													if (*(int *)&SunsetCourt_ShotClockBoard_TypeInfo.field_0xdc == 0) {
														func_0x02615088();
													}
													SunsetCourt_BoardArt.Box(pUVar8,"Home chip", * (SunsetCourt_ShotClockBoard_TypeInfo.interfaceOffsets + 8), 100.0,34.0,18.0,120.0,9.0,0x0,pMVar11);
													pUVar10 = SunsetCourt_BoardArt.Box(this.strip, "Away chip", * (SunsetCourt_ShotClockBoard_TypeInfo.interfaceOffsets + 9),2050.0,34.0,18.0,120.0,9.0, 0x0,pMVar11);
													pUVar8 = this.strip;
													pTVar13 = SunsetCourt_BoardArt.get_Big(pUVar10);
													pTVar14 = SunsetCourt_BoardArt.Txt(pUVar8,"Home name",pTVar13,78.0, * (SunsetCourt_ShotClockBoard_TypeInfo.interfaceOffsets + 8),150.0,36.0,460.0,116.0,0x1001,3.0,in_x4);
													this.name0 = pTVar14;
													pMVar11 = func_0x02614f88();
													pUVar8 = this.strip;
													pTVar13 = SunsetCourt_BoardArt.get_Big(pMVar11);
													pMVar11 = 0x1004;
													pTVar14 = SunsetCourt_BoardArt.Txt(pUVar8,"Away name",pTVar13,78.0, * (SunsetCourt_ShotClockBoard_TypeInfo.interfaceOffsets + 9),1558.0,36.0,460.0,116.0,0x1004,3.0,in_x4);
													this.name1 = pTVar14;
													func_0x02614f88();
													pUVar8 = this.strip;
													pIVar19 = SunsetCourt_BoardArt_TypeInfo.interfaceOffsets;
													uVar24 = *(undefined8 *)((long)&pIVar19[4].interfaceType + 4);
													pIVar2 = pIVar19[4].interfaceType;
													fVar27 = *(float *)&pIVar19[4].field_0xc;
													pSVar18 =  func_0x02615454(SunsetCourt_RollNumber_TypeInfo);
													c.b = (float)(int)((ulong)uVar24 >> 0x20);
													c._0_8_ = pIVar2;
													c.a = fVar27;
													SunsetCourt_RollNumber.ctor(pSVar18,pUVar8,"Home score", 640.0,14.0,260.0,160.0,150.0,c,pMVar11);
													this.score0 = pSVar18;
													func_0x02614f88(&this.score0,pSVar18);
													pUVar8 = this.strip;
													pIVar19 = SunsetCourt_BoardArt_TypeInfo.interfaceOffsets;
													uVar24 = *(undefined8 *)((long)&pIVar19[4].interfaceType + 4);
													pIVar2 = pIVar19[4].interfaceType;
													fVar27 = *(float *)&pIVar19[4].field_0xc;
													pSVar18 =  func_0x02615454(SunsetCourt_RollNumber_TypeInfo);
													c_00.b = (float)(int)((ulong)uVar24 >> 0x20);
													c_00._0_8_ = pIVar2;
													c_00.a = fVar27;
													SunsetCourt_RollNumber.ctor(pSVar18,pUVar8,"Away score", 1268.0,14.0,260.0,160.0,150.0,c_00,pMVar11);
													this.score1 = pSVar18;
													pMVar11 = func_0x02614f88(&this.score1,pSVar18);
													pUVar8 = this.strip;
													pTVar13 = SunsetCourt_BoardArt.get_Big(pMVar11);
													pTVar14 = SunsetCourt_BoardArt.Txt(pUVar8,"Clock",pTVar13,104.0, * (SunsetCourt_BoardArt_TypeInfo.interfaceOffsets + 6), 880.0,30.0,408.0,128.0,0x202,0.0,in_x4);
													this.clockText = pTVar14;
													func_0x02614f88(&this.clockText,pTVar14);
													if ((this.title != null) && (pUVar8 = TMPro_TMP_Text.get_rectTransform(this.title), pUVar8 != null)) {
														UVar29 = UnityEngine_RectTransform.get_anchoredPosition(pUVar8);
														this.titleX = UVar29.x;
														if ((this.title != null) && (pUVar8 = TMPro_TMP_Text.get_rectTransform(this.title), pUVar8 != null)) {
															UVar29 = UnityEngine_RectTransform.get_anchoredPosition(pUVar8);
															this.titleY = UVar29.y;
															if ((this.titleShadow != null) && (pUVar8 = TMPro_TMP_Text.get_rectTransform(this.titleShadow), pUVar8 != null)) {
																UVar29 = UnityEngine_RectTransform.get_anchoredPosition(pUVar8);
																this.shadowX = UVar29.x;
																if ((this.titleShadow != null) && (pUVar8 = TMPro_TMP_Text.get_rectTransform(this.titleShadow), pUVar8 != null)) {
																	UVar29 = UnityEngine_RectTransform.get_anchoredPosition(pUVar8);
																	this.shadowY = UVar29.y;
																	if ((this.sub != null) && (pUVar8 = TMPro_TMP_Text.get_rectTransform(this.sub), pUVar8 != null)) {
																		UVar29 = UnityEngine_RectTransform.get_anchoredPosition(pUVar8);
																		this.subX = UVar29.x;
																		if ((this.sub != null) && (pUVar8 = TMPro_TMP_Text.get_rectTransform(this.sub), pUVar8 != null)) {
																			UVar29 = UnityEngine_RectTransform.get_anchoredPosition(pUVar8);
																			this.subY = UVar29.y;
																			if ((this.kicker != null) && (pUVar8 = TMPro_TMP_Text.get_rectTransform(this.kicker), pUVar8 != null)) {
																				UVar29 = UnityEngine_RectTransform.get_anchoredPosition(pUVar8);
																				this.kickerX = UVar29.x;
																				if ((this.kicker != null) && (pUVar8 = TMPro_TMP_Text.get_rectTransform(this.kicker), pUVar8 != null)) {
																					UVar29 = UnityEngine_RectTransform.get_anchoredPosition(pUVar8);
																					this.kickerY = UVar29.y;
																					if (this.strip != null) {
																						UVar29 = UnityEngine_RectTransform.get_anchoredPosition(this.strip);
																						this.stripBaseY = UVar29.y;
																						if ((this.root != null) && (pUVar9 = UnityEngine_Component.get_gameObject( this.root), pUVar9 != null)) {
																							UnityEngine_GameObject.SetActive(pUVar9,false);
																							return;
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
										}
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_02921244:
		ThrowNullReferenceException();
	}

	private RawImage Stripes(string name, float y)
	{
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_UI_RawImage_o *__this_01;
		MethodInfo *method_00;
		UnityEngine_Texture_o *value;
		UnityEngine_RectTransform_o *pUVar1;

		pUVar1 = this.slide;
		if (*(int *)&SunsetCourt_BoardArt_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pUVar1 = SunsetCourt_BoardArt.Group(name,pUVar1,-60.0,y,2168.0,70.0,method);
		if (((pUVar1 != null) && (__this_00 = UnityEngine_Component.get_gameObject(pUVar1), __this_00 != null)) && (__this_01 =  UnityEngine_GameObject.AddComponent<__Canon>(__this_00,  Method_UnityEngine_GameObject_AddComponent<RawImage>__), __this_01 != null)) {
			method_00 =  (*(code *)(__this_01.klass.vtable)._24_get_raycastTarget.method) (__this_01,0,(__this_01.klass.vtable)._25_set_raycastTarget.methodPtr);
			value = SunsetCourt_BoardArt.get_Stripes(method_00);
			UnityEngine_UI_RawImage.set_texture(__this_01,value);
			UnityEngine_UI_RawImage.set_uvRect(__this_01,(UnityEngine_Rect_o)(ZEXT816(0x3f471c7241c0b60b) << 0x40));
			return __this_01;
		}
		ThrowNullReferenceException();
	}

	public void Strip(string home, string away, int s0, int s1, float now)
	{
		int iVar1;
		System_String_o *pSVar2;
		UnityEngine_GameObject_o *__this_00;
		TMPro_TextMeshProUGUI_o *pTVar3;
		SunsetCourt_RollNumber_o *__this_01;
		MethodInfo *method_00;
		bool bVar4;
		MethodInfo *method_01;
		int iStack_34;

		method_01 = (ulong)(uint)s0;
		pTVar3 = this.name0;
		if (pTVar3 != null) {
			(*(code *)(pTVar3.klass.vtable)._63_get_text.method) (pTVar3,home,(pTVar3.klass.vtable)._64_set_text.methodPtr);
			pTVar3 = this.name1;
			if (pTVar3 != null) {
				(*(code *)(pTVar3.klass.vtable)._63_get_text.method) (pTVar3,away,(pTVar3.klass.vtable)._64_set_text.methodPtr);
				this.next0 = s0;
				this.next1 = s1;
				if (0.0 <= this.start) {
					if (this.scoreShown == false) {
						return;
					}
					if (this.score0 != null) {
						SunsetCourt_RollNumber.Set(this.score0,s0,true,now,method_01);
						__this_01 = this.score1;
						if (__this_01 != null) {
							bVar4 = true;
							goto LAB_0292143c;
						}
					}
				}
				else if (this.score0 != null) {
					SunsetCourt_RollNumber.Set(this.score0,s0,false,now,method_01);
					__this_01 = this.score1;
					if (__this_01 != null) {
						bVar4 = false;
		LAB_0292143c:
						iVar1 = __this_01.value;
						if (iVar1 == s1) {
							return;
						}
						iStack_34 = s1;
						if (0.0 <= __this_01.start) {
							SunsetCourt_RollNumber.Finish(__this_01,(ulong)(uint)s1);
						}
						__this_01.value = s1;
						if ((iVar1 == -0x80000000) || (!bVar4)) {
							pTVar3 = __this_01.a;
							pSVar2 = System_Int32.ToString((int)&iStack_34);
							if (pTVar3 != null) {
								(*(code *)(pTVar3.klass.vtable)._63_get_text.method) (pTVar3,pSVar2,(pTVar3.klass.vtable)._64_set_text.methodPtr);
								return;
							}
						}
						else {
							pTVar3 = __this_01.b;
							pSVar2 = System_Int32.ToString((int)&iStack_34);
							if (pTVar3 != null) {
								(*(code *)(pTVar3.klass.vtable)._63_get_text.method) (pTVar3,pSVar2,(pTVar3.klass.vtable)._64_set_text.methodPtr);
								if ((__this_01.b != null) && (__this_00 = UnityEngine_Component.get_gameObject(__this_01.b), __this_00 != null)) {
									UnityEngine_GameObject.SetActive(__this_00,true);
									__this_01.start = now;
									SunsetCourt_RollNumber.Pose(__this_01,0.0,method_00);
									return;
								}
							}
						}
						ThrowNullReferenceException();
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void Clock(string text, Color c)
	{
		TMPro_TextMeshProUGUI_o *pTVar1;
		System_String_o *extraout_x1;
		System_String_o *extraout_x1_00;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;

		fVar7 = c.a;
		fVar5 = c.b;
		fVar3 = c.g;
		pTVar1 = this.clockText;
		if (pTVar1 != null) {
			fVar4 = fVar3;
			fVar6 = fVar5;
			fVar8 = fVar7;
			(*(code *)(pTVar1.klass.vtable)._63_get_text.method) (pTVar1,text,(pTVar1.klass.vtable)._64_set_text.methodPtr);
			pTVar1 = this.clockText;
			text = extraout_x1;
			if (pTVar1 != null) {
				fVar2 = (float)(*(code *)(pTVar1.klass.vtable)._21_unknown.method) (pTVar1,(pTVar1.klass.vtable)._22_get_color.methodPtr);
				fVar2 = fVar2 - c.r;
				if ((fVar8 - fVar7) * (fVar8 - fVar7) + (fVar6 - fVar5) * (fVar6 - fVar5) + fVar2 * fVar2 + (fVar4 - fVar3) * (fVar4 - fVar3) < 9.9999994e-11) {
					return;
				}
				pTVar1 = this.clockText;
				text = extraout_x1_00;
				if (pTVar1 != null) {
					(*(code *)(pTVar1.klass.vtable)._22_get_color.method) (c.r,fVar3,fVar5,fVar7,pTVar1,(pTVar1.klass.vtable)._23_set_color.methodPtr);
					return;
				}
			}
		}
		ThrowNullReferenceException(0,text);
	}

	public void Play(in BoardCallout.Spec s, float now, int old0, int old1)
	{
		int iVar1;
		bool bVar2;
		Il2CppRuntimeInterfaceOffsetPair *pIVar3;
		Il2CppRuntimeInterfaceOffsetPair *pIVar4;
		UnityEngine_GameObject_o *pUVar5;
		UnityEngine_UI_Image_o *pUVar6;
		UnityEngine_UI_RawImage_o *pUVar7;
		TMPro_TextMeshProUGUI_o *pTVar8;
		System_Random_o *__this_00;
		UnityEngine_RectTransform_o *__this_01;
		MethodInfo *extraout_x1;
		UnityEngine_Sprite_o *value;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar9;
		uint uVar10;
		System_Collections_Generic_List_BoardCallout_Spec__o *pSVar11;
		Il2CppRuntimeInterfaceOffsetPair *pIVar12;
		UnityEngine_UI_Image_array *pUVar13;
		Il2CppRuntimeInterfaceOffsetPair *pIVar14;
		UnityEngine_UI_RawImage_o *pUVar15;
		UnityEngine_Vector2_array *pUVar16;
		System_Single_array *pSVar17;
		TMPro_TextMeshProUGUI_o *pTVar18;
		long lVar19;
		uint uVar20;
		long lVar21;
		uint uVar22;
		float fVar23;
		float fVar30;
		Il2CppClass *pIVar24;
		undefined8 uVar25;
		ulong uVar26;
		double dVar27;
		double dVar28;
		ulong uVar29;
		float fVar31;
		System_String_o *pSVar32;
		float fVar34;
		undefined8 uVar33;
		System_String_o *pSVar35;
		System_String_o *pSVar36;
		System_String_o *pSVar37;
		undefined4 uVar38;
		undefined4 uVar39;
		undefined4 uVar40;
		undefined4 uVar41;
		undefined4 uVar43;
		undefined8 uVar42;
		UnityEngine_Vector2_o value_00;
		float fStack_b0;
		float fStack_ac;
		System_Random_o *pSStack_a8;

		pMVar9 = (ulong)(uint)old1;
		pSVar11 = this.waiting;
		if (pSVar11 != null) {
			iVar1 = pSVar11._size;
			pSVar11._size = 0;
			pSVar11._version = pSVar11._version + 1;
			if (0 < iVar1) {
				pMVar9 = 0x0;
				System_Array.Clear(pSVar11._items,0,iVar1);
			}
			if (this.score0 != null) {
				SunsetCourt_RollNumber.Set(this.score0,old0,false,now,pMVar9);
				if (this.score1 != null) {
					SunsetCourt_RollNumber.Set(this.score1,old1,false,now,pMVar9);
					pSVar35 = s.mark;
					pSVar32 = s.sub;
					fVar23 = (s.color).b;
					fVar30 = (s.color).a;
					fVar31 = (s.color).r;
					fVar34 = (s.color).g;
					iVar1 = s.fx;
					pSVar37 = s.title;
					pSVar36 = s.kicker;
					pSStack_a8 = 0x0;
					(this.spec).length = s.length;
					(this.spec).fx = iVar1;
					(this.spec).mark = pSVar35;
					(this.spec).sub = pSVar32;
					(this.spec).color.b = fVar23;
					(this.spec).color.a = fVar30;
					(this.spec).color.r = fVar31;
					(this.spec).color.g = fVar34;
					(this.spec).title = pSVar37;
					(this.spec).kicker = pSVar36;
					func_0x02614f88(&this.spec,0);
					this.start = now;
					this.scoreShown = false;
					if ((this.root != null) && (pUVar5 = UnityEngine_Component.get_gameObject(this.root), pUVar5 != null)) {
						UnityEngine_GameObject.SetActive(pUVar5,true);
						uVar41 = (s.color).r;
						uVar43 = (s.color).g;
						uVar39 = (s.color).b;
						uVar40 = (s.color).a;
						if (*(int *)&SunsetCourt_BoardArt_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						pIVar12 = SunsetCourt_BoardArt_TypeInfo.interfaceOffsets;
						fVar23 = (float)uVar41 - SUB84(pIVar12[6].interfaceType,0);
						fVar30 = (float)uVar43 - (float)((ulong)pIVar12[6].interfaceType >> 0x20);
						fVar31 = (float)uVar39 - (float)*(undefined8 *)&pIVar12[6].offset;
						fVar34 = (float)uVar40 - (float)((ulong)*(undefined8 *)&pIVar12[6].offset >> 0x20);
						fVar23 = fVar34 * fVar34 + fVar31 * fVar31 + fVar23 * fVar23 + fVar30 * fVar30;
						if (9.9999994e-11 <= fVar23) {
							uVar42._0_4_ = (s.color).r;
							uVar42._4_4_ = (s.color).g;
							fVar31 = (s.color).b;
							pIVar24 =  CONCAT44((float)uVar42._4_4_ + (0.0 - (float)uVar42._4_4_) * 0.62, (float)(undefined4)uVar42 + (0.0 - (float)(undefined4)uVar42) * 0.62);
							fVar30 = fVar31 + (0.0 - fVar31) * 0.62;
						}
						else {
							pIVar24 = pIVar12[1].interfaceType;
							fVar30 = (float)pIVar12[1].offset;
							uVar42._0_4_ = (s.color).r;
							uVar42._4_4_ = (s.color).g;
							fVar31 = (s.color).b;
						}
						pUVar6 = this.back;
						if (pUVar6 != null) {
							(*(code *)(pUVar6.klass.vtable)._22_get_color.method) (pIVar24,(ulong)pIVar24 >> 0x20,fVar30,0x3f800000,pUVar6, (pUVar6.klass.vtable)._23_set_color.methodPtr);
							pUVar6 = this.glow;
							if (pUVar6 != null) {
								(*(code *)(pUVar6.klass.vtable)._22_get_color.method) ((s.color).r,(s.color).g,(s.color).b, *(undefined4 *)(&UNK_01108490 /* constant table: float[] {0.85, 0.3, 6, 0.4} or int[] {1062836634, 1050253722, 1086324736, 1053609165} */ + (ulong)(fVar23 < 9.9999994e-11) * 4),pUVar6,(pUVar6.klass.vtable)._23_set_color.methodPtr);
								pUVar6 = this.rays;
								if (pUVar6 != null) {
									uVar25 = NEON_fmov(0x3f800000,4);
									uVar33 = NEON_fmov(0x3e800000,4);
									fVar23 = (float)((ulong)uVar42 >> 0x20);
									fVar23 = fVar23 + ((float)((ulong)uVar25 >> 0x20) - fVar23) * (float)((ulong)uVar33 >> 0x20);
									uVar26 = CONCAT44(fVar23,(float)uVar42 + ((float)uVar25 - (float)uVar42) * (float)uVar33);
									fVar31 = fVar31 + (1.0 - fVar31) * 0.25;
									(*(code *)(pUVar6.klass.vtable)._22_get_color.method) (uVar26,fVar23,fVar31, *(undefined4 *)(&UNK_01108b88 /* constant table: float[] {0.24, 0.42, -0.018, 0.018} or int[] {1047904911, 1054280253, -1131187012, 1016296636} */ + (ulong)(s.fx == 2) * 4),pUVar6, (pUVar6.klass.vtable)._23_set_color.methodPtr);
									if (this.rays != null) {
										pUVar5 = UnityEngine_Component.get_gameObject(this.rays);
										iVar1 = s.fx;
										if (pUVar5 != null) {
											UnityEngine_GameObject.SetActive(pUVar5,iVar1 == 1 || (iVar1 == 2 || iVar1 == 4));
											if ((this.ring != null) && (pUVar5 = UnityEngine_Component.get_gameObject(this.ring), pUVar5 != null)) {
												UnityEngine_GameObject.SetActive(pUVar5,s.fx != 0);
												if (this.stripesTop != null) {
													iVar1 = s.fx;
													pUVar5 = UnityEngine_Component.get_gameObject(this.stripesTop);
													if (pUVar5 != null) {
														UnityEngine_GameObject.SetActive(pUVar5,iVar1 == 3);
														if ((this.stripesBottom != null) && (pUVar5 = UnityEngine_Component.get_gameObject(this.stripesBottom), pUVar5 != null)) {
															UnityEngine_GameObject.SetActive(pUVar5,iVar1 == 3);
															pUVar7 = this.stripesBottom;
															if (pUVar7 != null) {
																pUVar15 = this.stripesTop;
																(*(code *)(pUVar7.klass.vtable)._22_get_color.method) (uVar26,fVar23,fVar31,0x3f59999a,pUVar7, (pUVar7.klass.vtable)._23_set_color.methodPtr);
																if (pUVar15 != null) {
																	(*(code *)(pUVar15.klass.vtable)._22_get_color.method) (uVar26,fVar23,fVar31,0x3f59999a,pUVar15, (pUVar15.klass.vtable)._23_set_color.methodPtr);
																	pTVar8 = this.kicker;
																	if (pTVar8 != null) {
																		pSVar32 = "";
																		if (s.kicker != null) {
																			pSVar32 = s.kicker;
																		}
																		(*(code *)(pTVar8.klass.vtable)._63_get_text.method) (pTVar8,pSVar32, (pTVar8.klass.vtable)._64_set_text.methodPtr);
																		pTVar8 = this.titleShadow;
																		pSVar32 = "";
																		if (s.title != null) {
																			pSVar32 = s.title;
																		}
																		if (pTVar8 != null) {
																			pTVar18 = this.title;
																			(*(code *)(pTVar8.klass.vtable)._63_get_text.method) (pTVar8,pSVar32, (pTVar8.klass.vtable)._64_set_text.methodPtr);
																			if (pTVar18 != null) {
																				(*(code *)(pTVar18.klass.vtable)._63_get_text.method) (pTVar18,pSVar32, (pTVar18.klass.vtable)._64_set_text.methodPtr);
																				pTVar8 = this.sub;
																				if (pTVar8 != null) {
																					pSVar32 = "";
																					if (s.sub != null) {
																						pSVar32 = s.sub;
																					}
																					(*(code *)(pTVar8.klass.vtable)._63_get_text.method) (pTVar8,pSVar32, (pTVar8.klass.vtable)._64_set_text.methodPtr);
																					pTVar8 = this.mark;
																					if (pTVar8 != null) {
																						pSVar32 = "";
																						if (s.mark != null) {
																							pSVar32 = s.mark;
																						}
																						(*(code *)(pTVar8.klass.vtable)._63_get_text.method) (pTVar8,pSVar32, (pTVar8.klass.vtable)._64_set_text.methodPtr);
																						iVar1 = s.fx;
																						uVar10 = 0x22;
																						if (((iVar1 != 2) && (iVar1 != 4)) && (uVar10 = 0xe, iVar1 != 1)) {
																							uVar10 = 0;
																						}
																						__this_00 =  func_0x02615454(System_Random_TypeInfo);
																						System_Random.ctor(__this_00,(int)(now * 1000.0));
																						pSStack_a8 = __this_00;
																						func_0x02614f88(&pSStack_a8,__this_00);
																						lVar19 = 0;
																						lVar21 = 0;
																						uVar22 = 0;
																						bVar2 = false;
																						while (pUVar13 = this.bits, pUVar13 != null) {
																							uVar20 = (uint)lVar21;
																							if ((uint)pUVar13.Length <= uVar20) goto LAB_02921e14;
																							if ((pUVar13[lVar21] == null) || (pUVar5 = UnityEngine_Component.get_gameObject( pUVar13[lVar21]), pUVar5 == null)) break;
																							UnityEngine_GameObject.SetActive(pUVar5,uVar20 < uVar10);
																							pMVar9 = extraout_x1;
																							if (uVar20 < uVar10) {
																								if (pSStack_a8 == null) break;
																								dVar27 = (double)(*(code *)(pSStack_a8.klass.vtable) ._7_Next.method) (pSStack_a8, (pSStack_a8.klass.vtable)._8_NextDouble.methodPtr);
																								pUVar16 = this.bitDir;
																								if (s.fx == 4) {
																									if ((pSStack_a8 == null) || (dVar27 = (double)(*(code *)(pSStack_a8.klass. vtable)._7_Next. method)(pSStack_a8, (pSStack_a8. klass. vtable)._8_NextDouble.methodPtr), pSStack_a8 == null)) break;
																									dVar28 = (double)(*(code *)(pSStack_a8.klass. vtable)._7_Next.method) (pSStack_a8, (pSStack_a8.klass. vtable)._8_NextDouble. methodPtr);
																									fVar34 = (float)dVar28;
																									fVar30 = (float)dVar27;
																								}
																								else {
																									fVar30 = (((float)dVar27 * 0.8 + (float)(int)uVar20) / (float)uVar10) * 3.1415927;
																									func_0x05c33a10(fVar30 + fVar30,&fStack_ac, &fStack_b0);
																									fVar34 = fStack_ac * 0.62;
																									fVar30 = fStack_b0;
																								}
																								if (pUVar16 == null) break;
																								if ((uint)pUVar16.Length <= uVar20) {
		LAB_02921e14:
																									ThrowIndexOutOfRangeException();
																								}
																								*(float *)((long)&pUVar16[0].x + lVar19) = fVar30;
																								*(float *)((long)&pUVar16[0].y + lVar19) = fVar34;
																								if (pSStack_a8 == null) break;
																								pSVar17 = this.bitSpeed;
																								dVar27 = (double)(*(code *)(pSStack_a8.klass.vtable) ._7_Next.method) (pSStack_a8, (pSStack_a8.klass.vtable)._8_NextDouble.methodPtr);
																								if (pSVar17 == null) break;
																								if ((uint)pSVar17.Length <= uVar20) goto LAB_02921e14;
																								pSVar17[lVar21] = (float)dVar27 * 0.65 + 0.55;
																								if (pSStack_a8 == null) break;
																								pSVar17 = this.bitSpin;
																								dVar27 = (double)(*(code *)(pSStack_a8.klass.vtable) ._7_Next.method) (pSStack_a8, (pSStack_a8.klass.vtable)._8_NextDouble.methodPtr);
																								if (pSVar17 == null) break;
																								if ((uint)pSVar17.Length <= uVar20) goto LAB_02921e14;
																								pSVar17[lVar21] = ((float)dVar27 + -0.5) * 720.0;
																								if (s.fx == 4) {
																									if (pSStack_a8 == null) break;
																									fVar30 = 20.0;
																									fVar34 = 26.0;
																								}
																								else {
																									if (pSStack_a8 == null) break;
																									fVar30 = 30.0;
																									fVar34 = 52.0;
																								}
																								dVar27 = (double)(*(code *)(pSStack_a8.klass.vtable) ._7_Next.method) (pSStack_a8, (pSStack_a8.klass.vtable)._8_NextDouble.methodPtr);
																								pUVar13 = this.bits;
																								if (pUVar13 == null) break;
																								if ((uint)pUVar13.Length <= uVar20) goto LAB_02921e14;
																								if ((pUVar13[lVar21] == null) || (__this_01 = UnityEngine_UI_Graphic.get_rectTransform( pUVar13[lVar21]), __this_01 == null)) break;
																								value_00.x = fVar34 * (float)dVar27 + fVar30;
																								fVar30 = value_00.x * 0.55;
																								if (s.fx != 4) {
																									fVar30 = value_00.x;
																								}
																								value_00.y = fVar30;
																								UnityEngine_RectTransform.set_sizeDelta(__this_01,value_00);
																								pUVar13 = this.bits;
																								if (pUVar13 == null) break;
																								if ((uint)pUVar13.Length <= uVar20) goto LAB_02921e14;
																								pUVar6 = pUVar13[lVar21];
																								if (s.fx == 4) {
																									value = 0x0;
																								}
																								else {
																									if (!bVar2) {
																										if (*(int *)&SunsetCourt_UIRetro_TypeInfo. field_0xdc == 0) {
																											func_0x02615088();
																										}
																										bVar2 = true;
																									}
																									value = SunsetCourt_UIRetro.get_SolidStar();
																								}
																								if (pUVar6 == null) break;
																								UnityEngine_UI_Image.set_sprite(pUVar6,value);
																								pUVar13 = this.bits;
																								if (pUVar13 == null) break;
																								if ((uint)pUVar13.Length <= uVar20) goto LAB_02921e14;
																								iVar1 = uVar20 + (uVar22 / 3) * -3;
																								if (iVar1 == 0) {
																									pIVar14 = SunsetCourt_BoardArt_TypeInfo. interfaceOffsets;
																									pIVar12 = pIVar14 + 6;
																									pIVar3 = pIVar14 + 6;
																									pIVar4 = pIVar14 + 6;
																									pIVar14 = pIVar14 + 6;
		LAB_02921d90:
																									uVar29 = (ulong)*(uint *)&pIVar12.interfaceType;
																									fVar30 = *(float *)((long)&pIVar3.interfaceType + 4);
																									fVar34 = (float)pIVar4.offset;
																									uVar38 = *(undefined4 *)&pIVar14.field_0xc;
																								}
																								else {
																									uVar38 = 0x3f800000;
																									uVar29 = uVar26;
																									fVar30 = fVar23;
																									fVar34 = fVar31;
																									if (iVar1 == 1) {
																										pIVar14 = SunsetCourt_BoardArt_TypeInfo. interfaceOffsets;
																										pIVar12 = pIVar14 + 4;
																										pIVar3 = pIVar14 + 4;
																										pIVar4 = pIVar14 + 4;
																										pIVar14 = pIVar14 + 4;
																										goto LAB_02921d90;
																									}
																								}
																								pUVar6 = pUVar13[lVar21];
																								if (pUVar6 == null) break;
																								(*(code *)(pUVar6.klass.vtable)._22_get_color.method)(uVar29,fVar30,fVar34,uVar38,pUVar6, (pUVar6.klass.vtable)._23_set_color.methodPtr);
																								pMVar9 = extraout_x1_00;
																							}
																							lVar21 = lVar21 + 1;
																							uVar22 = uVar22 + 1;
																							lVar19 = lVar19 + 8;
																							if ((int)lVar21 == 0x22) {
																								SunsetCourt_BoardCallout.Pose(this,0.0,now,pMVar9);
																								return;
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
											}
										}
									}
								}
							}
						}
					}
					ThrowNullReferenceException();
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void Then(in BoardCallout.Spec s, float now)
	{
		int iVar1;
		bool bVar2;
		Il2CppRuntimeInterfaceOffsetPair *pIVar3;
		Il2CppRuntimeInterfaceOffsetPair *pIVar4;
		float fVar5;
		UnityEngine_GameObject_o *pUVar6;
		UnityEngine_UI_Image_o *pUVar7;
		UnityEngine_UI_RawImage_o *pUVar8;
		TMPro_TextMeshProUGUI_o *pTVar9;
		System_Random_o *__this_00;
		UnityEngine_RectTransform_o *__this_01;
		System_Collections_Generic_List_BoardCallout_Spec__o *__this_02;
		MethodInfo *extraout_x1;
		UnityEngine_Sprite_o *value;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar10;
		MethodInfo *in_x3;
		uint uVar11;
		Il2CppRuntimeInterfaceOffsetPair *pIVar12;
		UnityEngine_UI_Image_array *pUVar13;
		SunsetCourt_BoardCallout_Spec_array *pSVar14;
		Il2CppRuntimeInterfaceOffsetPair *pIVar15;
		UnityEngine_UI_RawImage_o *pUVar16;
		UnityEngine_Vector2_array *pUVar17;
		System_Single_array *pSVar18;
		TMPro_TextMeshProUGUI_o *pTVar19;
		long lVar20;
		uint uVar21;
		long lVar22;
		uint uVar23;
		float fVar24;
		float fVar31;
		Il2CppClass *pIVar25;
		undefined8 uVar26;
		ulong uVar27;
		double dVar28;
		double dVar29;
		ulong uVar30;
		float fVar32;
		System_String_o *pSVar33;
		float fVar35;
		undefined8 uVar34;
		System_String_o *pSVar36;
		System_String_o *pSVar37;
		System_String_o *pSVar38;
		undefined4 uVar39;
		undefined4 uVar40;
		undefined4 uVar41;
		undefined4 uVar42;
		undefined4 uVar44;
		undefined8 uVar43;
		UnityEngine_Vector2_o value_00;
		undefined8 uStack_b0;
		System_Random_o *pSStack_a8;

		pMVar10 = Method_System_Collections_Generic_List<BoardCallout_Spec>_Add__;
		if (0.0 <= this.start) {
			__this_02 = this.waiting;
			if (__this_02 != null) {
				uVar11 = __this_02._size;
				if ((int)uVar11 < 2) {
					pSStack_a8 = s.title;
					uStack_b0 = s.kicker;
					pSVar36 = s.mark;
					pSVar33 = s.sub;
					fVar5 = s.length;
					iVar1 = s.fx;
					fVar24 = (s.color).b;
					fVar31 = (s.color).a;
					fVar32 = (s.color).r;
					fVar35 = (s.color).g;
					pSVar14 = __this_02._items;
					__this_02._version = __this_02._version + 1;
					if (pSVar14 == null) goto LAB_02921f8c;
					if (uVar11 < (uint)pSVar14.Length) {
						__this_02._size = uVar11 + 1;
						pSVar14[(int)uVar11].title = pSStack_a8;
						pSVar14[(int)uVar11].kicker = uStack_b0;
						pSVar14[(int)uVar11].mark = pSVar36;
						pSVar14[(int)uVar11].sub = pSVar33;
						pSVar14[(int)uVar11].color.b = fVar24;
						pSVar14[(int)uVar11].color.a = fVar31;
						pSVar14[(int)uVar11].color.r = fVar32;
						pSVar14[(int)uVar11].color.g = fVar35;
						pSVar14[(int)uVar11].length = fVar5;
						pSVar14[(int)uVar11].fx = iVar1;
						func_0x02614f88(pSVar14.m_Items + (int)uVar11,0);
					}
					else {
						System_Collections_Generic_List<BoardCallout_Spec>.AddWithResize(__this_02,&stack0xffffffffffffff90, *(MethodInfo_35F02AC **)(*(long *)(pMVar10 + 0x38) + 0x58));
					}
				}
				return;
			}
		}
		else if (this.score0 != null) {
			SunsetCourt_RollNumber.Set(this.score0,this.next0,false,now,in_x3);
			if (this.score1 != null) {
				SunsetCourt_RollNumber.Set(this.score1,this.next1,false,now,in_x3);
				pSVar36 = s.mark;
				pSVar33 = s.sub;
				fVar24 = (s.color).b;
				fVar31 = (s.color).a;
				fVar32 = (s.color).r;
				fVar35 = (s.color).g;
				iVar1 = s.fx;
				pSVar38 = s.title;
				pSVar37 = s.kicker;
				pSStack_a8 = 0x0;
				(this.spec).length = s.length;
				(this.spec).fx = iVar1;
				(this.spec).mark = pSVar36;
				(this.spec).sub = pSVar33;
				(this.spec).color.b = fVar24;
				(this.spec).color.a = fVar31;
				(this.spec).color.r = fVar32;
				(this.spec).color.g = fVar35;
				(this.spec).title = pSVar38;
				(this.spec).kicker = pSVar37;
				func_0x02614f88(&this.spec,0);
				this.start = now;
				this.scoreShown = false;
				if ((this.root != null) && (pUVar6 = UnityEngine_Component.get_gameObject(this.root), pUVar6 != null)) {
					UnityEngine_GameObject.SetActive(pUVar6,true);
					uVar42 = (s.color).r;
					uVar44 = (s.color).g;
					uVar40 = (s.color).b;
					uVar41 = (s.color).a;
					if (*(int *)&SunsetCourt_BoardArt_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					pIVar12 = SunsetCourt_BoardArt_TypeInfo.interfaceOffsets;
					fVar24 = (float)uVar42 - SUB84(pIVar12[6].interfaceType,0);
					fVar31 = (float)uVar44 - (float)((ulong)pIVar12[6].interfaceType >> 0x20);
					fVar32 = (float)uVar40 - (float)*(undefined8 *)&pIVar12[6].offset;
					fVar35 = (float)uVar41 - (float)((ulong)*(undefined8 *)&pIVar12[6].offset >> 0x20);
					fVar24 = fVar35 * fVar35 + fVar32 * fVar32 + fVar24 * fVar24 + fVar31 * fVar31;
					if (9.9999994e-11 <= fVar24) {
						uVar43._0_4_ = (s.color).r;
						uVar43._4_4_ = (s.color).g;
						fVar32 = (s.color).b;
						pIVar25 =  CONCAT44((float)uVar43._4_4_ + (0.0 - (float)uVar43._4_4_) * 0.62, (float)(undefined4)uVar43 + (0.0 - (float)(undefined4)uVar43) * 0.62);
						fVar31 = fVar32 + (0.0 - fVar32) * 0.62;
					}
					else {
						pIVar25 = pIVar12[1].interfaceType;
						fVar31 = (float)pIVar12[1].offset;
						uVar43._0_4_ = (s.color).r;
						uVar43._4_4_ = (s.color).g;
						fVar32 = (s.color).b;
					}
					pUVar7 = this.back;
					if (pUVar7 != null) {
						(*(code *)(pUVar7.klass.vtable)._22_get_color.method) (pIVar25,(ulong)pIVar25 >> 0x20,fVar31,0x3f800000,pUVar7, (pUVar7.klass.vtable)._23_set_color.methodPtr);
						pUVar7 = this.glow;
						if (pUVar7 != null) {
							(*(code *)(pUVar7.klass.vtable)._22_get_color.method) ((s.color).r,(s.color).g,(s.color).b, *(undefined4 *)(&UNK_01108490 /* constant table: float[] {0.85, 0.3, 6, 0.4} or int[] {1062836634, 1050253722, 1086324736, 1053609165} */ + (ulong)(fVar24 < 9.9999994e-11) * 4),pUVar7, (pUVar7.klass.vtable)._23_set_color.methodPtr);
							pUVar7 = this.rays;
							if (pUVar7 != null) {
								uVar26 = NEON_fmov(0x3f800000,4);
								uVar34 = NEON_fmov(0x3e800000,4);
								fVar24 = (float)((ulong)uVar43 >> 0x20);
								fVar24 = fVar24 + ((float)((ulong)uVar26 >> 0x20) - fVar24) * (float)((ulong)uVar34 >> 0x20);
								uVar27 = CONCAT44(fVar24,(float)uVar43 + ((float)uVar26 - (float)uVar43) * (float)uVar34);
								fVar32 = fVar32 + (1.0 - fVar32) * 0.25;
								(*(code *)(pUVar7.klass.vtable)._22_get_color.method) (uVar27,fVar24,fVar32, *(undefined4 *)(&UNK_01108b88 /* constant table: float[] {0.24, 0.42, -0.018, 0.018} or int[] {1047904911, 1054280253, -1131187012, 1016296636} */ + (ulong)(s.fx == 2) * 4),pUVar7, (pUVar7.klass.vtable)._23_set_color.methodPtr);
								if (this.rays != null) {
									pUVar6 = UnityEngine_Component.get_gameObject(this.rays);
									iVar1 = s.fx;
									if (pUVar6 != null) {
										UnityEngine_GameObject.SetActive(pUVar6,iVar1 == 1 || (iVar1 == 2 || iVar1 == 4));
										if ((this.ring != null) && (pUVar6 = UnityEngine_Component.get_gameObject(this.ring), pUVar6 != null)) {
											UnityEngine_GameObject.SetActive(pUVar6,s.fx != 0);
											if (this.stripesTop != null) {
												iVar1 = s.fx;
												pUVar6 = UnityEngine_Component.get_gameObject(this.stripesTop);
												if (pUVar6 != null) {
													UnityEngine_GameObject.SetActive(pUVar6,iVar1 == 3);
													if ((this.stripesBottom != null) && (pUVar6 = UnityEngine_Component.get_gameObject(this.stripesBottom), pUVar6 != null)) {
														UnityEngine_GameObject.SetActive(pUVar6,iVar1 == 3);
														pUVar8 = this.stripesBottom;
														if (pUVar8 != null) {
															pUVar16 = this.stripesTop;
															(*(code *)(pUVar8.klass.vtable)._22_get_color.method) (uVar27,fVar24,fVar32,0x3f59999a,pUVar8, (pUVar8.klass.vtable)._23_set_color.methodPtr);
															if (pUVar16 != null) {
																(*(code *)(pUVar16.klass.vtable)._22_get_color.method) (uVar27,fVar24,fVar32,0x3f59999a,pUVar16, (pUVar16.klass.vtable)._23_set_color.methodPtr);
																pTVar9 = this.kicker;
																if (pTVar9 != null) {
																	pSVar33 = "";
																	if (s.kicker != null) {
																		pSVar33 = s.kicker;
																	}
																	(*(code *)(pTVar9.klass.vtable)._63_get_text.method) (pTVar9,pSVar33, (pTVar9.klass.vtable)._64_set_text.methodPtr);
																	pTVar9 = this.titleShadow;
																	pSVar33 = "";
																	if (s.title != null) {
																		pSVar33 = s.title;
																	}
																	if (pTVar9 != null) {
																		pTVar19 = this.title;
																		(*(code *)(pTVar9.klass.vtable)._63_get_text.method) (pTVar9,pSVar33, (pTVar9.klass.vtable)._64_set_text.methodPtr);
																		if (pTVar19 != null) {
																			(*(code *)(pTVar19.klass.vtable)._63_get_text.method) (pTVar19,pSVar33, (pTVar19.klass.vtable)._64_set_text.methodPtr);
																			pTVar9 = this.sub;
																			if (pTVar9 != null) {
																				pSVar33 = "";
																				if (s.sub != null) {
																					pSVar33 = s.sub;
																				}
																				(*(code *)(pTVar9.klass.vtable)._63_get_text.method) (pTVar9,pSVar33, (pTVar9.klass.vtable)._64_set_text.methodPtr);
																				pTVar9 = this.mark;
																				if (pTVar9 != null) {
																					pSVar33 = "";
																					if (s.mark != null) {
																						pSVar33 = s.mark;
																					}
																					(*(code *)(pTVar9.klass.vtable)._63_get_text.method) (pTVar9,pSVar33, (pTVar9.klass.vtable)._64_set_text.methodPtr);
																					iVar1 = s.fx;
																					uVar11 = 0x22;
																					if (((iVar1 != 2) && (iVar1 != 4)) && (uVar11 = 0xe, iVar1 != 1)) {
																						uVar11 = 0;
																					}
																					__this_00 =  func_0x02615454(System_Random_TypeInfo);
																					System_Random.ctor(__this_00,(int)(now * 1000.0));
																					pSStack_a8 = __this_00;
																					func_0x02614f88(&pSStack_a8,__this_00);
																					lVar20 = 0;
																					lVar22 = 0;
																					uVar23 = 0;
																					bVar2 = false;
																					while (pUVar13 = this.bits, pUVar13 != null) {
																						uVar21 = (uint)lVar22;
																						if ((uint)pUVar13.Length <= uVar21) goto LAB_02921e14;
																						if ((pUVar13[lVar22] == null) || (pUVar6 = UnityEngine_Component.get_gameObject( pUVar13[lVar22]), pUVar6 == null)) break;
																						UnityEngine_GameObject.SetActive(pUVar6,uVar21 < uVar11);
																						pMVar10 = extraout_x1;
																						if (uVar21 < uVar11) {
																							if (pSStack_a8 == null) break;
																							dVar28 = (double)(*(code *)(pSStack_a8.klass.vtable). _7_Next.method) (pSStack_a8, (pSStack_a8.klass.vtable). _8_NextDouble.methodPtr);
																							pUVar17 = this.bitDir;
																							if (s.fx == 4) {
																								if ((pSStack_a8 == null) || (dVar28 = (double)(*(code *)(pSStack_a8.klass. vtable)._7_Next.method) (pSStack_a8, (pSStack_a8.klass. vtable)._8_NextDouble. methodPtr), pSStack_a8 == null)) break;
																								dVar29 = (double)(*(code *)(pSStack_a8.klass.vtable) ._7_Next.method) (pSStack_a8, (pSStack_a8.klass.vtable)._8_NextDouble.methodPtr);
																								fVar35 = (float)dVar29;
																								fVar31 = (float)dVar28;
																							}
																							else {
																								fVar31 = (((float)dVar28 * 0.8 + (float)(int)uVar21) / (float)uVar11) * 3.1415927;
																								func_0x05c33a10(fVar31 + fVar31,(long)&uStack_b0 + 4, &uStack_b0);
																								fVar35 = uStack_b0._4_4_ * 0.62;
																								fVar31 = (float)uStack_b0;
																							}
																							if (pUVar17 == null) break;
																							if ((uint)pUVar17.Length <= uVar21) {
		LAB_02921e14:
																								ThrowIndexOutOfRangeException();
																							}
																							*(float *)((long)&pUVar17[0].x + lVar20) = fVar31;
																							*(float *)((long)&pUVar17[0].y + lVar20) = fVar35;
																							if (pSStack_a8 == null) break;
																							pSVar18 = this.bitSpeed;
																							dVar28 = (double)(*(code *)(pSStack_a8.klass.vtable). _7_Next.method) (pSStack_a8, (pSStack_a8.klass.vtable). _8_NextDouble.methodPtr);
																							if (pSVar18 == null) break;
																							if ((uint)pSVar18.Length <= uVar21) goto LAB_02921e14;
																							pSVar18[lVar22] = (float)dVar28 * 0.65 + 0.55;
																							if (pSStack_a8 == null) break;
																							pSVar18 = this.bitSpin;
																							dVar28 = (double)(*(code *)(pSStack_a8.klass.vtable). _7_Next.method) (pSStack_a8, (pSStack_a8.klass.vtable). _8_NextDouble.methodPtr);
																							if (pSVar18 == null) break;
																							if ((uint)pSVar18.Length <= uVar21) goto LAB_02921e14;
																							pSVar18[lVar22] = ((float)dVar28 + -0.5) * 720.0;
																							if (s.fx == 4) {
																								if (pSStack_a8 == null) break;
																								fVar31 = 20.0;
																								fVar35 = 26.0;
																							}
																							else {
																								if (pSStack_a8 == null) break;
																								fVar31 = 30.0;
																								fVar35 = 52.0;
																							}
																							dVar28 = (double)(*(code *)(pSStack_a8.klass.vtable). _7_Next.method) (pSStack_a8, (pSStack_a8.klass.vtable). _8_NextDouble.methodPtr);
																							pUVar13 = this.bits;
																							if (pUVar13 == null) break;
																							if ((uint)pUVar13.Length <= uVar21) goto LAB_02921e14;
																							if ((pUVar13[lVar22] == null) || (__this_01 = UnityEngine_UI_Graphic.get_rectTransform( pUVar13[lVar22]), __this_01 == null)) break;
																							value_00.x = fVar35 * (float)dVar28 + fVar31;
																							fVar31 = value_00.x * 0.55;
																							if (s.fx != 4) {
																								fVar31 = value_00.x;
																							}
																							value_00.y = fVar31;
																							UnityEngine_RectTransform.set_sizeDelta(__this_01,value_00);
																							pUVar13 = this.bits;
																							if (pUVar13 == null) break;
																							if ((uint)pUVar13.Length <= uVar21) goto LAB_02921e14;
																							pUVar7 = pUVar13[lVar22];
																							if (s.fx == 4) {
																								value = 0x0;
																							}
																							else {
																								if (!bVar2) {
																									if (*(int *)&SunsetCourt_UIRetro_TypeInfo. field_0xdc == 0) {
																										func_0x02615088();
																									}
																									bVar2 = true;
																								}
																								value = SunsetCourt_UIRetro.get_SolidStar();
																							}
																							if (pUVar7 == null) break;
																							UnityEngine_UI_Image.set_sprite(pUVar7,value);
																							pUVar13 = this.bits;
																							if (pUVar13 == null) break;
																							if ((uint)pUVar13.Length <= uVar21) goto LAB_02921e14;
																							iVar1 = uVar21 + (uVar23 / 3) * -3;
																							if (iVar1 == 0) {
																								pIVar15 = SunsetCourt_BoardArt_TypeInfo. interfaceOffsets;
																								pIVar12 = pIVar15 + 6;
																								pIVar3 = pIVar15 + 6;
																								pIVar4 = pIVar15 + 6;
																								pIVar15 = pIVar15 + 6;
		LAB_02921d90:
																								uVar30 = (ulong)*(uint *)&pIVar12.interfaceType;
																								fVar31 = *(float *)((long)&pIVar3.interfaceType + 4);
																								fVar35 = (float)pIVar4.offset;
																								uVar39 = *(undefined4 *)&pIVar15.field_0xc;
																							}
																							else {
																								uVar39 = 0x3f800000;
																								uVar30 = uVar27;
																								fVar31 = fVar24;
																								fVar35 = fVar32;
																								if (iVar1 == 1) {
																									pIVar15 = SunsetCourt_BoardArt_TypeInfo. interfaceOffsets;
																									pIVar12 = pIVar15 + 4;
																									pIVar3 = pIVar15 + 4;
																									pIVar4 = pIVar15 + 4;
																									pIVar15 = pIVar15 + 4;
																									goto LAB_02921d90;
																								}
																							}
																							pUVar7 = pUVar13[lVar22];
																							if (pUVar7 == null) break;
																							(*(code *)(pUVar7.klass.vtable)._22_get_color.method) (uVar30,fVar31,fVar35,uVar39,pUVar7, (pUVar7.klass.vtable)._23_set_color. methodPtr);
																							pMVar10 = extraout_x1_00;
																						}
																						lVar22 = lVar22 + 1;
																						uVar23 = uVar23 + 1;
																						lVar20 = lVar20 + 8;
																						if ((int)lVar22 == 0x22) {
																							SunsetCourt_BoardCallout.Pose(this,0.0,now,pMVar10);
																							return;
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
										}
									}
								}
							}
						}
					}
				}
				ThrowNullReferenceException();
			}
		}
		LAB_02921f8c:
		ThrowNullReferenceException();
	}

	public void Stop()
	{
		int length;
		UnityEngine_GameObject_o *pUVar1;
		System_Collections_Generic_List_BoardCallout_Spec__o *pSVar2;
		long lVar3;

		pSVar2 = this.waiting;
		if (pSVar2 != null) {
			length = pSVar2._size;
			pSVar2._size = 0;
			pSVar2._version = pSVar2._version + 1;
			if (0 < length) {
				System_Array.Clear(pSVar2._items,0,length);
			}
			this.start = -1.0;
			if ((this.root != null) && (pUVar1 = UnityEngine_Component.get_gameObject(this.root), pUVar1 != null)) {
				if (pUVar1 == null) {
					ThrowNullReferenceException(0,0,0);
				}
				lVar3 = pUVar1.m_CachedPtr;
				if (lVar3 == 0) {
					FUN_05931ee8(pUVar1,0);
				}
				if (pcRam00000000063b9c08 == (code *)0x0) {
					pcRam00000000063b9c08 = (code *)func_0x02614fa0(&UNK_0119c57f /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
				}
				(*pcRam00000000063b9c08)(lVar3,0);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void Begin(in BoardCallout.Spec s, float now)
	{
		int iVar1;
		bool bVar2;
		Il2CppRuntimeInterfaceOffsetPair *pIVar3;
		Il2CppRuntimeInterfaceOffsetPair *pIVar4;
		UnityEngine_GameObject_o *pUVar5;
		UnityEngine_UI_Image_o *pUVar6;
		UnityEngine_UI_RawImage_o *pUVar7;
		TMPro_TextMeshProUGUI_o *pTVar8;
		System_Random_o *__this_00;
		UnityEngine_RectTransform_o *__this_01;
		MethodInfo *extraout_x1;
		UnityEngine_Sprite_o *value;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		uint uVar9;
		Il2CppRuntimeInterfaceOffsetPair *pIVar10;
		UnityEngine_UI_Image_array *pUVar11;
		Il2CppRuntimeInterfaceOffsetPair *pIVar12;
		UnityEngine_UI_RawImage_o *pUVar13;
		UnityEngine_Vector2_array *pUVar14;
		System_Single_array *pSVar15;
		TMPro_TextMeshProUGUI_o *pTVar16;
		long lVar17;
		uint uVar18;
		long lVar19;
		uint uVar20;
		float fVar21;
		float fVar28;
		Il2CppClass *pIVar22;
		undefined8 uVar23;
		ulong uVar24;
		double dVar25;
		double dVar26;
		ulong uVar27;
		float fVar29;
		System_String_o *pSVar30;
		float fVar32;
		undefined8 uVar31;
		System_String_o *pSVar33;
		System_String_o *pSVar34;
		System_String_o *pSVar35;
		undefined4 uVar36;
		undefined4 uVar37;
		undefined4 uVar38;
		undefined4 uVar39;
		undefined4 uVar41;
		undefined8 uVar40;
		UnityEngine_Vector2_o value_00;
		float fStack_b0;
		float fStack_ac;
		System_Random_o *pSStack_a8;

		pSVar33 = s.mark;
		pSVar30 = s.sub;
		fVar21 = (s.color).b;
		fVar28 = (s.color).a;
		fVar29 = (s.color).r;
		fVar32 = (s.color).g;
		iVar1 = s.fx;
		pSVar35 = s.title;
		pSVar34 = s.kicker;
		pSStack_a8 = 0x0;
		(this.spec).length = s.length;
		(this.spec).fx = iVar1;
		(this.spec).mark = pSVar33;
		(this.spec).sub = pSVar30;
		(this.spec).color.b = fVar21;
		(this.spec).color.a = fVar28;
		(this.spec).color.r = fVar29;
		(this.spec).color.g = fVar32;
		(this.spec).title = pSVar35;
		(this.spec).kicker = pSVar34;
		func_0x02614f88(&this.spec,0);
		this.start = now;
		this.scoreShown = false;
		if ((this.root != null) && (pUVar5 = UnityEngine_Component.get_gameObject(this.root), pUVar5 != null)) {
			UnityEngine_GameObject.SetActive(pUVar5,true);
			uVar39 = (s.color).r;
			uVar41 = (s.color).g;
			uVar37 = (s.color).b;
			uVar38 = (s.color).a;
			if (*(int *)&SunsetCourt_BoardArt_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pIVar10 = SunsetCourt_BoardArt_TypeInfo.interfaceOffsets;
			fVar21 = (float)uVar39 - SUB84(pIVar10[6].interfaceType,0);
			fVar28 = (float)uVar41 - (float)((ulong)pIVar10[6].interfaceType >> 0x20);
			fVar29 = (float)uVar37 - (float)*(undefined8 *)&pIVar10[6].offset;
			fVar32 = (float)uVar38 - (float)((ulong)*(undefined8 *)&pIVar10[6].offset >> 0x20);
			fVar21 = fVar32 * fVar32 + fVar29 * fVar29 + fVar21 * fVar21 + fVar28 * fVar28;
			if (9.9999994e-11 <= fVar21) {
				uVar40._0_4_ = (s.color).r;
				uVar40._4_4_ = (s.color).g;
				fVar29 = (s.color).b;
				pIVar22 =  CONCAT44((float)uVar40._4_4_ + (0.0 - (float)uVar40._4_4_) * 0.62, (float)(undefined4)uVar40 + (0.0 - (float)(undefined4)uVar40) * 0.62);
				fVar28 = fVar29 + (0.0 - fVar29) * 0.62;
			}
			else {
				pIVar22 = pIVar10[1].interfaceType;
				fVar28 = (float)pIVar10[1].offset;
				uVar40._0_4_ = (s.color).r;
				uVar40._4_4_ = (s.color).g;
				fVar29 = (s.color).b;
			}
			pUVar6 = this.back;
			if (pUVar6 != null) {
				(*(code *)(pUVar6.klass.vtable)._22_get_color.method) (pIVar22,(ulong)pIVar22 >> 0x20,fVar28,0x3f800000,pUVar6, (pUVar6.klass.vtable)._23_set_color.methodPtr);
				pUVar6 = this.glow;
				if (pUVar6 != null) {
					(*(code *)(pUVar6.klass.vtable)._22_get_color.method) ((s.color).r,(s.color).g,(s.color).b, *(undefined4 *)(&UNK_01108490 /* constant table: float[] {0.85, 0.3, 6, 0.4} or int[] {1062836634, 1050253722, 1086324736, 1053609165} */ + (ulong)(fVar21 < 9.9999994e-11) * 4),pUVar6, (pUVar6.klass.vtable)._23_set_color.methodPtr);
					pUVar6 = this.rays;
					if (pUVar6 != null) {
						uVar23 = NEON_fmov(0x3f800000,4);
						uVar31 = NEON_fmov(0x3e800000,4);
						fVar21 = (float)((ulong)uVar40 >> 0x20);
						fVar21 = fVar21 + ((float)((ulong)uVar23 >> 0x20) - fVar21) * (float)((ulong)uVar31 >> 0x20);
						uVar24 = CONCAT44(fVar21,(float)uVar40 + ((float)uVar23 - (float)uVar40) * (float)uVar31);
						fVar29 = fVar29 + (1.0 - fVar29) * 0.25;
						(*(code *)(pUVar6.klass.vtable)._22_get_color.method) (uVar24,fVar21,fVar29,*(undefined4 *)(&UNK_01108b88 /* constant table: float[] {0.24, 0.42, -0.018, 0.018} or int[] {1047904911, 1054280253, -1131187012, 1016296636} */ + (ulong)(s.fx == 2) * 4), pUVar6,(pUVar6.klass.vtable)._23_set_color.methodPtr);
						if (this.rays != null) {
							pUVar5 = UnityEngine_Component.get_gameObject(this.rays);
							iVar1 = s.fx;
							if (pUVar5 != null) {
								UnityEngine_GameObject.SetActive(pUVar5,iVar1 == 1 || (iVar1 == 2 || iVar1 == 4));
								if ((this.ring != null) && (pUVar5 = UnityEngine_Component.get_gameObject(this.ring), pUVar5 != null)) {
									UnityEngine_GameObject.SetActive(pUVar5,s.fx != 0);
									if (this.stripesTop != null) {
										iVar1 = s.fx;
										pUVar5 = UnityEngine_Component.get_gameObject(this.stripesTop);
										if (pUVar5 != null) {
											UnityEngine_GameObject.SetActive(pUVar5,iVar1 == 3);
											if ((this.stripesBottom != null) && (pUVar5 = UnityEngine_Component.get_gameObject(this.stripesBottom), pUVar5 != null)) {
												UnityEngine_GameObject.SetActive(pUVar5,iVar1 == 3);
												pUVar7 = this.stripesBottom;
												if (pUVar7 != null) {
													pUVar13 = this.stripesTop;
													(*(code *)(pUVar7.klass.vtable)._22_get_color.method) (uVar24,fVar21,fVar29,0x3f59999a,pUVar7, (pUVar7.klass.vtable)._23_set_color.methodPtr);
													if (pUVar13 != null) {
														(*(code *)(pUVar13.klass.vtable)._22_get_color.method) (uVar24,fVar21,fVar29,0x3f59999a,pUVar13, (pUVar13.klass.vtable)._23_set_color.methodPtr);
														pTVar8 = this.kicker;
														if (pTVar8 != null) {
															pSVar30 = "";
															if (s.kicker != null) {
																pSVar30 = s.kicker;
															}
															(*(code *)(pTVar8.klass.vtable)._63_get_text.method) (pTVar8,pSVar30,(pTVar8.klass.vtable)._64_set_text.methodPtr);
															pTVar8 = this.titleShadow;
															pSVar30 = "";
															if (s.title != null) {
																pSVar30 = s.title;
															}
															if (pTVar8 != null) {
																pTVar16 = this.title;
																(*(code *)(pTVar8.klass.vtable)._63_get_text.method) (pTVar8,pSVar30, (pTVar8.klass.vtable)._64_set_text.methodPtr);
																if (pTVar16 != null) {
																	(*(code *)(pTVar16.klass.vtable)._63_get_text.method) (pTVar16,pSVar30, (pTVar16.klass.vtable)._64_set_text.methodPtr);
																	pTVar8 = this.sub;
																	if (pTVar8 != null) {
																		pSVar30 = "";
																		if (s.sub != null) {
																			pSVar30 = s.sub;
																		}
																		(*(code *)(pTVar8.klass.vtable)._63_get_text.method) (pTVar8,pSVar30, (pTVar8.klass.vtable)._64_set_text.methodPtr);
																		pTVar8 = this.mark;
																		if (pTVar8 != null) {
																			pSVar30 = "";
																			if (s.mark != null) {
																				pSVar30 = s.mark;
																			}
																			(*(code *)(pTVar8.klass.vtable)._63_get_text.method) (pTVar8,pSVar30, (pTVar8.klass.vtable)._64_set_text.methodPtr);
																			iVar1 = s.fx;
																			uVar9 = 0x22;
																			if (((iVar1 != 2) && (iVar1 != 4)) && (uVar9 = 0xe, iVar1 != 1))
																			{
																				uVar9 = 0;
																			}
																			__this_00 =  func_0x02615454(System_Random_TypeInfo);
																			System_Random.ctor(__this_00,(int)(now * 1000.0));
																			pSStack_a8 = __this_00;
																			func_0x02614f88(&pSStack_a8,__this_00);
																			lVar17 = 0;
																			lVar19 = 0;
																			uVar20 = 0;
																			bVar2 = false;
																			while (pUVar11 = this.bits, pUVar11 != null) {
																				uVar18 = (uint)lVar19;
																				if ((uint)pUVar11.Length <= uVar18) goto LAB_02921e14;
																				if ((pUVar11[lVar19] == null) || (pUVar5 = UnityEngine_Component.get_gameObject( pUVar11[lVar19]), pUVar5 == null)) break;
																				UnityEngine_GameObject.SetActive(pUVar5,uVar18 < uVar9);
																				method_00 = extraout_x1;
																				if (uVar18 < uVar9) {
																					if (pSStack_a8 == null) break;
																					dVar25 = (double)(*(code *)(pSStack_a8.klass.vtable). _7_Next.method) (pSStack_a8, (pSStack_a8.klass.vtable). _8_NextDouble.methodPtr);
																					pUVar14 = this.bitDir;
																					if (s.fx == 4) {
																						if ((pSStack_a8 == null) || (dVar25 = (double)(*(code *)(pSStack_a8.klass.vtable) ._7_Next.method) (pSStack_a8, (pSStack_a8.klass.vtable)._8_NextDouble.methodPtr), pSStack_a8 == null)) break;
																						dVar26 = (double)(*(code *)(pSStack_a8.klass.vtable). _7_Next.method) (pSStack_a8, (pSStack_a8.klass.vtable). _8_NextDouble.methodPtr);
																						fVar32 = (float)dVar26;
																						fVar28 = (float)dVar25;
																					}
																					else {
																						fVar28 = (((float)dVar25 * 0.8 + (float)(int)uVar18) / (float)uVar9) * 3.1415927;
																						func_0x05c33a10(fVar28 + fVar28,&fStack_ac,&fStack_b0);
																						fVar32 = fStack_ac * 0.62;
																						fVar28 = fStack_b0;
																					}
																					if (pUVar14 == null) break;
																					if ((uint)pUVar14.Length <= uVar18) {
		LAB_02921e14:
																						ThrowIndexOutOfRangeException();
																					}
																					*(float *)((long)&pUVar14[0].x + lVar17) = fVar28;
																					*(float *)((long)&pUVar14[0].y + lVar17) = fVar32;
																					if (pSStack_a8 == null) break;
																					pSVar15 = this.bitSpeed;
																					dVar25 = (double)(*(code *)(pSStack_a8.klass.vtable). _7_Next.method) (pSStack_a8, (pSStack_a8.klass.vtable). _8_NextDouble.methodPtr);
																					if (pSVar15 == null) break;
																					if ((uint)pSVar15.Length <= uVar18) goto LAB_02921e14;
																					pSVar15[lVar19] = (float)dVar25 * 0.65 + 0.55;
																					if (pSStack_a8 == null) break;
																					pSVar15 = this.bitSpin;
																					dVar25 = (double)(*(code *)(pSStack_a8.klass.vtable). _7_Next.method) (pSStack_a8, (pSStack_a8.klass.vtable). _8_NextDouble.methodPtr);
																					if (pSVar15 == null) break;
																					if ((uint)pSVar15.Length <= uVar18) goto LAB_02921e14;
																					pSVar15[lVar19] = ((float)dVar25 + -0.5) * 720.0;
																					if (s.fx == 4) {
																						if (pSStack_a8 == null) break;
																						fVar28 = 20.0;
																						fVar32 = 26.0;
																					}
																					else {
																						if (pSStack_a8 == null) break;
																						fVar28 = 30.0;
																						fVar32 = 52.0;
																					}
																					dVar25 = (double)(*(code *)(pSStack_a8.klass.vtable). _7_Next.method) (pSStack_a8, (pSStack_a8.klass.vtable). _8_NextDouble.methodPtr);
																					pUVar11 = this.bits;
																					if (pUVar11 == null) break;
																					if ((uint)pUVar11.Length <= uVar18) goto LAB_02921e14;
																					if ((pUVar11[lVar19] == null) || (__this_01 = UnityEngine_UI_Graphic.get_rectTransform( pUVar11[lVar19]), __this_01 == null)) break;
																					value_00.x = fVar32 * (float)dVar25 + fVar28;
																					fVar28 = value_00.x * 0.55;
																					if (s.fx != 4) {
																						fVar28 = value_00.x;
																					}
																					value_00.y = fVar28;
																					UnityEngine_RectTransform.set_sizeDelta(__this_01,value_00);
																					pUVar11 = this.bits;
																					if (pUVar11 == null) break;
																					if ((uint)pUVar11.Length <= uVar18) goto LAB_02921e14;
																					pUVar6 = pUVar11[lVar19];
																					if (s.fx == 4) {
																						value = 0x0;
																					}
																					else {
																						if (!bVar2) {
																							if (*(int *)&SunsetCourt_UIRetro_TypeInfo.field_0xdc == 0) {
																								func_0x02615088();
																							}
																							bVar2 = true;
																						}
																						value = SunsetCourt_UIRetro.get_SolidStar();
																					}
																					if (pUVar6 == null) break;
																					UnityEngine_UI_Image.set_sprite(pUVar6,value);
																					pUVar11 = this.bits;
																					if (pUVar11 == null) break;
																					if ((uint)pUVar11.Length <= uVar18) goto LAB_02921e14;
																					iVar1 = uVar18 + (uVar20 / 3) * -3;
																					if (iVar1 == 0) {
																						pIVar12 = SunsetCourt_BoardArt_TypeInfo.interfaceOffsets;
																						pIVar10 = pIVar12 + 6;
																						pIVar3 = pIVar12 + 6;
																						pIVar4 = pIVar12 + 6;
																						pIVar12 = pIVar12 + 6;
		LAB_02921d90:
																						uVar27 = (ulong)*(uint *)&pIVar10.interfaceType;
																						fVar28 = *(float *)((long)&pIVar3.interfaceType + 4);
																						fVar32 = (float)pIVar4.offset;
																						uVar36 = *(undefined4 *)&pIVar12.field_0xc;
																					}
																					else {
																						uVar36 = 0x3f800000;
																						uVar27 = uVar24;
																						fVar28 = fVar21;
																						fVar32 = fVar29;
																						if (iVar1 == 1) {
																							pIVar12 = SunsetCourt_BoardArt_TypeInfo. interfaceOffsets;
																							pIVar10 = pIVar12 + 4;
																							pIVar3 = pIVar12 + 4;
																							pIVar4 = pIVar12 + 4;
																							pIVar12 = pIVar12 + 4;
																							goto LAB_02921d90;
																						}
																					}
																					pUVar6 = pUVar11[lVar19];
																					if (pUVar6 == null) break;
																					(*(code *)(pUVar6.klass.vtable)._22_get_color.method) (uVar27,fVar28,fVar32,uVar36,pUVar6, (pUVar6.klass.vtable)._23_set_color.methodPtr);
																					method_00 = extraout_x1_00;
																				}
																				lVar19 = lVar19 + 1;
																				uVar20 = uVar20 + 1;
																				lVar17 = lVar17 + 8;
																				if ((int)lVar19 == 0x22) {
																					SunsetCourt_BoardCallout.Pose(this,0.0,now,method_00);
																					return;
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
								}
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public bool Step(float now)
	{
		bool bVar1;
		System_Collections_Generic_List_BoardCallout_Spec__o *__this_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *in_x3;
		float t;
		SunsetCourt_BoardCallout_Spec_o SStack_98;
		SunsetCourt_BoardCallout_Spec_o SStack_60;

		if (0.0 <= this.start) {
			t = now - this.start;
			if ((this.spec).length <= t) {
				if (this.score0 == null) {
		LAB_02922e68:
					ThrowNullReferenceException();
				}
				SunsetCourt_RollNumber.Set(this.score0,this.next0,false,now,in_x3);
				if (this.score1 == null) goto LAB_02922e68;
				SunsetCourt_RollNumber.Set(this.score1,this.next1,false,now,in_x3);
				__this_00 = this.waiting;
				if (__this_00 == null) goto LAB_02922e68;
				if (__this_00._size < 1) {
					SunsetCourt_BoardCallout.Stop(this,method_00);
					goto LAB_02922d84;
				}
				System_Collections_Generic_List<BoardCallout_Spec>.get_Item(&SStack_98,__this_00,0,null);
				SStack_60.title = SStack_98.title;
				SStack_60.kicker = SStack_98.kicker;
				SStack_60.mark = SStack_98.mark;
				SStack_60.sub = SStack_98.sub;
				SStack_60.color.b = SStack_98.color.b;
				SStack_60.color.a = SStack_98.color.a;
				SStack_60.color.r = SStack_98.color.r;
				SStack_60.color.g = SStack_98.color.g;
				SStack_60.length = SStack_98.length;
				SStack_60.fx = SStack_98.fx;
				if (this.waiting == null) goto LAB_02922e68;
				method_01 = 0x0;
				System_Collections_Generic_List<BoardCallout_Spec>.RemoveAt(this.waiting,0,null);
				SunsetCourt_BoardCallout.Begin(this,&SStack_60,now,method_01);
			}
			else {
				SunsetCourt_BoardCallout.Pose(this,t,now,method);
			}
			bVar1 = true;
		}
		else {
		LAB_02922d84:
			bVar1 = false;
		}
		return bVar1;
	}

	private void Pose(float t, float now)
	{
		float *pfVar1;
		undefined4 uVar2;
		undefined4 uVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		bool bVar6;
		UnityEngine_RectTransform_o *__this_00;
		UnityEngine_GameObject_o *pUVar7;
		UnityEngine_UI_Image_o *pUVar8;
		UnityEngine_UI_RawImage_o *__this_01;
		UnityEngine_Component_o *__this_02;
		UnityEngine_UI_Graphic_o *__this_03;
		long *plVar9;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *in_x3;
		Il2CppRuntimeInterfaceOffsetPair *pIVar10;
		UnityEngine_UI_Image_array *pUVar11;
		UnityEngine_Vector2_array *pUVar12;
		System_Single_array *pSVar13;
		UnityEngine_RectTransform_o *pUVar14;
		TMPro_TextMeshProUGUI_o *__this_04;
		long lVar15;
		long lVar16;
		uint uVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o value_02;
		UnityEngine_Vector3_o value_03;
		UnityEngine_Vector3_o value_04;
		UnityEngine_Quaternion_o UVar24;
		UnityEngine_Rect_o value_05;
		UnityEngine_Rect_o value_06;
		UnityEngine_Vector2_o UVar25;
		UnityEngine_Vector2_o value_07;
		UnityEngine_Vector2_o value_08;
		UnityEngine_Vector2_o value_09;
		UnityEngine_Vector2_o value_10;
		UnityEngine_Vector2_o value_11;
		UnityEngine_Vector2_o value_12;
		UnityEngine_Vector2_o value_13;
		UnityEngine_Vector3_o UStack_b0;

		fVar22 = (this.spec).length;
		if (0.3 <= t) {
			if (*(int *)&SunsetCourt_BoardArt_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_BoardArt_TypeInfo,method);
			}
			fVar21 = (t - (fVar22 + -0.32)) / 0.32;
			fVar18 = 0.0;
			if ((0.0 <= fVar21) && (fVar18 = fVar21, 1.0 < fVar21)) {
				fVar18 = 1.0;
			}
			fVar18 = fVar18 * fVar18 * fVar18;
			fVar21 = 2308.0;
		}
		else {
			if (*(int *)&SunsetCourt_BoardArt_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_BoardArt_TypeInfo,method);
			}
			fVar18 = t / -0.3 + 1.0;
			fVar18 = fVar18 * fVar18 * fVar18 + -1.0 + 1.0;
			fVar21 = -2308.0;
		}
		pUVar14 = this.slide;
		if (pUVar14 != null) {
			fVar23 = this.slideX;
			UVar25 = UnityEngine_RectTransform.get_anchoredPosition(pUVar14);
			value_07.x = fVar18 * fVar21 + fVar23;
			value_07.y = (float)((ulong)UVar25 >> 0x20);
			UnityEngine_RectTransform.set_anchoredPosition(pUVar14,value_07);
			fVar21 = (t + -0.14) / 0.36;
			fVar18 = 0.0;
			if ((0.0 <= fVar21) && (fVar18 = fVar21, 1.0 < fVar21)) {
				fVar18 = 1.0;
			}
			fVar21 = 0.0;
			if (0.0 <= t + -0.7) {
				fVar21 = t + -0.7;
			}
			fVar21 = (float)func_0x05c33a30(fVar21 * 5.0);
			fVar23 = (t + -0.42) / 0.32;
			if ((((fVar23 < 0.0) || (1.0 < fVar23)) || (fVar23 <= 0.0)) || (1.0 <= fVar23)) {
				fVar19 = *(float *)&UnityEngine_Vector2_TypeInfo.interfaceOffsets.interfaceType;
				fVar20 = *(float *)((long)&UnityEngine_Vector2_TypeInfo.interfaceOffsets.interfaceType + 4);
			}
			else {
				fVar19 = (float)func_0x05c33a30(t * 83.0);
				fVar20 = (float)func_0x05c33a80(t * 71.0);
				fVar23 = (1.0 - fVar23) * 20.0;
				fVar19 = fVar19 * fVar23;
				fVar20 = fVar20 * fVar23;
			}
			if (this.title != null) {
				pUVar14 = TMPro_TMP_Text.get_rectTransform(this.title);
				if ((this.titleShadow != null) && (__this_00 = TMPro_TMP_Text.get_rectTransform(this.titleShadow), __this_00 != null)) {
					fVar23 = fVar18 + -1.0;
					fVar21 = (fVar21 * 0.016 + 1.0) * ((fVar23 * fVar23 * (fVar23 * 2.9 + 1.9) + 1.0) * -1.5 + 2.5);
					value.y = fVar21;
					value.x = fVar21;
					value.z = 1.0;
					UnityEngine_Transform.set_localScale(__this_00,value);
					if (pUVar14 != null) {
						value_00.y = fVar21;
						value_00.x = fVar21;
						value_00.z = 1.0;
						UnityEngine_Transform.set_localScale(pUVar14,value_00);
						if ((this.title != null) && (pUVar14 = TMPro_TMP_Text.get_rectTransform(this.title), pUVar14 != null)) {
							UVar25.y = fVar20 + this.titleY;
							UVar25.x = fVar19 + this.titleX;
							UnityEngine_RectTransform.set_anchoredPosition(pUVar14,UVar25);
							if ((this.titleShadow != null) && (pUVar14 = TMPro_TMP_Text.get_rectTransform(this.titleShadow), pUVar14 != null)) {
								value_08.y = fVar20 + this.shadowY;
								value_08.x = fVar19 + this.shadowX;
								UnityEngine_RectTransform.set_anchoredPosition(pUVar14,value_08);
								fVar18 = fVar18 * 3.0;
								fVar21 = 0.0;
								if ((0.0 <= fVar18) && (fVar21 = fVar18, 1.0 < fVar18)) {
									fVar21 = 1.0;
								}
								if (this.titleFade != null) {
									UnityEngine_CanvasGroup.set_alpha(this.titleFade,fVar21);
									if (this.titleFade != null) {
										__this_04 = this.titleShadow;
										fVar18 = UnityEngine_CanvasGroup.get_alpha(this.titleFade);
										if (__this_04 != null) {
											TMPro_TMP_Text.set_alpha(__this_04,fVar18 * 0.72);
											fVar21 = (t + -0.24) / 0.34;
											fVar18 = 0.0;
											if ((0.0 <= fVar21) && (fVar18 = fVar21, 1.0 < fVar21)) {
												fVar18 = 1.0;
											}
											if ((this.kicker != null) && (pUVar14 = TMPro_TMP_Text.get_rectTransform(this.kicker), pUVar14 != null)) {
												fVar18 = 1.0 - fVar18;
												fVar18 = 1.0 - fVar18 * fVar18 * fVar18;
												value_09.x = this.kickerX + (1.0 - fVar18) * -220.0;
												value_09.y = this.kickerY;
												UnityEngine_RectTransform.set_anchoredPosition(pUVar14,value_09);
												if (this.kickerFade != null) {
													UnityEngine_CanvasGroup.set_alpha(this.kickerFade,fVar18);
													fVar21 = (t + -0.42) / 0.34;
													fVar18 = 0.0;
													if ((0.0 <= fVar21) && (fVar18 = fVar21, 1.0 < fVar21)) {
														fVar18 = 1.0;
													}
													if ((this.sub != null) && (pUVar14 = TMPro_TMP_Text.get_rectTransform(this.sub), pUVar14 != null)) {
														fVar18 = 1.0 - fVar18;
														fVar18 = 1.0 - fVar18 * fVar18 * fVar18;
														value_10.y = this.subY + (1.0 - fVar18) * -90.0;
														value_10.x = this.subX;
														UnityEngine_RectTransform.set_anchoredPosition(pUVar14,value_10);
														if (this.subFade != null) {
															UnityEngine_CanvasGroup.set_alpha(this.subFade,fVar18);
															fVar21 = (t + -0.18) / 0.7;
															fVar18 = 0.0;
															if ((0.0 <= fVar21) && (fVar18 = fVar21, 1.0 < fVar21)) {
																fVar18 = 1.0;
															}
															if (this.mark != null) {
																pUVar14 = TMPro_TMP_Text.get_rectTransform(this.mark);
																fVar21 = fVar18 + -1.0;
																fVar23 = fVar21 * fVar21 * (fVar21 * 2.9 + 1.9) + 1.0;
																fVar21 = 0.0;
																if ((0.0 <= fVar23) && (fVar21 = fVar23, 1.0 < fVar23)) {
																	fVar21 = 1.0;
																}
																if (pUVar14 != null) {
																	pIVar10 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
																	fVar21 = t * 0.035 + fVar21 * 0.45 + 0.55;
																	value_01.z = *(float *)((long)&pIVar10[1].interfaceType + 4) * fVar21;
																	value_01.y = *(float *)&pIVar10[1].interfaceType * fVar21;
																	value_01.x = *(float *)&pIVar10.field_0xc * fVar21;
																	UnityEngine_Transform.set_localScale(pUVar14,value_01);
																	if (this.markFade != null) {
																		UnityEngine_CanvasGroup.set_alpha(this.markFade,fVar18 * 0.09);
																		if ((this.rays != null) && (pUVar7 = UnityEngine_Component.get_gameObject(this.rays), pUVar7 != null)) {
																			bVar6 = UnityEngine_GameObject.get_activeSelf(pUVar7);
																			if (bVar6) {
																				if (this.rays == null) goto LAB_02922d64;
																				pUVar14 = UnityEngine_UI_Graphic.get_rectTransform(this.rays);
																				fVar18 = 34.0;
																				UStack_b0.x = 0.0;
																				UStack_b0.y = 0.0;
																				if ((this.spec).fx != 2) {
																					fVar18 = 18.0;
																				}
																				UStack_b0.z = fVar18 * t * 0.017453292;
																				UVar24 = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_b0);
																				if (pUVar14 == null) goto LAB_02922d64;
																				UnityEngine_Transform.set_localRotation(pUVar14,UVar24);
																				if (this.rays == null) goto LAB_02922d64;
																				pUVar14 = UnityEngine_UI_Graphic.get_rectTransform(this.rays);
																				fVar21 = t + -0.1 + t + -0.1;
																				fVar18 = 0.0;
																				if ((0.0 <= fVar21) && (fVar18 = fVar21, 1.0 < fVar21)) {
																					fVar18 = 1.0;
																				}
																				if (pUVar14 == null) goto LAB_02922d64;
																				pIVar10 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
																				fVar18 = fVar18 + -1.0;
																				fVar18 = (fVar18 * fVar18 * (fVar18 * 2.9 + 1.9) + 1.0) * 0.7 + 0.3;
																				value_02.z = *(float *)((long)&pIVar10[1].interfaceType + 4) * fVar18;
																				value_02.y = *(float *)&pIVar10[1].interfaceType * fVar18;
																				value_02.x = *(float *)&pIVar10.field_0xc * fVar18;
																				UnityEngine_Transform.set_localScale(pUVar14,value_02);
																			}
																			if ((this.glow != null) && (pUVar14 = UnityEngine_UI_Graphic.get_rectTransform( this.glow), pUVar14 != null)) {
																				pIVar10 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
																				fVar21 = *(float *)((long)&pIVar10[1].interfaceType + 4);
																				fVar18 = (float)func_0x05c33a30(t * 6.0);
																				fVar18 = fVar18 * 0.1 + 0.9;
																				value_03.z = fVar18 * fVar21;
																				value_03.y = fVar18 * *(float *)&pIVar10[1].interfaceType;
																				value_03.x = fVar18 * *(float *)&pIVar10.field_0xc;
																				UnityEngine_Transform.set_localScale(pUVar14,value_03);
																				if ((this.ring != null) && (pUVar7 = UnityEngine_Component.get_gameObject( this.ring), pUVar7 != null)) {
																					bVar6 = UnityEngine_GameObject.get_activeSelf(pUVar7);
																					if (bVar6) {
																						fVar21 = (t + -0.4) / 0.75;
																						fVar18 = 0.0;
																						if ((0.0 <= fVar21) && (fVar18 = fVar21, 1.0 < fVar21)) {
																							fVar18 = 1.0;
																						}
																						if (this.ring == null) goto LAB_02922d64;
																						pUVar14 = UnityEngine_UI_Graphic.get_rectTransform( this.ring);
																						fVar23 = 1.0 - fVar18;
																						fVar19 = 1.0 - fVar23 * fVar23 * fVar23;
																						fVar21 = 0.0;
																						if ((0.0 <= fVar19) && (fVar21 = fVar19, 1.0 < fVar19)) {
																							fVar21 = 1.0;
																						}
																						if (pUVar14 == null) goto LAB_02922d64;
																						pIVar10 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
																						fVar21 = fVar21 * 2.45 + 0.25;
																						value_04.z = *(float *)((long)&pIVar10[1].interfaceType + 4) * fVar21;
																						value_04.y = *(float *)&pIVar10[1].interfaceType * fVar21;
																						value_04.x = *(float *)&pIVar10.field_0xc * fVar21;
																						UnityEngine_Transform.set_localScale(pUVar14,value_04);
																						pUVar8 = this.ring;
																						if (pUVar8 == null) goto LAB_02922d64;
																						fVar23 = fVar23 * fVar23 * 0.6;
																						if (fVar18 <= 0.0) {
																							fVar23 = 0.0;
																						}
																						(*(code *)(pUVar8.klass.vtable)._22_get_color.method) (0x3f800000,0x3f7851ec,0x3f6147ae,fVar23,pUVar8, (pUVar8.klass.vtable)._23_set_color.methodPtr);
																					}
																					if ((this.stripesTop != null) && (pUVar7 = UnityEngine_Component.get_gameObject( this.stripesTop), pUVar7 != null)) {
																						bVar6 = UnityEngine_GameObject.get_activeSelf(pUVar7);
																						if (bVar6) {
																							__this_01 = this.stripesTop;
																							if (__this_01 == null) goto LAB_02922d64;
																							fVar18 = (__this_01.m_UVRect).m_YMin;
																							uVar4 = (__this_01.m_UVRect).m_Width;
																							uVar5 = (__this_01.m_UVRect).m_Height;
																							value_06.m_Height = (float)uVar5;
																							value_06.m_Width = (float)uVar4;
																							uVar2 = (__this_01.m_UVRect).m_Width;
																							uVar3 = (__this_01.m_UVRect).m_Height;
																							value_05.m_Height = (float)uVar3;
																							value_05.m_Width = (float)uVar2;
																							if (*(int *)&UnityEngine_Rect_TypeInfo.field_0xdc == 0)
																							{
																								func_0x02615088(UnityEngine_Rect_TypeInfo);
																								__this_01 = this.stripesTop;
																								if (__this_01 == null) goto LAB_02922d64;
																							}
																							value_05.m_XMin = t * -1.1;
																							value_05.m_YMin = fVar18;
																							UnityEngine_UI_RawImage.set_uvRect(__this_01,value_05);
																							if (this.stripesBottom == null) goto LAB_02922d64;
																							value_06.m_XMin = t * 1.1;
																							value_06.m_YMin = fVar18;
																							UnityEngine_UI_RawImage.set_uvRect(this.stripesBottom,value_06);
																						}
																						lVar15 = 0x20;
																						lVar16 = 8;
																						fVar21 = (t + -0.36) / 1.35;
																						fVar18 = 1.0;
																						if (fVar21 <= 1.0) {
																							fVar18 = fVar21;
																						}
																						fVar23 = 0.0;
																						if (0.0 <= fVar21) {
																							fVar23 = fVar18;
																						}
																						fVar18 = 1.0 - fVar23;
																						do {
																							pUVar11 = this.bits;
																							if (pUVar11 == null) goto LAB_02922d64;
																							uVar17 = (int)lVar16 - 8;
																							if ((uint)pUVar11.Length <= uVar17) goto LAB_02922d68;
																							__this_02 = *(UnityEngine_Component_o **) ((long)pUVar11.m_Items + lVar15 + -0x20);
																							if ((__this_02 == null) || (pUVar7 = UnityEngine_Component.get_gameObject(__this_02), pUVar7 == null)) goto LAB_02922d64;
																							bVar6 = UnityEngine_GameObject.get_activeSelf(pUVar7);
																							if (bVar6) {
																								pUVar11 = this.bits;
																								if (pUVar11 == null) goto LAB_02922d64;
																								if ((uint)pUVar11.Length <= uVar17) goto LAB_02922d68;
																								__this_03 = *(UnityEngine_UI_Graphic_o **) ((long)pUVar11.m_Items + lVar15 + -0x20);
																								if (__this_03 == null) goto LAB_02922d64;
																								pUVar14 = UnityEngine_UI_Graphic.get_rectTransform(__this_03);
																								if ((this.spec).fx == 4) {
																									pUVar12 = this.bitDir;
																									if (pUVar12 == null) goto LAB_02922d64;
																									if ((uint)pUVar12.Length <= uVar17) goto LAB_02922d68;
																									pSVar13 = this.bitSpeed;
																									if (pSVar13 == null) goto LAB_02922d64;
																									if ((uint)pSVar13.Length <= uVar17) goto LAB_02922d68;
																									pfVar1 = (float *)((long)&(( (pUVar12.m_Items + -4)).obj).klass + lVar15);
																									fVar19 = pfVar1[1] + pSVar13[lVar16 + -8] * t * 0.55;
																									fVar19 = fVar19 - (float)(int)fVar19;
																									fVar21 = 0.0;
																									if ((0.0 <= fVar19) && (fVar21 = fVar19, 1.0 < fVar19)) {
																										fVar21 = 1.0;
																									}
																									if (pUVar14 == null) goto LAB_02922d64;
																									fVar20 = *pfVar1;
																									fVar19 = (float)func_0x05c33a30(t * 3.0 + (float)(int)uVar17);
																									value_11.x = fVar19 * 40.0 + fVar20 * 2048.0;
																									value_11.y = fVar21 * -962.0 + 60.0;
																									UnityEngine_RectTransform.set_anchoredPosition(pUVar14,value_11);
																								}
																								else {
																									pSVar13 = this.bitSpeed;
																									if (pSVar13 == null) goto LAB_02922d64;
																									if ((uint)pSVar13.Length <= uVar17) goto LAB_02922d68;
																									pUVar12 = this.bitDir;
																									if (pUVar12 == null) goto LAB_02922d64;
																									if ((uint)pUVar12.Length <= uVar17) goto LAB_02922d68;
																									if (pUVar14 == null) goto LAB_02922d64;
																									pfVar1 = (float *)((long)&(( (pUVar12.m_Items + -4)).obj).klass + lVar15);
																									fVar21 = (1.0 - fVar18 * fVar18 * fVar18) * 1150.0 * pSVar13[lVar16 + -8];
																									value_12.x = fVar21 * *pfVar1 + 1024.0;
																									value_12.y = (fVar21 * pfVar1[1] + -410.0) - fVar23 * fVar23 * 240.0;
																									UnityEngine_RectTransform.set_anchoredPosition(pUVar14,value_12);
																								}
																								pSVar13 = this.bitSpin;
																								if (pSVar13 == null) goto LAB_02922d64;
																								if ((uint)pSVar13.Length <= uVar17) {
		LAB_02922d68:
																									ThrowIndexOutOfRangeException();
																								}
																								UStack_b0.x = 0.0;
																								UStack_b0.y = 0.0;
																								UStack_b0.z = pSVar13[lVar16 + -8] * t * 0.017453292;
																								UVar24 = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_b0);
																								UnityEngine_Transform.set_localRotation(pUVar14,UVar24);
																								pUVar11 = this.bits;
																								if (pUVar11 == null) goto LAB_02922d64;
																								if ((uint)pUVar11.Length <= uVar17) goto LAB_02922d68;
																								plVar9 = *(long **)((long)pUVar11.m_Items + lVar15 + -0x20);
																								if (plVar9 == (long *)0x0) goto LAB_02922d64;
																								(**(code **)(*plVar9 + 0x290)) (plVar9,*(undefined8 *)(*plVar9 + 0x298));
																								pUVar11 = this.bits;
																								if (pUVar11 == null) goto LAB_02922d64;
																								if ((uint)pUVar11.Length <= uVar17) goto LAB_02922d68;
																								plVar9 = *(long **)((long)pUVar11.m_Items + lVar15 + -0x20);
																								if (plVar9 == (long *)0x0) goto LAB_02922d64;
																								(**(code **)(*plVar9 + 0x2a0)) (plVar9,*(undefined8 *)(*plVar9 + 0x2a8));
																							}
																							lVar15 = lVar15 + 8;
																							lVar16 = lVar16 + 1;
																						} while ((int)lVar15 != 0x130);
																						fVar21 = (t + -0.3) / 0.35;
																						fVar18 = 0.0;
																						if ((0.0 <= fVar21) && (fVar18 = fVar21, 1.0 < fVar21)) {
																							fVar18 = 1.0;
																						}
																						pUVar14 = this.strip;
																						if (pUVar14 != null) {
																							fVar18 = 1.0 - fVar18;
																							UVar25 = UnityEngine_RectTransform.get_anchoredPosition(pUVar14);
																							value_13.y = this.stripBaseY + (fVar18 * fVar18 * fVar18 + -1.0 + 1.0) * -182.0;
																							value_13.x = UVar25.x;
																							UnityEngine_RectTransform.set_anchoredPosition(pUVar14,value_13);
																							method_00 = extraout_x1_00;
																							if (this.scoreShown == false) {
																								fVar22 = fVar22 * 0.5;
																								fVar18 = 0.95;
																								if (fVar22 <= 0.95) {
																									fVar18 = fVar22;
																								}
																								if (fVar18 <= t) {
																									this.scoreShown = true;
																									if (this.score0 == null) goto LAB_02922d64;
																									SunsetCourt_RollNumber.Set(this.score0,this.next0,true,now, in_x3);
																									if (this.score1 == null) goto LAB_02922d64;
																									SunsetCourt_RollNumber.Set(this.score1,this.next1,true,now, in_x3);
																									method_00 = extraout_x1_01;
																								}
																							}
																							if (this.score0 != null) {
																								SunsetCourt_RollNumber.Step(this.score0,now,method_00);
																								if (this.score1 != null)
																								{
																									SunsetCourt_RollNumber.Step(this.score1,now,method_01);
																									return;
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
		LAB_02922d64:
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	internal static float <Begin>g__R|63_0(ref BoardCallout.<>c__DisplayClass63_0 )
	{
		double dVar1;

		param_1 = (long *)*param_1;
		if (param_1 != (long *)0x0) {
			dVar1 = (double)(**(code **)(*param_1 + 0x1b0))(param_1,*(undefined8 *)(*param_1 + 0x1b8));
			return (float)dVar1;
		}
		ThrowNullReferenceException();
	}
}

