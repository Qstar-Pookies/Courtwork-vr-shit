// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
public class FireRing : MonoBehaviour // TypeDefIndex: 2002
{
	// Fields
	public VRPlayerRig rig; // 0x20
	public CourtworkAvatar avatar; // 0x28
	private static Material sFlame; // 0x0
	private static Material sGlow; // 0x8
	[Tooltip("Additive particle material (URP Particles/Unlit), textures are generated at runtime.")]
	public Material flameMaterial; // 0x30
	[Tooltip("Additive material for the glowing ground ring.")]
	public Material glowMaterial; // 0x38
	public float radius; // 0x40
	public Color glowColor; // 0x44
	private Transform root; // 0x58
	private NetPlayer netOwner; // 0x60
	private ParticleSystem flames; // 0x68
	private Renderer glow; // 0x70
	private MaterialPropertyBlock mpb; // 0x78
	private float level; // 0x80
	private float target; // 0x84
	private bool hot; // 0x88
	private static readonly int IdBaseColor; // 0x10
	private bool idleApplied; // 0x89

	// Properties
	public bool Burning { get; }

	// Methods

	public bool get_Burning()
	{
		return this.hot;
	}

	private void Start()
	{
		System_Action_bool__o *pSVar1;
		System_Action_bool__c *pSVar2;
		SunsetCourt_FireRing_c *pSVar3;
		bool bVar4;
		System_Delegate_o *pSVar5;
		long lVar6;
		System_Action_bool__o *pSVar7;
		Il2CppRuntimeInterfaceOffsetPair *pIVar8;
		UnityEngine_Material_o **ppUVar9;
		UnityEngine_Object_o *x;
		System_Action_bool__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_00;
		System_Action_bool__o **ppSVar10;
		SunsetCourt_VRPlayerRig_o **ppSVar11;
		SunsetCourt_ShotTracker_o *pSVar12;
		System_Action_bool__o *a;
		SunsetCourt_VRPlayerRig_o *pSVar13;
		UnityEngine_Material_o **ppUVar14;
		Il2CppClass *pIVar15;
		UnityEngine_Material_o **ppUVar16;

		ppSVar11 = &this.rig;
		pSVar13 = *ppSVar11;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar4 = UnityEngine_Object.op_Equality(pSVar13,null);
		if ((bVar4) && (bVar4 = UnityEngine_Object.op_Equality(this.avatar,null), bVar4)) {
			pSVar13 =  UnityEngine_Component.GetComponent<__Canon>(this,  Method_UnityEngine_Component_GetComponent<VRPlayerRig>__);
			this.rig = pSVar13;
			func_0x02614f88(ppSVar11,pSVar13);
		}
		ppUVar14 = &this.flameMaterial;
		bVar4 = UnityEngine_Object.op_Inequality(*ppUVar14,null);
		if (bVar4) {
			pIVar15 = *ppUVar14;
			if (*(int *)&SunsetCourt_FireRing_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			SunsetCourt_FireRing_TypeInfo.interfaceOffsets.interfaceType = pIVar15;
			pIVar8 = SunsetCourt_FireRing_TypeInfo.interfaceOffsets;
		}
		else {
			if (*(int *)&SunsetCourt_FireRing_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pIVar15 = SunsetCourt_FireRing_TypeInfo.interfaceOffsets.interfaceType;
			*ppUVar14 = pIVar15;
			pIVar8 = (Il2CppRuntimeInterfaceOffsetPair *)ppUVar14;
		}
		func_0x02614f88(pIVar8,pIVar15);
		ppUVar16 = &this.glowMaterial;
		bVar4 = UnityEngine_Object.op_Inequality(*ppUVar16,null);
		pSVar3 = SunsetCourt_FireRing_TypeInfo;
		if (bVar4) {
			*(UnityEngine_Material_o **)&SunsetCourt_FireRing_TypeInfo.interfaceOffsets.offset = *ppUVar16;
			ppUVar9 = (UnityEngine_Material_o **)&pSVar3.interfaceOffsets.offset;
		}
		else {
			*ppUVar16 = *(UnityEngine_Material_o **)&SunsetCourt_FireRing_TypeInfo.interfaceOffsets.offset;
			ppUVar9 = ppUVar16;
		}
		func_0x02614f88(ppUVar9);
		bVar4 = UnityEngine_Object.op_Equality(*ppUVar14,null);
		method_00 = extraout_x1_00;
		if (bVar4) {
			x =  UnityEngine_Object.FindAnyObjectByType<__Canon>(Method_UnityEngine_Object_FindAnyObjectByType<FireRing>__);
			bVar4 = UnityEngine_Object.op_Inequality(x,null);
			method_00 = extraout_x1_01;
			if ((bVar4) && (bVar4 = UnityEngine_Object.op_Inequality(x,this), method_00 = extraout_x1_02, bVar4)) {
				if (x == null) goto LAB_029fb1e0;
				*ppUVar14 = x[2].klass;
				func_0x02614f88(ppUVar14);
				*ppUVar16 = x[2].monitor;
				func_0x02614f88(ppUVar16);
				method_00 = extraout_x1_03;
			}
		}
		SunsetCourt_FireRing.Build(this,method_00);
		bVar4 = UnityEngine_Object.op_Inequality(this.rig,null);
		if (!bVar4) {
			return;
		}
		if (*ppSVar11 != null) {
			bVar4 = UnityEngine_Object.op_Inequality((*ppSVar11)._Shots_k__BackingField, 0x0);
			if (!bVar4) {
				return;
			}
			if (*ppSVar11 != null) {
				pSVar12 = (*ppSVar11)._Shots_k__BackingField;
				__this_00 = func_0x02615454(System_Action<bool>_TypeInfo);
				System_Action<bool>.ctor(__this_00,this,(longlong)Method_SunsetCourt_FireRing_SetHeat__, 0x0);
				if (pSVar12 != null) {
					ppSVar10 = &pSVar12.HeatChanged;
					a = *ppSVar10;
					do {
						pSVar5 = System_Delegate.Combine(a,__this_00);
						pSVar2 = System_Action<bool>_TypeInfo;
						if (pSVar5 == null) {
							lVar6 = 0;
						}
						else {
							lVar6 = func_0x0261508c(pSVar5,System_Action<bool>_TypeInfo);
							if (lVar6 == 0) {
								FUN_026156ac(pSVar5,pSVar2);
							}
						}
						pSVar7 = func_0x02708750(a,lVar6,ppSVar10);
						DataMemoryBarrier(2,3);
						pSVar1 = a;
						if (pSVar7 != a) {
							pSVar1 = pSVar7;
						}
						func_0x026166d0(ppSVar10);
						bVar4 = pSVar1 != a;
						a = pSVar1;
					} while (bVar4);
					return;
				}
			}
		}
		LAB_029fb1e0:
		ThrowNullReferenceException();
	}

	private void OnDestroy()
	{
		bool bVar1;
		System_Action_bool__o *__this_00;
		UnityEngine_GameObject_o *pUVar2;
		MethodInfo *extraout_x1;
		undefined8 uVar3;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		longlong lVar4;
		SunsetCourt_VRPlayerRig_o *x;
		SunsetCourt_ShotTracker_o *__this_01;

		x = this.rig;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (this.rig == null) goto LAB_029fbf88;
			bVar1 = UnityEngine_Object.op_Inequality(this.rig._Shots_k__BackingField, 0x0);
			if (bVar1) {
				if (this.rig == null) goto LAB_029fbf88;
				__this_01 = this.rig._Shots_k__BackingField;
				__this_00 = func_0x02615454(System_Action<bool>_TypeInfo);
				System_Action<bool>.ctor(__this_00,this,(longlong)Method_SunsetCourt_FireRing_SetHeat__, 0x0);
				if (__this_01 == null) goto LAB_029fbf88;
				SunsetCourt_ShotTracker.remove_HeatChanged(__this_01,__this_00);
			}
		}
		bVar1 = UnityEngine_Object.op_Inequality(this.root,null);
		if (!bVar1) {
			return;
		}
		if (this.root != null) {
			pUVar2 = UnityEngine_Component.get_gameObject(this.root);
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
		LAB_029fbf88:
		ThrowNullReferenceException();
	}

	public void SetHeat(bool on)
	{
		UnityEngine_Object_c *pUVar1;
		bool bVar2;
		UnityEngine_ParticleSystem_o *pUVar3;
		UnityEngine_Transform_o *x;
		Il2CppClass *pIVar4;
		float fVar5;
		undefined1 auStack_c0 [144];

		if (this.hot != on) {
			this.hot = on;
			pUVar1 = UnityEngine_Object_TypeInfo;
			x = this.root;
			fVar5 = 1.0;
			if (!on) {
				fVar5 = 0.0;
			}
			this.target = fVar5;
			if (*(int *)&pUVar1.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar2 = UnityEngine_Object.op_Equality(x,null);
			if ((!bVar2) && (on)) {
				pUVar3 = this.flames;
				if (pUVar3 != null) {
					FUN_059990f8(pUVar3,0x2d);
					if (*(int *)&UnityEngine_ParticleSystem_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					pIVar4 = UnityEngine_ParticleSystem_TypeInfo.interfaceOffsets.interfaceType;
					if (pIVar4 != null) {
						func_0x05c33a50(auStack_c0,0,0x90);
						(*(code *)pIVar4.namespaze) (pIVar4.element_class,pUVar3,auStack_c0,0x2d,0, *(undefined8 *)&(pIVar4.byval_arg).bits);
					}
					return;
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void Build()
	{
		bool bVar1;
		UnityEngine_GameObject_o *pUVar2;
		UnityEngine_Transform_o *pUVar3;
		UnityEngine_MaterialPropertyBlock_o *__this_00;
		UnityEngine_MeshFilter_o *__this_01;
		UnityEngine_Mesh_o *value;
		UnityEngine_Renderer_o *pUVar4;
		MethodInfo *method_00;
		UnityEngine_Texture2D_o *pUVar5;
		UnityEngine_ParticleSystem_o *pUVar6;
		UnityEngine_Gradient_o *__this_02;
		UnityEngine_GradientColorKey_array *colorKeys;
		UnityEngine_GradientAlphaKey_array *alphaKeys;
		UnityEngine_Keyframe_array *keys;
		UnityEngine_AnimationCurve_o *__this_03;
		MethodInfo *method_01;
		SunsetCourt_ShotTracker_o *__this_04;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *pMVar7;
		UnityEngine_Renderer_o **ppUVar8;
		UnityEngine_ParticleSystem_o **ppUVar9;
		UnityEngine_Transform_o **ppUVar10;
		UnityEngine_Material_o *pUVar11;
		UnityEngine_Material_o *pUVar12;
		undefined8 uVar13;
		float fVar14;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Color_o col;
		UnityEngine_Color_o col_00;
		UnityEngine_Color_o col_01;
		UnityEngine_Color_o col_02;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_490;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_470;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_450;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_430;
		UnityEngine_Keyframe_o UStack_410;
		UnityEngine_Keyframe_o UStack_3f0;
		UnityEngine_Keyframe_o UStack_3d0;
		UnityEngine_ParticleSystem_MinMaxGradient_o UStack_3b0;
		UnityEngine_ParticleSystem_MinMaxGradient_o UStack_378;
		UnityEngine_GradientAlphaKey_o UStack_340;
		UnityEngine_GradientAlphaKey_o UStack_338;
		UnityEngine_GradientAlphaKey_o UStack_330;
		UnityEngine_GradientAlphaKey_o UStack_328;
		UnityEngine_GradientColorKey_o UStack_320;
		UnityEngine_GradientColorKey_o UStack_308;
		UnityEngine_GradientColorKey_o UStack_2f0;
		UnityEngine_GradientColorKey_o UStack_2d8;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_2c0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_2a0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_280;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_260;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_240;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_220;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_200;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_1e0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_1c0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_1a0;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_180;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_160;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_140;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_120;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_100;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_e0;
		UnityEngine_ParticleSystem_NoiseModule_o UStack_b8;
		UnityEngine_ParticleSystem_SizeOverLifetimeModule_o UStack_b0;
		UnityEngine_ParticleSystem_ColorOverLifetimeModule_o UStack_a8;
		UnityEngine_ParticleSystem_VelocityOverLifetimeModule_o UStack_a0;
		UnityEngine_ParticleSystem_ShapeModule_o UStack_98;
		UnityEngine_ParticleSystem_EmissionModule_o UStack_90;
		UnityEngine_ParticleSystem_MainModule_o UStack_88;

		UStack_88.m_ParticleSystem = 0x0;
		UStack_90.m_ParticleSystem = 0x0;
		UStack_98.m_ParticleSystem = 0x0;
		UStack_a0.m_ParticleSystem = 0x0;
		UStack_a8.m_ParticleSystem = 0x0;
		UStack_b0.m_ParticleSystem = 0x0;
		UStack_b8.m_ParticleSystem = 0x0;
		pUVar2 = func_0x02615454(UnityEngine_GameObject_TypeInfo,method);
		UnityEngine_GameObject.ctor(pUVar2,"HeatCheckFireRing");
		if (pUVar2 != null) {
			pUVar3 = UnityEngine_GameObject.get_transform(pUVar2);
			ppUVar10 = &this.root;
			*ppUVar10 = pUVar3;
			func_0x02614f88(ppUVar10,pUVar3);
			__this_00 =  func_0x02615454(UnityEngine_MaterialPropertyBlock_TypeInfo);
			UnityEngine_MaterialPropertyBlock.ctor(__this_00);
			this.mpb = __this_00;
			func_0x02614f88(&this.mpb,__this_00);
			pUVar2 = func_0x02615454(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar2,"Glow");
			if ((pUVar2 != null) && (pUVar3 = UnityEngine_GameObject.get_transform(pUVar2), pUVar3 != null)) {
				UnityEngine_Transform.SetParent(pUVar3,*ppUVar10,false);
				pUVar3 = UnityEngine_GameObject.get_transform(pUVar2);
				if (pUVar3 != null) {
					uVar13 = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[1].offset;
					value_00.x = (float)uVar13 * 0.012;
					value_00.z = *(float *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2].interfaceType * 0.012;
					value_00.y = (float)((ulong)uVar13 >> 0x20) * 0.012;
					UnityEngine_Transform.set_localPosition(pUVar3,value_00);
					__this_01 =  UnityEngine_GameObject.AddComponent<__Canon>(pUVar2, Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
					fVar14 = this.radius;
					pMVar7 = extraout_x1_00;
					if (*(int *)&SunsetCourt_FireRing_TypeInfo.field_0xdc == 0) {
						func_0x02615088(SunsetCourt_FireRing_TypeInfo);
						pMVar7 = extraout_x1_01;
					}
					value = SunsetCourt_FireRing.RingMesh(fVar14 + -0.2,fVar14 + 0.24,0x30,pMVar7);
					if (__this_01 != null) {
						UnityEngine_MeshFilter.set_sharedMesh(__this_01,value);
						pUVar4 =  UnityEngine_GameObject.AddComponent<__Canon>(pUVar2, Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__);
						ppUVar8 = &this.glow;
						*ppUVar8 = pUVar4;
						func_0x02614f88(ppUVar8,pUVar4);
						pUVar11 = this.glowMaterial;
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar1 = UnityEngine_Object.op_Inequality(pUVar11,null);
						if (bVar1) {
							pUVar12 = this.glowMaterial;
							pUVar11 = func_0x02615454(UnityEngine_Material_TypeInfo);
							pMVar7 = 0x0;
							UnityEngine_Material.ctor(pUVar11,pUVar12);
							pUVar5 = SunsetCourt_FireRing.GlowTexture(method_00);
							SunsetCourt_FireRing.SetTex(pUVar11,pUVar5,pMVar7);
							if (this.glow == null) goto LAB_029fbe64;
							UnityEngine_Renderer.set_sharedMaterial(this.glow,pUVar11);
						}
						if (*ppUVar8 != null) {
							UnityEngine_Renderer.set_shadowCastingMode(*ppUVar8,0);
							if (*ppUVar8 != null) {
								UnityEngine_Renderer.set_receiveShadows(*ppUVar8,false);
								pUVar2 = func_0x02615454(UnityEngine_GameObject_TypeInfo);
								UnityEngine_GameObject.ctor(pUVar2,"Flames");
								if ((pUVar2 != null) && (pUVar3 = UnityEngine_GameObject.get_transform(pUVar2), pUVar3 != null)) {
									UnityEngine_Transform.SetParent(pUVar3,this.root,false);
									pUVar6 =  UnityEngine_GameObject.AddComponent<__Canon>(pUVar2, Method_UnityEngine_GameObject_AddComponent<ParticleSystem>__);
									ppUVar9 = &this.flames;
									*ppUVar9 = pUVar6;
									func_0x02614f88(ppUVar9,pUVar6);
									if (*ppUVar9 != null) {
										UnityEngine_ParticleSystem.Stop(*ppUVar9,true,0);
										if (*ppUVar9 != null) {
											UStack_88 = UnityEngine_ParticleSystem.get_main(*ppUVar9);
											UnityEngine_ParticleSystem_MainModule.set_loop(&UStack_88,true);
											UnityEngine_ParticleSystem_MainModule.set_duration(&UStack_88,1.0);
											UStack_e0.m_CurveMin = 0x0;
											UStack_e0.m_Mode = 0;
											UStack_e0.m_CurveMultiplier = 0.0;
											UStack_e0.m_ConstantMin = 0.0;
											UStack_e0.m_ConstantMax = 0.0;
											UStack_e0.m_CurveMax = 0x0;
											UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_e0,0.45,0.85);
											UStack_100.m_CurveMin = UStack_e0.m_CurveMin;
											UStack_100.m_Mode = UStack_e0.m_Mode;
											UStack_100.m_CurveMultiplier = UStack_e0.m_CurveMultiplier;
											UStack_100.m_ConstantMin = UStack_e0.m_ConstantMin;
											UStack_100.m_ConstantMax = UStack_e0.m_ConstantMax;
											UStack_100.m_CurveMax = UStack_e0.m_CurveMax;
											UnityEngine_ParticleSystem_MainModule.set_startLifetime(&UStack_88,&UStack_100);
											UStack_120.m_CurveMin = 0x0;
											UStack_120.m_Mode = 0;
											UStack_120.m_CurveMultiplier = 0.0;
											UStack_120.m_ConstantMin = 0.0;
											UStack_120.m_ConstantMax = 0.0;
											UStack_120.m_CurveMax = 0x0;
											UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_120,0.02,0.12);
											UStack_140.m_CurveMin = UStack_120.m_CurveMin;
											UStack_140.m_Mode = UStack_120.m_Mode;
											UStack_140.m_CurveMultiplier = UStack_120.m_CurveMultiplier;
											UStack_140.m_ConstantMin = UStack_120.m_ConstantMin;
											UStack_140.m_ConstantMax = UStack_120.m_ConstantMax;
											UStack_140.m_CurveMax = UStack_120.m_CurveMax;
											UnityEngine_ParticleSystem_MainModule.set_startSpeed(&UStack_88,&UStack_140);
											UStack_160.m_CurveMin = 0x0;
											UStack_160.m_Mode = 0;
											UStack_160.m_CurveMultiplier = 0.0;
											UStack_160.m_ConstantMin = 0.0;
											UStack_160.m_ConstantMax = 0.0;
											UStack_160.m_CurveMax = 0x0;
											UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_160,0.24,0.42);
											UStack_180.m_CurveMin = UStack_160.m_CurveMin;
											UStack_180.m_Mode = UStack_160.m_Mode;
											UStack_180.m_CurveMultiplier = UStack_160.m_CurveMultiplier;
											UStack_180.m_ConstantMin = UStack_160.m_ConstantMin;
											UStack_180.m_ConstantMax = UStack_160.m_ConstantMax;
											UStack_180.m_CurveMax = UStack_160.m_CurveMax;
											UnityEngine_ParticleSystem_MainModule.set_startSize(&UStack_88,&UStack_180);
											UStack_1a0.m_CurveMin = 0x0;
											UStack_1a0.m_Mode = 0;
											UStack_1a0.m_CurveMultiplier = 0.0;
											UStack_1a0.m_ConstantMin = 0.0;
											UStack_1a0.m_ConstantMax = 0.0;
											UStack_1a0.m_CurveMax = 0x0;
											UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_1a0,-0.25,0.25);
											UStack_1c0.m_CurveMin = UStack_1a0.m_CurveMin;
											UStack_1c0.m_Mode = UStack_1a0.m_Mode;
											UStack_1c0.m_CurveMultiplier = UStack_1a0.m_CurveMultiplier;
											UStack_1c0.m_ConstantMin = UStack_1a0.m_ConstantMin;
											UStack_1c0.m_ConstantMax = UStack_1a0.m_ConstantMax;
											UStack_1c0.m_CurveMax = UStack_1a0.m_CurveMax;
											UnityEngine_ParticleSystem_MainModule.set_startRotation(&UStack_88,&UStack_1c0);
											UnityEngine_ParticleSystem_MainModule.set_simulationSpace(&UStack_88,1);
											UnityEngine_ParticleSystem_MainModule.set_maxParticles(&UStack_88,0x6e);
											UnityEngine_ParticleSystem_MainModule.set_playOnAwake(&UStack_88,false);
											if (*ppUVar9 != null) {
												UStack_90 = UnityEngine_ParticleSystem.get_emission(*ppUVar9);
												UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_1e0,0.0);
												UStack_200.m_CurveMin = UStack_1e0.m_CurveMin;
												UStack_200.m_Mode = UStack_1e0.m_Mode;
												UStack_200.m_CurveMultiplier = UStack_1e0.m_CurveMultiplier;
												UStack_200.m_ConstantMin = UStack_1e0.m_ConstantMin;
												UStack_200.m_ConstantMax = UStack_1e0.m_ConstantMax;
												UStack_200.m_CurveMax = UStack_1e0.m_CurveMax;
												UnityEngine_ParticleSystem_EmissionModule.set_rateOverTime(&UStack_90,&UStack_200);
												if (*ppUVar9 != null) {
													UStack_98 = UnityEngine_ParticleSystem.get_shape(*ppUVar9);
													UnityEngine_ParticleSystem_ShapeModule.set_shapeType(&UStack_98,10);
													UnityEngine_ParticleSystem_ShapeModule.set_radius(&UStack_98,this.radius);
													UnityEngine_ParticleSystem_ShapeModule.set_radiusThickness(&UStack_98,0.08);
													UnityEngine_ParticleSystem_ShapeModule.set_rotation(&UStack_98,(UnityEngine_Vector3_o)ZEXT812(0x42b40000));
													if (this.flames != null) {
														UStack_a0 = UnityEngine_ParticleSystem.get_velocityOverLifetime(this.flames);
														UnityEngine_ParticleSystem_VelocityOverLifetimeModule.set_enabled(&UStack_a0,true);
														UnityEngine_ParticleSystem_VelocityOverLifetimeModule.set_space(&UStack_a0,1);
														UStack_220.m_CurveMin = 0x0;
														UStack_220.m_Mode = 0;
														UStack_220.m_CurveMultiplier = 0.0;
														UStack_220.m_ConstantMin = 0.0;
														UStack_220.m_ConstantMax = 0.0;
														UStack_220.m_CurveMax = 0x0;
														UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_220,-0.06,0.06);
														UStack_240.m_CurveMin = UStack_220.m_CurveMin;
														UStack_240.m_Mode = UStack_220.m_Mode;
														UStack_240.m_CurveMultiplier = UStack_220.m_CurveMultiplier;
														UStack_240.m_ConstantMin = UStack_220.m_ConstantMin;
														UStack_240.m_ConstantMax = UStack_220.m_ConstantMax;
														UStack_240.m_CurveMax = UStack_220.m_CurveMax;
														UnityEngine_ParticleSystem_VelocityOverLifetimeModule.set_x(&UStack_a0,&UStack_240);
														UStack_260.m_CurveMin = 0x0;
														UStack_260.m_Mode = 0;
														UStack_260.m_CurveMultiplier = 0.0;
														UStack_260.m_ConstantMin = 0.0;
														UStack_260.m_ConstantMax = 0.0;
														UStack_260.m_CurveMax = 0x0;
														UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_260,0.55,1.15);
														UStack_280.m_CurveMin = UStack_260.m_CurveMin;
														UStack_280.m_Mode = UStack_260.m_Mode;
														UStack_280.m_CurveMultiplier = UStack_260.m_CurveMultiplier;
														UStack_280.m_ConstantMin = UStack_260.m_ConstantMin;
														UStack_280.m_ConstantMax = UStack_260.m_ConstantMax;
														UStack_280.m_CurveMax = UStack_260.m_CurveMax;
														UnityEngine_ParticleSystem_VelocityOverLifetimeModule.set_y(&UStack_a0,&UStack_280);
														UStack_2a0.m_CurveMin = 0x0;
														UStack_2a0.m_Mode = 0;
														UStack_2a0.m_CurveMultiplier = 0.0;
														UStack_2a0.m_ConstantMin = 0.0;
														UStack_2a0.m_ConstantMax = 0.0;
														UStack_2a0.m_CurveMax = 0x0;
														UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_2a0,-0.06,0.06);
														UStack_2c0.m_CurveMin = UStack_2a0.m_CurveMin;
														UStack_2c0.m_Mode = UStack_2a0.m_Mode;
														UStack_2c0.m_CurveMultiplier = UStack_2a0.m_CurveMultiplier;
														UStack_2c0.m_ConstantMin = UStack_2a0.m_ConstantMin;
														UStack_2c0.m_ConstantMax = UStack_2a0.m_ConstantMax;
														UStack_2c0.m_CurveMax = UStack_2a0.m_CurveMax;
														UnityEngine_ParticleSystem_VelocityOverLifetimeModule.set_z(&UStack_a0,&UStack_2c0);
														if (*ppUVar9 != null) {
															UStack_a8 = UnityEngine_ParticleSystem.get_colorOverLifetime(*ppUVar9);
															UnityEngine_ParticleSystem_ColorOverLifetimeModule.set_enabled(&UStack_a8,true);
															__this_02 =  func_0x02615454(UnityEngine_Gradient_TypeInfo);
															UnityEngine_Gradient.ctor(__this_02);
															colorKeys =  func_0x02614ff8(UnityEngine_GradientColorKey___TypeInfo,4);
															UStack_2d8.color.r = 0.0;
															UStack_2d8.color.g = 0.0;
															UStack_2d8.color.b = 0.0;
															UStack_2d8.color.a = 0.0;
															UStack_2d8.time = 0.0;
															col.b = 0.6;
															col.a = 1.0;
															col.r = 1.0;
															col.g = 0.93;
															UnityEngine_GradientColorKey.ctor(&UStack_2d8,col,0.0);
															if (colorKeys != null) {
																if (*(int *)(colorKeys + 0x18) != 0) {
																	*(float *)(colorKeys + 0x30) = UStack_2d8.time;
																	*(undefined8 *)(colorKeys + 0x28) = UStack_2d8.color._8_8_;
																	*(undefined8 *)(colorKeys + 0x20) = UStack_2d8.color._0_8_;
																	UStack_2f0.color.r = 0.0;
																	UStack_2f0.color.g = 0.0;
																	UStack_2f0.color.b = 0.0;
																	UStack_2f0.color.a = 0.0;
																	UStack_2f0.time = 0.0;
																	col_00.b = 0.12;
																	col_00.a = 1.0;
																	col_00.r = 1.0;
																	col_00.g = 0.55;
																	UnityEngine_GradientColorKey.ctor(&UStack_2f0,col_00,0.35);
																	if ((*(uint *)(colorKeys + 0x18) & 0xfffffffe) != 0) {
																		*(float *)(colorKeys + 0x44) = UStack_2f0.time;
																		*(undefined8 *)(colorKeys + 0x3c) = UStack_2f0.color._8_8_;
																		*(undefined8 *)(colorKeys + 0x34) = UStack_2f0.color._0_8_;
																		UStack_308.color.r = 0.0;
																		UStack_308.color.g = 0.0;
																		UStack_308.color.b = 0.0;
																		UStack_308.color.a = 0.0;
																		UStack_308.time = 0.0;
																		col_01.b = 0.05;
																		col_01.a = 1.0;
																		col_01.r = 0.95;
																		col_01.g = 0.22;
																		UnityEngine_GradientColorKey.ctor(&UStack_308,col_01,0.7);
																		if (2 < *(uint *)(colorKeys + 0x18)) {
																			*(float *)(colorKeys + 0x58) = UStack_308.time;
																			*(undefined8 *)(colorKeys + 0x50) = UStack_308.color._8_8_;
																			*(undefined8 *)(colorKeys + 0x48) = UStack_308.color._0_8_;
																			UStack_320.color.r = 0.0;
																			UStack_320.color.g = 0.0;
																			UStack_320.color.b = 0.0;
																			UStack_320.color.a = 0.0;
																			UStack_320.time = 0.0;
																			col_02.b = 0.02;
																			col_02.a = 1.0;
																			col_02.r = 0.4;
																			col_02.g = 0.05;
																			UnityEngine_GradientColorKey.ctor(&UStack_320,col_02,1.0);
																			if ((*(uint *)(colorKeys + 0x18) & 0xfffffffc) != 0) {
																				*(float *)(colorKeys + 0x6c) = UStack_320.time;
																				*(undefined8 *)(colorKeys + 100) = UStack_320.color._8_8_;
																				*(undefined8 *)(colorKeys + 0x5c) = UStack_320.color._0_8_;
																				alphaKeys =  func_0x02614ff8(UnityEngine_GradientAlphaKey___TypeInfo,4);
																				UStack_328.alpha = 0.0;
																				UStack_328.time = 0.0;
																				UnityEngine_GradientAlphaKey.ctor(&UStack_328,0.0,0.0);
																				if (alphaKeys == null) goto LAB_029fbe64;
																				if (*(int *)(alphaKeys + 0x18) != 0) {
																					*(alphaKeys + 0x20) = UStack_328;
																					UStack_330.alpha = 0.0;
																					UStack_330.time = 0.0;
																					UnityEngine_GradientAlphaKey.ctor(&UStack_330,1.0,0.12);
																					if ((*(uint *)(alphaKeys + 0x18) & 0xfffffffe) != 0) {
																						*(alphaKeys + 0x28) = UStack_330;
																						UStack_338.alpha = 0.0;
																						UStack_338.time = 0.0;
																						UnityEngine_GradientAlphaKey.ctor(&UStack_338,0.7,0.6);
																						if (2 < *(uint *)(alphaKeys + 0x18)) {
																							*(alphaKeys + 0x30) = UStack_338;
																							UStack_340.alpha = 0.0;
																							UStack_340.time = 0.0;
																							UnityEngine_GradientAlphaKey.ctor(&UStack_340,0.0,1.0);
																							if ((*(uint *)(alphaKeys + 0x18) & 0xfffffffc) != 0) {
																								*(alphaKeys + 0x38) = UStack_340;
																								if (__this_02 != null) {
																									UnityEngine_Gradient.SetKeys(__this_02,colorKeys,alphaKeys);
																									UnityEngine_ParticleSystem_MinMaxGradient.op_Implicit(&UStack_378,__this_02);
																									UStack_3b0.m_GradientMin = UStack_378.m_GradientMin;
																									UStack_3b0.m_Mode = UStack_378.m_Mode;
																									UStack_3b0._4_4_ = UStack_378._4_4_;
																									UStack_3b0.m_ColorMin.r = UStack_378.m_ColorMin.r;
																									UStack_3b0.m_ColorMin.g = UStack_378.m_ColorMin.g;
																									UStack_3b0.m_GradientMax = UStack_378.m_GradientMax;
																									UStack_3b0.m_ColorMax.r = UStack_378.m_ColorMax.r;
																									UStack_3b0.m_ColorMax.g = UStack_378.m_ColorMax.g;
																									UStack_3b0.m_ColorMin.b = UStack_378.m_ColorMin.b;
																									UStack_3b0.m_ColorMin.a = UStack_378.m_ColorMin.a;
																									UStack_3b0.m_ColorMax.b = UStack_378.m_ColorMax.b;
																									UStack_3b0.m_ColorMax.a = UStack_378.m_ColorMax.a;
																									UnityEngine_ParticleSystem_ColorOverLifetimeModule.set_color(&UStack_a8,&UStack_3b0);
																									if (*ppUVar9 != null)
																									{
																										UStack_b0 = UnityEngine_ParticleSystem.get_sizeOverLifetime(*ppUVar9);
																										UnityEngine_ParticleSystem_SizeOverLifetimeModule.set_enabled(&UStack_b0,true);
																										keys =  func_0x02614ff8(UnityEngine_Keyframe___TypeInfo,3);
																										UStack_3d0.m_Time = 0.0;
																										UStack_3d0.m_Value = 0.0;
																										UStack_3d0.m_InTangent = 0.0;
																										UStack_3d0.m_OutTangent = 0.0;
																										UStack_3d0.m_OutWeight = 0.0;
																										UStack_3d0.m_WeightedMode = 0;
																										UStack_3d0.m_InWeight = 0.0;
																										UnityEngine_Keyframe.ctor(&UStack_3d0,0.0,0.55);
																										if (keys != null) {
																											if (*(int *)(keys + 0x18) != 0) {
																												*(undefined8 *)(keys + 0x28) = UStack_3d0._8_8_;
																												*(undefined8 *)(keys + 0x20) = UStack_3d0._0_8_;
																												*(float *)(keys + 0x38) = UStack_3d0.m_OutWeight;
																												*(undefined8 *)(keys + 0x30) = UStack_3d0._16_8_;
																												UStack_3f0.m_Time = 0.0;
																												UStack_3f0.m_Value = 0.0;
																												UStack_3f0.m_InTangent = 0.0;
																												UStack_3f0.m_OutTangent = 0.0;
																												UStack_3f0.m_OutWeight = 0.0;
																												UStack_3f0.m_WeightedMode = 0;
																												UStack_3f0.m_InWeight = 0.0;
																												UnityEngine_Keyframe.ctor(&UStack_3f0,0.25,1.0);
																												if ((*(uint *)(keys + 0x18) & 0xfffffffe) != 0) {
																													*(float *)(keys + 0x54) = UStack_3f0.m_OutWeight;
																													*(undefined8 *)(keys + 0x44) = UStack_3f0._8_8_;
																													*(undefined8 *)(keys + 0x3c) = UStack_3f0._0_8_;
																													*(undefined8 *)(keys + 0x4c) = UStack_3f0._16_8_;
																													UStack_410.m_Time = 0.0;
																													UStack_410.m_Value = 0.0;
																													UStack_410.m_InTangent = 0.0;
																													UStack_410.m_OutTangent = 0.0;
																													UStack_410.m_OutWeight = 0.0;
																													UStack_410.m_WeightedMode = 0;
																													UStack_410.m_InWeight = 0.0;
																													UnityEngine_Keyframe.ctor(&UStack_410,1.0,0.15);
																													if (2 < *(uint *)(keys + 0x18)) {
																														*(float *)(keys + 0x70) = UStack_410.m_OutWeight;
																														*(undefined8 *)(keys + 0x68) = UStack_410._16_8_;
																														*(undefined8 *)(keys + 0x60) = UStack_410._8_8_;
																														*(undefined8 *)(keys + 0x58) = UStack_410._0_8_;
																														__this_03 = func_0x02615454(UnityEngine_AnimationCurve_TypeInfo);
																										UnityEngine_AnimationCurve.ctor(__this_03,keys);
																										UStack_430.m_CurveMin = 0x0;
																										UStack_430.m_Mode = 0;
																										UStack_430.m_CurveMultiplier = 0.0;
																										UStack_430.m_ConstantMin = 0.0;
																										UStack_430.m_ConstantMax = 0.0;
																										UStack_430.m_CurveMax = 0x0;
																										UnityEngine_ParticleSystem_MinMaxCurve.ctor(&UStack_430,1.0,__this_03);
																										UStack_450.m_CurveMin = UStack_430.m_CurveMin;
																										UStack_450.m_Mode = UStack_430.m_Mode;
																										UStack_450.m_CurveMultiplier = UStack_430.m_CurveMultiplier;
																										UStack_450.m_ConstantMin = UStack_430.m_ConstantMin;
																										UStack_450.m_ConstantMax = UStack_430.m_ConstantMax;
																										UStack_450.m_CurveMax = UStack_430.m_CurveMax;
																										UnityEngine_ParticleSystem_SizeOverLifetimeModule.set_size(&UStack_b0,&UStack_450);
																										if (*ppUVar9 != null) {
																											UStack_b8 = UnityEngine_ParticleSystem.get_noise(*ppUVar9);
																										UnityEngine_ParticleSystem_NoiseModule.set_enabled(&UStack_b8,true);
																										UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_470,0.22);
																										UStack_490.m_CurveMin = UStack_470.m_CurveMin;
																										UStack_490.m_Mode = UStack_470.m_Mode;
																										UStack_490.m_CurveMultiplier = UStack_470.m_CurveMultiplier;
																										UStack_490.m_ConstantMin = UStack_470.m_ConstantMin;
																										UStack_490.m_ConstantMax = UStack_470.m_ConstantMax;
																										UStack_490.m_CurveMax = UStack_470.m_CurveMax;
																										UnityEngine_ParticleSystem_NoiseModule.set_strength(&UStack_b8,&UStack_490);
																										UnityEngine_ParticleSystem_NoiseModule.set_frequency(&UStack_b8,1.6);
																										UnityEngine_ParticleSystem_NoiseModule.set_quality(&UStack_b8,0);
																										pUVar4 = 

																										UnityEngine_GameObject.GetComponent<__Canon>(pUVar2,

																										Method_UnityEngine_GameObject_GetComponent<ParticleSystemRenderer>__);
																										if (pUVar4 != null) {

																										UnityEngine_ParticleSystemRenderer.set_renderMode(pUVar4,0);
																										UnityEngine_Renderer.set_shadowCastingMode(pUVar4,0);
																										UnityEngine_Renderer.set_receiveShadows(pUVar4,false);
																										bVar1 = UnityEngine_Object.op_Inequality( this.flameMaterial, 0x0);
																										if (bVar1) {
																											pUVar12 = this.flameMaterial;
																											pUVar11 =  func_0x02615454(UnityEngine_Material_TypeInfo);
																										pMVar7 = 0x0;
																										UnityEngine_Material.ctor(pUVar11,pUVar12);
																										pUVar5 = SunsetCourt_FireRing.FlameTexture(method_01);
																										SunsetCourt_FireRing.SetTex(pUVar11,pUVar5,pMVar7);
																										UnityEngine_Renderer.set_sharedMaterial(pUVar4,pUVar11);
																										}
																										if (*ppUVar9 != null) {
																											UnityEngine_ParticleSystem.Play(*ppUVar9);
																											bVar1 = UnityEngine_Object.op_Inequality( this.rig, 0x0);
																											if (bVar1) {
																												if (this.rig == null) goto LAB_029fbe64;
																												pMVar7 = 0x0;
																												bVar1 = UnityEngine_Object.op_Inequality( this.rig. _Shots_k__BackingField, 0x0);
																												if (bVar1) {
																													if ((this.rig == null) || (__this_04 = this.rig. _Shots_k__BackingField, __this_04 == null)) goto LAB_029fbe64;
																													bVar1 = SunsetCourt_ShotTracker.get_HeatCheck(__this_04);
																										if (bVar1) {
																											SunsetCourt_FireRing.SetHeat(this,true,pMVar7);
																										}
																										}
																										}
																										return;
																										}
																										}
																										}
																										goto LAB_029fbe64;
																										}
																										}
																										}
																										goto LAB_029fbe68;
																										}
																									}
																								}
																								goto LAB_029fbe64;
																							}
																						}
																					}
																				}
																			}
																		}
																	}
																}
		LAB_029fbe68:
																ThrowIndexOutOfRangeException();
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
		LAB_029fbe64:
		ThrowNullReferenceException();
	}

	private static void SetTex(Material m, Texture2D t)
	{
		bool bVar1;
		int iVar2;
		long lVar3;
		longlong lVar4;

		bVar1 = UnityEngine_Material.HasProperty(m,"_BaseMap");
		if (bVar1) {
			UnityEngine_Material.SetTexture(m,"_BaseMap",t);
		}
		bVar1 = UnityEngine_Material.HasProperty(m,"_MainTex");
		if (bVar1) {
			iVar2 = UnityEngine_Shader.PropertyToID("_MainTex","_MainTex");
			if (m != null) {
				lVar3 = m.m_CachedPtr;
				if (lVar3 == 0) {
					FUN_05931ee8(m,0);
				}
				lVar4 = 0;
				if (t != null) {
					lVar4 = t.m_CachedPtr;
				}
				if (*(int *)&UnityEngine_Material_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				if (pcRam00000000063b8fa8 == (code *)0x0) {
					pcRam00000000063b8fa8 = (code *)func_0x02614fa0(&UNK_01191dbd /* constant table: int[] {1953066581, 1735279993, 778399337, 1702125901} */);
				}
				(*pcRam00000000063b8fa8)(lVar3,iVar2,lVar4);
				return;
			}
			ThrowNullReferenceException();
		}
		return;
	}

	private void LateUpdate()
	{
		bool bVar1;
		bool bVar2;
		SunsetCourt_NetPlayer_o *pSVar3;
		UnityEngine_GameObject_o *pUVar4;
		MethodInfo *extraout_x1;
		SunsetCourt_AvatarPose_o *pSVar5;
		UnityEngine_Transform_o *pUVar6;
		SunsetCourt_NetPlayer_o **ppSVar7;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_MaterialPropertyBlock_o *__this_01;
		float fVar8;
		undefined4 uVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		undefined4 uVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		UnityEngine_Vector3_o UVar17;
		UnityEngine_Color_o value;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_80;
		UnityEngine_ParticleSystem_MinMaxCurve_o UStack_58;
		UnityEngine_ParticleSystem_EmissionModule_o UStack_38;

		pUVar6 = this.root;
		UStack_38.m_ParticleSystem = 0x0;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar6,null);
		if (bVar1) {
			return;
		}
		bVar1 = UnityEngine_Object.op_Inequality(this.avatar,null);
		if (bVar1) {
			ppSVar7 = &this.netOwner;
			bVar1 = UnityEngine_Object.op_Equality(*ppSVar7,null);
			if (bVar1) {
				pSVar3 =  UnityEngine_Component.GetComponent<__Canon>(this,  Method_UnityEngine_Component_GetComponent<NetPlayer>__);
				this.netOwner = pSVar3;
				func_0x02614f88(ppSVar7,pSVar3);
			}
			bVar1 = UnityEngine_Object.op_Inequality(*ppSVar7,null);
			if (bVar1) {
				if (*ppSVar7 == null) goto LAB_029fcdbc;
				bVar1 = SunsetCourt_NetPlayer.get_HiddenFromMe(*ppSVar7);
			}
			else {
				bVar1 = false;
			}
			if ((this.root == null) || (pUVar4 = UnityEngine_Component.get_gameObject(this.root), pUVar4 == null)) goto LAB_029fcdbc;
			bVar2 = UnityEngine_GameObject.get_activeSelf(pUVar4);
			if (bVar1 == bVar2) {
				if ((this.root == null) || (pUVar4 = UnityEngine_Component.get_gameObject(this.root), pUVar4 == null)) goto LAB_029fcdbc;
				UnityEngine_GameObject.SetActive(pUVar4,(bool)((bVar1 ^ 0xffU) & 1));
			}
			if (bVar1 != false) {
				return;
			}
		}
		bVar1 = UnityEngine_Object.op_Inequality(this.avatar,null);
		if (bVar1) {
			if (((this.avatar == null) || (pSVar5 = this.avatar.pose, pSVar5 == null)) || (__this_00 = this.root, __this_00 == null)) goto LAB_029fcdbc;
			fVar13 = (pSVar5.headPos).z;
			fVar8 = pSVar5.floorY;
			fVar15 = (pSVar5.headPos).x;
		}
		else {
			bVar1 = UnityEngine_Object.op_Inequality(this.rig,null);
			if (!bVar1) {
				return;
			}
			if (this.rig == null) goto LAB_029fcdbc;
			bVar1 = UnityEngine_Object.op_Inequality(this.rig.head,null);
			if (!bVar1) {
				return;
			}
			if ((this.rig == null) || (pUVar6 = this.rig.head, pUVar6 == null)) goto LAB_029fcdbc;
			UVar17 = UnityEngine_Transform.get_position(pUVar6);
			fVar13 = UVar17.z;
			fVar15 = UVar17.x;
			if (this.rig == null) goto LAB_029fcdbc;
			__this_00 = this.root;
			pUVar6 = UnityEngine_Component.get_transform(this.rig);
			if (pUVar6 == null) goto LAB_029fcdbc;
			UVar17 = UnityEngine_Transform.get_position(pUVar6);
			fVar8 = UVar17.y;
			if (__this_00 == null) goto LAB_029fcdbc;
		}
		UVar17.y = fVar8;
		UVar17.x = fVar15;
		UVar17.z = fVar13;
		UnityEngine_Transform.set_position(__this_00,UVar17);
		fVar14 = this.level;
		fVar16 = this.target;
		fVar13 = UnityEngine_Time.get_deltaTime();
		fVar8 = this.target;
		fVar13 = fVar13 / *(float *)(&UNK_01107ac8 /* constant table: float[] {0.8, 0.35, 0.12, 0.35} or int[] {1061997773, 1051931443, 1039516303, 1051931443} */ + (ulong)(this.level < fVar8) * 4);
		fVar15 = -fVar13;
		if (0.0 <= fVar16 - fVar14) {
			fVar15 = fVar13;
		}
		fVar15 = fVar14 + fVar15;
		if (ABS(fVar16 - fVar14) <= fVar13) {
			fVar15 = fVar16;
		}
		this.level = fVar15;
		if (fVar15 <= 0.0) {
			if ((fVar8 <= 0.0) && (this.idleApplied != false)) {
				return;
			}
			bVar1 = fVar8 <= 0.0;
		}
		else {
			bVar1 = false;
		}
		this.idleApplied = bVar1;
		if (this.flames != null) {
			UStack_38 = UnityEngine_ParticleSystem.get_emission(this.flames);
			UnityEngine_ParticleSystem_MinMaxCurve.op_Implicit(&UStack_58,this.level * 110.0);
			UStack_80.m_CurveMin = UStack_58.m_CurveMin;
			UStack_80.m_Mode = UStack_58.m_Mode;
			UStack_80.m_CurveMultiplier = UStack_58.m_CurveMultiplier;
			UStack_80.m_ConstantMin = UStack_58.m_ConstantMin;
			UStack_80.m_ConstantMax = UStack_58.m_ConstantMax;
			UStack_80.m_CurveMax = UStack_58.m_CurveMax;
			UnityEngine_ParticleSystem_EmissionModule.set_rateOverTime(&UStack_38,&UStack_80);
			fVar15 = UnityEngine_Time.get_time();
			fVar15 = UnityEngine_Mathf.PerlinNoise(fVar15 * 7.0,0.3);
			bVar1 = UnityEngine_Object.op_Inequality(this.glow,null);
			if (!bVar1) {
				return;
			}
			if (this.mpb == null) {
				return;
			}
			if (this.glow != null) {
				UnityEngine_Renderer.set_enabled(this.glow,0.01 < this.level);
				if (this.glow != null) {
					bVar1 = UnityEngine_Renderer.get_enabled(this.glow);
					if (!bVar1) {
						return;
					}
					if (this.glow != null) {
						UnityEngine_Renderer.GetPropertyBlock(this.glow,this.mpb);
						__this_01 = this.mpb;
						if (*(int *)&SunsetCourt_FireRing_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						if (__this_01 != null) {
							fVar15 = (fVar15 * 0.15 + 0.85) * this.level * 1.6;
							uVar11 = (this.glowColor).b;
							uVar12 = (this.glowColor).a;
							uVar9 = (this.glowColor).r;
							uVar10 = (this.glowColor).g;
							value.r = (float)uVar9 * fVar15;
							value.g = (float)uVar10 * fVar15;
							value.a = (float)uVar12 * fVar15;
							value.b = (float)uVar11 * fVar15;
							UnityEngine_MaterialPropertyBlock.SetColor(__this_01, *(int *)&SunsetCourt_FireRing_TypeInfo.interfaceOffsets[1].interfaceType, value);
							if (this.glow != null) {
								UnityEngine_Renderer.SetPropertyBlock(this.glow,this.mpb);
								return;
							}
						}
					}
				}
			}
		}
		LAB_029fcdbc:
		ThrowNullReferenceException();
	}

	private static float SS(float e0, float e1, float x)
	{
		float fVar1;
		float fVar2;

		fVar2 = (x - e0) / (e1 - e0);
		fVar1 = 0.0;
		if ((0.0 <= fVar2) && (fVar1 = fVar2, 1.0 < fVar2)) {
			fVar1 = 1.0;
		}
		return fVar1 * fVar1 * (3.0 - (fVar1 + fVar1));
	}

	private static Mesh RingMesh(float r0, float r1, int seg)
	{
		uint uVar1;
		ulonglong uVar2;
		UnityEngine_Vector3_array *value;
		UnityEngine_Vector2_array *value_00;
		System_Int32_array *value_01;
		UnityEngine_Object_o *this;
		int iVar3;
		uint uVar4;
		uint uVar5;
		float fVar6;
		float fStack_98;
		float fStack_94;

		value = func_0x02614ff8(UnityEngine_Vector3___TypeInfo,seg * 2 + 2);
		if (value != null) {
			value_00 =  func_0x02614ff8(UnityEngine_Vector2_.TypeInfo,(int)value.Length);
			value_01 = func_0x02614ff8(int___TypeInfo,seg * 6);
			if (-1 < seg) {
				iVar3 = 0;
				uVar4 = 5;
				uVar5 = 1;
				do {
					uVar1 = uVar5 - 1;
					if ((uint)value.Length <= uVar1) {
		LAB_029fc364:
						ThrowIndexOutOfRangeException();
					}
					fVar6 = (float)iVar3 / (float)seg;
					func_0x05c33a10(fVar6 * 3.1415927 + fVar6 * 3.1415927,&fStack_94,&fStack_98);
					value[(int)uVar1].x = fStack_98 * r0;
					value[(int)uVar1].y = r0 * 0.0;
					value[(int)uVar1].z = fStack_94 * r0;
					if ((uint)value.Length <= uVar5) goto LAB_029fc364;
					value[(int)uVar5].x = fStack_98 * r1;
					value[(int)uVar5].y = r1 * 0.0;
					value[(int)uVar5].z = fStack_94 * r1;
					if (value_00 == null) goto LAB_029fc368;
					if ((uint)value_00.Length <= uVar1) goto LAB_029fc364;
					value_00[(int)uVar1].x = 0.0;
					uVar2 = value_00.Length;
					value_00[(int)uVar1].y = fVar6;
					if ((uint)uVar2 <= uVar5) goto LAB_029fc364;
					value_00[(int)uVar5].x = 1.0;
					value_00[(int)uVar5].y = fVar6;
					if (iVar3 < seg) {
						if (value_01 == null) goto LAB_029fc368;
						if ((uint)value_01.Length <= uVar4 - 5) goto LAB_029fc364;
						value_01[(int)(uVar4 - 5)] = uVar1;
						if ((uint)value_01.Length <= uVar4 - 4) goto LAB_029fc364;
						value_01[(int)(uVar4 - 4)] = uVar5 + 1;
						if ((uint)value_01.Length <= uVar4 - 3) goto LAB_029fc364;
						value_01[(int)(uVar4 - 3)] = uVar5;
						if ((uint)value_01.Length <= uVar4 - 2) goto LAB_029fc364;
						value_01[(int)(uVar4 - 2)] = uVar5;
						if ((uint)value_01.Length <= uVar4 - 1) goto LAB_029fc364;
						value_01[(int)(uVar4 - 1)] = uVar5 + 1;
						if ((uint)value_01.Length <= uVar4) goto LAB_029fc364;
						value_01[(int)uVar4] = uVar5 + 2;
					}
					iVar3 = iVar3 + 1;
					uVar4 = uVar4 + 6;
					uVar5 = uVar5 + 2;
				} while (iVar3 <= seg);
			}
			this = func_0x02615454(UnityEngine_Mesh_TypeInfo);
			UnityEngine_Mesh.ctor(this);
			if (this != null) {
				UnityEngine_Object.set_name(this,"FireRing");
				UnityEngine_Mesh.set_vertices(this,value);
				UnityEngine_Mesh.set_uv(this,value_00);
				UnityEngine_Mesh.set_triangles(this,value_01);
				UnityEngine_Mesh.RecalculateNormals(this);
				UnityEngine_Mesh.RecalculateBounds(this);
				return this;
			}
		}
		LAB_029fc368:
		ThrowNullReferenceException();
	}

	private static Texture2D GlowTexture()
	{
		bool bVar1;
		UnityEngine_Texture_o *this;
		int x;
		int y;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Color_o color;

		this = func_0x02615454(UnityEngine_Texture2D_TypeInfo);
		UnityEngine_Texture2D.ctor(this,0x80,4,4,false);
		if (this != null) {
			UnityEngine_Texture.set_wrapMode(this,1);
			x = 0;
			bVar1 = false;
			do {
				fVar6 = (float)x / 127.0;
				fVar2 = (fVar6 + -0.45) / 0.16;
				fVar2 = (float)func_0x05c33a20(-(fVar2 * fVar2));
				fVar3 = (fVar6 + -0.45) / 0.4;
				fVar3 = (float)func_0x05c33a20(-(fVar3 * fVar3));
				if (!bVar1) {
					if (*(int *)&SunsetCourt_FireRing_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar1 = true;
				}
				fVar5 = fVar6 / 0.15;
				fVar4 = 0.0;
				if ((0.0 <= fVar5) && (fVar4 = fVar5, 1.0 < fVar5)) {
					fVar4 = 1.0;
				}
				fVar5 = (fVar6 + -1.0) / -0.19999999;
				fVar6 = 0.0;
				if ((0.0 <= fVar5) && (fVar6 = fVar5, 1.0 < fVar5)) {
					fVar6 = 1.0;
				}
				y = 0;
				fVar2 = (fVar2 + fVar3 * 0.35) * fVar4 * fVar4 * (3.0 - (fVar4 + fVar4)) * fVar6 * fVar6 * (3.0 - (fVar6 + fVar6));
				do {
					color.g = fVar2;
					color.r = fVar2;
					color.a = fVar2;
					color.b = fVar2;
					UnityEngine_Texture2D.SetPixel(this,x,y,color);
					y = y + 1;
				} while (y != 4);
				x = x + 1;
			} while (x != 0x80);
			UnityEngine_Texture2D.Apply(this);
			return this;
		}
		ThrowNullReferenceException();
	}

	private static Texture2D FlameTexture()
	{
		bool bVar1;
		UnityEngine_Texture_o *this;
		int y;
		int x;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		UnityEngine_Color_o color;

		this = func_0x02615454(UnityEngine_Texture2D_TypeInfo);
		UnityEngine_Texture2D.ctor(this,0x40,0x80,4,true);
		if (this != null) {
			UnityEngine_Texture.set_wrapMode(this,1);
			y = 0;
			bVar1 = false;
			fVar7 = 1.0;
			do {
				fVar2 = ((float)y + 0.5) * 0.0078125;
				fVar6 = (fVar2 + 0.12) / 0.3;
				fVar4 = 1.0 - fVar2;
				fVar8 = fVar2 / 0.18;
				fVar9 = (fVar2 + -1.0) / -0.45;
				fVar5 = fVar7;
				if (fVar4 <= 1.0) {
					fVar5 = fVar4;
				}
				fVar3 = (fVar2 + -0.6) * -2.0;
				fVar2 = 0.0;
				if (0.0 <= fVar4) {
					fVar2 = fVar5;
				}
				fVar2 = (float)func_0x05c33a90(fVar2,0x3f0ccccd);
				x = 0;
				fVar5 = fVar7;
				if (fVar6 <= 1.0) {
					fVar5 = fVar6;
				}
				fVar4 = 0.0;
				if (0.0 <= fVar6) {
					fVar4 = fVar5;
				}
				fVar5 = 1.0;
				if (fVar8 <= 1.0) {
					fVar5 = fVar8;
				}
				fVar6 = 0.0;
				if (0.0 <= fVar8) {
					fVar6 = fVar5;
				}
				fVar5 = 1.0;
				if (fVar9 <= 1.0) {
					fVar5 = fVar9;
				}
				fVar8 = 0.0;
				if (0.0 <= fVar9) {
					fVar8 = fVar5;
				}
				fVar2 = fVar2 * 0.95 * fVar4 * fVar4 * (3.0 - (fVar4 + fVar4));
				fVar5 = fVar7;
				if (fVar3 <= 1.0) {
					fVar5 = fVar3;
				}
				fVar4 = 0.0;
				if (0.0 <= fVar3) {
					fVar4 = fVar5;
				}
				do {
					if (!bVar1) {
						if (*(int *)&SunsetCourt_FireRing_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar1 = true;
					}
					fVar5 = 9.0;
					if (0.001 < fVar2) {
						fVar5 = ((float)x + 0.5) * 0.015625;
						fVar5 = ABS(fVar5 + fVar5 + -1.0) / fVar2;
					}
					fVar3 = 1.0 - fVar5;
					fVar9 = 0.0;
					if ((0.0 <= fVar3) && (fVar9 = fVar3, 1.0 < fVar3)) {
						fVar9 = 1.0;
					}
					fVar3 = fVar5 * -1.8 + 1.0;
					fVar5 = 0.0;
					if ((0.0 <= fVar3) && (fVar5 = fVar3, 1.0 < fVar3)) {
						fVar5 = 1.0;
					}
					color.a = fVar9 * fVar9 * (3.0 - (fVar9 + fVar9)) * fVar6 * fVar6 * (3.0 - (fVar6 + fVar6)) * fVar8 * fVar8 * (3.0 - (fVar8 + fVar8));
					fVar9 = color.a + fVar5 * fVar4 * fVar4 * (3.0 - (fVar4 + fVar4)) * 0.6;
					fVar5 = 0.0;
					if ((0.0 <= fVar9) && (fVar5 = fVar9, 1.0 < fVar9)) {
						fVar5 = 1.0;
					}
					color.g = fVar5;
					color.r = fVar5;
					color.b = fVar5;
					UnityEngine_Texture2D.SetPixel(this,x,y,color);
					x = x + 1;
				} while (x != 0x40);
				y = y + 1;
			} while (y != 0x80);
			UnityEngine_Texture2D.Apply(this,true);
			return this;
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		(this.glowColor).a = 1.0;
		(this.glowColor).g = 0.42;
		(this.glowColor).b = 0.08;
		this.radius = 0.48;
		(this.glowColor).r = 1.0;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}

	private static void .cctor()
	{
		int iVar1;

		iVar1 = UnityEngine_Shader.PropertyToID("_BaseColor");
		*(int *)&SunsetCourt_FireRing_TypeInfo.interfaceOffsets[1].interfaceType = iVar1;
		return;
	}
}

