// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private struct ShotClockBoard.<>c__DisplayClass66_0 // TypeDefIndex: 2467
{
	// Fields
	public Shader lit; // 0x0
	public ShotClockBoard <>4__this; // 0x8
}

// Namespace: SunsetCourt
public class ShotClockBoard : MonoBehaviour // TypeDefIndex: 2468
{
	// Fields
	private const int TexW = 640;
	private const int TexH = 320;
	private const float PageW = 1024;
	private const float PageH = 512;
	public const float Width = 1.8;
	public const float Height = 0.9;
	private const int MaxPips = 5;
	private static readonly Color Bg; // 0x0
	private static readonly Color Label; // 0x10
	private static readonly Color Amber; // 0x20
	private static readonly Color White; // 0x30
	private static readonly Color LampOff; // 0x40
	private static readonly Color LedRed; // 0x50
	private static readonly Color LedWarm; // 0x60
	private static readonly Color LedAmber; // 0x70
	public static readonly Color P1; // 0x80
	public static readonly Color P2; // 0x90
	private RenderTexture tex; // 0x20
	private Camera cam; // 0x28
	private Material mat; // 0x30
	private Material glow; // 0x38
	private Color accentCol; // 0x40
	private GameObject live; // 0x50
	private GameObject idle; // 0x58
	private GameObject shotGroup; // 0x60
	private GameObject bigClockGroup; // 0x68
	private GameObject smallClockGroup; // 0x70
	private GameObject shotOnly; // 0x78
	private GameObject divider; // 0x80
	private SevenSeg segShotBig; // 0x88
	private TextMeshProUGUI shotOnlyLabel; // 0x90
	private TextMeshProUGUI n0; // 0x98
	private TextMeshProUGUI n1; // 0xA0
	private TextMeshProUGUI tagLine; // 0xA8
	private TextMeshProUGUI status; // 0xB0
	private TextMeshProUGUI header; // 0xB8
	private TextMeshProUGUI r0; // 0xC0
	private TextMeshProUGUI r1; // 0xC8
	private TextMeshProUGUI clockLabel; // 0xD0
	private TextMeshProUGUI idleTag; // 0xD8
	private TextMeshProUGUI idleBig; // 0xE0
	private TextMeshProUGUI idleSub; // 0xE8
	private TextMeshProUGUI idleRules; // 0xF0
	private SevenSeg segS0; // 0xF8
	private SevenSeg segS1; // 0x100
	private SevenSeg segShot; // 0x108
	private SevenSeg segClockBig; // 0x110
	private SevenSeg segClockSmall; // 0x118
	private Image bar0; // 0x120
	private Image bar1; // 0x128
	private readonly Image[] pips0; // 0x130
	private readonly Image[] pips1; // 0x138
	private TextMeshProUGUI to0Label; // 0x140
	private TextMeshProUGUI to1Label; // 0x148
	private BoardView shown; // 0x150
	private bool hasShown; // 0x1F8
	private int lShot; // 0x1FC
	private int lClock; // 0x200
	private int lBeat; // 0x204
	private int lFlash; // 0x208
	private int flashTeam; // 0x20C
	private float flashEnd; // 0x210
	private float nextRender; // 0x214
	private bool dirty; // 0x218
	private static int count; // 0xA0

	// Methods

