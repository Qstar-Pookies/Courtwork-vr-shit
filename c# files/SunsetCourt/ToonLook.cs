// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
public static class ToonLook // TypeDefIndex: 2647
{
	// Fields
	public const float Amount = 0;
	public const float Retro = 1;
	public const string InkPass = "CWInk";
	private const float OutlineMaxSize = 5;
	public const float CartoonInk = 0.7;
	public const string InkFeature = "CW Ink";
	private static Shader toon; // 0x0
	private static readonly Dictionary<ValueTuple<Material, bool>, Material> cache; // 0x8
	private static readonly HashSet<string> convert; // 0x10
	public const float InkScale = 0;
	public const float PropInk = 0.0045;
	public const float CharCel = 0;
	public const float BallInk = 0.0045;
	public const float WorldCel = 0;
	public const float MapInk = 0;
	public const float Comic = 0;
	public static readonly Vector4 ComicInk; // 0x18
	public static readonly Vector4 ComicCool; // 0x28
	public static readonly Vector4 ComicHatch; // 0x38

	// Methods

	[RuntimeInitializeOnLoadMethod(1)]
	private static void Init()
	{
		bool bVar1;
		SunsetCourt_ToonLook_c *method_00;
		MethodInfo *method_01;
		UnityEngine_Events_UnityAction_Scene__LoadSceneMode__o *pUVar2;
		System_Action_o *pSVar3;
		System_Delegate_o *pSVar4;
		System_Delegate_o *pSVar5;
		System_Delegate_o *a;
		Il2CppRuntimeInterfaceOffsetPair *pIVar6;

		method_00 = SunsetCourt_ToonLook_TypeInfo;
		if (*(int *)&SunsetCourt_ToonLook_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		SunsetCourt_ToonLook.SetGlobals(method_00);
		SunsetCourt_ToonLook.ApplyOutlines(method_01);
		pUVar2 =  func_0x02615454(UnityEngine_Events_UnityAction<Scene,_LoadSceneMode>_TypeInfo);
		UnityEngine_Events_UnityAction<Scene,___Il2CppInt32Enum>.ctor(pUVar2,0x0, (longlong)Method_SunsetCourt_ToonLook_OnLoaded__,null);
		if (*(int *)&UnityEngine_SceneManagement_SceneManager_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		UnityEngine_SceneManagement_SceneManager.remove_sceneLoaded(pUVar2);
		pUVar2 =  func_0x02615454(UnityEngine_Events_UnityAction<Scene,_LoadSceneMode>_TypeInfo);
		UnityEngine_Events_UnityAction<Scene,___Il2CppInt32Enum>.ctor(pUVar2,0x0, (longlong)Method_SunsetCourt_ToonLook_OnLoaded__,null);
		UnityEngine_SceneManagement_SceneManager.add_sceneLoaded(pUVar2);
		pSVar3 = func_0x02615454(System_Action_TypeInfo);
		System_Action.ctor(pSVar3,0x0,(longlong)Method_SunsetCourt_ToonLook_Restore__);
		if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		UnityEngine_Application.remove_quitting(pSVar3);
		pSVar3 = func_0x02615454(System_Action_TypeInfo);
		System_Action.ctor(pSVar3,0x0,(longlong)Method_SunsetCourt_ToonLook_Restore__);
		if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		a = *(System_Delegate_o **)&UnityEngine_Application_TypeInfo.interfaceOffsets[3].offset;
		do {
			pSVar4 = System_Delegate.Combine(a,pSVar3);
			if ((pSVar4 != null) && (pSVar4.klass != System_Action_TypeInfo)) {
				FUN_026156ac(pSVar4);
			}
			pIVar6 = UnityEngine_Application_TypeInfo.interfaceOffsets;
			pSVar5 = func_0x02708750(a,pSVar4,&pIVar6[3].offset);
			DataMemoryBarrier(2,3);
			pSVar4 = a;
			if (pSVar5 != a) {
				pSVar4 = pSVar5;
			}
			func_0x026166d0(&pIVar6[3].offset);
			bVar1 = pSVar4 != a;
			a = pSVar4;
		} while (bVar1);
		return;
	}

	public static void ApplyOutlines()
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		System___Canon_array *pSVar4;
		System_String_o *pSVar5;
		UnityEngine_Material_o *this;
		UnityEngine_Object_o *pUVar6;
		uint uVar7;
		float fVar8;

		if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar2 = SunsetCourt_GameSettings.get_CartoonOutlines();
		fVar8 = 0.7;
		if (!bVar2) {
			fVar8 = 0.0;
		}
		UnityEngine_Shader.SetGlobalFloat("_CW_InkScale",fVar8);
		pSVar4 = UnityEngine_Resources.FindObjectsOfTypeAll<__Canon>( Method_UnityEngine_Resources_FindObjectsOfTypeAll<ScriptableRendererFeature>__);
		if (pSVar4 == null) {
		LAB_029672ec:
			ThrowNullReferenceException();
		}
		uVar1 = (uint)pSVar4.Length;
		if (0 < (int)uVar1) {
			uVar7 = 0;
			do {
				pUVar6 = pSVar4[(int)uVar7];
				if (pUVar6 == null) goto LAB_029672ec;
				pSVar5 = UnityEngine_Object.get_name(pUVar6);
				bVar3 = System_String.op_Equality(pSVar5,"CW Ink");
				if ((bVar3) && (bVar2 != (*(char *)&pUVar6[1].klass != '\0'))) {
					*(bool *)&pUVar6[1].klass = bVar2;
				}
				uVar1 = (uint)pSVar4.Length;
				uVar7 = uVar7 + 1;
			} while ((int)uVar7 < (int)uVar1);
		}
		if (!bVar2) {
			return;
		}
		if (*(int *)&SunsetCourt_ToonLook_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pSVar4 = UnityEngine_Resources.FindObjectsOfTypeAll<__Canon>( Method_UnityEngine_Resources_FindObjectsOfTypeAll<Material>__);
		if (pSVar4 != null) {
			uVar1 = (uint)pSVar4.Length;
			if (0 < (int)uVar1) {
				bVar2 = false;
				uVar7 = 0;
				do {
					this = pSVar4[(int)uVar7];
					if (this == null) goto LAB_02967504;
					pUVar6 = UnityEngine_Material.get_shader(this);
					if (!bVar2) {
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar2 = true;
					}
					bVar3 = UnityEngine_Object.op_Inequality(pUVar6,null);
					pSVar5 = "";
					if (bVar3) {
						pUVar6 =  UnityEngine_Material.get_shader(this);
						if (pUVar6 == null) goto LAB_02967504;
						pSVar5 = UnityEngine_Object.get_name(pUVar6);
					}
					bVar3 = System_String.op_Equality(pSVar5,"SunsetCourt/GymSurface");
					if ((((bVar3) || (bVar3 = System_String.op_Equality(pSVar5,"SunsetCourt/City"), bVar3)) || ((bVar3 = System_String.op_Equality(pSVar5,"SunsetCourt/ToonTex"), bVar3 && (fVar8 = UnityEngine_Material.GetFloat(this,"_OutlineWidth"), fVar8 <= 0.0)))) && (bVar3 = UnityEngine_Material.GetShaderPassEnabled(this,"CWInk"), bVar3)) {
						UnityEngine_Material.SetShaderPassEnabled(this,"CWInk",false);
					}
					uVar1 = (uint)pSVar4.Length;
					uVar7 = uVar7 + 1;
				} while ((int)uVar7 < (int)uVar1);
			}
			return;
		}
		LAB_02967504:
		ThrowNullReferenceException();
	}

	private static void SkipEmptyInk()
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		System___Canon_array *pSVar4;
		UnityEngine_Object_o *pUVar5;
		System_String_o *a;
		UnityEngine_Material_o *this;
		uint uVar6;
		float fVar7;

		pSVar4 = UnityEngine_Resources.FindObjectsOfTypeAll<__Canon>( Method_UnityEngine_Resources_FindObjectsOfTypeAll<Material>__);
		if (pSVar4 != null) {
			uVar1 = (uint)pSVar4.Length;
			if (0 < (int)uVar1) {
				bVar2 = false;
				uVar6 = 0;
				do {
					this = pSVar4[(int)uVar6];
					if (this == null) goto LAB_02967504;
					pUVar5 = UnityEngine_Material.get_shader(this);
					if (!bVar2) {
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar2 = true;
					}
					bVar3 = UnityEngine_Object.op_Inequality(pUVar5,null);
					a = "";
					if (bVar3) {
						pUVar5 =  UnityEngine_Material.get_shader(this);
						if (pUVar5 == null) goto LAB_02967504;
						a = UnityEngine_Object.get_name(pUVar5);
					}
					bVar3 = System_String.op_Equality(a,"SunsetCourt/GymSurface");
					if ((((bVar3) || (bVar3 = System_String.op_Equality(a,"SunsetCourt/City"), bVar3)) || ((bVar3 = System_String.op_Equality(a,"SunsetCourt/ToonTex"), bVar3 && (fVar7 = UnityEngine_Material.GetFloat(this,"_OutlineWidth"), fVar7 <= 0.0)))) && (bVar3 = UnityEngine_Material.GetShaderPassEnabled(this,"CWInk"), bVar3)) {
						UnityEngine_Material.SetShaderPassEnabled(this,"CWInk",false);
					}
					uVar1 = (uint)pSVar4.Length;
					uVar6 = uVar6 + 1;
				} while ((int)uVar6 < (int)uVar1);
			}
			return;
		}
		LAB_02967504:
		ThrowNullReferenceException();
	}

	private static void Restore()
	{
		uint uVar1;
		bool bVar2;
		System___Canon_array *pSVar3;
		System_String_o *a;
		UnityEngine_Object_o *this;
		uint uVar4;

		pSVar3 = UnityEngine_Resources.FindObjectsOfTypeAll<__Canon>( Method_UnityEngine_Resources_FindObjectsOfTypeAll<ScriptableRendererFeature>__);
		if (pSVar3 != null) {
			uVar1 = (uint)pSVar3.Length;
			if (0 < (int)uVar1) {
				uVar4 = 0;
				do {
					this = pSVar3[(int)uVar4];
					if (this == null) goto LAB_029675c8;
					a = UnityEngine_Object.get_name(this);
					bVar2 = System_String.op_Equality(a,"CW Ink");
					if (bVar2) {
						*(undefined1 *)&this[1].klass = 0;
					}
					uVar1 = (uint)pSVar3.Length;
					uVar4 = uVar4 + 1;
				} while ((int)uVar4 < (int)uVar1);
			}
			return;
		}
		LAB_029675c8:
		ThrowNullReferenceException();
	}

	public static void SetGlobals()
	{
		bool bVar1;
		int iVar2;
		UnityEngine_Texture_o *value;

		UnityEngine_Shader.SetGlobalFloat("_CW_Toon",0.0);
		UnityEngine_Shader.SetGlobalFloat("_CW_InkScale",0.0);
		UnityEngine_Shader.SetGlobalFloat("_CW_CharCel",0.0);
		UnityEngine_Shader.SetGlobalFloat("_CW_WorldCel",0.0);
		UnityEngine_Shader.SetGlobalFloat("_CW_MapInk",0.0);
		value =  UnityEngine_Resources.Load<__Canon>("CWBrush", Method_UnityEngine_Resources_Load<Texture2D>__);
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		UnityEngine_Object.op_Inequality(value,null);
		UnityEngine_Shader.SetGlobalFloat("_CW_Comic",0.0);
		bVar1 = UnityEngine_Object.op_Inequality(value,null);
		if (bVar1) {
			UnityEngine_Shader.SetGlobalTexture("_CW_Brush",value);
		}
		if (*(int *)&SunsetCourt_ToonLook_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		UnityEngine_Shader.SetGlobalVector("_CW_ComicInk", *&SunsetCourt_ToonLook_TypeInfo.interfaceOffsets[1].offset);
		UnityEngine_Shader.SetGlobalVector("_CW_ComicCool", *&SunsetCourt_ToonLook_TypeInfo.interfaceOffsets[2].offset);
		UnityEngine_Shader.SetGlobalVector("_CW_ComicHatch", *&SunsetCourt_ToonLook_TypeInfo.interfaceOffsets[3].offset);
		UnityEngine_Shader.SetGlobalFloat("_CW_RefPass",1.0);
		iVar2 = UnityEngine_Shader.PropertyToID("_CW_Retro");
		if (pcRam00000000063b8de0 == (code *)0x0) {
			pcRam00000000063b8de0 = (code *)func_0x02614fa0(&UNK_0112d306 /* constant table: int[] {1953066581, 1735279993, 778399337, 1684105299} */);
		}
		(*pcRam00000000063b8de0)(0x3f800000,iVar2);
		return;
	}

	private static void OnLoaded(Scene s, LoadSceneMode mode)
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		System___Canon_array *pSVar4;
		System_String_o *pSVar5;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		UnityEngine_Material_o *this;
		UnityEngine_Object_o *pUVar6;
		uint uVar7;
		float fVar8;

		method_00 = (ulong)(uint)mode;
		if (*(int *)&SunsetCourt_ToonLook_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method_00 = extraout_x1_00;
		}
		SunsetCourt_ToonLook.ConvertScene(s,method_00);
		if (*(int *)&SunsetCourt_GameSettings_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar2 = SunsetCourt_GameSettings.get_CartoonOutlines();
		fVar8 = 0.7;
		if (!bVar2) {
			fVar8 = 0.0;
		}
		UnityEngine_Shader.SetGlobalFloat("_CW_InkScale",fVar8);
		pSVar4 = UnityEngine_Resources.FindObjectsOfTypeAll<__Canon>( Method_UnityEngine_Resources_FindObjectsOfTypeAll<ScriptableRendererFeature>__);
		if (pSVar4 == null) {
		LAB_029672ec:
			ThrowNullReferenceException();
		}
		uVar1 = (uint)pSVar4.Length;
		if (0 < (int)uVar1) {
			uVar7 = 0;
			do {
				pUVar6 = pSVar4[(int)uVar7];
				if (pUVar6 == null) goto LAB_029672ec;
				pSVar5 = UnityEngine_Object.get_name(pUVar6);
				bVar3 = System_String.op_Equality(pSVar5,"CW Ink");
				if ((bVar3) && (bVar2 != (*(char *)&pUVar6[1].klass != '\0'))) {
					*(bool *)&pUVar6[1].klass = bVar2;
				}
				uVar1 = (uint)pSVar4.Length;
				uVar7 = uVar7 + 1;
			} while ((int)uVar7 < (int)uVar1);
		}
		if (!bVar2) {
			return;
		}
		if (*(int *)&SunsetCourt_ToonLook_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pSVar4 = UnityEngine_Resources.FindObjectsOfTypeAll<__Canon>( Method_UnityEngine_Resources_FindObjectsOfTypeAll<Material>__);
		if (pSVar4 != null) {
			uVar1 = (uint)pSVar4.Length;
			if (0 < (int)uVar1) {
				bVar2 = false;
				uVar7 = 0;
				do {
					this = pSVar4[(int)uVar7];
					if (this == null) goto LAB_02967504;
					pUVar6 = UnityEngine_Material.get_shader(this);
					if (!bVar2) {
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar2 = true;
					}
					bVar3 = UnityEngine_Object.op_Inequality(pUVar6,null);
					pSVar5 = "";
					if (bVar3) {
						pUVar6 =  UnityEngine_Material.get_shader(this);
						if (pUVar6 == null) goto LAB_02967504;
						pSVar5 = UnityEngine_Object.get_name(pUVar6);
					}
					bVar3 = System_String.op_Equality(pSVar5,"SunsetCourt/GymSurface");
					if ((((bVar3) || (bVar3 = System_String.op_Equality(pSVar5,"SunsetCourt/City"), bVar3)) || ((bVar3 = System_String.op_Equality(pSVar5,"SunsetCourt/ToonTex"), bVar3 && (fVar8 = UnityEngine_Material.GetFloat(this,"_OutlineWidth"), fVar8 <= 0.0)))) && (bVar3 = UnityEngine_Material.GetShaderPassEnabled(this,"CWInk"), bVar3)) {
						UnityEngine_Material.SetShaderPassEnabled(this,"CWInk",false);
					}
					uVar1 = (uint)pSVar4.Length;
					uVar7 = uVar7 + 1;
				} while ((int)uVar7 < (int)uVar1);
			}
			return;
		}
		LAB_02967504:
		ThrowNullReferenceException();
	}

	public static int ConvertScene(Scene s)
	{
		uint uVar1;
		bool bVar2;
		int iVar3;
		UnityEngine_GameObject_array *pUVar4;
		System___Canon_array *pSVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_02;
		ulong uVar6;
		Il2CppClass *pIVar7;
		int iVar8;
		ulong uVar9;
		ulong uVar10;
		UnityEngine_SceneManagement_Scene_o UStack_48;

		UStack_48.m_Handle.m_Value.m_rawData = s.m_Handle.m_Value.m_rawData;
		if (*(int *)&SunsetCourt_ToonLook_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_ToonLook_TypeInfo,method);
			method = extraout_x1_00;
		}
		pIVar7 = SunsetCourt_ToonLook_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(pIVar7,null);
		if (bVar2) {
			pIVar7 = UnityEngine_Shader.Find("SunsetCourt/ToonTex");
			SunsetCourt_ToonLook_TypeInfo.interfaceOffsets.interfaceType = pIVar7;
			func_0x02614f88(SunsetCourt_ToonLook_TypeInfo.interfaceOffsets,pIVar7);
		}
		bVar2 = UnityEngine_Object.op_Equality( SunsetCourt_ToonLook_TypeInfo.interfaceOffsets.interfaceType, 0x0);
		if ((!bVar2) && (bVar2 = UnityEngine_SceneManagement_Scene.IsValid(&UStack_48), bVar2)) {
			pUVar4 = UnityEngine_SceneManagement_Scene.GetRootGameObjects(&UStack_48);
			if (pUVar4 == null) {
		LAB_02967800:
				ThrowNullReferenceException();
			}
			uVar1 = (uint)pUVar4.Length;
			if (0 < (int)uVar1) {
				uVar9 = 0;
				iVar8 = 0;
				do {
					if (uVar1 <= uVar9) {
		LAB_029677fc:
						ThrowIndexOutOfRangeException();
					}
					if ((pUVar4[uVar9] == null) || (pSVar5 = UnityEngine_GameObject.GetComponentsInChildren<__Canon>(pUVar4[uVar9],true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Renderer>__), pSVar5 == null)) goto LAB_02967800;
					if (0 < (int)pSVar5.Length) {
						uVar10 = 0;
						uVar6 = pSVar5.Length & 0xffffffff;
						method_00 = extraout_x1_01;
						do {
							if (uVar6 <= uVar10) goto LAB_029677fc;
							iVar3 = SunsetCourt_ToonLook.Convert(pSVar5[uVar10],method_00);
							uVar1 = (uint)pSVar5.Length;
							uVar6 = (ulong)uVar1;
							uVar10 = uVar10 + 1;
							iVar8 = iVar3 + iVar8;
							method_00 = extraout_x1_02;
						} while ((long)uVar10 < (long)(int)uVar1);
					}
					uVar1 = (uint)pUVar4.Length;
					uVar9 = uVar9 + 1;
					if ((int)uVar1 <= (int)uVar9) {
						return iVar8;
					}
				} while( true );
			}
		}
		return 0;
	}

	public static int Convert(Renderer r)
	{
		uint uVar1;
		System_ValueTuple___Canon__bool__o key;
		System_ValueTuple___Canon__bool__o key_00;
		bool bVar2;
		int iVar3;
		UnityEngine_GameObject_o *this;
		UnityEngine_Object_o *pUVar4;
		Il2CppClass *pIVar5;
		UnityEngine_Material_array *value;
		System_String_o *pSVar6;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		UnityEngine_LineRenderer_c *pUVar7;
		ulong uVar8;
		ulong uVar9;
		UnityEngine_Material_o *pUVar10;
		System_Collections_Generic_Dictionary_TKey__TValue__o *pSVar11;
		float fVar12;
		float fVar13;
		UnityEngine_Bounds_o UStack_a8;
		undefined8 uStack_90;
		float fStack_88;
		UnityEngine_Material_o *pUStack_78;

		fStack_88 = 0.0;
		uStack_90 = 0;
		pUStack_78 = 0x0;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(r,null);
		if (!bVar2) {
			if (r == null) {
		LAB_02967d40:
				ThrowNullReferenceException();
			}
			pUVar7 = r.klass;
			if (pUVar7 == UnityEngine_ParticleSystemRenderer_TypeInfo) {
				return 0;
			}
			if (pUVar7 == UnityEngine_LineRenderer_TypeInfo) {
				return 0;
			}
			if (pUVar7 == UnityEngine_TrailRenderer_TypeInfo) {
				return 0;
			}
			if (((byte)pUVar7.field_0x128 < (byte)UnityEngine_SkinnedMeshRenderer_TypeInfo.field_0x128) || (*(UnityEngine_SkinnedMeshRenderer_c **) ((long)pUVar7.rgctx_data + (ulong)(byte)UnityEngine_SkinnedMeshRenderer_TypeInfo.field_0x128 * 8 + -8) != UnityEngine_SkinnedMeshRenderer_TypeInfo)) {
				this = UnityEngine_Component.get_gameObject(r);
				if (this == null) goto LAB_02967d40;
				iVar3 = UnityEngine_GameObject.get_layer(this);
				if (iVar3 != 5) {
					pUVar4 =  UnityEngine_Component.GetComponent<__Canon>(r,  Method_UnityEngine_Component_GetComponent<TMP_Text>__);
					bVar2 = UnityEngine_Object.op_Inequality(pUVar4,null);
					if (!bVar2) {
						if (*(int *)&SunsetCourt_ToonLook_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar2 = UnityEngine_Object.op_Equality( SunsetCourt_ToonLook_TypeInfo.interfaceOffsets.interfaceType, 0x0);
						if (bVar2) {
							pIVar5 =  UnityEngine_Shader.Find("SunsetCourt/ToonTex");
							SunsetCourt_ToonLook_TypeInfo.interfaceOffsets.interfaceType = pIVar5;
							func_0x02614f88(SunsetCourt_ToonLook_TypeInfo.interfaceOffsets,pIVar5);
						}
						bVar2 = UnityEngine_Object.op_Equality( SunsetCourt_ToonLook_TypeInfo.interfaceOffsets.interfaceType, 0x0);
						if (!bVar2) {
							value = UnityEngine_Renderer.get_sharedMaterials(r);
							UnityEngine_Renderer.get_bounds(&UStack_a8,r);
							uStack_90 = CONCAT44(UStack_a8.m_Extents.y + UStack_a8.m_Extents.y, UStack_a8.m_Extents.x + UStack_a8.m_Extents.x);
							fStack_88 = UStack_a8.m_Extents.z + UStack_a8.m_Extents.z;
							fVar12 = (float)func_0x02822268(&uStack_90,0);
							if (value != null) {
								if ((int)value.Length < 1) {
									iVar3 = 0;
								}
								else {
									iVar3 = 0;
									uVar9 = 0;
									uVar8 = value.Length & 0xffffffff;
									do {
										pUVar10 = value[uVar9];
										bVar2 = UnityEngine_Object.op_Equality(pUVar10,null);
										if (!bVar2) {
											if (pUVar10 == null) goto LAB_02967d40;
											pUVar4 =  UnityEngine_Material.get_shader(pUVar10);
											bVar2 = UnityEngine_Object.op_Equality(pUVar4,null);
											if (!bVar2) {
												pIVar5 = SunsetCourt_ToonLook_TypeInfo.interfaceOffsets[1].interfaceType;
												pUVar4 =  UnityEngine_Material.get_shader(pUVar10);
												if ((pUVar4 == null) || (pSVar6 = UnityEngine_Object.get_name(pUVar4), pIVar5 == null)) goto LAB_02967d40;
												bVar2 = System_Collections_Generic_HashSet<__Canon>.Contains(pIVar5, pSVar6,  Method_System_Collections_Generic_HashSet<string>_Contains__);
												if (bVar2) {
													pSVar6 = UnityEngine_Material.GetTag(pUVar10,"CourtworkKeepPBR",false);
													bVar2 = System_String.op_Equality(pSVar6,"1");
													if (((!bVar2) && ((bVar2 = UnityEngine_Material.HasProperty(pUVar10,"_Surface"), !bVar2 || (fVar13 = UnityEngine_Material.GetFloat(pUVar10,"_Surface"), fVar13 <= 0.5)))) && ((bVar2 = UnityEngine_Material.HasProperty(pUVar10,"_AlphaClip"), !bVar2 || (fVar13 = UnityEngine_Material.GetFloat(pUVar10,"_AlphaClip"), fVar13 <= 0.5)))) {
														pSVar11 = *(System_Collections_Generic_Dictionary_TKey__TValue__o **) &SunsetCourt_ToonLook_TypeInfo.interfaceOffsets.offset;
														UStack_a8.m_Center.x = 0.0;
														UStack_a8.m_Center.y = 0.0;
														UStack_a8.m_Center.z = 0.0;
														UStack_a8.m_Extents.x = 0.0;
														System_ValueTuple<__Canon,_bool>.ctor(&UStack_a8, pUVar10,fVar12 < 5.0, 0x0);
														if (pSVar11 == null) goto LAB_02967d40;
														method_00 =  CONCAT44(UStack_a8.m_Extents.x,UStack_a8.m_Center.z);
														key._8_4_ = UStack_a8.m_Center.z;
														key.Item1 = UStack_a8.m_Center._0_8_;
														key._12_4_ = UStack_a8.m_Extents.x;
														bVar2 = System_Collections_Generic_Dictionary<ValueTuple<__Canon,_bool>,___Canon>.TryGetValue(pSVar11,key,(System___Canon_o **)&pUStack_78,  Method_System_Collections_Generic_Dictionary<ValueTuple<Material,_bool>,_Material>_TryGetValue__);
														if (bVar2) {
															method_00 = 0x0;
															bVar2 = UnityEngine_Object.op_Equality(pUStack_78, 0x0);
															if (bVar2) goto LAB_02967c8c;
														}
														else {
		LAB_02967c8c:
															pUStack_78 = SunsetCourt_ToonLook.Make(pUVar10,fVar12 < 5.0,method_00);
															pSVar11 = *(System_Collections_Generic_Dictionary_TKey__TValue__o **) &SunsetCourt_ToonLook_TypeInfo.interfaceOffsets.offset;
															UStack_a8.m_Center.x = 0.0;
															UStack_a8.m_Center.y = 0.0;
															UStack_a8.m_Center.z = 0.0;
															UStack_a8.m_Extents.x = 0.0;
															System_ValueTuple<__Canon,_bool>.ctor(&UStack_a8, pUVar10,fVar12 < 5.0, 0x0);
															if (pSVar11 == null) goto LAB_02967d40;
															key_00._8_4_ = UStack_a8.m_Center.z;
															key_00.Item1 = UStack_a8.m_Center._0_8_;
															key_00._12_4_ = UStack_a8.m_Extents.x;
															System_Collections_Generic_Dictionary<ValueTuple<__Canon,_bool>,___Canon>.set_Item(pSVar11,key_00,pUStack_78,  Method_System_Collections_Generic_Dictionary<ValueTuple<Material,_bool>,_Material>_set_Item__);
														}
														pUVar10 = pUStack_78;
														func_0x022f20cc(value,pUStack_78);
														func_0x022edd4c(value,uVar9,pUVar10);
														iVar3 = 1;
													}
												}
											}
										}
										uVar1 = (uint)value.Length;
										uVar8 = (ulong)uVar1;
										uVar9 = uVar9 + 1;
									} while ((long)uVar9 < (long)(int)uVar1);
								}
								if (iVar3 == 0) {
									return 0;
								}
								UnityEngine_Renderer.set_sharedMaterials(r,value);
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

	private static Material Make(Material src, bool outline)
	{
		bool bVar1;
		int value;
		UnityEngine_Material_o *this;
		System_String_o *pSVar2;
		UnityEngine_Texture_o *pUVar3;
		Il2CppClass *shader;
		System_String_o **ppSVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		UnityEngine_Vector2_o UVar9;
		UnityEngine_Color_o UVar10;

		if (*(int *)&SunsetCourt_ToonLook_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		shader = SunsetCourt_ToonLook_TypeInfo.interfaceOffsets.interfaceType;
		this = func_0x02615454(UnityEngine_Material_TypeInfo);
		UnityEngine_Material.ctor(this,shader);
		if (src == null) {
		LAB_029682c8:
			ThrowNullReferenceException();
		}
		pSVar2 = UnityEngine_Object.get_name(src);
		pSVar2 = System_String.Concat(pSVar2," (Toon)");
		if (this == null) goto LAB_029682c8;
		ppSVar4 = &"_BaseColor";
		UnityEngine_Object.set_name(this,pSVar2);
		UnityEngine_Material.set_enableInstancing(this,true);
		bVar1 = UnityEngine_Material.HasProperty(src,"_BaseMap");
		if (bVar1) {
			pUVar3 = UnityEngine_Material.GetTexture(src,"_BaseMap");
			UnityEngine_Material.SetTexture(this,"_BaseMap",pUVar3);
			UVar9 = UnityEngine_Material.GetTextureScale(src,"_BaseMap");
			UnityEngine_Material.SetTextureScale(this,"_BaseMap",UVar9);
			UVar9 = UnityEngine_Material.GetTextureOffset(src,"_BaseMap");
			UnityEngine_Material.SetTextureOffset(this,"_BaseMap",UVar9);
		}
		else {
			bVar1 = UnityEngine_Material.HasProperty(src,"_MainTex");
			if (bVar1) {
				pUVar3 = UnityEngine_Material.GetTexture(src,"_MainTex");
				UnityEngine_Material.SetTexture(this,"_BaseMap",pUVar3);
			}
		}
		bVar1 = UnityEngine_Material.HasProperty(src,"_BaseColor");
		if (bVar1) {
		LAB_02967fdc:
			UVar10 = UnityEngine_Material.GetColor(src,*ppSVar4);
			fVar8 = UVar10.b;
			fVar7 = UVar10.g;
			fVar6 = UVar10.r;
		}
		else {
			ppSVar4 = &"_Color";
			bVar1 = UnityEngine_Material.HasProperty(src,"_Color");
			if (bVar1) goto LAB_02967fdc;
			fVar6 = 1.0;
			fVar7 = 1.0;
			fVar8 = 1.0;
		}
		bVar1 = UnityEngine_Material.HasProperty(src,"_Metallic");
		fVar5 = 0.0;
		if ((bVar1) && (fVar5 = UnityEngine_Material.GetFloat(src,"_Metallic"), 0.5 < fVar5)) {
			fVar6 = fVar6 + (1.0 - fVar6) * 0.18;
			fVar7 = fVar7 + (1.0 - fVar7) * 0.18;
			fVar8 = fVar8 + (1.0 - fVar8) * 0.18;
		}
		UVar10.g = fVar7;
		UVar10.r = fVar6;
		UVar10.a = 1.0;
		UVar10.b = fVar8;
		UnityEngine_Material.SetColor(this,"_BaseColor",UVar10);
		bVar1 = UnityEngine_Material.HasProperty(src,"_Smoothness");
		if (bVar1) {
			fVar6 = UnityEngine_Material.GetFloat(src,"_Smoothness");
		}
		else {
			fVar6 = 0.3;
		}
		if (fVar6 <= fVar5) {
			fVar6 = fVar5;
		}
		fVar7 = 0.0;
		if ((0.0 <= fVar6) && (fVar7 = fVar6, 1.0 < fVar6)) {
			fVar7 = 1.0;
		}
		UnityEngine_Material.SetFloat(this,"_Spec",fVar7 * 0.4 + 0.1);
		bVar1 = UnityEngine_Material.IsKeywordEnabled(src,"_EMISSION");
		if ((!bVar1) || (bVar1 = UnityEngine_Material.HasProperty(src,"_EmissionColor"), !bVar1)) goto LAB_02968210;
		UVar10 = UnityEngine_Material.GetColor(src,"_EmissionColor");
		UnityEngine_Material.SetColor(this,"_EmissionColor",UVar10);
		bVar1 = UnityEngine_Material.HasProperty(src,"_EmissionMap");
		if (bVar1) {
			pUVar3 = UnityEngine_Material.GetTexture(src,"_EmissionMap");
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
			if (!bVar1) goto LAB_029681f4;
			pUVar3 = UnityEngine_Material.GetTexture(src,"_EmissionMap");
		}
		else {
		LAB_029681f4:
			pUVar3 = UnityEngine_Texture2D.get_whiteTexture();
		}
		UnityEngine_Material.SetTexture(this,"_EmissionMap",pUVar3);
		LAB_02968210:
		bVar1 = UnityEngine_Material.HasProperty(src,"_Cull");
		if (bVar1) {
			fVar6 = UnityEngine_Material.GetFloat(src,"_Cull");
			UnityEngine_Material.SetFloat(this,"_Cull",fVar6);
		}
		fVar6 = 0.0045;
		if (!outline) {
			fVar6 = 0.0;
		}
		UnityEngine_Material.SetFloat(this,"_OutlineWidth",fVar6);
		UnityEngine_Material.SetShaderPassEnabled(this,"CWInk",outline);
		value = UnityEngine_Material.get_renderQueue(src);
		UnityEngine_Material.set_renderQueue(this,value);
		return this;
	}

	private static void .cctor()
	{
		SunsetCourt_ToonLook_c *pSVar1;
		System_Collections_Generic_Dictionary_TKey__TValue__o *this;
		Il2CppClass *__this_00;
		Il2CppRuntimeInterfaceOffsetPair *pIVar2;

		this =  func_0x02615454(System_Collections_Generic_Dictionary<ValueTuple<Material,_bool>,_Material>_TypeInfo);
		System_Collections_Generic_Dictionary<ValueTuple<__Canon,_bool>,___Canon>.ctor(this, Method_System_Collections_Generic_Dictionary<ValueTuple<Material,_bool>,_Material>__ctor__);
		pSVar1 = SunsetCourt_ToonLook_TypeInfo;
		*(System_Collections_Generic_Dictionary_TKey__TValue__o **) &SunsetCourt_ToonLook_TypeInfo.interfaceOffsets.offset = this;
		func_0x02614f88(&pSVar1.interfaceOffsets.offset,this);
		__this_00 = func_0x02615454(System_Collections_Generic_HashSet<string>_TypeInfo);
		System_Collections_Generic_HashSet<__Canon>.ctor(__this_00, Method_System_Collections_Generic_HashSet<string>__ctor__);
		if (__this_00 != null) {
			System_Collections_Generic_HashSet<__Canon>.Add(__this_00, "Universal Render Pipeline/Lit", Method_System_Collections_Generic_HashSet<string>_Add__);
			System_Collections_Generic_HashSet<__Canon>.Add(__this_00, "Universal Render Pipeline/Simple Lit", Method_System_Collections_Generic_HashSet<string>_Add__);
			System_Collections_Generic_HashSet<__Canon>.Add(__this_00, "Universal Render Pipeline/Baked Lit", Method_System_Collections_Generic_HashSet<string>_Add__);
			System_Collections_Generic_HashSet<__Canon>.Add(__this_00, "Universal Render Pipeline/Complex Lit", Method_System_Collections_Generic_HashSet<string>_Add__);
			System_Collections_Generic_HashSet<__Canon>.Add(__this_00, "Standard", Method_System_Collections_Generic_HashSet<string>_Add__);
			pSVar1 = SunsetCourt_ToonLook_TypeInfo;
			SunsetCourt_ToonLook_TypeInfo.interfaceOffsets[1].interfaceType = __this_00;
			func_0x02614f88(pSVar1.interfaceOffsets + 1,__this_00);
			pSVar1 = SunsetCourt_ToonLook_TypeInfo;
			pIVar2 = SunsetCourt_ToonLook_TypeInfo.interfaceOffsets;
			pIVar2[2].interfaceType = 0x4402000000000000;
			*(undefined8 *)&pIVar2[1].offset = 0x3e4ccccd;
			pIVar2 = pSVar1.interfaceOffsets;
			pIVar2[3].interfaceType = 0x3f4000003f800000;
			*(undefined8 *)&pIVar2[2].offset = 0x3eb851ec3f051eb8;
			pIVar2 = pSVar1.interfaceOffsets;
			pIVar2[4].interfaceType = 0x3f59999a3ecccccd;
			*(undefined8 *)&pIVar2[3].offset = 0x3e3851ec3e851eb8;
			return;
		}
		ThrowNullReferenceException();
	}
}

