// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
public class CameraMode : MonoBehaviour // TypeDefIndex: 1983
{
	// Fields
	private static CameraMode inst; // 0x0
	[CompilerGenerated]
	private bool <Active>k__BackingField; // 0x20
	public const float MoveSpeed = 2.6;
	public const float LiftSpeed = 1.8;
	public const float MaxDistance = 60;
	public const float SpawnDistance = 1.8;
	public const float Turn = 180;
	public Vector2 simMove; // 0x24
	public float simLift; // 0x2C
	private VRPlayerRig rig; // 0x30
	private Camera bodyCam; // 0x38
	private Camera eyeCam; // 0x40
	private AudioListener bodyEar; // 0x48
	private AudioListener eyeEar; // 0x50
	private Transform viewRoot; // 0x58
	private Transform eye; // 0x60
	private Transform hint; // 0x68
	private TextMeshPro hintText; // 0x70
	private string bodyTag; // 0x78
	private Vector3 vel; // 0x80
	private float hintT; // 0x8C

	// Properties
	public static CameraMode I { get; }
	public bool Active { get; set; }
	public static bool SticksTaken { get; }

	// Methods

	public static CameraMode get_I()
	{
		bool bVar1;
		UnityEngine_Object_o *target;
		Il2CppClass *pIVar2;

		pIVar2 = SunsetCourt_CameraMode_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Equality(pIVar2,null);
		if (bVar1) {
			target = func_0x02615454(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(target,"CameraMode");
			UnityEngine_Object.DontDestroyOnLoad(target);
			pIVar2 =  UnityEngine_GameObject.AddComponent<__Canon>(target,  Method_UnityEngine_GameObject_AddComponent<CameraMode>__);
			SunsetCourt_CameraMode_TypeInfo.interfaceOffsets.interfaceType = pIVar2;
			func_0x02614f88(SunsetCourt_CameraMode_TypeInfo.interfaceOffsets,pIVar2);
		}
		return  SunsetCourt_CameraMode_TypeInfo.interfaceOffsets.interfaceType;
	}

	[CompilerGenerated]
	public bool get_Active()
	{
		return this._Active_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Active(bool value)
	{
		this._Active_k__BackingField = value;
		return;
	}

	public static bool get_SticksTaken()
	{
		bool bVar1;
		Il2CppClass *pIVar2;

		pIVar2 = SunsetCourt_CameraMode_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pIVar2,null);
		if (bVar1) {
			pIVar2 = SunsetCourt_CameraMode_TypeInfo.interfaceOffsets.interfaceType;
			bVar1 = *(char *)&(pIVar2.byval_arg).data != '\0';
		}
		else {
			bVar1 = false;
		}
		return bVar1;
	}

	private static Vector3 Flat(Vector3 v)
	{
		float fVar1;
		Il2CppClass *pIVar2;
		float fVar3;
		float fVar4;
		UnityEngine_Vector3_o UVar5;

		fVar3 = v.z;
		fVar1 = v.x;
		fVar4 = fVar1 * fVar1 + fVar3 * fVar3;
		if (fVar4 <= 0.0001) {
			pIVar2 = *(Il2CppClass **)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[4].offset;
			fVar3 = *(float *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[5].interfaceType;
		}
		else {
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fVar4 = SQRT(fVar4);
			if (fVar4 <= 1e-05) {
				pIVar2 = UnityEngine_Vector3_TypeInfo.interfaceOffsets.interfaceType;
				fVar3 = (float)UnityEngine_Vector3_TypeInfo.interfaceOffsets.offset;
			}
			else {
				pIVar2 = CONCAT44(0.0 / fVar4,fVar1 / fVar4);
				fVar3 = fVar3 / fVar4;
			}
		}
		UVar5.z = fVar3;
		UVar5._0_8_ = pIVar2;
		return UVar5;
	}

	private void OnEnable()
	{
		uint uVar1;
		int iVar2;
		uint uVar3;
		UnityEngine_Events_UnityAction_o *__this_00;
		Il2CppClass *obj;
		Il2CppClass *pIVar4;
		System_Delegate_o *pSVar5;
		MethodInfo *extraout_x1;
		undefined8 uVar6;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		int iVar7;
		undefined1 auVar8 [16];
		System_Delegate_o *pSStack_60;
		ulong uStack_58;
		System_Delegate_o *pSStack_50;
		bool abStack_44 [4];

		__this_00 =  func_0x02615454(UnityEngine_Events_UnityAction_TypeInfo,method);
		UnityEngine_Events_UnityAction.ctor(__this_00,this, (longlong)Method_SunsetCourt_CameraMode_OnBeforeRender__);
		if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		uVar6 = 0;
		if (*(int *)&UnityEngine_BeforeRenderHelper_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			uVar6 = extraout_x1_01;
		}
		uStack_58 = 0;
		pSStack_50 = 0x0;
		pSStack_60 = 0x0;
		if (*(int *)&UnityEngine_BeforeRenderHelper_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		uVar1 = FUN_058d585c(__this_00);
		abStack_44[0] = false;
		obj = UnityEngine_BeforeRenderHelper_TypeInfo.interfaceOffsets.interfaceType;
		System_Threading_Monitor.Enter(obj,abStack_44);
		pIVar4 = UnityEngine_BeforeRenderHelper_TypeInfo.interfaceOffsets.interfaceType;
		if (pIVar4 != null) {
			iVar7 = 0;
			do {
				if ((*(int *)&pIVar4.namespaze <= iVar7) || (iVar2 = FUN_036eba3c(pIVar4,iVar7,0), (int)uVar1 < iVar2)) {
					pSStack_50 = 0x0;
					uStack_58 = (ulong)uVar1;
					pSVar5 = System_Delegate.Combine(0x0,__this_00);
					if ((pSVar5 != null) && (pSVar5.klass != UnityEngine_Events_UnityAction_TypeInfo)) {
						FUN_026156ac(pSVar5);
					}
					pSStack_50 = pSVar5;
					func_0x02614f88(&pSStack_50,pSVar5);
					pIVar4 = UnityEngine_BeforeRenderHelper_TypeInfo.interfaceOffsets.interfaceType;
					FUN_036ecd04(pIVar4,iVar7,uStack_58,pSStack_50, Method_System_Collections_Generic_List<BeforeRenderHelper_OrderBlock>_Insert__);
		LAB_058c627c:
					if (abStack_44[0] != false) {
						System_Threading_Monitor.Exit(obj);
					}
					return;
				}
				pIVar4 = UnityEngine_BeforeRenderHelper_TypeInfo.interfaceOffsets.interfaceType;
				uVar3 = FUN_036eba3c(pIVar4,iVar7,0);
				if (uVar1 == uVar3) {
					pIVar4 = UnityEngine_BeforeRenderHelper_TypeInfo.interfaceOffsets.interfaceType;
					auVar8 = FUN_036eba3c(pIVar4,iVar7,0);
					pSStack_60 = auVar8._8_8_;
					pSVar5 = System_Delegate.Combine(pSStack_60,__this_00);
					if ((pSVar5 != null) && (pSVar5.klass != UnityEngine_Events_UnityAction_TypeInfo)) {
						FUN_026156ac(pSVar5);
					}
					pSStack_60 = pSVar5;
					func_0x02614f88(&pSStack_60,pSVar5);
					pIVar4 = UnityEngine_BeforeRenderHelper_TypeInfo.interfaceOffsets.interfaceType;
					FUN_036eba90(pIVar4,iVar7,auVar8._0_8_,pSStack_60,0);
					goto LAB_058c627c;
				}
				iVar7 = iVar7 + 1;
				pIVar4 = UnityEngine_BeforeRenderHelper_TypeInfo.interfaceOffsets.interfaceType;
			} while (pIVar4 != null);
		}
		ThrowNullReferenceException();
	}

	private void OnDisable()
	{
		int iVar1;
		int iVar2;
		UnityEngine_Events_UnityAction_o *__this_00;
		Il2CppClass *obj;
		Il2CppClass *pIVar3;
		System_Delegate_o *pSVar4;
		MethodInfo *extraout_x1;
		undefined8 uVar5;
		undefined8 extraout_x1_00;
		undefined8 extraout_x1_01;
		int iVar6;
		undefined1 auVar7 [16];
		System_Delegate_o *pSStack_40;
		bool abStack_34 [4];

		__this_00 =  func_0x02615454(UnityEngine_Events_UnityAction_TypeInfo,method);
		UnityEngine_Events_UnityAction.ctor(__this_00,this, (longlong)Method_SunsetCourt_CameraMode_OnBeforeRender__);
		if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		uVar5 = 0;
		if (*(int *)&UnityEngine_BeforeRenderHelper_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			uVar5 = extraout_x1_01;
		}
		pSStack_40 = 0x0;
		if (*(int *)&UnityEngine_BeforeRenderHelper_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		iVar1 = FUN_058d585c(__this_00);
		abStack_34[0] = false;
		obj = UnityEngine_BeforeRenderHelper_TypeInfo.interfaceOffsets.interfaceType;
		System_Threading_Monitor.Enter(obj,abStack_34);
		pIVar3 = UnityEngine_BeforeRenderHelper_TypeInfo.interfaceOffsets.interfaceType;
		if (pIVar3 != null) {
			iVar6 = 0;
			do {
				if ((*(int *)&pIVar3.namespaze <= iVar6) || (iVar2 = FUN_036eba3c(pIVar3,iVar6,0), iVar1 < iVar2)) {
		LAB_058c657c:
					if (abStack_34[0] != false) {
						System_Threading_Monitor.Exit(obj);
					}
					return;
				}
				pIVar3 = UnityEngine_BeforeRenderHelper_TypeInfo.interfaceOffsets.interfaceType;
				iVar2 = FUN_036eba3c(pIVar3,iVar6,0);
				if (iVar1 == iVar2) {
					pIVar3 = UnityEngine_BeforeRenderHelper_TypeInfo.interfaceOffsets.interfaceType;
					auVar7 = FUN_036eba3c(pIVar3,iVar6,0);
					pSStack_40 = auVar7._8_8_;
					pSVar4 = System_Delegate.Remove(pSStack_40,__this_00);
					if ((pSVar4 != null) && (pSVar4.klass != UnityEngine_Events_UnityAction_TypeInfo)) {
						FUN_026156ac(pSVar4);
					}
					pSStack_40 = pSVar4;
					func_0x02614f88(&pSStack_40,pSVar4);
					pIVar3 = UnityEngine_BeforeRenderHelper_TypeInfo.interfaceOffsets.interfaceType;
					FUN_036eba90(pIVar3,iVar6,auVar7._0_8_,pSStack_40,0);
					if (pSStack_40 == null) {
						pIVar3 = UnityEngine_BeforeRenderHelper_TypeInfo.interfaceOffsets.interfaceType;
						FUN_036ecf64(pIVar3,iVar6,0);
					}
					goto LAB_058c657c;
				}
				iVar6 = iVar6 + 1;
				pIVar3 = UnityEngine_BeforeRenderHelper_TypeInfo.interfaceOffsets.interfaceType;
			} while (pIVar3 != null);
		}
		ThrowNullReferenceException();
	}

	private void OnDestroy()
	{
		System_String_o **ppSVar1;
		bool bVar2;
		uint uVar3;
		UnityEngine_AudioClip_array *pUVar4;
		SunsetCourt_Sfx_c *method_00;
		UnityEngine_Object_o *x;
		UnityEngine_GameObject_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_01;
		UnityEngine_Camera_o *pUVar5;
		long lVar6;
		float fVar7;

		if (this._Active_k__BackingField == false) {
			return;
		}
		if (this._Active_k__BackingField == false) {
			return;
		}
		this._Active_k__BackingField = false;
		pUVar5 = this.eyeCam;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
		if (bVar2) {
			if (this.eyeCam == null) goto LAB_029eaac0;
			UnityEngine_Behaviour.set_enabled(this.eyeCam,false);
			if (this.eyeCam == null) goto LAB_029eaac0;
			UnityEngine_Component.set_tag(this.eyeCam,"Untagged");
		}
		bVar2 = UnityEngine_Object.op_Inequality(this.eyeEar,null);
		if (bVar2) {
			if (this.eyeEar == null) goto LAB_029eaac0;
			UnityEngine_Behaviour.set_enabled(this.eyeEar,false);
		}
		bVar2 = UnityEngine_Object.op_Inequality(this.bodyCam,null);
		if (bVar2) {
			if (this.bodyCam == null) goto LAB_029eaac0;
			UnityEngine_Behaviour.set_enabled(this.bodyCam,true);
			pUVar5 = this.bodyCam;
			bVar2 = System_String.IsNullOrEmpty(this.bodyTag);
			if (pUVar5 == null) goto LAB_029eaac0;
			ppSVar1 = &"MainCamera";
			if (!bVar2) {
				ppSVar1 = &this.bodyTag;
			}
			UnityEngine_Component.set_tag(pUVar5,*ppSVar1);
		}
		bVar2 = UnityEngine_Object.op_Inequality(this.bodyEar,null);
		if (bVar2) {
			if (this.bodyEar == null) goto LAB_029eaac0;
			UnityEngine_Behaviour.set_enabled(this.bodyEar,true);
		}
		bVar2 = UnityEngine_Object.op_Inequality(this.viewRoot,null);
		if (bVar2) {
			if ((this.viewRoot == null) || (__this_00 = UnityEngine_Component.get_gameObject(this.viewRoot), __this_00 == null)) {
		LAB_029eaac0:
				ThrowNullReferenceException();
			}
			UnityEngine_GameObject.SetActive(__this_00,false);
		}
		if (*(int *)&SunsetCourt_Sfx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		method_00 = SunsetCourt_Sfx_TypeInfo;
		if (*(int *)&SunsetCourt_Sfx_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		x = SunsetCourt_Sfx.Source(method_00);
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(x,null);
		if (bVar2) {
			return;
		}
		UnityEngine_AudioSource.set_spatialBlend(x,0.0);
		UnityEngine_AudioSource.set_reverbZoneMix(x,0.0);
		method_01 = 0x20;
		if (*(int *)&SunsetCourt_Sfx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method_01 = extraout_x1_00;
		}
		pUVar4 = SunsetCourt_Sfx.Set(0x20,method_01);
		if (pUVar4 != null) {
			uVar3 = UnityEngine_Random.Range(0,(int)pUVar4.Length);
			if (x != null) {
				UnityEngine_AudioSource.set_clip(x,pUVar4[(int)uVar3]);
				UnityEngine_AudioSource.set_volume(x, *(float *)&SunsetCourt_Sfx_TypeInfo.interfaceOffsets[2].field_0xc * 0.45);
				fVar7 = UnityEngine_Random.Range(0.97,1.03);
				UnityEngine_AudioSource.set_pitch(x,fVar7 * 1.0);
				if (x != null) {
					lVar6 = x.m_CachedPtr;
					if (lVar6 == 0) {
						FUN_05931e58(x,"source",0);
					}
					if (pcRam00000000063b7a40 == (code *)0x0) {
						pcRam00000000063b7a40 = (code *)func_0x02614fa0(&UNK_011966dd /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
					}
					(*pcRam00000000063b7a40)(lVar6,0);
					return;
				}
				FUN_059c2a60(0,"source",0);
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException();
	}

	public void Enter()
	{
		uint uVar1;
		UnityEngine_Rendering_Universal_UniversalAdditionalCameraData_o UVar2;
		bool bVar3;
		uint uVar4;
		uint uVar5;
		uint uVar6;
		SunsetCourt_VRPlayerRig_o *pSVar7;
		UnityEngine_Transform_o *pUVar8;
		UnityEngine_Camera_o *pUVar9;
		UnityEngine_Rendering_Universal_UniversalAdditionalCameraData_o *pUVar10;
		UnityEngine_Rendering_Universal_UniversalAdditionalCameraData_o *pUVar11;
		MethodInfo *method_00;
		UnityEngine_Object_o *x;
		UnityEngine_Rigidbody_o *__this_00;
		System_String_o *pSVar12;
		UnityEngine_AudioListener_o *pUVar13;
		UnityEngine_GameObject_o *__this_01;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		SunsetCourt_VRPlayerRig_o **ppSVar14;
		UnityEngine_AudioListener_o **ppUVar15;
		UnityEngine_Camera_o **ppUVar16;
		UnityEngine_Transform_o *pUVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		UnityEngine_Vector3_o origin;
		UnityEngine_Vector3_o UVar22;
		UnityEngine_Vector3_o UVar23;
		UnityEngine_Vector3_o value;
		UnityEngine_Quaternion_o UVar24;
		UnityEngine_RaycastHit_o UStack_d0;
		float fStack_a0;
		float fStack_9c;
		float fStack_98;
		UnityEngine_Vector3_o UStack_90;

		fStack_98 = 0.0;
		fStack_a0 = 0.0;
		fStack_9c = 0.0;
		UStack_d0.m_FaceID = 0;
		UStack_d0.m_Distance = 0.0;
		UStack_d0.m_Normal.y = 0.0;
		UStack_d0.m_Normal.z = 0.0;
		UStack_d0.m_Collider.m_rawData = 0;
		UStack_d0.m_UV.x = 0.0;
		UStack_d0.m_UV.y = 0.0;
		UStack_d0.m_Point.z = 0.0;
		UStack_d0.m_Normal.x = 0.0;
		UStack_d0.m_Point.x = 0.0;
		UStack_d0.m_Point.y = 0.0;
		if (this._Active_k__BackingField != false) {
			return;
		}
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		pSVar7 =  UnityEngine_Object.FindAnyObjectByType<__Canon>( Method_UnityEngine_Object_FindAnyObjectByType<VRPlayerRig>__);
		ppSVar14 = &this.rig;
		*ppSVar14 = pSVar7;
		func_0x02614f88(ppSVar14,pSVar7);
		bVar3 = UnityEngine_Object.op_Equality(*ppSVar14,null);
		if (bVar3) {
			return;
		}
		if (*ppSVar14 == null) goto LAB_029eb288;
		bVar3 = UnityEngine_Object.op_Equality((*ppSVar14).head,null);
		if (bVar3) {
			return;
		}
		if (*ppSVar14 == null) goto LAB_029eb288;
		bVar3 = UnityEngine_Object.op_Equality((*ppSVar14).trackingSpace,null);
		if (bVar3) {
			return;
		}
		if ((*ppSVar14 == null) || (pUVar8 = (*ppSVar14).head, pUVar8 == null)) goto LAB_029eb288;
		pUVar9 =  UnityEngine_Component.GetComponent<__Canon>(pUVar8, Method_UnityEngine_Component_GetComponent<Camera>__);
		ppUVar16 = &this.bodyCam;
		*ppUVar16 = pUVar9;
		func_0x02614f88(ppUVar16,pUVar9);
		bVar3 = UnityEngine_Object.op_Equality(*ppUVar16,null);
		if (bVar3) {
			return;
		}
		bVar3 = UnityEngine_Object.op_Equality(this.viewRoot,null);
		if (bVar3) {
			SunsetCourt_CameraMode.Build(this,method_01);
		}
		if (this.eyeCam == null) goto LAB_029eb288;
		UnityEngine_Camera.CopyFrom(this.eyeCam,this.bodyCam);
		if (this.eyeCam == null) goto LAB_029eb288;
		UnityEngine_Camera.set_targetTexture(this.eyeCam,null);
		uVar4 = UnityEngine_LayerMask.NameToLayer("LocalHidden");
		uVar5 = UnityEngine_LayerMask.NameToLayer("AvatarSelf");
		if (*ppUVar16 == null) goto LAB_029eb288;
		uVar6 = UnityEngine_Camera.get_cullingMask(*ppUVar16);
		uVar1 = 0;
		if (-1 < (int)uVar4) {
			uVar1 = 1 << (ulong)(uVar4 & 0x1f);
		}
		uVar6 = uVar6 | uVar1;
		if (-1 < (int)uVar5) {
			if (*(int *)&SunsetCourt_StudioPowers_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar3 = SunsetCourt_StudioPowers.get_HideMe();
			uVar4 = 1 << (ulong)(uVar5 & 0x1f);
			if (bVar3) {
				uVar6 = uVar6 & (uVar4 ^ 0xffffffff);
			}
			else {
				uVar6 = uVar6 | uVar4;
			}
		}
		if (this.eyeCam == null) goto LAB_029eb288;
		UnityEngine_Camera.set_cullingMask(this.eyeCam,uVar6);
		pUVar10 = UnityEngine_Rendering_Universal_CameraExtensions.GetUniversalAdditionalCameraData(this.bodyCam);
		pUVar11 = UnityEngine_Rendering_Universal_CameraExtensions.GetUniversalAdditionalCameraData(this.eyeCam);
		if ((pUVar10 == null) || (pUVar11 == null)) goto LAB_029eb288;
		pUVar11[0x4c] = pUVar10[0x4c];
		*(undefined4 *)(pUVar11 + 0x50) = *(undefined4 *)(pUVar10 + 0x50);
		*(undefined4 *)(pUVar11 + 0x54) = *(undefined4 *)(pUVar10 + 0x54);
		UVar2 = pUVar10[0x20];
		pUVar11[0x5b] = (UnityEngine_Rendering_Universal_UniversalAdditionalCameraData_o)0x1;
		pUVar11[0x20] = UVar2;
		if ((*ppSVar14 == null) || (pUVar8 = (*ppSVar14).head, pUVar8 == null)) goto LAB_029eb288;
		origin = UnityEngine_Transform.get_position(pUVar8);
		if ((*ppSVar14 == null) || (pUVar8 = (*ppSVar14).head, pUVar8 == null)) goto LAB_029eb288;
		UVar22 = UnityEngine_Transform.get_forward(pUVar8);
		fVar18 = UVar22.z;
		fStack_a0 = UVar22.x;
		fStack_9c = 0.0;
		fVar19 = fStack_a0 * fStack_a0 + fVar18 * fVar18;
		fStack_98 = fVar18;
		if (fVar19 <= 0.0001) {
			if ((*ppSVar14 == null) || (pUVar8 = (*ppSVar14).trackingSpace, pUVar8 == null)) goto LAB_029eb288;
			UVar22 = UnityEngine_Transform.get_forward(pUVar8);
			UVar22 = SunsetCourt_CameraMode.Flat(UVar22,method_00);
			fVar18 = UVar22.z;
			fVar19 = UVar22.y;
			fStack_a0 = UVar22.x;
		}
		else {
			fStack_a0 = (float)func_0x02793018(&fStack_a0,0);
		}
		fStack_9c = fVar19;
		fStack_98 = fVar18;
		uVar5 = UnityEngine_LayerMask.NameToLayer("AvatarSelf");
		uVar4 = 0;
		if (-1 < (int)uVar5) {
			uVar4 = 1 << (ulong)(uVar5 & 0x1f);
		}
		uVar6 = UnityEngine_LayerMask.NameToLayer("LocalHidden");
		UVar22.y = fStack_9c;
		UVar22.x = fStack_a0;
		UVar22.z = fStack_98;
		uVar5 = 0;
		if (-1 < (int)uVar6) {
			uVar5 = 1 << (ulong)(uVar6 & 0x1f);
		}
		if (*(int *)&UnityEngine_Physics_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar3 = UnityEngine_Physics.SphereCast(origin,0.16,UVar22,&UStack_d0,1.8,((uVar5 | uVar4) ^ 0xffffffff) & 0xffffffdf,1);
		fVar19 = 1.8;
		if (bVar3) {
			x = UnityEngine_RaycastHit.get_rigidbody(&UStack_d0);
			bVar3 = UnityEngine_Object.op_Equality(x,null);
			if (!bVar3) {
				__this_00 = UnityEngine_RaycastHit.get_rigidbody(&UStack_d0);
				if (__this_00 == null) goto LAB_029eb288;
				bVar3 = UnityEngine_Rigidbody.get_isKinematic(__this_00);
				if (!bVar3) goto LAB_029eaf4c;
			}
			fVar19 = 0.5;
			if (0.5 <= UStack_d0.m_Distance + -0.15) {
				fVar19 = UStack_d0.m_Distance + -0.15;
			}
		}
		LAB_029eaf4c:
		if ((this.rig != null) && (pUVar8 = this.rig.head, pUVar8 != null)) {
			pUVar17 = this.eye;
			UVar22 = UnityEngine_Transform.get_localPosition(pUVar8);
			if ((*ppSVar14 != null) && ((pUVar8 = (*ppSVar14).head, pUVar8 != 0x0 && (UVar24 = UnityEngine_Transform.get_localRotation(pUVar8), pUVar17 != null)))) {
				UnityEngine_Transform.SetLocalPositionAndRotation(pUVar17,UVar22,UVar24);
				if ((this.rig != null) && (pUVar8 = this.rig.trackingSpace, pUVar8 != null)) {
					pUVar17 = this.viewRoot;
					UVar24 = UnityEngine_Transform.get_rotation(pUVar8);
					fVar21 = UVar24.w;
					fVar20 = UVar24.z;
					fVar18 = UVar24.y;
					UStack_90.z = 0.0;
					UStack_90.x = 0.0;
					UStack_90.y = 3.1415927;
					UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_90);
					UVar24.x = func_0x027930d4(UVar24.x,0);
					if (pUVar17 != null) {
						UVar24.y = fVar18;
						UVar24.w = fVar21;
						UVar24.z = fVar20;
						UnityEngine_Transform.set_rotation(pUVar17,UVar24);
						pUVar8 = this.viewRoot;
						if (pUVar8 != null) {
							UVar22 = UnityEngine_Transform.get_position(pUVar8);
							if (this.eye != null) {
								fVar18 = fVar19 * fStack_98;
								fVar20 = fVar19 * fStack_9c;
								fVar19 = fVar19 * fStack_a0;
								UVar23 = UnityEngine_Transform.get_position(this.eye);
								value.x = UVar22.x + ((origin.x + fVar19) - UVar23.x);
								value.y = UVar22.y + ((origin.y + fVar20) - UVar23.y);
								value.z = UVar22.z + ((origin.z + fVar18) - UVar23.z);
								UnityEngine_Transform.set_position(pUVar8,value);
								pUVar9 = this.bodyCam;
								fVar19 = (float)UnityEngine_Vector3_TypeInfo.interfaceOffsets.offset;
								*(Il2CppClass **)&this.vel = UnityEngine_Vector3_TypeInfo.interfaceOffsets.interfaceType;
								(this.vel).z = fVar19;
								if (pUVar9 != null) {
									pSVar12 = UnityEngine_Component.get_tag(pUVar9);
									this.bodyTag = pSVar12;
									func_0x02614f88(&this.bodyTag,pSVar12);
									if (this.bodyCam != null) {
										UnityEngine_Behaviour.set_enabled(this.bodyCam,false);
										if (*ppUVar16 != null) {
											UnityEngine_Component.set_tag(*ppUVar16,"Untagged");
											if (this.eyeCam != null) {
												UnityEngine_Component.set_tag(this.eyeCam,"MainCamera");
												if (this.eyeCam != null) {
													UnityEngine_Behaviour.set_enabled(this.eyeCam,true);
													if ((*ppSVar14 != null) && (pUVar8 = (*ppSVar14).head, pUVar8 != null)) {
														pUVar13 =  UnityEngine_Component.GetComponentInChildren<__Canon>(pUVar8,  Method_UnityEngine_Component_GetComponentInChildren<AudioListener>__);
														ppUVar15 = &this.bodyEar;
														*ppUVar15 = pUVar13;
														func_0x02614f88(ppUVar15,pUVar13);
														bVar3 = UnityEngine_Object.op_Equality(*ppUVar15, 0x0);
														if (bVar3) {
															pUVar13 =  UnityEngine_Object.FindAnyObjectByType<__Canon>( Method_UnityEngine_Object_FindAnyObjectByType<AudioListener>__);
															*ppUVar15 = pUVar13;
															func_0x02614f88(ppUVar15,pUVar13);
														}
														bVar3 = UnityEngine_Object.op_Inequality(*ppUVar15, 0x0);
														if (bVar3) {
															if (*ppUVar15 == null) goto LAB_029eb288;
															UnityEngine_Behaviour.set_enabled(*ppUVar15,false);
														}
														if (this.eyeEar != null) {
															UnityEngine_Behaviour.set_enabled(this.eyeEar,true);
															if ((this.viewRoot != null) && (__this_01 = UnityEngine_Component.get_gameObject(this.viewRoot), __this_01 != null)) {
																UnityEngine_GameObject.SetActive(__this_01,true);
																this._Active_k__BackingField = true;
																this.hintT = 0.0;
																if (*(int *)&SunsetCourt_Sfx_TypeInfo.field_0xdc == 0) {
																	func_0x02615088();
																}
																SunsetCourt_Sfx.Play2D(0x1f,0.45,1.0);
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
		LAB_029eb288:
		ThrowNullReferenceException();
	}

	public void Exit()
	{
		System_String_o **ppSVar1;
		bool bVar2;
		uint uVar3;
		UnityEngine_AudioClip_array *pUVar4;
		SunsetCourt_Sfx_c *method_00;
		UnityEngine_Object_o *x;
		UnityEngine_GameObject_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_01;
		UnityEngine_Camera_o *pUVar5;
		long lVar6;
		float fVar7;

		if (this._Active_k__BackingField == false) {
			return;
		}
		this._Active_k__BackingField = false;
		pUVar5 = this.eyeCam;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
		if (bVar2) {
			if (this.eyeCam == null) goto LAB_029eaac0;
			UnityEngine_Behaviour.set_enabled(this.eyeCam,false);
			if (this.eyeCam == null) goto LAB_029eaac0;
			UnityEngine_Component.set_tag(this.eyeCam,"Untagged");
		}
		bVar2 = UnityEngine_Object.op_Inequality(this.eyeEar,null);
		if (bVar2) {
			if (this.eyeEar == null) goto LAB_029eaac0;
			UnityEngine_Behaviour.set_enabled(this.eyeEar,false);
		}
		bVar2 = UnityEngine_Object.op_Inequality(this.bodyCam,null);
		if (bVar2) {
			if (this.bodyCam == null) goto LAB_029eaac0;
			UnityEngine_Behaviour.set_enabled(this.bodyCam,true);
			pUVar5 = this.bodyCam;
			bVar2 = System_String.IsNullOrEmpty(this.bodyTag);
			if (pUVar5 == null) goto LAB_029eaac0;
			ppSVar1 = &"MainCamera";
			if (!bVar2) {
				ppSVar1 = &this.bodyTag;
			}
			UnityEngine_Component.set_tag(pUVar5,*ppSVar1);
		}
		bVar2 = UnityEngine_Object.op_Inequality(this.bodyEar,null);
		if (bVar2) {
			if (this.bodyEar == null) goto LAB_029eaac0;
			UnityEngine_Behaviour.set_enabled(this.bodyEar,true);
		}
		bVar2 = UnityEngine_Object.op_Inequality(this.viewRoot,null);
		if (bVar2) {
			if ((this.viewRoot == null) || (__this_00 = UnityEngine_Component.get_gameObject(this.viewRoot), __this_00 == null)) {
		LAB_029eaac0:
				ThrowNullReferenceException();
			}
			UnityEngine_GameObject.SetActive(__this_00,false);
		}
		if (*(int *)&SunsetCourt_Sfx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		method_00 = SunsetCourt_Sfx_TypeInfo;
		if (*(int *)&SunsetCourt_Sfx_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		x = SunsetCourt_Sfx.Source(method_00);
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(x,null);
		if (bVar2) {
			return;
		}
		UnityEngine_AudioSource.set_spatialBlend(x,0.0);
		UnityEngine_AudioSource.set_reverbZoneMix(x,0.0);
		method_01 = 0x20;
		if (*(int *)&SunsetCourt_Sfx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method_01 = extraout_x1_00;
		}
		pUVar4 = SunsetCourt_Sfx.Set(0x20,method_01);
		if (pUVar4 != null) {
			uVar3 = UnityEngine_Random.Range(0,(int)pUVar4.Length);
			if (x != null) {
				UnityEngine_AudioSource.set_clip(x,pUVar4[(int)uVar3]);
				UnityEngine_AudioSource.set_volume(x, *(float *)&SunsetCourt_Sfx_TypeInfo.interfaceOffsets[2].field_0xc * 0.45);
				fVar7 = UnityEngine_Random.Range(0.97,1.03);
				UnityEngine_AudioSource.set_pitch(x,fVar7 * 1.0);
				if (x != null) {
					lVar6 = x.m_CachedPtr;
					if (lVar6 == 0) {
						FUN_05931e58(x,"source",0);
					}
					if (pcRam00000000063b7a40 == (code *)0x0) {
						pcRam00000000063b7a40 = (code *)func_0x02614fa0(&UNK_011966dd /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
					}
					(*pcRam00000000063b7a40)(lVar6,0);
					return;
				}
				FUN_059c2a60(0,"source",0);
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException();
	}

	private void Build()
	{
		UnityEngine_GameObject_o *pUVar1;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Camera_o *pUVar3;
		UnityEngine_AudioListener_o *pUVar4;
		UnityEngine_Object_o *__this_00;
		UnityEngine_Object_o *obj;
		UnityEngine_Shader_o *shader;
		UnityEngine_Material_o *__this_01;
		UnityEngine_Renderer_o *__this_02;
		TMPro_TextMeshPro_o *pTVar5;
		UnityEngine_RectTransform_o *__this_03;
		MethodInfo *extraout_x1;
		TMPro_TextMeshPro_o **ppTVar6;
		UnityEngine_Transform_o **ppUVar7;
		UnityEngine_Transform_o *__this_04;
		UnityEngine_Camera_o **ppUVar8;
		UnityEngine_AudioListener_o **ppUVar9;
		UnityEngine_Transform_o **ppUVar10;
		UnityEngine_Transform_o **ppUVar11;
		UnityEngine_Vector3_o value;
		UnityEngine_Quaternion_o value_00;
		UnityEngine_Color_o value_01;
		UnityEngine_Vector3_o UStack_50;

		pUVar1 = func_0x02615454(UnityEngine_GameObject_TypeInfo,method);
		UnityEngine_GameObject.ctor(pUVar1,"CameraModeView");
		if (pUVar1 != null) {
			pUVar2 = UnityEngine_GameObject.get_transform(pUVar1);
			ppUVar7 = &this.viewRoot;
			*ppUVar7 = pUVar2;
			func_0x02614f88(ppUVar7,pUVar2);
			__this_04 = *ppUVar7;
			pUVar2 = UnityEngine_Component.get_transform(this);
			if (__this_04 != null) {
				UnityEngine_Transform.SetParent(__this_04,pUVar2,false);
				pUVar1 = func_0x02615454(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(pUVar1,"CameraModeEye");
				if (pUVar1 != null) {
					pUVar2 = UnityEngine_GameObject.get_transform(pUVar1);
					ppUVar11 = &this.eye;
					*ppUVar11 = pUVar2;
					func_0x02614f88(ppUVar11,pUVar2);
					if (*ppUVar11 != null) {
						UnityEngine_Transform.SetParent(*ppUVar11,*ppUVar7,false);
						if ((*ppUVar11 != null) && (pUVar1 = UnityEngine_Component.get_gameObject(*ppUVar11), pUVar1 != null)) {
							pUVar3 =  UnityEngine_GameObject.AddComponent<__Canon>(pUVar1, Method_UnityEngine_GameObject_AddComponent<Camera>__);
							ppUVar8 = &this.eyeCam;
							*ppUVar8 = pUVar3;
							func_0x02614f88(ppUVar8,pUVar3);
							if (*ppUVar8 != null) {
								UnityEngine_Behaviour.set_enabled(*ppUVar8,false);
								if ((*ppUVar11 != null) && (pUVar1 = UnityEngine_Component.get_gameObject(*ppUVar11), pUVar1 != null)) {
									pUVar4 =  UnityEngine_GameObject.AddComponent<__Canon>(pUVar1, Method_UnityEngine_GameObject_AddComponent<AudioListener>__);
									ppUVar9 = &this.eyeEar;
									*ppUVar9 = pUVar4;
									func_0x02614f88(ppUVar9,pUVar4);
									if (*ppUVar9 != null) {
										UnityEngine_Behaviour.set_enabled(*ppUVar9,false);
										pUVar1 =  func_0x02615454(UnityEngine_GameObject_TypeInfo);
										UnityEngine_GameObject.ctor(pUVar1,"CameraModeHint");
										if (pUVar1 != null) {
											pUVar2 = UnityEngine_GameObject.get_transform(pUVar1);
											ppUVar10 = &this.hint;
											*ppUVar10 = pUVar2;
											func_0x02614f88(ppUVar10,pUVar2);
											if (*ppUVar10 != null) {
												UnityEngine_Transform.SetParent(*ppUVar10,*ppUVar11,false);
												if (*ppUVar10 != null) {
													UnityEngine_Transform.set_localPosition(*ppUVar10, (UnityEngine_Vector3_o)(ZEXT812(0x3fa66666be8f5c29) << 0x20));
													pUVar2 = *ppUVar10;
													UStack_50.z = 0.0;
													UStack_50.x = 0.20943952;
													UStack_50.y = 0.0;
													value_00 = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_50);
													if (pUVar2 != null) {
														UnityEngine_Transform.set_localRotation(pUVar2,value_00);
														__this_00 =  UnityEngine_GameObject.CreatePrimitive(5);
														if (__this_00 != null) {
															obj =  UnityEngine_GameObject.GetComponent<__Canon>(__this_00,  Method_UnityEngine_GameObject_GetComponent<Collider>__);
															if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
																func_0x02615088(UnityEngine_Object_TypeInfo);
															}
															UnityEngine_Object.Destroy(obj);
															UnityEngine_Object.set_name(__this_00,"Back");
															pUVar2 = UnityEngine_GameObject.get_transform(__this_00);
															if (pUVar2 != null) {
																UnityEngine_Transform.SetParent(pUVar2,*ppUVar10,false);
																pUVar2 = UnityEngine_GameObject.get_transform(__this_00);
																if (pUVar2 != null) {
																	UnityEngine_Transform.set_localPosition(pUVar2,(UnityEngine_Vector3_o) (ZEXT412(0x3ba3d70a) << 0x40));
																	pUVar2 = UnityEngine_GameObject.get_transform(__this_00);
																	if (pUVar2 != null) {
																		value.z = 1.0;
																		value.x = 0.92;
																		value.y = 0.2;
																		UnityEngine_Transform.set_localScale(pUVar2,value);
																		shader = UnityEngine_Shader.Find("Sprites/Default");
																		__this_01 =  func_0x02615454(UnityEngine_Material_TypeInfo);
																		UnityEngine_Material.ctor(__this_01,shader);
																		if (__this_01 != null) {
																			value_01.b = 0.03;
																			value_01.a = 0.72;
																			value_01.r = 0.02;
																			value_01.g = 0.02;
																			UnityEngine_Material.set_color(__this_01,value_01);
																			__this_02 =  UnityEngine_GameObject.GetComponent<__Canon>(__this_00, 

																										Method_UnityEngine_GameObject_GetComponent<Renderer>__);
																			if (__this_02 != null) {
																				UnityEngine_Renderer.set_sharedMaterial(__this_02,__this_01);
																				UnityEngine_Renderer.set_shadowCastingMode(__this_02,0);
																				pUVar1 =  func_0x02615454(UnityEngine_GameObject_TypeInfo);
																				UnityEngine_GameObject.ctor(pUVar1,"Text");
																				if (pUVar1 != null) {
																					pTVar5 =  UnityEngine_GameObject.AddComponent<__Canon>(pUVar1,

																										Method_UnityEngine_GameObject_AddComponent<TextMeshPro>__);
																					ppTVar6 = &this.hintText;
																					*ppTVar6 = pTVar5;
																					func_0x02614f88(ppTVar6,pTVar5);
																					if ((*ppTVar6 != null) && (pUVar2 = TMPro_TextMeshPro.get_transform(*ppTVar6), pUVar2 != null)) {
																						UnityEngine_Transform.SetParent(pUVar2,*ppUVar10,false);
																						if ((*ppTVar6 != null) && (__this_03 = TMPro_TMP_Text.get_rectTransform(*ppTVar6), __this_03 != null)) {
																							UnityEngine_RectTransform.set_sizeDelta(__this_03, (UnityEngine_Vector2_o)0x3e3851ec3f6147ae);
																							if (*ppTVar6 != null) {
																								TMPro_TMP_Text.set_fontSize(*ppTVar6,0.42);
																								if (*ppTVar6 != null) {
																									TMPro_TMP_Text.set_alignment(*ppTVar6,0x202);
																									if (*ppTVar6 != null) {
																										TMPro_TMP_Text.set_textWrappingMode(*ppTVar6,0);
																										pTVar5 = *ppTVar6;
																										if (pTVar5 != null) {
																											(*(code *)(pTVar5.klass.vtable)._22_get_color. method)(0x3f800000,0x3f800000, 0x3f800000,0x3f800000,pTVar5, (pTVar5.klass.vtable). _23_set_color.methodPtr);
																											if (*ppTVar6 != null) {
																												TMPro_TextMeshPro.set_sortingOrder(*ppTVar6,10);
																												pTVar5 = *ppTVar6;
																												if (pTVar5 != null) {
																													(*(code *)(pTVar5.klass.vtable). _63_get_text.method) (pTVar5,"<b>CAMERA MODE</b>\nLEFT STICK  MOVE   ·   RIGHT STICK  UP / DOWN\nLEFT MENU BUTTON  BACK TO YOU", (pTVar5.klass.vtable). _64_set_text.methodPtr);
																													if ((*ppUVar7 != null) && (pUVar1 = UnityEngine_Component.get_gameObject(*ppUVar7), pUVar1 != null)) {
																											UnityEngine_GameObject.SetActive(pUVar1,false);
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
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void LateUpdate()
	{
		System_String_o **ppSVar1;
		bool bVar2;
		bool bVar3;
		bool bVar4;
		uint uVar5;
		uint uVar6;
		uint uVar7;
		UnityEngine_AudioClip_array *pUVar8;
		SunsetCourt_Sfx_c *method_00;
		UnityEngine_Object_o *pUVar9;
		UnityEngine_GameObject_o *pUVar10;
		MethodInfo *method_01;
		UnityEngine_InputSystem_Controls_KeyControl_o *pUVar11;
		UnityEngine_Transform_o *pUVar12;
		UnityEngine_Rigidbody_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar13;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		Il2CppRuntimeInterfaceOffsetPair *pIVar14;
		UnityEngine_Camera_o *pUVar15;
		SunsetCourt_VRPlayerRig_o *pSVar16;
		Il2CppClass *pIVar17;
		UnityEngine_Transform_o *pUVar18;
		long lVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		float fVar25;
		float fVar26;
		float fVar27;
		float fVar29;
		float fVar30;
		undefined8 uVar31;
		float fVar32;
		undefined4 uVar33;
		undefined4 uVar34;
		float fVar35;
		float fVar36;
		UnityEngine_Vector3_o UVar37;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o UVar38;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector2_o UVar39;
		UnityEngine_Quaternion_o UVar40;
		float fStack_100;
		float fStack_fc;
		UnityEngine_RaycastHit_o UStack_f0;
		undefined8 uStack_c0;
		float fStack_b8;
		UnityEngine_Vector3_o UStack_b0;
		float fVar28;

		fStack_b8 = 0.0;
		uStack_c0 = 0;
		UStack_f0.m_FaceID = 0;
		UStack_f0.m_Distance = 0.0;
		UStack_f0.m_Normal.y = 0.0;
		UStack_f0.m_Normal.z = 0.0;
		UStack_f0.m_Collider.m_rawData = 0;
		UStack_f0.m_UV.x = 0.0;
		UStack_f0.m_UV.y = 0.0;
		UStack_f0.m_Point.z = 0.0;
		UStack_f0.m_Normal.x = 0.0;
		UStack_f0.m_Point.x = 0.0;
		UStack_f0.m_Point.y = 0.0;
		if (this._Active_k__BackingField == false) {
			return;
		}
		pSVar16 = this.rig;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Equality(pSVar16,null);
		if ((!bVar3) && (bVar3 = UnityEngine_Object.op_Equality(this.bodyCam,null), !bVar3)) {
			if (this.rig == null) goto LAB_029ec2f4;
			bVar3 = UnityEngine_Object.op_Equality(this.rig.head,null);
			if (!bVar3) {
				fVar20 = UnityEngine_Time.get_unscaledDeltaTime();
				if (this.rig != null) {
					UVar39 = SunsetCourt_CameraMode.<LateUpdate>g__Dead_35_0((this.rig._LeftInput_k__BackingField).stick,method_01);
					pSVar16 = this.rig;
					if (pSVar16 != null) {
						fVar30 = (pSVar16._RightInput_k__BackingField).stick.y;
						fVar32 = ABS(fVar30);
						fVar25 = 0.0;
						if (0.15 < fVar32) {
							fVar25 = (fVar32 + -0.15) / 0.79999995;
							fVar32 = 0.0;
							if ((0.0 <= fVar25) && (fVar32 = fVar25, 1.0 < fVar25)) {
								fVar32 = 1.0;
							}
							fVar25 = -fVar32;
							if (0.0 <= fVar30) {
								fVar25 = fVar32;
							}
						}
						fVar32 = (this.simMove).y;
						fVar30 = (this.simMove).x;
						fVar25 = fVar25 + this.simLift;
						if (pSVar16._XRActive_k__BackingField == false) {
							pIVar17 = UnityEngine_InputSystem_Keyboard_TypeInfo.interfaceOffsets.interfaceType;
							if (pIVar17 != null) {
								pUVar11 = UnityEngine_InputSystem_Keyboard.get_rKey(pIVar17);
								if (pUVar11 == null) goto LAB_029ec2f4;
								bVar3 = UnityEngine_InputSystem_Controls_ButtonControl.get_isPressed(pUVar11);
								pUVar11 = UnityEngine_InputSystem_Keyboard.get_fKey(pIVar17);
								if (pUVar11 == null) goto LAB_029ec2f4;
								fVar36 = 1.0;
								fVar21 = fVar36;
								if (!bVar3) {
									fVar21 = 0.0;
								}
								bVar3 = UnityEngine_InputSystem_Controls_ButtonControl.get_isPressed(pUVar11);
								if (!bVar3) {
									fVar36 = 0.0;
								}
								fVar25 = fVar25 + (fVar21 - fVar36);
							}
						}
						if ((this.rig != null) && (pUVar12 = this.rig.trackingSpace, pUVar12 != null)) {
							pUVar18 = this.viewRoot;
							UVar40 = UnityEngine_Transform.get_rotation(pUVar12);
							fVar28 = UVar40.w;
							fVar29 = UVar40.z;
							fVar27 = UVar40.y;
							fVar21 = UVar40.x;
							UStack_b0.z = 0.0;
							UStack_b0.x = 0.0;
							UStack_b0.y = 3.1415927;
							UVar40 = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_b0);
							fVar22 = UVar40.w;
							fVar26 = UVar40.z;
							fVar23 = UVar40.y;
							fVar36 = UVar40.x;
							if (pUVar18 != null) {
								UVar40.w = ((fVar28 * fVar22 - fVar21 * fVar36) - fVar27 * fVar23) - fVar29 * fVar26;
								UVar40.z = (fVar21 * fVar23 + fVar28 * fVar26 + fVar29 * fVar22) - fVar27 * fVar36;
								UVar40.y = (fVar29 * fVar36 + fVar28 * fVar23 + fVar27 * fVar22) - fVar21 * fVar26;
								UVar40.x = (fVar27 * fVar26 + fVar28 * fVar36 + fVar21 * fVar22) - fVar29 * fVar23;
								UnityEngine_Transform.set_rotation(pUVar18,UVar40);
								if (this.eye != null) {
									UVar37 = UnityEngine_Transform.get_forward(this.eye);
									fVar27 = UVar37.z;
									fVar21 = UVar37.x;
									fVar36 = fVar21 * fVar21 + fVar27 * fVar27;
									if (fVar36 <= 0.0001) {
										if (this.viewRoot == null) goto LAB_029ec2f4;
										UVar37 = UnityEngine_Transform.get_forward(this.viewRoot);
										fVar27 = UVar37.z;
										fVar23 = UVar37.y;
										fVar21 = UVar37.x;
									}
									else {
										if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
											func_0x02615088();
										}
										fVar36 = SQRT(fVar36);
										if (fVar36 <= 1e-05) {
											pIVar14 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
											fVar21 = *(float *)&pIVar14.interfaceType;
											fVar23 = *(float *)((long)&pIVar14.interfaceType + 4);
											fVar27 = (float)pIVar14.offset;
										}
										else {
											fVar21 = fVar21 / fVar36;
											fVar23 = 0.0 / fVar36;
											fVar27 = fVar27 / fVar36;
										}
									}
									fVar30 = UVar39.x + fVar30;
									fVar32 = UVar39.y + fVar32;
									fVar29 = *(float *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2].interfaceType;
									uVar31 = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[1].offset;
									fVar28 = (float)((ulong)uVar31 >> 0x20);
									fVar26 = (float)uVar31;
									fVar36 = (float)NEON_fminnm(fVar20,0x3d4ccccd);
									fVar20 = -1.0;
									if ((-1.0 <= fVar25) && (fVar20 = fVar25, 1.0 < fVar25)) {
										fVar20 = 1.0;
									}
									uVar33 = (this.vel).x;
									uVar34 = (this.vel).y;
									fVar35 = (this.vel).z;
									fVar22 = (float)func_0x05c33a20(fVar36 * -9.0);
									fVar22 = 1.0 - fVar22;
									fVar25 = 0.0;
									if ((0.0 <= fVar22) && (fVar25 = fVar22, 1.0 < fVar22)) {
										fVar25 = 1.0;
									}
									fVar22 = (float)uVar33 + (((fVar21 * fVar32 + (fVar27 * fVar28 - fVar23 * fVar29) * fVar30) * 2.6 + fVar26 * fVar20 * 1.8) - (float)uVar33) * fVar25;
									fVar24 = (float)uVar34 + (((fVar23 * fVar32 + (fVar21 * fVar29 - fVar27 * fVar26) * fVar30) * 2.6 + fVar28 * fVar20 * 1.8) - (float)uVar34) * fVar25;
									fVar35 = fVar35 + (((fVar32 * fVar27 + fVar30 * (fVar23 * fVar26 - fVar21 * fVar28)) * 2.6 + fVar29 * fVar20 * 1.8) - fVar35) * fVar25;
									fStack_100 = fVar22 * fVar36;
									fStack_fc = fVar24 * fVar36;
									fVar20 = fVar36 * fVar35;
									(this.vel).z = fVar35;
									(this.vel).x = fVar22;
									(this.vel).y = fVar24;
									pMVar13 = extraout_x1_02;
									if (1e-10 < fVar20 * fVar20 + fStack_100 * fStack_100 + fStack_fc * fStack_fc) {
										if (this.eye == null) goto LAB_029ec2f4;
										UVar37 = UnityEngine_Transform.get_position(this.eye);
										fVar32 = UVar37.z;
										fVar30 = UVar37.y;
										fVar25 = UVar37.x;
										uVar6 = UnityEngine_LayerMask.NameToLayer("AvatarSelf");
										uVar5 = 0;
										if (-1 < (int)uVar6) {
											uVar5 = 1 << (ulong)(uVar6 & 0x1f);
										}
										uVar7 = UnityEngine_LayerMask.NameToLayer("LocalHidden");
										uVar6 = 0;
										if (-1 < (int)uVar7) {
											uVar6 = 1 << (ulong)(uVar7 & 0x1f);
										}
										bVar3 = false;
										bVar4 = true;
										do {
											bVar2 = bVar4;
											fVar21 = fStack_100 * fStack_100 + fStack_fc * fStack_fc + fVar20 * fVar20;
											if (fVar21 <= 1e-10) break;
											if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
												func_0x02615088();
											}
											fVar21 = SQRT(fVar21);
											if (fVar21 <= 1e-05) {
												pIVar17 = UnityEngine_Vector3_TypeInfo.interfaceOffsets.interfaceType;
												fVar27 = (float)UnityEngine_Vector3_TypeInfo.interfaceOffsets.offset;
											}
											else {
												fVar27 = fVar20 / fVar21;
												pIVar17 = CONCAT44(fStack_fc / fVar21,fStack_100 / fVar21);
											}
											if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
												func_0x02615088();
											}
											if (!bVar3) {
												if (*(int *)&UnityEngine_Physics_TypeInfo.field_0xdc == 0) {
													func_0x02615088();
												}
												bVar3 = true;
											}
											UVar37.y = fVar30;
											UVar37.x = fVar25;
											UVar37.z = fVar32;
											UVar38.z = fVar27;
											UVar38._0_8_ = pIVar17;
											bVar4 = UnityEngine_Physics.SphereCast(UVar37,0.14,UVar38,&UStack_f0,fVar21, ((uVar6 | uVar5) ^ 0xffffffff) & 0xffffffdf,1);
											if (!bVar4) break;
											pUVar9 =  UnityEngine_RaycastHit.get_rigidbody(&UStack_f0);
											bVar4 = UnityEngine_Object.op_Inequality(pUVar9,null);
											if (bVar4) {
												__this_00 = UnityEngine_RaycastHit.get_rigidbody(&UStack_f0);
												if (__this_00 == null) goto LAB_029ec2f4;
												bVar4 = UnityEngine_Rigidbody.get_isKinematic(__this_00);
												if (!bVar4) break;
											}
											fVar27 = 0.0;
											if (0.0 <= UStack_f0.m_Distance + -0.01) {
												fVar27 = UStack_f0.m_Distance + -0.01;
											}
											if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
												func_0x02615088();
											}
											if (fVar21 <= 1e-05) {
												pIVar17 = UnityEngine_Vector3_TypeInfo.interfaceOffsets.interfaceType;
												fVar21 = (float)UnityEngine_Vector3_TypeInfo.interfaceOffsets.offset;
											}
											else {
												pIVar17 = CONCAT44(fStack_fc / fVar21,fStack_100 / fVar21);
												fVar21 = fVar20 / fVar21;
											}
											pUVar12 = this.viewRoot;
											if (pUVar12 == null) goto LAB_029ec2f4;
											fVar23 = SUB84(pIVar17,0) * fVar27;
											fVar29 = (float)((ulong)pIVar17 >> 0x20) * fVar27;
											fVar27 = fVar27 * fVar21;
											UVar37 = UnityEngine_Transform.get_position(pUVar12);
											value.z = fVar27 + UVar37.z;
											value.x = fVar23 + UVar37.x;
											value.y = fVar29 + UVar37.y;
											UnityEngine_Transform.set_position(pUVar12,value);
											fVar20 = fVar20 - fVar27;
											fStack_100 = fStack_100 - fVar23;
											fStack_fc = fStack_fc - fVar29;
											fVar21 = UStack_f0.m_Normal.z * UStack_f0.m_Normal.z + UStack_f0.m_Normal.x * UStack_f0.m_Normal.x + UStack_f0.m_Normal.y * UStack_f0.m_Normal.y;
											if (*(float *)&UnityEngine_Mathf_TypeInfo.interfaceOffsets.interfaceType <= fVar21) {
												fVar21 = (fVar20 * UStack_f0.m_Normal.z + fStack_100 * UStack_f0.m_Normal.x + fStack_fc * UStack_f0.m_Normal.y) / fVar21;
												fStack_100 = fStack_100 - UStack_f0.m_Normal.x * fVar21;
												fStack_fc = fStack_fc - UStack_f0.m_Normal.y * fVar21;
												fVar20 = fVar20 - UStack_f0.m_Normal.z * fVar21;
											}
											fVar25 = fVar25 + fVar23;
											fVar30 = fVar30 + fVar29;
											fVar32 = fVar32 + fVar27;
											bVar4 = false;
										} while (bVar2);
										pUVar12 = this.viewRoot;
										if (pUVar12 == null) goto LAB_029ec2f4;
										UVar37 = UnityEngine_Transform.get_position(pUVar12);
										value_00.y = fStack_fc + UVar37.y;
										value_00.z = fVar20 + UVar37.z;
										value_00.x = fStack_100 + UVar37.x;
										UnityEngine_Transform.set_position(pUVar12,value_00);
										if (this.viewRoot == null) goto LAB_029ec2f4;
										UVar37 = UnityEngine_Transform.get_position(this.viewRoot);
										if ((this.rig == null) || (pUVar12 = this.rig.trackingSpace, pUVar12 == null)) goto LAB_029ec2f4;
										UVar38 = UnityEngine_Transform.get_position(pUVar12);
										fVar30 = UVar37.x - UVar38.x;
										fVar25 = UVar37.y - UVar38.y;
										fVar20 = UVar37.z - UVar38.z;
										uStack_c0 = CONCAT44(fVar25,fVar30);
										pMVar13 = extraout_x1_03;
										fStack_b8 = fVar20;
										if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
											func_0x02615088();
											pMVar13 = extraout_x1_05;
										}
										if (60.0 < SQRT(fVar30 * fVar30 + fVar25 * fVar25 + fVar20 * fVar20)) {
											if ((this.rig == null) || (pUVar12 = this.rig.trackingSpace, pUVar12 == null)) goto LAB_029ec2f4;
											pUVar18 = this.viewRoot;
											UVar37 = UnityEngine_Transform.get_position(pUVar12);
											fVar20 = UVar37.z;
											fVar25 = UVar37.y;
											fVar30 = (float)func_0x02793018(&uStack_c0,0);
											if (pUVar18 == null) goto LAB_029ec2f4;
											value_01.z = UVar37.z + fVar20 * 60.0;
											value_01.y = UVar37.y + fVar25 * 60.0;
											value_01.x = UVar37.x + fVar30 * 60.0;
											UnityEngine_Transform.set_position(pUVar18,value_01);
											pMVar13 = extraout_x1_06;
										}
									}
									SunsetCourt_CameraMode.Track(this,pMVar13);
									fVar36 = fVar36 + this.hintT;
									this.hintT = fVar36;
									fVar25 = (fVar36 + -5.0) / -0.8 + 1.0;
									fVar20 = 0.0;
									if ((0.0 <= fVar25) && (fVar20 = fVar25, 1.0 < fVar25)) {
										fVar20 = 1.0;
									}
									if ((this.hint != null) && (pUVar10 = UnityEngine_Component.get_gameObject(this.hint), pUVar10 != null)) {
										UnityEngine_GameObject.SetActive(pUVar10,0.0 < fVar20);
										if (0.0 < fVar20) {
											if (this.hintText == null) goto LAB_029ec2f4;
											TMPro_TMP_Text.set_alpha(this.hintText,fVar20);
										}
										return;
									}
								}
							}
						}
					}
				}
		LAB_029ec2f4:
				ThrowNullReferenceException();
			}
		}
		if (this._Active_k__BackingField == false) {
			return;
		}
		this._Active_k__BackingField = false;
		pUVar15 = this.eyeCam;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pUVar15,null);
		if (bVar3) {
			if (this.eyeCam == null) goto LAB_029eaac0;
			UnityEngine_Behaviour.set_enabled(this.eyeCam,false);
			if (this.eyeCam == null) goto LAB_029eaac0;
			UnityEngine_Component.set_tag(this.eyeCam,"Untagged");
		}
		bVar3 = UnityEngine_Object.op_Inequality(this.eyeEar,null);
		if (bVar3) {
			if (this.eyeEar == null) goto LAB_029eaac0;
			UnityEngine_Behaviour.set_enabled(this.eyeEar,false);
		}
		bVar3 = UnityEngine_Object.op_Inequality(this.bodyCam,null);
		if (bVar3) {
			if (this.bodyCam == null) goto LAB_029eaac0;
			UnityEngine_Behaviour.set_enabled(this.bodyCam,true);
			pUVar15 = this.bodyCam;
			bVar3 = System_String.IsNullOrEmpty(this.bodyTag);
			if (pUVar15 == null) goto LAB_029eaac0;
			ppSVar1 = &"MainCamera";
			if (!bVar3) {
				ppSVar1 = &this.bodyTag;
			}
			UnityEngine_Component.set_tag(pUVar15,*ppSVar1);
		}
		bVar3 = UnityEngine_Object.op_Inequality(this.bodyEar,null);
		if (bVar3) {
			if (this.bodyEar == null) goto LAB_029eaac0;
			UnityEngine_Behaviour.set_enabled(this.bodyEar,true);
		}
		bVar3 = UnityEngine_Object.op_Inequality(this.viewRoot,null);
		if (bVar3) {
			if ((this.viewRoot == null) || (pUVar10 = UnityEngine_Component.get_gameObject(this.viewRoot), pUVar10 == null)) {
		LAB_029eaac0:
				ThrowNullReferenceException();
			}
			UnityEngine_GameObject.SetActive(pUVar10,false);
		}
		if (*(int *)&SunsetCourt_Sfx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		method_00 = SunsetCourt_Sfx_TypeInfo;
		if (*(int *)&SunsetCourt_Sfx_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		pUVar9 = SunsetCourt_Sfx.Source(method_00);
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Equality(pUVar9,null);
		if (bVar3) {
			return;
		}
		UnityEngine_AudioSource.set_spatialBlend(pUVar9,0.0);
		UnityEngine_AudioSource.set_reverbZoneMix(pUVar9,0.0);
		pMVar13 = 0x20;
		if (*(int *)&SunsetCourt_Sfx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			pMVar13 = extraout_x1_00;
		}
		pUVar8 = SunsetCourt_Sfx.Set(0x20,pMVar13);
		if (pUVar8 != null) {
			uVar5 = UnityEngine_Random.Range(0,(int)pUVar8.Length);
			if (pUVar9 != null) {
				UnityEngine_AudioSource.set_clip(pUVar9,pUVar8[(int)uVar5]);
				UnityEngine_AudioSource.set_volume(pUVar9, *(float *)&SunsetCourt_Sfx_TypeInfo.interfaceOffsets[2].field_0xc * 0.45);
				fVar20 = UnityEngine_Random.Range(0.97,1.03);
				UnityEngine_AudioSource.set_pitch(pUVar9,fVar20 * 1.0);
				if (pUVar9 != null) {
					lVar19 = pUVar9.m_CachedPtr;
					if (lVar19 == 0) {
						FUN_05931e58(pUVar9,"source",0);
					}
					if (pcRam00000000063b7a40 == (code *)0x0) {
						pcRam00000000063b7a40 = (code *)func_0x02614fa0(&UNK_011966dd /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
					}
					(*pcRam00000000063b7a40)(lVar19,0);
					return;
				}
				FUN_059c2a60(0,"source",0);
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException();
	}

	private static int LayerBit(string name)
	{
		int iVar1;
		uint uVar2;

		uVar2 = UnityEngine_LayerMask.NameToLayer(name);
		iVar1 = 0;
		if (-1 < (int)uVar2) {
			iVar1 = 1 << (ulong)(uVar2 & 0x1f);
		}
		return iVar1;
	}

	private void OnBeforeRender()
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		MethodInfo *extraout_x1;
		long lVar3;
		SunsetCourt_VRPlayerRig_o *x;
		UnityEngine_Transform_o *pUVar4;

		if (this._Active_k__BackingField == false) {
			return;
		}
		x = this.rig;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			return;
		}
		if (this.rig != null) {
			bVar1 = UnityEngine_Object.op_Equality(this.rig.head,null);
			if (bVar1) {
				return;
			}
			bVar1 = UnityEngine_Object.op_Equality(this.eye,null);
			if (bVar1) {
				return;
			}
			if ((this.rig != null) && (pUVar2 = this.rig.head, pUVar2 != null)) {
				pUVar4 = this.eye;
				UnityEngine_Transform.get_localPosition(pUVar2);
				if ((this.rig != null) && ((pUVar2 = this.rig.head, pUVar2 != 0x0 && (UnityEngine_Transform.get_localRotation(pUVar2), pUVar4 != null)))) {
					if (pUVar4 == null) {
						ThrowNullReferenceException(0,0);
					}
					lVar3 = pUVar4.m_CachedPtr;
					if (lVar3 != 0) {
						if (pcRam00000000063ba368 == (code *)0x0) {
							pcRam00000000063ba368 = (code *)func_0x02614fa0(&UNK_01122856 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */);
						}
						(*pcRam00000000063ba368)(lVar3,&stack0xffffffffffffffd4,&stack0xffffffffffffffc4);
						return;
					}
					FUN_05931ee8(pUVar4,0);
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void Track()
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		MethodInfo *extraout_x1;
		long lVar3;
		SunsetCourt_VRPlayerRig_o *x;
		UnityEngine_Transform_o *pUVar4;

		x = this.rig;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (bVar1) {
			return;
		}
		if (this.rig != null) {
			bVar1 = UnityEngine_Object.op_Equality(this.rig.head,null);
			if (bVar1) {
				return;
			}
			bVar1 = UnityEngine_Object.op_Equality(this.eye,null);
			if (bVar1) {
				return;
			}
			if ((this.rig != null) && (pUVar2 = this.rig.head, pUVar2 != null)) {
				pUVar4 = this.eye;
				UnityEngine_Transform.get_localPosition(pUVar2);
				if ((this.rig != null) && ((pUVar2 = this.rig.head, pUVar2 != 0x0 && (UnityEngine_Transform.get_localRotation(pUVar2), pUVar4 != null)))) {
					if (pUVar4 == null) {
						ThrowNullReferenceException(0,0);
					}
					lVar3 = pUVar4.m_CachedPtr;
					if (lVar3 != 0) {
						if (pcRam00000000063ba368 == (code *)0x0) {
							pcRam00000000063ba368 = (code *)func_0x02614fa0(&UNK_01122856 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */);
						}
						(*pcRam00000000063ba368)(lVar3,&stack0xffffffffffffffd4,&stack0xffffffffffffffc4);
						return;
					}
					FUN_05931ee8(pUVar4,0);
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}

	[CompilerGenerated]
	internal static Vector2 <LateUpdate>g__Dead|35_0(Vector2 v)
	{
		float fVar1;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		UnityEngine_Vector2_o UVar6;

		fVar2 = v.y;
		fVar1 = v.x;
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		fVar3 = SQRT(fVar1 * fVar1 + fVar2 * fVar2);
		if (0.15 <= fVar3) {
			fVar4 = 1.0;
			if (fVar3 <= 1.0) {
				fVar4 = fVar3;
			}
			fVar5 = (fVar4 + -0.15) / 0.79999995;
			fVar4 = 0.0;
			if ((0.0 <= fVar5) && (fVar4 = fVar5, 1.0 < fVar5)) {
				fVar4 = 1.0;
			}
			fVar1 = (fVar1 / fVar3) * fVar4;
			fVar4 = (fVar2 / fVar3) * fVar4;
		}
		else {
			fVar1 = *(float *)&UnityEngine_Vector2_TypeInfo.interfaceOffsets.interfaceType;
			fVar4 = *(float *)((long)&UnityEngine_Vector2_TypeInfo.interfaceOffsets.interfaceType + 4);
		}
		UVar6.y = fVar4;
		UVar6.x = fVar1;
		return UVar6;
	}
}