	public static ShotClockBoard Create(Vector3 centre, Vector3 facing, Material screenSource)
	{
		int index;
		UnityEngine_GameObject_o *this;
		UnityEngine_Transform_o *__this_00;
		SunsetCourt_ShotClockBoard_o *__this_01;
		MethodInfo *extraout_x1;
		MethodInfo *in_x3;
		Il2CppRuntimeInterfaceOffsetPair *pIVar1;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector3_o UStack_78;
		UnityEngine_Vector3_o UStack_6c;

		this = func_0x02615454(UnityEngine_GameObject_TypeInfo,method);
		UnityEngine_GameObject.ctor(this,"ShotClock");
		if (this != null) {
			__this_00 = UnityEngine_GameObject.get_transform(this);
			UStack_6c.x = -facing.x;
			UStack_6c.y = -facing.y;
			UStack_6c.z = -facing.z;
			pIVar1 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
			UStack_78.x = (float)pIVar1[1].offset;
			UStack_78.y = *(float *)&pIVar1[1].field_0xc;
			UStack_78.z = *(float *)&pIVar1[2].interfaceType;
			rotation = UnityEngine_Quaternion.Internal_LookRotation(&UStack_6c,&UStack_78);
			if (__this_00 != null) {
				UnityEngine_Transform.SetPositionAndRotation(__this_00,centre,rotation);
				__this_01 =  UnityEngine_GameObject.AddComponent<__Canon>(this, Method_UnityEngine_GameObject_AddComponent<ShotClockBoard>__);
				if (*(int *)&SunsetCourt_ShotClockBoard_TypeInfo.field_0xdc == 0) {
					func_0x02615088(SunsetCourt_ShotClockBoard_TypeInfo);
				}
				index = *(int *)&SunsetCourt_ShotClockBoard_TypeInfo.interfaceOffsets[10].interfaceType;
				*(int *)&SunsetCourt_ShotClockBoard_TypeInfo.interfaceOffsets[10].interfaceType = index + 1;
				if (__this_01 != null) {
					SunsetCourt_ShotClockBoard.Build(__this_01,screenSource,index,in_x3);
					return __this_01;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void Build(Material screenSource, int index)
	{
		float fVar1;
		System_RuntimeTypeHandle_o handle;
		Il2CppClass *pIVar2;
		bool bVar3;
		UnityEngine_GameObject_o *pUVar4;
		System_String_o *pSVar5;
		SunsetCourt_BoardTheme_o *pSVar6;
		undefined8 uVar7;
		undefined8 uVar8;
		UnityEngine_Texture_o *pUVar9;
		UnityEngine_Material_o *pUVar10;
		UnityEngine_Transform_o *pUVar11;
		UnityEngine_MeshRenderer_o *pUVar12;
		UnityEngine_Shader_o *shader;
		UnityEngine_GameObject_o *pUVar13;
		UnityEngine_Transform_o *pUVar14;
		UnityEngine_Camera_o *pUVar15;
		System___Canon_o *pSVar16;
		System_Type_array *components;
		System_Type_o *pSVar17;
		long lVar18;
		UnityEngine_Canvas_o *__this_00;
		UnityEngine_RectTransform_o *pUVar19;
		UnityEngine_UI_Image_o *pUVar20;
		UnityEngine_RectTransform_o *pUVar21;
		TMPro_TextMeshProUGUI_o *pTVar22;
		SunsetCourt_SevenSeg_o *pSVar23;
		UnityEngine_Sprite_o *pUVar24;
		long lVar25;
		UnityEngine_UI_Graphic_o *pUVar26;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *method_06;
		System_String_o **ppSVar27;
		Il2CppRuntimeInterfaceOffsetPair *pIVar28;
		TMPro_TextMeshProUGUI_o **ppTVar29;
		UnityEngine_Camera_o **ppUVar30;
		UnityEngine_UI_Image_array *pUVar31;
		UnityEngine_GameObject_o **ppUVar32;
		UnityEngine_Material_o **ppUVar33;
		UnityEngine_RenderTexture_o **ppUVar34;
		int iVar35;
		ulong uVar36;
		undefined1 auVar37 [16];
		undefined4 uVar38;
		undefined4 uVar39;
		undefined4 uVar40;
		undefined4 uVar41;
		undefined4 uVar42;
		undefined4 uVar43;
		undefined4 uVar44;
		undefined4 uVar45;
		UnityEngine_Vector3_o value;
		UnityEngine_Color_o UVar46;
		UnityEngine_Color_o color;
		UnityEngine_GameObject_o *pUStack_c0;
		UnityEngine_SceneManagement_Scene_o UStack_b8;
		UnityEngine_Shader_o *pUStack_b0;
		SunsetCourt_ShotClockBoard_o *pSStack_a8;
		int iStack_94;

		iStack_94 = index;
		pUStack_c0 = 0x0;
		UStack_b8.m_Handle.m_Value.m_rawData = (UnityEngine_SceneManagement_SceneHandle_o)(UnityEngine_EntityId_o)0x0;
		pUStack_b0 = 0x0;
		pSStack_a8 = this;
		func_0x02614f88(&pSStack_a8,this);
		pUVar4 = UnityEngine_Component.get_gameObject(this);
		if (pUVar4 != null) {
			UStack_b8 = UnityEngine_GameObject.get_scene(pUVar4);
			pSVar5 = UnityEngine_SceneManagement_Scene.get_name(&UStack_b8);
			if (*(int *)&SunsetCourt_BoardTheme_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_BoardTheme_TypeInfo);
			}
			pSVar6 = SunsetCourt_BoardTheme.For(pSVar5);
			pUStack_b0 = UnityEngine_Shader.Find("Universal Render Pipeline/Lit");
			uVar7 = func_0x02614f88(&pUStack_b0,pUStack_b0);
			uVar7 = SunsetCourt_ShotClockBoard.<Build>g__Solid_66_0(0x3cf5c28f,0x3cf5c28f,0x3d0f5c29,0x3f800000,uVar7,&pUStack_b0);
			if (pSVar6 == null) goto LAB_028d5600;
			uVar8 = SunsetCourt_ShotClockBoard.<Build>g__Solid_66_0((pSVar6.frame).r,(pSVar6.frame).g,(pSVar6.frame).b,(pSVar6.frame).a,uVar7,&pUStack_b0);
			SunsetCourt_ShotClockBoard.<Build>g__Block_66_1(ZEXT816(0),0,0x3d8f5c29,0x3fee147a,0x3f75c28f,0x3df5c28f,this,"Case",uVar7);
			SunsetCourt_ShotClockBoard.<Build>g__Block_66_1(ZEXT816(0),0x3ef851eb,0x3c23d70a,0x3ff851eb,0x3d8f5c29,0x3d4ccccd,this, "FrameTop",uVar8);
			SunsetCourt_ShotClockBoard.<Build>g__Block_66_1(ZEXT816(0),0xbef851eb,0x3c23d70a,0x3ff851eb,0x3d8f5c29,0x3d4ccccd,this, "FrameBottom",uVar8);
			SunsetCourt_ShotClockBoard.<Build>g__Block_66_1(0xbf6f5c29,0,0x3c23d70a,0x3d8f5c29,0x3f851eb8,0x3d4ccccd,this,"FrameLeft",uVar8);
			SunsetCourt_ShotClockBoard.<Build>g__Block_66_1(0x3f6f5c29,0,0x3c23d70a,0x3d8f5c29,0x3f851eb8,0x3d4ccccd,this,"FrameRight",uVar8);
			SunsetCourt_ShotClockBoard.<Build>g__Block_66_1(0xbf0a3d71,0xbf147ae1,0x3d8f5c29,0x3d8f5c29,0x3e0f5c29,0x3d8f5c29,this, "MountLeft",uVar7);
			SunsetCourt_ShotClockBoard.<Build>g__Block_66_1(0x3f0a3d71,0xbf147ae1,0x3d8f5c29,0x3d8f5c29,0x3e0f5c29,0x3d8f5c29,this, "MountRight",uVar7);
			auVar37 = NEON_fmov(0x3f800000,4);
			uVar42 = (pSVar6.accent).b;
			uVar44 = (pSVar6.accent).a;
			uVar38 = (pSVar6.accent).r;
			uVar40 = (pSVar6.accent).g;
			(this.accentCol).b = (float)uVar42 + (auVar37._8_4_ - (float)uVar42) * 0.12;
			(this.accentCol).a = (float)uVar44 + (auVar37._12_4_ - (float)uVar44) * 0.12;
			(this.accentCol).r = (float)uVar38 + (auVar37._0_4_ - (float)uVar38) * 0.12;
			(this.accentCol).g = (float)uVar40 + (auVar37._4_4_ - (float)uVar40) * 0.12;
			pUVar9 = UnityEngine_Texture2D.get_whiteTexture();
			pUVar10 = SunsetCourt_FxKit.Mat(pUVar9,this.accentCol,true,false,method);
			ppUVar33 = &this.glow;
			*ppUVar33 = pUVar10;
			func_0x02614f88(ppUVar33,pUVar10);
			pUVar11 = UnityEngine_Component.get_transform(this);
			pUVar12 = SunsetCourt_FxKit.Quad("Accent",pUVar11,*ppUVar33,1.8399999,0.024,method);
			if ((pUVar12 == null) || (pUVar11 = UnityEngine_Component.get_transform(pUVar12), pUVar11 == null)) goto LAB_028d5600;
			UnityEngine_Transform.set_localPosition(pUVar11,(UnityEngine_Vector3_o)(ZEXT812(0xbc8b4396bef851eb) << 0x20));
			pUVar11 = UnityEngine_Component.get_transform(this);
			pUVar12 = SunsetCourt_FxKit.Quad("AccentTop",pUVar11,this.glow,1.8399999,0.024,method);
			if ((pUVar12 == null) || (pUVar11 = UnityEngine_Component.get_transform(pUVar12), pUVar11 == null)) goto LAB_028d5600;
			UnityEngine_Transform.set_localPosition(pUVar11,(UnityEngine_Vector3_o)(ZEXT812(0xbc8b43963ef851eb) << 0x20));
			pUVar9 = func_0x02615454(UnityEngine_RenderTexture_TypeInfo);
			method_05 = 0x10;
			method_06 = 0x0;
			UnityEngine_RenderTexture.ctor(pUVar9,0x280,0x140,0x10,0,2);
			if (pUVar9 == null) goto LAB_028d5600;
			UnityEngine_Object.set_name(pUVar9,"ShotClockPage");
			UnityEngine_RenderTexture.set_useMipMap(pUVar9,true);
			UnityEngine_RenderTexture.set_autoGenerateMips(pUVar9,true);
			UnityEngine_Texture.set_filterMode(pUVar9,2);
			UnityEngine_Texture.set_anisoLevel(pUVar9,4);
			UnityEngine_Texture.set_wrapMode(pUVar9,1);
			ppUVar34 = &this.tex;
			*ppUVar34 = pUVar9;
			func_0x02614f88(ppUVar34,pUVar9);
			if (*ppUVar34 == null) goto LAB_028d5600;
			UnityEngine_RenderTexture.Create(*ppUVar34);
			pUVar11 = UnityEngine_Component.get_transform(this);
			pUVar12 = SunsetCourt_FxKit.Quad("Screen",pUVar11,0x0,1.8,0.9, method_05);
			if ((pUVar12 == null) || (pUVar11 = UnityEngine_Component.get_transform(pUVar12), pUVar11 == null)) goto LAB_028d5600;
			UnityEngine_Transform.set_localPosition(pUVar11,(UnityEngine_Vector3_o)(ZEXT412(0xbb449ba6) << 0x40));
			pUVar11 = UnityEngine_Component.get_transform(pUVar12);
			if (pUVar11 == null) goto LAB_028d5600;
			UnityEngine_Transform.set_localRotation(pUVar11,* UnityEngine_Quaternion_TypeInfo.interfaceOffsets);
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar3 = UnityEngine_Object.op_Inequality(screenSource,null);
			if (bVar3) {
				pUVar10 = func_0x02615454(UnityEngine_Material_TypeInfo);
				UnityEngine_Material.ctor(pUVar10,screenSource);
				if (pUVar10 == null) goto LAB_028d5600;
				UnityEngine_Object.set_hideFlags(pUVar10,0x14);
				ppUVar33 = &this.mat;
				*ppUVar33 = pUVar10;
				func_0x02614f88(ppUVar33,pUVar10);
				pUVar10 = *ppUVar33;
				if (pUVar10 == null) goto LAB_028d5600;
				ppSVar27 = &"_MainTex";
			}
			else {
				shader = UnityEngine_Shader.Find("Universal Render Pipeline/Unlit");
				pUVar10 = func_0x02615454(UnityEngine_Material_TypeInfo);
				UnityEngine_Material.ctor(pUVar10,shader);
				if (pUVar10 == null) goto LAB_028d5600;
				UnityEngine_Object.set_hideFlags(pUVar10,0x14);
				ppUVar33 = &this.mat;
				*ppUVar33 = pUVar10;
				func_0x02614f88(ppUVar33,pUVar10);
				pUVar10 = *ppUVar33;
				if (pUVar10 == null) goto LAB_028d5600;
				ppSVar27 = &"_BaseMap";
			}
			UnityEngine_Material.SetTexture(pUVar10,*ppSVar27,this.tex);
			UnityEngine_Renderer.set_sharedMaterial(pUVar12,this.mat);
			pSVar5 = System_Int32.ToString((int)&iStack_94);
			pSVar5 = System_String.Concat("ShotClockPage",pSVar5);
			pUVar4 = func_0x02615454(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar4,pSVar5);
			if ((pUVar4 == null) || (pUVar11 = UnityEngine_GameObject.get_transform(pUVar4), pUVar11 == null)) goto LAB_028d5600;
			value.x = (float)iStack_94 * 40.0 + 300.0;
			value.y = -1000.0;
			value.z = 0.0;
			UnityEngine_Transform.set_position(pUVar11,value);
			pUVar13 = func_0x02615454(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar13,"Camera");
			if (pUVar13 == null) goto LAB_028d5600;
			UnityEngine_GameObject.set_layer(pUVar13,5);
			pUVar11 = UnityEngine_GameObject.get_transform(pUVar13);
			pUVar14 = UnityEngine_GameObject.get_transform(pUVar4);
			if (pUVar11 == null) goto LAB_028d5600;
			UnityEngine_Transform.SetParent(pUVar11,pUVar14,false);
			pUVar15 =  UnityEngine_GameObject.AddComponent<__Canon>(pUVar13, Method_UnityEngine_GameObject_AddComponent<Camera>__);
			ppUVar30 = &this.cam;
			*ppUVar30 = pUVar15;
			func_0x02614f88(ppUVar30,pUVar15);
			if (*ppUVar30 == null) goto LAB_028d5600;
			UnityEngine_Behaviour.set_enabled(*ppUVar30,false);
			if (*ppUVar30 == null) goto LAB_028d5600;
			UnityEngine_Camera.set_orthographic(*ppUVar30,true);
			if (*ppUVar30 == null) goto LAB_028d5600;
			UnityEngine_Camera.set_orthographicSize(*ppUVar30,1.0);
			if (*ppUVar30 == null) goto LAB_028d5600;
			UnityEngine_Camera.set_nearClipPlane(*ppUVar30,0.1);
			if (*ppUVar30 == null) goto LAB_028d5600;
			UnityEngine_Camera.set_farClipPlane(*ppUVar30,4.0);
			if (*ppUVar30 == null) goto LAB_028d5600;
			UnityEngine_Camera.set_clearFlags(*ppUVar30,2);
			pUVar15 = *ppUVar30;
			if (*(int *)&SunsetCourt_ShotClockBoard_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (pUVar15 == null) goto LAB_028d5600;
			UnityEngine_Camera.set_backgroundColor(pUVar15,*SunsetCourt_ShotClockBoard_TypeInfo.interfaceOffsets);
			if (*ppUVar30 == null) goto LAB_028d5600;
			UnityEngine_Camera.set_cullingMask(*ppUVar30,0x20);
			if (*ppUVar30 == null) goto LAB_028d5600;
			UnityEngine_Camera.set_allowHDR(*ppUVar30,false);
			if (*ppUVar30 == null) goto LAB_028d5600;
			UnityEngine_Camera.set_allowMSAA(*ppUVar30,false);
			if (*ppUVar30 == null) goto LAB_028d5600;
			UnityEngine_Camera.set_targetTexture(*ppUVar30,*ppUVar34);
			pSVar16 = UnityEngine_GameObject.AddComponent<__Canon>(pUVar13, Method_UnityEngine_GameObject_AddComponent<UniversalAdditionalCameraData>__);
			if (pSVar16 == null) goto LAB_028d5600;
			*(undefined1 *)((long)&pSVar16[3].klass + 4) = 0;
			*(undefined1 *)&pSVar16[1].monitor = 0;
			*(undefined4 *)((long)&pSVar16[1].monitor + 4) = 0;
			*(undefined4 *)&pSVar16[1].field_0x10 = 0;
			*(undefined4 *)&pSVar16[3].monitor = 0;
			pIVar2 = System_Type___TypeInfo;
			pSVar16[3].field_0x13 = 0;
			components = func_0x02614ff8(pIVar2,1);
			handle.value = _DAT_06026e20;
			if (*(int *)&System_Type_TypeInfo.field_0xdc == 0) {
				func_0x02615088(System_Type_TypeInfo);
			}
			pSVar17 = System_Type.GetTypeFromHandle(handle);
			if (components == null) goto LAB_028d5600;
			if ((pSVar17 != null) && (lVar18 = func_0x0261508c(pSVar17,((components.obj).klass).element_class), lVar18 == 0)) {
		LAB_028d5608:
				uVar7 = func_0x0261549c();
				FUN_02615078(uVar7,0);
			}
			if ((int)components.Length == 0) {
		LAB_028d5604:
				ThrowIndexOutOfRangeException();
			}
			components[0] = pSVar17;
			func_0x02614f88(components.m_Items,pSVar17);
			pUVar13 = func_0x02615454(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar13,"Page",components);
			if (pUVar13 == null) goto LAB_028d5600;
			UnityEngine_GameObject.set_layer(pUVar13,5);
			pUVar11 = UnityEngine_GameObject.get_transform(pUVar13);
			pUVar14 = UnityEngine_GameObject.get_transform(pUVar4);
			if (pUVar11 == null) goto LAB_028d5600;
			UnityEngine_Transform.SetParent(pUVar11,pUVar14,false);
			__this_00 =  UnityEngine_GameObject.AddComponent<__Canon>(pUVar13, Method_UnityEngine_GameObject_AddComponent<Canvas>__);
			if (__this_00 == null) goto LAB_028d5600;
			UnityEngine_Canvas.set_renderMode(__this_00,1);
			UnityEngine_Canvas.set_worldCamera(__this_00,*ppUVar30);
			UnityEngine_Canvas.set_planeDistance(__this_00,1.0);
			pSVar16 = UnityEngine_GameObject.AddComponent<__Canon>(pUVar13, Method_UnityEngine_GameObject_AddComponent<CanvasScaler>__);
			if (pSVar16 == null) goto LAB_028d5600;
			*(undefined4 *)&pSVar16[1].monitor = 0;
			UnityEngine_UI_CanvasScaler.set_scaleFactor(pSVar16,0.625);
			pUVar11 = UnityEngine_GameObject.get_transform(pUVar13);
			if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_UIKit_TypeInfo);
			}
			pUVar19 = SunsetCourt_UIKit.Rect("P",pUVar11);
			if (pUVar19 == null) goto LAB_028d5600;
			UnityEngine_RectTransform.set_pivot(pUVar19,(UnityEngine_Vector2_o)0x3f80000000000000);
			UnityEngine_RectTransform.set_anchorMax(pUVar19,(UnityEngine_Vector2_o)0x3f80000000000000);
			UnityEngine_RectTransform.set_anchorMin(pUVar19,(UnityEngine_Vector2_o)0x3f80000000000000);
			UnityEngine_RectTransform.set_anchoredPosition(pUVar19,(UnityEngine_Vector2_o) UnityEngine_Vector2_TypeInfo.interfaceOffsets.interfaceType);
			UnityEngine_RectTransform.set_sizeDelta(pUVar19,(UnityEngine_Vector2_o)0x4400000044800000);
			pUVar11 = UnityEngine_GameObject.get_transform(pUVar4);
			pUVar14 = UnityEngine_Component.get_transform(this);
			if (pUVar11 == null) goto LAB_028d5600;
			UnityEngine_Transform.SetParent(pUVar11,pUVar14,true);
			UVar46.b = 0.07058824;
			UVar46.a = 1.0;
			UVar46.r = 0.03529412;
			UVar46.g = 0.05490196;
			pUVar20 = SunsetCourt_UIKit.Box("Display face",pUVar19,UVar46,0.0, 0x0);
			if (pUVar20 == null) goto LAB_028d5600;
			pUVar21 = UnityEngine_UI_Graphic.get_rectTransform(pUVar20);
			SunsetCourt_UIKit.Fill(pUVar21,0.0);
			uVar43 = (pSVar6.accent).b;
			uVar45 = (pSVar6.accent).a;
			uVar39 = (pSVar6.accent).r;
			uVar41 = (pSVar6.accent).g;
			pIVar28 = SunsetCourt_ShotClockBoard_TypeInfo.interfaceOffsets;
			fVar1 = *(float *)((long)&pIVar28.interfaceType + 4);
			color.r = *(float *)&pIVar28.interfaceType + ((float)uVar39 - *(float *)&pIVar28.interfaceType) * 0.55;
			color.g = fVar1 + ((float)uVar41 - fVar1) * 0.55;
			color.a = *(float *)&pIVar28.field_0xc + ((float)uVar45 - *(float *)&pIVar28.field_0xc) * 0.55;
			color.b = (float)pIVar28.offset + ((float)uVar43 - (float)pIVar28.offset) * 0.55;
			pUVar20 = SunsetCourt_UIKit.Box("Status divider",pUVar19,color,0.0, 0x0);
			if (pUVar20 == null) goto LAB_028d5600;
			pUVar21 = UnityEngine_UI_Graphic.get_rectTransform(pUVar20);
			SunsetCourt_ShotClockBoard.Place(pUVar21,48.0,376.0,928.0,3.0,method_00);
			pUVar4 = UnityEngine_Component.get_gameObject(pUVar20);
			this.divider = pUVar4;
			func_0x02614f88();
			pUVar21 = SunsetCourt_UIKit.Rect("Live",pUVar19);
			if (pUVar21 == null) goto LAB_028d5600;
			pUVar4 = UnityEngine_Component.get_gameObject(pUVar21);
			ppUVar32 = &this.live;
			*ppUVar32 = pUVar4;
			func_0x02614f88(ppUVar32,pUVar4);
			if (*ppUVar32 == null) goto LAB_028d5600;
			pUVar21 =  UnityEngine_GameObject.get_transform(*ppUVar32);
			if (pUVar21 != null) {
				if (pUVar21.klass != UnityEngine_RectTransform_TypeInfo) goto LAB_028d5614;
			}
			SunsetCourt_UIKit.Fill(pUVar21,0.0);
			if (*ppUVar32 == null) goto LAB_028d5600;
			pUVar11 = UnityEngine_GameObject.get_transform(*ppUVar32);
			pTVar22 = SunsetCourt_ShotClockBoard.Txt("Name0",pUVar11,"",44.0, * (SunsetCourt_ShotClockBoard_TypeInfo.interfaceOffsets + 8),15.0,8.0,330.0,58.0,true,method_06);
			this.n0 = pTVar22;
			func_0x02614f88();
			pTVar22 = SunsetCourt_ShotClockBoard.Txt("Name1",pUVar11,"",44.0, * (SunsetCourt_ShotClockBoard_TypeInfo.interfaceOffsets + 9),679.0,8.0, 330.0,58.0,true,method_06);
			this.n1 = pTVar22;
			func_0x02614f88();
			pTVar22 = SunsetCourt_ShotClockBoard.Txt("Mode",pUVar11,"",25.0, * (SunsetCourt_ShotClockBoard_TypeInfo.interfaceOffsets + 1),347.0,14.0, 330.0,36.0,false,method_06);
			this.tagLine = pTVar22;
			func_0x02614f88();
			pSVar23 = SunsetCourt_ShotClockBoard.Digits(pUVar11,"Score0","00",180.0,72.0,190.0, * (SunsetCourt_ShotClockBoard_TypeInfo.interfaceOffsets + 8),&pUStack_c0, method_06);
			this.segS0 = pSVar23;
			func_0x02614f88(&this.segS0,pSVar23);
			pSVar23 = SunsetCourt_ShotClockBoard.Digits(pUVar11,"Score1","00",844.0,72.0,190.0, * (SunsetCourt_ShotClockBoard_TypeInfo.interfaceOffsets + 9),&pUStack_c0, method_06);
			this.segS1 = pSVar23;
			func_0x02614f88(&this.segS1,pSVar23);
			pUVar20 = SunsetCourt_UIKit.Box("Ball0",pUVar11, * (SunsetCourt_ShotClockBoard_TypeInfo.interfaceOffsets + 4),0.0, 0x0);
			this.bar0 = pUVar20;
			func_0x02614f88(&this.bar0,pUVar20);
			if (this.bar0 == null) goto LAB_028d5600;
			pUVar21 = UnityEngine_UI_Graphic.get_rectTransform(this.bar0);
			SunsetCourt_ShotClockBoard.Place(pUVar21,34.0,272.0,292.0,10.0,method_01);
			pUVar20 = SunsetCourt_UIKit.Box("Ball1",pUVar11, * (SunsetCourt_ShotClockBoard_TypeInfo.interfaceOffsets + 4),0.0, 0x0);
			this.bar1 = pUVar20;
			func_0x02614f88(&this.bar1,pUVar20);
			if (this.bar1 == null) goto LAB_028d5600;
			pUVar21 = UnityEngine_UI_Graphic.get_rectTransform(this.bar1);
			SunsetCourt_ShotClockBoard.Place(pUVar21,698.0,272.0,292.0,10.0,method_02);
			pTVar22 = SunsetCourt_ShotClockBoard.Txt("TO0",pUVar11,"T.O.",20.0, * (SunsetCourt_ShotClockBoard_TypeInfo.interfaceOffsets + 1),34.0,292.0, 60.0,28.0,false,method_06);
			this.to0Label = pTVar22;
			func_0x02614f88(&this.to0Label,pTVar22);
			pTVar22 = SunsetCourt_ShotClockBoard.Txt("TO1",pUVar11,"T.O.",20.0, * (SunsetCourt_ShotClockBoard_TypeInfo.interfaceOffsets + 1),698.0,292.0, 60.0,28.0,false,method_06);
			this.to1Label = pTVar22;
			func_0x02614f88(&this.to1Label,pTVar22);
			iVar35 = 0;
			uVar36 = 0;
			lVar18 = 0x20;
			do {
				pUVar31 = this.pips0;
				UVar46 = *(SunsetCourt_ShotClockBoard_TypeInfo.interfaceOffsets + 4);
				pUVar24 = SunsetCourt_UIKit.get_Circle();
				pUVar20 = SunsetCourt_UIKit.Box("Pip",pUVar11,UVar46,0.0,pUVar24);
				if (pUVar31 == null) goto LAB_028d5600;
				if ((pUVar20 != null) && (lVar25 = func_0x0261508c(pUVar20,((pUVar31.obj).klass).element_class), lVar25 == 0)) goto LAB_028d5608;
				if ((uint)pUVar31.Length <= uVar36) goto LAB_028d5604;
				*(UnityEngine_UI_Image_o **)((long)pUVar31.m_Items + lVar18 + -0x20) = pUVar20;
				func_0x02614f88((long)pUVar31.m_Items + lVar18 + -0x20,pUVar20);
				pUVar31 = this.pips0;
				if (pUVar31 == null) goto LAB_028d5600;
				if ((uint)pUVar31.Length <= uVar36) goto LAB_028d5604;
				pUVar26 = *(UnityEngine_UI_Graphic_o **)((long)pUVar31.m_Items + lVar18 + -0x20);
				if (pUVar26 == null) goto LAB_028d5600;
				pUVar21 = UnityEngine_UI_Graphic.get_rectTransform(pUVar26);
				SunsetCourt_ShotClockBoard.Place(pUVar21,(float)iVar35 + 100.0,297.0,18.0,18.0,method_03);
				pUVar31 = this.pips1;
				UVar46 = *(SunsetCourt_ShotClockBoard_TypeInfo.interfaceOffsets + 4);
				pUVar24 = SunsetCourt_UIKit.get_Circle();
				pUVar20 = SunsetCourt_UIKit.Box("Pip",pUVar11,UVar46,0.0,pUVar24);
				if (pUVar31 == null) goto LAB_028d5600;
				if ((pUVar20 != null) && (lVar25 = func_0x0261508c(pUVar20,((pUVar31.obj).klass).element_class), lVar25 == 0)) goto LAB_028d5608;
				if ((uint)pUVar31.Length <= uVar36) goto LAB_028d5604;
				*(UnityEngine_UI_Image_o **)((long)pUVar31.m_Items + lVar18 + -0x20) = pUVar20;
				func_0x02614f88((long)pUVar31.m_Items + lVar18 + -0x20,pUVar20);
				pUVar31 = this.pips1;
				if (pUVar31 == null) goto LAB_028d5600;
				if ((uint)pUVar31.Length <= uVar36) goto LAB_028d5604;
				pUVar26 = *(UnityEngine_UI_Graphic_o **)((long)pUVar31.m_Items + lVar18 + -0x20);
				if (pUVar26 == null) goto LAB_028d5600;
				pUVar21 = UnityEngine_UI_Graphic.get_rectTransform(pUVar26);
				SunsetCourt_ShotClockBoard.Place(pUVar21,(float)iVar35 + 764.0,297.0,18.0,18.0,method_04);
				lVar18 = lVar18 + 8;
				uVar36 = uVar36 + 1;
				iVar35 = iVar35 + 0x1a;
			} while (lVar18 != 0x48);
			pTVar22 = SunsetCourt_ShotClockBoard.Txt("Roster0",pUVar11,"",24.0, * (SunsetCourt_ShotClockBoard_TypeInfo.interfaceOffsets + 3),10.0,328.0, 340.0,40.0,false,method_06);
			this.r0 = pTVar22;
			func_0x02614f88();
			pTVar22 = SunsetCourt_ShotClockBoard.Txt("Roster1",pUVar11,"",24.0, * (SunsetCourt_ShotClockBoard_TypeInfo.interfaceOffsets + 3),674.0,328.0, 340.0,40.0,false,method_06);
			this.r1 = pTVar22;
			func_0x02614f88();
			pSVar23 = SunsetCourt_ShotClockBoard.Digits(pUVar11,"ShotClock","00",512.0,62.0,176.0, * (SunsetCourt_ShotClockBoard_TypeInfo.interfaceOffsets + 5), &this.shotGroup,method_06);
			this.segShot = pSVar23;
			func_0x02614f88(&this.segShot,pSVar23);
			pSVar23 = SunsetCourt_ShotClockBoard.Digits(pUVar11,"GameClockSmall","00:00",512.0,256.0,56.0, * (SunsetCourt_ShotClockBoard_TypeInfo.interfaceOffsets + 7), &this.smallClockGroup,method_06);
			this.segClockSmall = pSVar23;
			func_0x02614f88(&this.segClockSmall,pSVar23);
			pSVar23 = SunsetCourt_ShotClockBoard.Digits(pUVar11,"GameClock","00:00",512.0,106.0,100.0, * (SunsetCourt_ShotClockBoard_TypeInfo.interfaceOffsets + 7), &this.bigClockGroup,method_06);
			this.segClockBig = pSVar23;
			func_0x02614f88(&this.segClockBig,pSVar23);
			pTVar22 = SunsetCourt_ShotClockBoard.Txt("ClockLabel",pUVar11,"",26.0, * (SunsetCourt_ShotClockBoard_TypeInfo.interfaceOffsets + 1),347.0,222.0, 330.0,36.0,false,method_06);
			this.clockLabel = pTVar22;
			func_0x02614f88();
			pTVar22 = SunsetCourt_ShotClockBoard.Txt("Status",pUVar11,"",40.0, * (SunsetCourt_ShotClockBoard_TypeInfo.interfaceOffsets + 3),24.0,384.0, 976.0,52.0,false,method_06);
			this.status = pTVar22;
			func_0x02614f88();
			pTVar22 = SunsetCourt_ShotClockBoard.Txt("Header",pUVar11,"",26.0, * (SunsetCourt_ShotClockBoard_TypeInfo.interfaceOffsets + 1),24.0,448.0, 976.0,36.0,false,method_06);
			this.header = pTVar22;
			func_0x02614f88(&this.header,pTVar22);
			if (this.live == null) goto LAB_028d5600;
			UnityEngine_GameObject.SetActive(this.live,false);
			pUVar21 = SunsetCourt_UIKit.Rect("ShotOnly",pUVar19);
			if (pUVar21 == null) goto LAB_028d5600;
			pUVar4 = UnityEngine_Component.get_gameObject(pUVar21);
			ppUVar32 = &this.shotOnly;
			*ppUVar32 = pUVar4;
			func_0x02614f88(ppUVar32,pUVar4);
			if (*ppUVar32 == null) goto LAB_028d5600;
			pUVar21 =  UnityEngine_GameObject.get_transform(*ppUVar32);
			if (pUVar21 != null) {
				if (pUVar21.klass != UnityEngine_RectTransform_TypeInfo) goto LAB_028d5614;
			}
			SunsetCourt_UIKit.Fill(pUVar21,0.0);
			if (*ppUVar32 != null) {
				pUVar11 = UnityEngine_GameObject.get_transform(*ppUVar32);
				pSVar23 = SunsetCourt_ShotClockBoard.Digits(pUVar11,"ShotBig","00",512.0,34.0,400.0, * (SunsetCourt_ShotClockBoard_TypeInfo.interfaceOffsets + 5),&pUStack_c0, method_06);
				this.segShotBig = pSVar23;
				func_0x02614f88(&this.segShotBig,pSVar23);
				if (this.shotOnly != null) {
					pUVar11 = UnityEngine_GameObject.get_transform(this.shotOnly);
					pTVar22 = SunsetCourt_ShotClockBoard.Txt("ShotLabel",pUVar11,"SHOT CLOCK",30.0, * (SunsetCourt_ShotClockBoard_TypeInfo.interfaceOffsets + 1),24.0,450.0,976.0,44.0,false,method_06);
					this.shotOnlyLabel = pTVar22;
					func_0x02614f88(&this.shotOnlyLabel,pTVar22);
					if (this.shotOnly != null) {
						UnityEngine_GameObject.SetActive(this.shotOnly,false);
						pUVar19 = SunsetCourt_UIKit.Rect("Idle",pUVar19);
						if (pUVar19 != null) {
							pUVar4 = UnityEngine_Component.get_gameObject(pUVar19);
							ppUVar32 = &this.idle;
							*ppUVar32 = pUVar4;
							func_0x02614f88(ppUVar32,pUVar4);
							if (*ppUVar32 != null) {
								pUVar19 =  UnityEngine_GameObject.get_transform(*ppUVar32);
								if (pUVar19 != null) {
									if (pUVar19.klass != UnityEngine_RectTransform_TypeInfo) {
		LAB_028d5614:
										FUN_026156ac();
									}
								}
								SunsetCourt_UIKit.Fill(pUVar19,0.0);
								if (*ppUVar32 != null) {
									pUVar11 = UnityEngine_GameObject.get_transform(*ppUVar32);
									pTVar22 = SunsetCourt_ShotClockBoard.Txt("IdleTag",pUVar11,"",40.0, * (SunsetCourt_ShotClockBoard_TypeInfo.interfaceOffsets + 2), 24.0,26.0,976.0,52.0,false,method_06);
									this.idleTag = pTVar22;
									func_0x02614f88();
									pTVar22 = SunsetCourt_ShotClockBoard.Txt("IdleBig",pUVar11,"",128.0, * (SunsetCourt_ShotClockBoard_TypeInfo.interfaceOffsets + 8), 24.0,84.0,976.0,150.0,true,method_06);
									this.idleBig = pTVar22;
									func_0x02614f88();
									pTVar22 = SunsetCourt_ShotClockBoard.Txt("IdleSub",pUVar11,"",40.0, * (SunsetCourt_ShotClockBoard_TypeInfo.interfaceOffsets + 3), 24.0,258.0,976.0,56.0,false,method_06);
									this.idleSub = pTVar22;
									func_0x02614f88();
									SunsetCourt_ShotClockBoard.Txt("IdleHint",pUVar11,"NEXT GAME",24.0, * (SunsetCourt_ShotClockBoard_TypeInfo.interfaceOffsets + 1),24.0,326.0, 976.0,34.0,false,method_06);
									pTVar22 = SunsetCourt_ShotClockBoard.Txt("IdleRules",pUVar11,"",32.0, * (SunsetCourt_ShotClockBoard_TypeInfo.interfaceOffsets + 1), 24.0,392.0,976.0,96.0,false,method_06);
									ppTVar29 = &this.idleRules;
									*ppTVar29 = pTVar22;
									func_0x02614f88(ppTVar29,pTVar22);
									if (*ppTVar29 != null) {
										TMPro_TMP_Text.set_textWrappingMode(*ppTVar29,1);
										return;
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_028d5600:
		ThrowNullReferenceException();
	}

	private static void Place(RectTransform rt, float x, float y, float w, float h)
	{
		long lVar1;
		UnityEngine_Vector2_o value;

		UnityEngine_RectTransform.set_pivot(rt,(UnityEngine_Vector2_o)0x3f80000000000000);
		UnityEngine_RectTransform.set_anchorMax(rt,(UnityEngine_Vector2_o)0x3f80000000000000);
		UnityEngine_RectTransform.set_anchorMin(rt,(UnityEngine_Vector2_o)0x3f80000000000000);
		value.y = -y;
		value.x = x;
		UnityEngine_RectTransform.set_anchoredPosition(rt,value);
		if (rt != null) {
			lVar1 = rt.m_CachedPtr;
			if (lVar1 == 0) {
				FUN_05931ee8(rt,0);
			}
			if (pcRam00000000063ba2c0 == (code *)0x0) {
				pcRam00000000063ba2c0 = (code *)func_0x02614fa0(&UNK_0117ef01 /* constant table: int[] {1953066581, 1735279993, 778399337, 1952671058} */);
			}
			(*pcRam00000000063ba2c0)(lVar1,&stack0xffffffffffffffe8);
			return;
		}
		ThrowNullReferenceException(0,0);
	}

	private static SevenSeg Digits(Transform parent, string name, string layout, float centreX, float y, float h, Color col, out GameObject group)
	{
		int iVar1;
		int iVar2;
		UnityEngine_RectTransform_o *rt;
		SunsetCourt_SevenSeg_o *this;
		UnityEngine_RectTransform_o *__this_00;
		UnityEngine_GameObject_o *pUVar3;
		float fVar4;
		UnityEngine_Vector2_o UVar5;
		UnityEngine_Vector2_o value;

		if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		rt = SunsetCourt_UIKit.Rect(name,parent);
		SunsetCourt_UIKit.Fill(rt,0.0);
		this = func_0x02615454(SunsetCourt_SevenSeg_TypeInfo);
		SunsetCourt_SevenSeg.ctor(this,rt,layout,0.0,y,h,col);
		if ((this != null) && (rt != null)) {
			fVar4 = this._Width_k__BackingField;
			iVar1 = UnityEngine_Transform.get_childCount(rt);
			if (0 < iVar1) {
				iVar1 = 0;
				do {
					__this_00 =  UnityEngine_Transform.GetChild(rt,iVar1);
					if (__this_00 == null) goto LAB_028d5d10;
					if (__this_00.klass != UnityEngine_RectTransform_TypeInfo) {
						FUN_026156ac(__this_00);
					}
					UVar5 = UnityEngine_RectTransform.get_anchoredPosition(__this_00);
					value.x = centreX + fVar4 * -0.5 + UVar5.x;
					value.y = UVar5.y + 0.0;
					UnityEngine_RectTransform.set_anchoredPosition(__this_00,value);
					iVar1 = iVar1 + 1;
					iVar2 = UnityEngine_Transform.get_childCount(rt);
				} while (iVar1 < iVar2);
			}
			pUVar3 = UnityEngine_Component.get_gameObject(rt);
			*group = pUVar3;
			func_0x02614f88(group,pUVar3);
			return this;
		}
		LAB_028d5d10:
		ThrowNullReferenceException();
	}

	private static TextMeshProUGUI Txt(string name, Transform parent, string s, float size, Color c, float x, float y, float w, float h, bool heavy)
	{
		TMPro_TextMeshProUGUI_o *this;
		UnityEngine_RectTransform_o *rt;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;

		if (heavy) {
			if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			this = SunsetCourt_UIKit.Title(name,parent,s,size,c,0x202,0.0,false);
		}
		else {
			if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			this = SunsetCourt_UIKit.Label(name,parent,s,size,c,true,0x202,3.0);
		}
		if (this != null) {
			rt = TMPro_TMP_Text.get_rectTransform(this);
			method_00 = extraout_x1;
			if (*(int *)&SunsetCourt_ShotClockBoard_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_ShotClockBoard_TypeInfo);
				method_00 = extraout_x1_00;
			}
			SunsetCourt_ShotClockBoard.Place(rt,x,y,w,h,method_00);
			TMPro_TMP_Text.set_enableAutoSizing(this,true);
			TMPro_TMP_Text.set_fontSizeMax(this,size);
			TMPro_TMP_Text.set_fontSizeMin(this,size * 0.4);
			return this;
		}
		ThrowNullReferenceException();
	}

	private bool Same(in BoardView v, int shotS, int clockS, int beat, int flash)
	{
		bool bVar1;
		undefined4 uVar2;
		undefined4 uVar3;
		undefined4 uVar4;
		undefined4 uVar5;
		undefined4 uVar6;
		undefined4 uVar7;
		undefined4 uVar8;
		undefined4 uVar9;

		if ((((((((this.hasShown == false) || (v.game != (this.shown).game)) || (this.lShot != shotS)) || (((this.lClock != clockS || (this.lBeat != beat)) || ((this.lFlash != flash || ((v.s0 != (this.shown).s0 || (v.s1 != (this.shown).s1)))))))) || (v.ball != (this.shown).ball)) || (((((v.winner != (this.shown).winner || (v.to0 != (this.shown).to0)) || (v.to1 != (this.shown).to1)) || ((v.toMax != (this.shown).toMax || (v.shotRuns != (this.shown).shotRuns)))) || ((uVar2 = (this.shown).statusCol.r, uVar3 = (this.shown).statusCol.g, uVar8 = (this.shown).statusCol.b, uVar9 = (this.shown).statusCol.a, uVar4 = (v.statusCol).r, uVar5 = (v.statusCol).g, uVar6 = (v.statusCol).b, uVar7 = (v.statusCol).a, 9.9999994e-11 <= ((float)uVar7 - (float)uVar9) * ((float)uVar7 - (float)uVar9) + ((float)uVar6 - (float)uVar8) * ((float)uVar6 - (float)uVar8) + ((float)uVar4 - (float)uVar2) * ((float)uVar4 - (float)uVar2) + ((float)uVar5 - (float)uVar3) * ((float)uVar5 - (float)uVar3) || ((bVar1 = System_String.op_Equality(v.name0,(this.shown).name0), !bVar1 || (bVar1 = System_String.op_Equality(v.name1,(this.shown).name1), !bVar1)))))))) || ((bVar1 = System_String.op_Equality(v.status,(this.shown).status), !bVar1 || (((bVar1 = System_String.op_Equality(v.head,(this.shown).head), !bVar1 || (bVar1 = System_String.op_Equality(v.mode,(this.shown).mode), !bVar1)) || (bVar1 = System_String.op_Equality(v.roster0,(this.shown).roster0), !bVar1)))))) || (((bVar1 = System_String.op_Equality(v.roster1,(this.shown).roster1), !bVar1 || (bVar1 = System_String.op_Equality(v.idleTitle,(this.shown).idleTitle), !bVar1)) || ((bVar1 = System_String.op_Equality(v.idleSub,(this.shown).idleSub), !bVar1 || (bVar1 = System_String.op_Equality(v.idleRules,(this.shown).idleRules), !bVar1)))))) {
			func_0x05c33a70(&this.shown,v,0xa8);
			func_0x02614f88(&(this.shown).name0,0);
			bVar1 = false;
			this.lShot = shotS;
			this.hasShown = true;
			this.lClock = clockS;
			this.lBeat = beat;
			this.lFlash = flash;
		}
		else {
			bVar1 = true;
		}
		return bVar1;
	}

	public void Show(in BoardView v)
	{
		bool bVar1;
		Il2CppRuntimeInterfaceOffsetPair *pIVar2;
		System_String_o **ppSVar3;
		Il2CppRuntimeInterfaceOffsetPair *pIVar4;
		Il2CppRuntimeInterfaceOffsetPair *pIVar5;
		bool bVar6;
		int iVar7;
		TMPro_TextMeshProUGUI_o *pTVar8;
		System_String_o *pSVar9;
		UnityEngine_Material_o *pUVar10;
		MethodInfo *method_00;
		MethodInfo *in_x6;
		uint shotS;
		int iVar11;
		Il2CppRuntimeInterfaceOffsetPair *pIVar12;
		long lVar13;
		SunsetCourt_SevenSeg_o *pSVar14;
		uint beat;
		float fVar15;
		float fVar16;
		UnityEngine_Color_o c;

		fVar15 = UnityEngine_Time.get_unscaledTime();
		if (v.game == false) {
			bVar1 = true;
			shotS = 0xffffffff;
			iVar7 = -1;
		LAB_028d61b0:
			iVar11 = -1;
			if (bVar1) goto LAB_028d61c8;
		LAB_028d61d4:
			beat = (int)(fVar15 / 0.16) & 1;
		}
		else {
			fVar16 = v.shot;
			if (0.0 <= fVar16) {
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				shotS = (uint)(float)(int)fVar16;
				if (0x62 < (int)shotS) {
					shotS = 99;
				}
				if (v.game == false) {
					iVar7 = -1;
					bVar1 = true;
					goto LAB_028d61b0;
				}
			}
			else {
				shotS = 0xffffffff;
			}
			fVar16 = v.clock;
			if (0.0 <= fVar16) {
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				iVar7 = (int)(float)(int)fVar16;
				if (0x176e < iVar7) {
					iVar7 = 5999;
				}
				if (v.game != false) goto LAB_028d6124;
			}
			else {
				iVar7 = -1;
		LAB_028d6124:
				if ((this.hasShown != false) && ((this.shown).game != false)) {
					if ((this.shown).s0 < v.s0) {
						iVar11 = 0;
					}
					else {
						if (v.s1 <= (this.shown).s1) goto LAB_028d6180;
						iVar11 = 1;
					}
					this.flashTeam = iVar11;
					this.flashEnd = fVar15 + 1.3;
				}
		LAB_028d6180:
				if (v.game != false) {
					bVar1 = v.shotRuns == false || shotS != 0;
					if (this.flashEnd <= fVar15) goto LAB_028d61b0;
					iVar11 = this.flashTeam;
					if (bVar1) goto LAB_028d61c8;
					goto LAB_028d61d4;
				}
			}
			iVar11 = -1;
			bVar1 = true;
		LAB_028d61c8:
			if (-1 < iVar11) goto LAB_028d61d4;
			beat = 0;
		}
		bVar6 = SunsetCourt_ShotClockBoard.Same(this,v,shotS,iVar7,beat,iVar11,in_x6);
		if (bVar6) {
			return;
		}
		this.dirty = true;
		if (this.live == null) goto LAB_028d660c;
		UnityEngine_GameObject.SetActive(this.live,false);
		if (this.idle == null) goto LAB_028d660c;
		UnityEngine_GameObject.SetActive(this.idle,v.game == false);
		if (this.shotOnly == null) goto LAB_028d660c;
		UnityEngine_GameObject.SetActive(this.shotOnly,v.game);
		if (this.divider == null) goto LAB_028d660c;
		UnityEngine_GameObject.SetActive(this.divider,v.game == false);
		if (v.game == false) {
			pTVar8 = this.idleTag;
			if (pTVar8 == null) goto LAB_028d660c;
			pSVar9 = "";
			if (v.mode != null) {
				pSVar9 = v.mode;
			}
			(*(code *)(pTVar8.klass.vtable)._63_get_text.method) (pTVar8,pSVar9,(pTVar8.klass.vtable)._64_set_text.methodPtr);
			pTVar8 = this.idleBig;
			if (pTVar8 == null) goto LAB_028d660c;
			pSVar9 = "";
			if (v.idleTitle != null) {
				pSVar9 = v.idleTitle;
			}
			(*(code *)(pTVar8.klass.vtable)._63_get_text.method) (pTVar8,pSVar9,(pTVar8.klass.vtable)._64_set_text.methodPtr);
			pTVar8 = this.idleSub;
			if (pTVar8 == null) goto LAB_028d660c;
			pSVar9 = "";
			if (v.idleSub != null) {
				pSVar9 = v.idleSub;
			}
			(*(code *)(pTVar8.klass.vtable)._63_get_text.method) (pTVar8,pSVar9,(pTVar8.klass.vtable)._64_set_text.methodPtr);
			pTVar8 = this.idleRules;
			if (pTVar8 == null) goto LAB_028d660c;
			pSVar9 = "";
			if (v.idleRules != null) {
				pSVar9 = v.idleRules;
			}
			(*(code *)(pTVar8.klass.vtable)._63_get_text.method) (pTVar8,pSVar9,(pTVar8.klass.vtable)._64_set_text.methodPtr);
			pUVar10 = this.glow;
			if (pUVar10 == null) goto LAB_028d660c;
			goto LAB_028d65ec;
		}
		if (((int)shotS < 0) || (-1 < v.winner)) {
			pSVar14 = this.segShotBig;
			if (*(int *)&SunsetCourt_ShotClockBoard_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (pSVar14 == null) goto LAB_028d660c;
			SunsetCourt_SevenSeg.SetColor(pSVar14,* (SunsetCourt_ShotClockBoard_TypeInfo.interfaceOffsets + 4));
			if (this.segShotBig == null) goto LAB_028d660c;
			SunsetCourt_SevenSeg.Set(this.segShotBig,"  ",true);
			pTVar8 = this.shotOnlyLabel;
			if (pTVar8 == null) goto LAB_028d660c;
			ppSVar3 = &"SHOT CLOCK";
			if (-1 < v.winner) {
				ppSVar3 = &"FINAL";
			}
			(*(code *)(pTVar8.klass.vtable)._63_get_text.method) (pTVar8,*ppSVar3,(pTVar8.klass.vtable)._64_set_text.methodPtr);
		}
		else {
			pSVar14 = this.segShotBig;
			if (bVar1) {
				if (v.shotRuns == false) {
					if (*(int *)&SunsetCourt_ShotClockBoard_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					pIVar12 = SunsetCourt_ShotClockBoard_TypeInfo.interfaceOffsets;
					pIVar2 = pIVar12 + 7;
					pIVar4 = pIVar12 + 7;
					pIVar5 = pIVar12 + 7;
					pIVar12 = pIVar12 + 7;
				}
				else {
					iVar7 = *(int *)&SunsetCourt_ShotClockBoard_TypeInfo.field_0xdc;
					if (shotS < 6) goto LAB_028d6454;
					if (iVar7 == 0) {
						func_0x02615088();
					}
					pIVar12 = SunsetCourt_ShotClockBoard_TypeInfo.interfaceOffsets;
					pIVar2 = pIVar12 + 6;
					pIVar4 = pIVar12 + 6;
					pIVar5 = pIVar12 + 6;
					pIVar12 = pIVar12 + 6;
				}
			}
			else {
				iVar7 = *(int *)&SunsetCourt_ShotClockBoard_TypeInfo.field_0xdc;
		LAB_028d6454:
				if (iVar7 == 0) {
					func_0x02615088();
				}
				pIVar12 = SunsetCourt_ShotClockBoard_TypeInfo.interfaceOffsets;
				pIVar2 = pIVar12 + 5;
				pIVar4 = pIVar12 + 5;
				pIVar5 = pIVar12 + 5;
				pIVar12 = pIVar12 + 5;
			}
			if (pSVar14 == null) goto LAB_028d660c;
			c.a = *(undefined4 *)&pIVar12.field_0xc;
			c.b = pIVar5.offset;
			c.g = *(undefined4 *)((long)&pIVar4.interfaceType + 4);
			c.r = *(undefined4 *)&pIVar2.interfaceType;
			SunsetCourt_SevenSeg.SetColor(pSVar14,c);
			pSVar14 = this.segShotBig;
			pSVar9 = "  ";
			if (!(bool)(beat != 0 & (bVar1 ^ 1U))) {
				pSVar9 = SunsetCourt_ShotClockBoard.Two(shotS,method_00);
			}
			if (pSVar14 == null) goto LAB_028d660c;
			SunsetCourt_SevenSeg.Set(pSVar14,pSVar9,true);
			pTVar8 = this.shotOnlyLabel;
			if (pTVar8 == null) goto LAB_028d660c;
			(*(code *)(pTVar8.klass.vtable)._63_get_text.method) (pTVar8,"SHOT CLOCK",(pTVar8.klass.vtable)._64_set_text.methodPtr);
		}
		pUVar10 = this.glow;
		if (pUVar10 != null) {
		LAB_028d65ec:
			iVar7 = UnityEngine_Shader.PropertyToID("_Color","_Color");
			lVar13 = pUVar10.m_CachedPtr;
			if (lVar13 != 0) {
				if (*(int *)&UnityEngine_Material_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				if (pcRam00000000063b8f98 == (code *)0x0) {
					pcRam00000000063b8f98 = (code *)func_0x02614fa0(&UNK_0116ad9c /* constant table: int[] {1953066581, 1735279993, 778399337, 1702125901} */);
				}
				(*pcRam00000000063b8f98)(lVar13,iVar7,&stack0xffffffffffffffc0);
				return;
			}
			FUN_05931ee8(pUVar10,0);
		}
		LAB_028d660c:
		ThrowNullReferenceException();
	}

	private static string Two(int n)
	{
		uint uVar1;
		System_String_o *str1;
		uint uStack_14;

		if (0x62 < n) {
			n = 99;
		}
		uVar1 = n & (n >> 0x1f ^ 0xffffffffU);
		uStack_14 = uVar1;
		str1 = System_Int32.ToString((int)&uStack_14);
		if (uVar1 < 10) {
			str1 = System_String.Concat(" ",str1);
		}
		return str1;
	}

	public void SetVisible(bool on)
	{
		bool bVar1;
		UnityEngine_GameObject_o *pUVar2;
		long lVar3;

		pUVar2 = UnityEngine_Component.get_gameObject(this);
		if (pUVar2 != null) {
			bVar1 = UnityEngine_GameObject.get_activeSelf(pUVar2);
			if (bVar1 == on) {
				return;
			}
			pUVar2 = UnityEngine_Component.get_gameObject(this);
			if (pUVar2 != null) {
				if (pUVar2 == null) {
					ThrowNullReferenceException(0,on,0);
				}
				lVar3 = pUVar2.m_CachedPtr;
				if (lVar3 == 0) {
					FUN_05931ee8(pUVar2,0);
				}
				if (pcRam00000000063b9c08 == (code *)0x0) {
					pcRam00000000063b9c08 = (code *)func_0x02614fa0(&UNK_0119c57f /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
				}
				(*pcRam00000000063b9c08)(lVar3,on);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void LateUpdate()
	{
		bool bVar1;
		long lVar2;
		UnityEngine_Camera_o *pUVar3;
		float fVar4;

		if ((this.dirty != false) && (fVar4 = UnityEngine_Time.get_unscaledTime(), this.nextRender <= fVar4)) {
			pUVar3 = this.cam;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar1 = UnityEngine_Object.op_Equality(pUVar3,null);
			if (!bVar1) {
				if (*(int *)&SunsetCourt_BoardRender_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar1 = SunsetCourt_BoardRender.TryTake();
				if (bVar1) {
					this.dirty = false;
					fVar4 = UnityEngine_Time.get_unscaledTime();
					this.nextRender = fVar4 + 0.08;
					if (this.tex != null) {
						bVar1 = UnityEngine_RenderTexture.IsCreated(this.tex);
						if (!bVar1) {
							if (this.tex == null) goto LAB_028d680c;
							UnityEngine_RenderTexture.Create(this.tex);
						}
						UnityEngine_Canvas.ForceUpdateCanvases();
						pUVar3 = this.cam;
						if (pUVar3 != null) {
							if (pUVar3 == null) {
								ThrowNullReferenceException(0,0);
							}
							lVar2 = pUVar3.m_CachedPtr;
							if (lVar2 == 0) {
								FUN_05931ee8(pUVar3,0);
							}
							if (pcRam00000000063b8598 == (code *)0x0) {
								pcRam00000000063b8598 = (code *)func_0x02614fa0(&UNK_0113b808 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667139} */);
							}
							(*pcRam00000000063b8598)(lVar2);
							return;
						}
					}
		LAB_028d680c:
					ThrowNullReferenceException();
				}
			}
		}
		return;
	}

	private void OnDestroy()
	{
		bool bVar1;
		UnityEngine_Material_o *pUVar2;
		MethodInfo *extraout_x1;
		undefined8 uVar3;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		longlong lVar4;
		UnityEngine_RenderTexture_o *x;

		x = this.tex;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			UnityEngine_RenderTexture.Release(this.tex);
			UnityEngine_Object.Destroy(this.tex);
		}
		bVar1 = UnityEngine_Object.op_Inequality(this.mat,null);
		if (bVar1) {
			UnityEngine_Object.Destroy(this.mat);
		}
		bVar1 = UnityEngine_Object.op_Inequality(this.glow,null);
		if (bVar1) {
			pUVar2 = this.glow;
			uVar3 = 0;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				uVar3 = extraout_x1_01;
			}
			lVar4 = 0;
			if (pUVar2 != null) {
				lVar4 = pUVar2.m_CachedPtr;
			}
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (pcRam00000000063b9db8 == (code *)0x0) {
				pcRam00000000063b9db8 = (code *)func_0x02614fa0(&UNK_011474be /* constant table: int[] {1953066581, 1735279993, 778399337, 1701470799} */);
			}
			(*pcRam00000000063b9db8)(0,lVar4);
			return;
		}
		return;
	}

	public void .ctor()
	{
		Il2CppClass *pIVar1;
		UnityEngine_UI_Image_array *pUVar2;
		undefined1 auVar3 [16];

		pIVar1 = UnityEngine_UI_Image___TypeInfo;
		auVar3 = NEON_fmov(0x3f800000,4);
		(this.accentCol).b = (float)(int)auVar3._8_8_;
		(this.accentCol).a = (float)(int)((ulong)auVar3._8_8_ >> 0x20);
		(this.accentCol).r = (float)(int)auVar3._0_8_;
		(this.accentCol).g = (float)(int)((ulong)auVar3._0_8_ >> 0x20);
		pUVar2 = func_0x02614ff8(pIVar1,5);
		this.pips0 = pUVar2;
		func_0x02614f88(&this.pips0,pUVar2);
		pUVar2 = func_0x02614ff8(UnityEngine_UI_Image___TypeInfo,5);
		this.pips1 = pUVar2;
		func_0x02614f88(&this.pips1,pUVar2);
		this.lShot = -2;
		this.lClock = -2;
		this.flashEnd = -1.0;
		this.dirty = true;
		this.lFlash = -1;
		this.flashTeam = -1;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}

	private static void .cctor()
	{
		SunsetCourt_ShotClockBoard_c *pSVar1;
		Il2CppRuntimeInterfaceOffsetPair *pIVar2;

		pIVar2 = SunsetCourt_ShotClockBoard_TypeInfo.interfaceOffsets;
		*(undefined8 *)&pIVar2.offset = 0x3f8000003d60e0e1;
		pIVar2.interfaceType = 0x3d0080813cc0c0c1;
		pSVar1 = SunsetCourt_ShotClockBoard_TypeInfo;
		pIVar2 = SunsetCourt_ShotClockBoard_TypeInfo.interfaceOffsets;
		*(undefined8 *)&pIVar2[1].offset = 0x3f8000003f38b8b9;
		pIVar2[1].interfaceType = 0x3f20a0a13f169697;
		pIVar2 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar2[2].offset = 0x3f8000003e808081;
		pIVar2[2].interfaceType = 0x3f38b8b93f800000;
		pIVar2 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar2[3].offset = 0x3f8000003f7afafb;
		pIVar2[3].interfaceType = 0x3f76f6f73f74f4f5;
		pIVar2 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar2[4].offset = 0x3f8000003e38b8b9;
		pIVar2[4].interfaceType = 0x3e0888893df0f0f1;
		pIVar2 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar2[5].offset = 0x3f8000003e008081;
		pIVar2[5].interfaceType = 0x3e30b0b13f800000;
		pIVar2 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar2[6].offset = 0x3f8000003e40c0c1;
		pIVar2[6].interfaceType = 0x3ec0c0c13f800000;
		pIVar2 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar2[7].offset = 0x3f8000003e20a0a1;
		pIVar2[7].interfaceType = 0x3f30b0b13f800000;
		pIVar2 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar2[8].offset = 0x3f8000003f800000;
		pIVar2[8].interfaceType = 0x3f44c4c53e808081;
		pIVar2 = pSVar1.interfaceOffsets;
		*(undefined8 *)&pIVar2[9].offset = 0x3f8000003e30b0b1;
		pIVar2[9].interfaceType = 0x3f0080813f800000;
		return;
	}

	[CompilerGenerated]
	private Material <Build>g__Solid|66_0(Color c, ref ShotClockBoard.<>c__DisplayClass66_0 )
	{
		UnityEngine_Material_o *this;
		UnityEngine_Shader_o *shader;
		UnityEngine_Color_o value;

		shader = *param_6;
		this = func_0x02615454(UnityEngine_Material_TypeInfo);
		UnityEngine_Material.ctor(this,shader);
		if (this != null) {
			UnityEngine_Object.set_hideFlags(this,0x14);
			value.g = (float)param_2;
			value.r = (float)param_1;
			value.a = (float)param_4;
			value.b = (float)param_3;
			UnityEngine_Material.SetColor(this,"_BaseColor",value);
			UnityEngine_Material.SetFloat(this,"_Smoothness",0.5);
			return this;
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	private void <Build>g__Block|66_1(string name, Vector3 pos, Vector3 size, Material m, ref ShotClockBoard.<>c__DisplayClass66_0 )
	{
		uint uVar1;
		System_ValueTuple___Canon__bool__o key;
		System_ValueTuple___Canon__bool__o key_00;
		bool bVar2;
		int iVar3;
		UnityEngine_Object_o *pUVar4;
		UnityEngine_Object_o *pUVar5;
		UnityEngine_Transform_o *pUVar6;
		UnityEngine_Transform_o *parent;
		UnityEngine_GameObject_o *this;
		Il2CppClass *pIVar7;
		UnityEngine_Material_array *value;
		System_String_o *pSVar8;
		MethodInfo *method;
		MethodInfo *method_00;
		UnityEngine_Object_c *pUVar9;
		ulong uVar10;
		ulong uVar11;
		UnityEngine_Material_o *pUVar12;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSVar13;
		float fVar14;
		float fVar15;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Bounds_o UStack_a8;
		undefined8 uStack_90;
		float fStack_88;
		UnityEngine_Material_o *pUStack_78;

		pUVar4 = UnityEngine_GameObject.CreatePrimitive(3);
		if (pUVar4 != null) {
			UnityEngine_Object.set_name(pUVar4,param_8);
			pUVar5 =  UnityEngine_GameObject.GetComponent<__Canon>(pUVar4, Method_UnityEngine_GameObject_GetComponent<Collider>__);
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088(UnityEngine_Object_TypeInfo);
			}
			UnityEngine_Object.Destroy(pUVar5);
			pUVar6 = UnityEngine_GameObject.get_transform(pUVar4);
			parent = UnityEngine_Component.get_transform(param_7);
			if (pUVar6 != null) {
				UnityEngine_Transform.SetParent(pUVar6,parent,false);
				pUVar6 = UnityEngine_GameObject.get_transform(pUVar4);
				if (pUVar6 != null) {
					value_00.y = (float)param_2;
					value_00.x = (float)param_1;
					value_00.z = param_3;
					UnityEngine_Transform.set_localPosition(pUVar6,value_00);
					pUVar6 = UnityEngine_GameObject.get_transform(pUVar4);
					if (pUVar6 != null) {
						value_01.y = (float)param_5;
						value_01.x = (float)param_4;
						value_01.z = param_6;
						UnityEngine_Transform.set_localScale(pUVar6,value_01);
						pUVar4 =  UnityEngine_GameObject.GetComponent<__Canon>(pUVar4,  Method_UnityEngine_GameObject_GetComponent<MeshRenderer>__);
						if (pUVar4 != null) {
							UnityEngine_Renderer.set_sharedMaterial(pUVar4,param_9);
							SunsetCourt_FxKit.Plain(pUVar4,method);
							if (*(int *)&SunsetCourt_ToonLook_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							fStack_88 = 0.0;
							uStack_90 = 0;
							pUStack_78 = 0x0;
							if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							bVar2 = UnityEngine_Object.op_Equality(pUVar4,null);
							if (!bVar2) {
								if (pUVar4 == null) {
		LAB_02967d40:
									ThrowNullReferenceException();
								}
								pUVar9 = pUVar4.klass;
								if (pUVar9 == UnityEngine_ParticleSystemRenderer_TypeInfo) {
									return 0;
								}
								if (pUVar9 == UnityEngine_LineRenderer_TypeInfo) {
									return 0;
								}
								if (pUVar9 == UnityEngine_TrailRenderer_TypeInfo) {
									return 0;
								}
								if (((byte)pUVar9.field_0x128 < (byte)UnityEngine_SkinnedMeshRenderer_TypeInfo.field_0x128) || (*(UnityEngine_SkinnedMeshRenderer_c **) ((long)pUVar9.rgctx_data + (ulong)(byte)UnityEngine_SkinnedMeshRenderer_TypeInfo.field_0x128 * 8 + -8) != UnityEngine_SkinnedMeshRenderer_TypeInfo)) {
									this = UnityEngine_Component.get_gameObject(pUVar4);
									if (this == null) goto LAB_02967d40;
									iVar3 = UnityEngine_GameObject.get_layer(this);
									if (iVar3 != 5) {
										pUVar5 =  UnityEngine_Component.GetComponent<__Canon>(pUVar4,  Method_UnityEngine_Component_GetComponent<TMP_Text>__);
										bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
										if (!bVar2) {
											if (*(int *)&SunsetCourt_ToonLook_TypeInfo.field_0xdc == 0) {
												func_0x02615088();
											}
											bVar2 = UnityEngine_Object.op_Equality( SunsetCourt_ToonLook_TypeInfo.interfaceOffsets. interfaceType,null);
											if (bVar2) {
												pIVar7 =  UnityEngine_Shader.Find("SunsetCourt/ToonTex");
												SunsetCourt_ToonLook_TypeInfo.interfaceOffsets.interfaceType = pIVar7;
												func_0x02614f88(SunsetCourt_ToonLook_TypeInfo.interfaceOffsets,pIVar7);
											}
											bVar2 = UnityEngine_Object.op_Equality( SunsetCourt_ToonLook_TypeInfo.interfaceOffsets. interfaceType,null);
											if (!bVar2) {
												value = UnityEngine_Renderer.get_sharedMaterials(pUVar4);
												UnityEngine_Renderer.get_bounds(&UStack_a8,pUVar4);
												uStack_90 = CONCAT44(UStack_a8.m_Extents.y + UStack_a8.m_Extents.y, UStack_a8.m_Extents.x + UStack_a8.m_Extents.x);
												fStack_88 = UStack_a8.m_Extents.z + UStack_a8.m_Extents.z;
												fVar14 = (float)func_0x02822268(&uStack_90,0);
												if (value != null) {
													if ((int)value.Length < 1) {
														iVar3 = 0;
													}
													else {
														iVar3 = 0;
														uVar11 = 0;
														uVar10 = value.Length & 0xffffffff;
														do {
															pUVar12 = value[uVar11];
															bVar2 = UnityEngine_Object.op_Equality(pUVar12, 0x0);
															if (!bVar2) {
																if (pUVar12 == null) goto LAB_02967d40;
																pUVar5 =  UnityEngine_Material.get_shader(pUVar12);
																bVar2 = UnityEngine_Object.op_Equality(pUVar5,null);
																if (!bVar2) {
																	pIVar7 = SunsetCourt_ToonLook_TypeInfo.interfaceOffsets[1]. interfaceType;
																	pUVar5 =  UnityEngine_Material.get_shader(pUVar12);
																	if ((pUVar5 == null) || (pSVar8 = UnityEngine_Object.get_name(pUVar5), pIVar7 == null)) goto LAB_02967d40;
																	bVar2 = System_Collections_Generic_HashSet<__Canon>.Contains(pIVar7,pSVar8, 

																										Method_System_Collections_Generic_HashSet<string>_Contains__);
																	if (bVar2) {
																		pSVar8 = UnityEngine_Material.GetTag(pUVar12,"CourtworkKeepPBR",false);
																		bVar2 = System_String.op_Equality(pSVar8,"1");
																		if (((!bVar2) && ((bVar2 = UnityEngine_Material.HasProperty(pUVar12,"_Surface"), !bVar2 || (fVar15 = UnityEngine_Material.GetFloat(pUVar12,"_Surface"), fVar15 <= 0.5)))) && ((bVar2 = UnityEngine_Material.HasProperty(pUVar12,"_AlphaClip"), !bVar2 || (fVar15 = UnityEngine_Material.GetFloat(pUVar12,"_AlphaClip"), fVar15 <= 0.5)))) {
																			pSVar13 = *(System_Collections_Generic_Dictionary_TKey__TValue__o **)&SunsetCourt_ToonLook_TypeInfo.interfaceOffsets .offset;
																			UStack_a8.m_Center.x = 0.0;
																			UStack_a8.m_Center.y = 0.0;
																			UStack_a8.m_Center.z = 0.0;
																			UStack_a8.m_Extents.x = 0.0;
																			System_ValueTuple<__Canon,_bool>.ctor(&UStack_a8, pUVar12,fVar14 < 5.0, 0x0);
																			if (pSVar13 == null) goto LAB_02967d40;
																			method_00 =  CONCAT44(UStack_a8.m_Extents.x,UStack_a8.m_Center.z);
																			key._8_4_ = UStack_a8.m_Center.z;
																			key.Item1 = UStack_a8.m_Center._0_8_;
																			key._12_4_ = UStack_a8.m_Extents.x;
																			bVar2 = System_Collections_Generic_Dictionary<ValueTuple<__Canon,_bool>,___Canon>.TryGetValue(pSVar13,key,(System___Canon_o **)&pUStack_78, 

																										Method_System_Collections_Generic_Dictionary<ValueTuple<Material,_bool>,_Material>_TryGetValue__);
																			if (bVar2) {
																				method_00 = 0x0;
																				bVar2 = UnityEngine_Object.op_Equality(pUStack_78, 0x0);
																				if (bVar2) goto LAB_02967c8c;
																			}
																			else {
		LAB_02967c8c:
																				pUStack_78 = SunsetCourt_ToonLook.Make(pUVar12,fVar14 < 5.0,method_00);
																				pSVar13 = *(System_Collections_Generic_Dictionary_TKey__TValue__o **)&SunsetCourt_ToonLook_TypeInfo. interfaceOffsets.offset;
																				UStack_a8.m_Center.x = 0.0;
																				UStack_a8.m_Center.y = 0.0;
																				UStack_a8.m_Center.z = 0.0;
																				UStack_a8.m_Extents.x = 0.0;
																				System_ValueTuple<__Canon,_bool>.ctor(&UStack_a8, pUVar12,fVar14 < 5.0, 0x0);
																				if (pSVar13 ==  0x0) goto LAB_02967d40;
																				key_00._8_4_ = UStack_a8.m_Center.z;
																				key_00.Item1 = UStack_a8.m_Center._0_8_;
																				key_00._12_4_ = UStack_a8.m_Extents.x;
																				System_Collections_Generic_Dictionary<ValueTuple<__Canon,_bool>,___Canon>.set_Item(pSVar13,key_00,pUStack_78,  Method_System_Collections_Generic_Dictionary<ValueTuple<Material,_bool>,_Material>_set_Item__);
																			}
																			pUVar12 = pUStack_78;
																			func_0x022f20cc(value,pUStack_78);
																			func_0x022edd4c(value,uVar11,pUVar12);
																			iVar3 = 1;
																		}
																	}
																}
															}
															uVar1 = (uint)value.Length;
															uVar10 = (ulong)uVar1;
															uVar11 = uVar11 + 1;
														} while ((long)uVar11 < (long)(int)uVar1);
													}
													if (iVar3 == 0) {
														return 0;
													}
													UnityEngine_Renderer.set_sharedMaterials(pUVar4,value);
													return iVar3;
												}
												goto LAB_02967d40;
											}
										}
									}
								}
							}
							return 0;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}
}

