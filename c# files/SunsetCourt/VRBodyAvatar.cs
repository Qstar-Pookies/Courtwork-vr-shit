// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
[DefaultExecutionOrder(50)]
public class VRBodyAvatar : MonoBehaviour // TypeDefIndex: 2665
{
	// Fields
	public VRPlayerRig rig; // 0x20
	public Animator animator; // 0x28
	[Tooltip("Eye height of the model at scale 1; the body is scaled to the player's real height.")]
	public float modelEyeHeight; // 0x30
	public float bodyBackOffset; // 0x34
	private Transform model; // 0x38
	private Transform hips; // 0x40
	private Transform headBone; // 0x48
	private Transform lUA; // 0x50
	private Transform lLA; // 0x58
	private Transform lH; // 0x60
	private Transform rUA; // 0x68
	private Transform rLA; // 0x70
	private Transform rH; // 0x78
	private Transform lUL; // 0x80
	private Transform lLL; // 0x88
	private Transform lF; // 0x90
	private Transform rUL; // 0x98
	private Transform rLL; // 0xA0
	private Transform rF; // 0xA8
	private Vector3 lHandBind; // 0xB0
	private Vector3 rHandBind; // 0xBC
	private float bodyYaw; // 0xC8
	private float lClose; // 0xCC
	private float rClose; // 0xD0
	private float scale; // 0xD4
	private static readonly Quaternion LeftHandOffset; // 0x0
	private static readonly Quaternion RightHandOffset; // 0x10
	private static readonly Vector3 FistScale; // 0x20
	private static readonly int SpeedId; // 0x2C
	private static readonly int GroundedId; // 0x30
	private static readonly int VSpeedId; // 0x34

	// Methods

	private void Start()
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		MethodInfo *extraout_x1;
		SunsetCourt_VRPlayerRig_o *pSVar3;
		UnityEngine_Object_o *x;
		long lVar4;
		UnityEngine_Vector3_o UVar5;

		x = this.animator;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar1) {
			if (this.animator != null) {
				bVar1 = UnityEngine_Animator.get_isHuman(this.animator);
				if (!bVar1) goto LAB_02979264;
				if (this.animator != null) {
					pUVar2 = UnityEngine_Component.get_transform(this.animator);
					this.model = pUVar2;
					func_0x02614f88(&this.model,pUVar2);
					if (this.animator != null) {
						pUVar2 = UnityEngine_Animator.GetBoneTransform(this.animator,0);
						this.hips = pUVar2;
						func_0x02614f88(&this.hips,pUVar2);
						if (this.animator != null) {
							pUVar2 = UnityEngine_Animator.GetBoneTransform(this.animator,10);
							this.headBone = pUVar2;
							func_0x02614f88(&this.headBone,pUVar2);
							if (this.animator != null) {
								pUVar2 = UnityEngine_Animator.GetBoneTransform(this.animator,0xd);
								this.lUA = pUVar2;
								func_0x02614f88(&this.lUA,pUVar2);
								if (this.animator != null) {
									pUVar2 = UnityEngine_Animator.GetBoneTransform(this.animator,0xf);
									this.lLA = pUVar2;
									func_0x02614f88(&this.lLA,pUVar2);
									if (this.animator != null) {
										pUVar2 = UnityEngine_Animator.GetBoneTransform(this.animator,0x11);
										this.lH = pUVar2;
										func_0x02614f88(&this.lH,pUVar2);
										if (this.animator != null) {
											pUVar2 = UnityEngine_Animator.GetBoneTransform(this.animator,0xe);
											this.rUA = pUVar2;
											func_0x02614f88(&this.rUA,pUVar2);
											if (this.animator != null) {
												pUVar2 = UnityEngine_Animator.GetBoneTransform(this.animator,0x10);
												this.rLA = pUVar2;
												func_0x02614f88(&this.rLA,pUVar2);
												if (this.animator != null) {
													pUVar2 = UnityEngine_Animator.GetBoneTransform(this.animator,0x12);
													this.rH = pUVar2;
													func_0x02614f88(&this.rH,pUVar2);
													if (this.animator != null) {
														pUVar2 = UnityEngine_Animator.GetBoneTransform(this.animator,1);
														this.lUL = pUVar2;
														func_0x02614f88(&this.lUL,pUVar2);
														if (this.animator != null) {
															pUVar2 = UnityEngine_Animator.GetBoneTransform(this.animator,3);
															this.lLL = pUVar2;
															func_0x02614f88(&this.lLL,pUVar2);
															if (this.animator != null) {
																pUVar2 = UnityEngine_Animator.GetBoneTransform(this.animator,5);
																this.lF = pUVar2;
																func_0x02614f88(&this.lF,pUVar2);
																if (this.animator != null) {
																	pUVar2 = UnityEngine_Animator.GetBoneTransform(this.animator,2);
																	this.rUL = pUVar2;
																	func_0x02614f88(&this.rUL,pUVar2);
																	if (this.animator != null) {
																		pUVar2 = UnityEngine_Animator.GetBoneTransform(this.animator,4);
																		this.rLL = pUVar2;
																		func_0x02614f88(&this.rLL,pUVar2);
																		if (this.animator != null) {
																			pUVar2 = UnityEngine_Animator.GetBoneTransform(this.animator,6);
																			this.rF = pUVar2;
																			func_0x02614f88(&this.rF,pUVar2);
																			if (this.lH != null) {
																				UVar5 = UnityEngine_Transform.get_localPosition(this.lH);
																				pUVar2 = this.rH;
																				(this.lHandBind).x = UVar5.x;
																				(this.lHandBind).y = UVar5.y;
																				(this.lHandBind).z = UVar5.z;
																				if (pUVar2 != null) {
																					UVar5 = UnityEngine_Transform.get_localPosition(pUVar2);
																					pSVar3 = this.rig;
																					(this.rHandBind).x = UVar5.x;
																					(this.rHandBind).y = UVar5.y;
																					(this.rHandBind).z = UVar5.z;
																					if ((pSVar3 != null) && (pUVar2 = pSVar3.head, pUVar2 != null)) {
																						UVar5 = UnityEngine_Transform.get_eulerAngles(pUVar2);
																						this.bodyYaw = UVar5.y;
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
		LAB_02979264:
		if (this == null) {
			ThrowNullReferenceException(0,0,0);
		}
		lVar4 = this.m_CachedPtr;
		if (lVar4 == 0) {
			FUN_05931ee8(this,0);
		}
		if (pcRam00000000063b9b30 == (code *)0x0) {
			pcRam00000000063b9b30 = (code *)func_0x02614fa0(&UNK_01175591 /* constant table: int[] {1953066581, 1735279993, 778399337, 1634231618} */);
		}
		(*pcRam00000000063b9b30)(lVar4,0);
		return;
	}

	private void Update()
	{
		int id;
		undefined4 uVar1;
		MethodInfo *extraout_x1;
		SunsetCourt_VRPlayerRig_o *pSVar2;
		UnityEngine_Animator_o *pUVar3;
		long lVar4;
		float fVar5;
		float value;

		pUVar3 = this.animator;
		if (*(int *)&SunsetCourt_VRBodyAvatar_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_VRBodyAvatar_TypeInfo,method);
		}
		if (this.rig != null) {
			value = this.rig._HorizontalSpeed_k__BackingField;
			id = *(int *)&SunsetCourt_VRBodyAvatar_TypeInfo.interfaceOffsets[2].field_0xc;
			fVar5 = UnityEngine_Time.get_deltaTime();
			if (pUVar3 != null) {
				UnityEngine_Animator.SetFloat(pUVar3,id,value,0.1,fVar5);
				if ((this.rig != null) && (this.animator != null)) {
					UnityEngine_Animator.SetBool(this.animator, *(int *)&SunsetCourt_VRBodyAvatar_TypeInfo.interfaceOffsets[3].interfaceType, this.rig._Grounded_k__BackingField);
					pSVar2 = this.rig;
					if (pSVar2 != null) {
						fVar5 = 0.0;
						pUVar3 = this.animator;
						if (pSVar2._Grounded_k__BackingField == false) {
							fVar5 = pSVar2.vy;
						}
						if (pUVar3 != null) {
							uVar1 = *(undefined4 *) ((long)&SunsetCourt_VRBodyAvatar_TypeInfo.interfaceOffsets[3].interfaceType + 4);
							if (pUVar3 == null) {
								ThrowNullReferenceException(0,uVar1,0);
							}
							lVar4 = pUVar3.m_CachedPtr;
							if (lVar4 == 0) {
								FUN_05931ee8(pUVar3,0);
							}
							if (pcRam00000000063b7828 == (code *)0x0) {
								pcRam00000000063b7828 = (code *)func_0x02614fa0(&UNK_01127dd0 /* constant table: int[] {1953066581, 1735279993, 778399337, 1835626049} */);
							}
							(*pcRam00000000063b7828)(fVar5,lVar4,uVar1);
							return;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void LateUpdate()
	{
		UnityEngine_Transform_o *pUVar1;
		MethodInfo *in_x3;
		MethodInfo *in_x6;
		Il2CppRuntimeInterfaceOffsetPair *pIVar2;
		SunsetCourt_VRPlayerRig_o *pSVar3;
		UnityEngine_Transform_o *pUVar4;
		SunsetCourt_VRHand_o *hand;
		UnityEngine_Transform_o *pUVar5;
		float fVar6;
		undefined8 uVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Quaternion_o value;
		UnityEngine_Quaternion_o value_00;
		UnityEngine_Vector3_o UVar11;
		UnityEngine_Vector3_o UVar12;
		UnityEngine_Vector3_o UVar13;
		UnityEngine_Vector3_o position;
		UnityEngine_Vector3_o value_01;
		UnityEngine_Vector3_o UStack_8c;

		fVar6 = UnityEngine_Time.get_deltaTime();
		if ((this.rig == null) || (pUVar1 = this.rig.head, pUVar1 == null)) goto LAB_02979920;
		fVar8 = this.bodyYaw;
		UVar11 = UnityEngine_Transform.get_eulerAngles(pUVar1);
		fVar8 = UVar11.y - fVar8;
		fVar8 = fVar8 - (float)(int)(fVar8 / 360.0) * 360.0;
		fVar9 = 0.0;
		if ((0.0 <= fVar8) && ((fVar9 = 360.0, 360.0 < fVar8 || (fVar9 = fVar8, 180.0 < fVar8)))) {
			fVar9 = fVar9 + -360.0;
		}
		fVar10 = this.bodyYaw;
		fVar8 = 14.0;
		if (ABS(fVar9) <= 60.0) {
			fVar8 = 5.0;
		}
		fVar6 = (float)func_0x05c33a20(-(fVar8 * fVar6));
		fVar10 = fVar10 + fVar9 * (1.0 - fVar6);
		this.bodyYaw = fVar10;
		if (this.rig == null) goto LAB_02979920;
		fVar9 = this.rig._StandingHeight_k__BackingField / this.modelEyeHeight;
		fVar6 = 0.8;
		if ((0.8 <= fVar9) && (fVar6 = fVar9, 1.2 < fVar9)) {
			fVar6 = 1.2;
		}
		this.scale = fVar6;
		UStack_8c.x = 0.0;
		UStack_8c.y = fVar10 * 0.017453292;
		UStack_8c.z = 0.0;
		rotation = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_8c);
		fVar6 = rotation.w;
		if ((this.rig == null) || (pUVar1 = this.rig.head, pUVar1 == null)) goto LAB_02979920;
		UVar11 = UnityEngine_Transform.get_position(pUVar1);
		if (this.model == null) goto LAB_02979920;
		fVar9 = this.scale;
		pIVar2 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
		UVar12.z = *(float *)((long)&pIVar2[1].interfaceType + 4) * fVar9;
		UVar12.y = fVar9 * *(float *)&pIVar2[1].interfaceType;
		UVar12.x = fVar9 * *(float *)&pIVar2.field_0xc;
		UnityEngine_Transform.set_localScale(this.model,UVar12);
		if (this.rig == null) goto LAB_02979920;
		pUVar4 = this.model;
		pUVar1 = UnityEngine_Component.get_transform(this.rig);
		if (pUVar1 == null) goto LAB_02979920;
		UVar12 = UnityEngine_Transform.get_position(pUVar1);
		UVar13 = UnityEngine_Quaternion.op_Multiply(rotation,* &UnityEngine_Vector3_TypeInfo.interfaceOffsets[4].offset);
		if (pUVar4 == null) goto LAB_02979920;
		fVar9 = this.bodyBackOffset * this.scale;
		position.z = UVar11.z - UVar13.z * fVar9;
		position.y = UVar12.y - UVar13.y * fVar9;
		position.x = UVar11.x - UVar13.x * fVar9;
		UnityEngine_Transform.SetPositionAndRotation(pUVar4,position,rotation);
		if (this.headBone == null) goto LAB_02979920;
		uVar7 = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets.field_0xc;
		UVar11.x = (float)uVar7 * 0.0001;
		UVar11.z = *(float *)((long)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[1].interfaceType + 4) * 0.0001;
		UVar11.y = (float)((ulong)uVar7 >> 0x20) * 0.0001;
		UnityEngine_Transform.set_localScale(this.headBone,UVar11);
		if (this.lH == null) goto LAB_02979920;
		UnityEngine_Transform.set_localPosition(this.lH,this.lHandBind);
		if (this.rH == null) goto LAB_02979920;
		UnityEngine_Transform.set_localPosition(this.rH,this.rHandBind);
		pSVar3 = this.rig;
		if (pSVar3 == null) goto LAB_02979920;
		if ((pSVar3._Grounded_k__BackingField == false) || (fVar9 = pSVar3._StandingHeight_k__BackingField - pSVar3._HeadHeight_k__BackingField, fVar9 < 0.0)) {
		LAB_02979860:
			pUVar1 = this.lUA;
			pUVar4 = this.lLA;
			hand = pSVar3.leftHand;
			pUVar5 = this.lH;
			if (*(int *)&SunsetCourt_VRBodyAvatar_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
		}
		else {
			fVar8 = this.scale * 0.6;
			if (fVar9 <= fVar8) {
				fVar8 = fVar9;
			}
			if (fVar8 <= 0.01) goto LAB_02979860;
			if (this.lF == null) goto LAB_02979920;
			UVar11 = UnityEngine_Transform.get_position(this.lF);
			if (this.rF == null) goto LAB_02979920;
			UVar12 = UnityEngine_Transform.get_position(this.rF);
			if (this.lF == null) goto LAB_02979920;
			value = UnityEngine_Transform.get_rotation(this.lF);
			if (this.rF == null) goto LAB_02979920;
			value_00 = UnityEngine_Transform.get_rotation(this.rF);
			pUVar1 = this.hips;
			if (pUVar1 == null) goto LAB_02979920;
			UVar13 = UnityEngine_Transform.get_position(pUVar1);
			pIVar2 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
			value_01.z = UVar13.z + fVar8 * *(float *)&pIVar2[2].field_0xc;
			value_01.x = UVar13.x + fVar8 * *(float *)((long)&pIVar2[2].interfaceType + 4);
			value_01.y = UVar13.y + fVar8 * (float)pIVar2[2].offset;
			UnityEngine_Transform.set_position(pUVar1,value_01);
			fVar6 = *(float *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[5].interfaceType;
			UVar13 = UnityEngine_Quaternion.op_Multiply(rotation,* &UnityEngine_Vector3_TypeInfo.interfaceOffsets[4].offset);
			pUVar1 = this.lUL;
			pUVar4 = this.lLL;
			pUVar5 = this.lF;
			if (*(int *)&SunsetCourt_VRBodyAvatar_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			SunsetCourt_VRBodyAvatar.TwoBone(pUVar1,pUVar4,pUVar5,UVar11,UVar13,in_x3);
			if (this.lF == null) goto LAB_02979920;
			UnityEngine_Transform.set_rotation(this.lF,value);
			SunsetCourt_VRBodyAvatar.TwoBone(this.rUL,this.rLL,this.rF,UVar12,UVar13,in_x3);
			if (this.rF == null) goto LAB_02979920;
			UnityEngine_Transform.set_rotation(this.rF,value_00);
			if (this.rig == null) goto LAB_02979920;
			pUVar1 = this.lUA;
			pUVar4 = this.lLA;
			hand = this.rig.leftHand;
			pUVar5 = this.lH;
		}
		SunsetCourt_VRBodyAvatar.Arm(this,hand,pUVar1,pUVar4,pUVar5, *SunsetCourt_VRBodyAvatar_TypeInfo.interfaceOffsets,-1.0, rotation,&this.lClose,fVar6,in_x6);
		if (this.rig != null) {
			SunsetCourt_VRBodyAvatar.Arm(this,this.rig.rightHand,this.rUA,this.rLA,this.rH, * (SunsetCourt_VRBodyAvatar_TypeInfo.interfaceOffsets + 1),1.0,rotation, &this.rClose,fVar6,in_x6);
			return;
		}
		LAB_02979920:
		ThrowNullReferenceException();
	}

	private void Arm(VRHand hand, Transform upper, Transform lower, Transform handBone, Quaternion offset, float side, Quaternion bodyRot, ref float close, float dt)
	{
		UnityEngine_Transform_o *pUVar1;
		UnityEngine_Transform_o *pUVar2;
		long lVar3;
		float fVar4;
		Il2CppClass *pIVar5;
		float fVar6;
		undefined8 uVar7;
		float fVar8;
		float fVar9;
		UnityEngine_Vector3_o UVar10;
		UnityEngine_Vector3_o UVar11;
		UnityEngine_Vector3_o UVar12;
		UnityEngine_Vector3_o target;
		float in_stack_00000010;

		pUVar2 = lower;
		if (hand != null) {
			fVar6 = *close;
			fVar9 = 0.0;
			if (hand._Closed_k__BackingField != false) {
				fVar9 = 1.0;
			}
			fVar4 = -(in_stack_00000010 * 12.0);
			if (0.0 <= fVar9 - fVar6) {
				fVar4 = in_stack_00000010 * 12.0;
			}
			fVar4 = fVar6 + fVar4;
			if (ABS(fVar9 - fVar6) <= in_stack_00000010 * 12.0) {
				fVar4 = fVar9;
			}
			*close = fVar4;
			uVar7 = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets.field_0xc;
			fVar9 = *(float *)((long)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[1].interfaceType + 4);
			if (*(int *)&SunsetCourt_VRBodyAvatar_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				fVar4 = *close;
			}
			fVar6 = 0.0;
			if ((0.0 <= fVar4) && (fVar6 = fVar4, 1.0 < fVar4)) {
				fVar6 = 1.0;
			}
			if (handBone != null) {
				pIVar5 = SunsetCourt_VRBodyAvatar_TypeInfo.interfaceOffsets[2].interfaceType;
				fVar4 = (float)uVar7;
				fVar8 = (float)((ulong)uVar7 >> 0x20);
				UVar10.x = fVar4 + (SUB84(pIVar5,0) - fVar4) * fVar6;
				UVar10.z = fVar9 + ((float)SunsetCourt_VRBodyAvatar_TypeInfo.interfaceOffsets[2].offset - fVar9) * fVar6;
				UVar10.y = fVar8 + ((float)((ulong)pIVar5 >> 0x20) - fVar8) * fVar6;
				UnityEngine_Transform.set_localScale(handBone,UVar10);
				if (hand._Tracked_k__BackingField == false) {
					return;
				}
				pUVar1 = UnityEngine_Component.get_transform(hand);
				if (pUVar1 != null) {
					UVar10 = UnityEngine_Transform.get_position(pUVar1);
					pUVar1 = UnityEngine_Component.get_transform(hand);
					if (pUVar1 != null) {
						UVar11 = UnityEngine_Transform.get_forward(pUVar1);
						fVar9 = this.scale * 0.065;
						UVar12.x = side * 0.5;
						UVar12.y = -1.0;
						UVar12.z = -0.35;
						UVar12 = UnityEngine_Quaternion.op_Multiply(bodyRot,UVar12);
						target.y = UVar10.y - UVar11.y * fVar9;
						target.x = UVar10.x - UVar11.x * fVar9;
						target.z = UVar10.z - UVar11.z * fVar9;
						SunsetCourt_VRBodyAvatar.TwoBone(upper,lower,handBone,target,UVar12,pUVar2);
						pUVar2 = UnityEngine_Component.get_transform(hand);
						if (pUVar2 != null) {
							UnityEngine_Transform.get_rotation(pUVar2);
							if (handBone == null) {
								ThrowNullReferenceException(0,0);
							}
							lVar3 = handBone.m_CachedPtr;
							if (lVar3 == 0) {
								FUN_05931ee8(handBone,0);
							}
							if (pcRam00000000063ba360 == (code *)0x0) {
								pcRam00000000063ba360 = (code *)func_0x02614fa0(&UNK_01113513 /* constant table: int[] {1953066581, 1735279993, 778399337, 1851880020} */);
							}
							(*pcRam00000000063ba360)(lVar3,&stack0xffffffffffffffd4,&stack0xffffffffffffffc4);
							return;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private static void TwoBone(Transform a, Transform b, Transform c, Vector3 target, Vector3 hint)
	{
		Il2CppRuntimeInterfaceOffsetPair *pIVar1;
		float fVar2;
		float fVar3;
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
		float fVar14;
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Vector3_o UVar16;
		UnityEngine_Vector3_o UVar17;
		UnityEngine_Vector3_o UVar18;
		UnityEngine_Quaternion_o UVar19;
		UnityEngine_Quaternion_o value;
		UnityEngine_Vector3_o UStack_98;
		UnityEngine_Vector3_o UStack_8c;

		if (a != null) {
			UVar15 = UnityEngine_Transform.get_position(a);
			if (b != null) {
				UVar16 = UnityEngine_Transform.get_position(b);
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				UVar17 = UnityEngine_Transform.get_position(b);
				if (c != null) {
					fVar14 = UVar15.x - UVar16.x;
					fVar11 = UVar15.y - UVar16.y;
					UVar18 = UnityEngine_Transform.get_position(c);
					fVar7 = UVar15.z - UVar16.z;
					if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					fVar2 = UVar17.x - UVar18.x;
					fVar3 = UVar17.y - UVar18.y;
					fVar4 = UVar17.z - UVar18.z;
					UVar15 = UnityEngine_Transform.get_position(a);
					fVar12 = target.y - UVar15.y;
					fVar9 = target.x - UVar15.x;
					fVar8 = target.z - UVar15.z;
					if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					fVar5 = SQRT(fVar7 * fVar7 + fVar14 * fVar14 + fVar11 * fVar11);
					fVar14 = fVar8 * fVar8 + fVar9 * fVar9 + fVar12 * fVar12;
					fVar7 = SQRT(fVar14);
					fVar2 = SQRT(fVar4 * fVar4 + fVar2 * fVar2 + fVar3 * fVar3);
					fVar11 = 0.02;
					if ((0.02 <= fVar7) && (fVar3 = fVar5 + fVar2 + -0.002, fVar11 = fVar7, fVar3 < fVar7)) {
						fVar11 = fVar3;
					}
					if (fVar14 <= 1e-08) {
						pIVar1 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
						fVar9 = *(float *)((long)&pIVar1[2].interfaceType + 4);
						fVar12 = (float)pIVar1[2].offset;
						fVar8 = *(float *)&pIVar1[2].field_0xc;
					}
					else {
						if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						if (fVar7 <= 1e-05) {
							pIVar1 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
							fVar9 = *(float *)&pIVar1.interfaceType;
							fVar12 = *(float *)((long)&pIVar1.interfaceType + 4);
							fVar8 = (float)pIVar1.offset;
						}
						else {
							fVar9 = fVar9 / fVar7;
							fVar12 = fVar12 / fVar7;
							fVar8 = fVar8 / fVar7;
						}
					}
					fVar14 = hint.z * fVar8 + hint.x * fVar9 + hint.y * fVar12;
					fVar7 = hint.x - fVar9 * fVar14;
					fVar3 = hint.y - fVar12 * fVar14;
					fVar14 = hint.z - fVar8 * fVar14;
					if (fVar14 * fVar14 + fVar7 * fVar7 + fVar3 * fVar3 < 1e-06) {
						pIVar1 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
						fVar14 = *(float *)((long)&pIVar1[4].interfaceType + 4);
						fVar7 = fVar12 * fVar14 - fVar8 * *(float *)&pIVar1[4].interfaceType;
						fVar3 = fVar8 * *(float *)&pIVar1[3].field_0xc - fVar9 * fVar14;
						fVar14 = fVar9 * *(float *)&pIVar1[4].interfaceType - fVar12 * *(float *)&pIVar1[3].field_0xc;
					}
					if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					fVar13 = 0.0;
					fVar6 = 0.0;
					fVar10 = 0.0;
					fVar4 = SQRT(fVar7 * fVar7 + fVar3 * fVar3 + fVar14 * fVar14);
					if (1e-05 < fVar4) {
						fVar13 = fVar7 / fVar4;
						fVar6 = fVar3 / fVar4;
						fVar10 = fVar14 / fVar4;
					}
					fVar2 = ((fVar5 * fVar5 - fVar2 * fVar2) + fVar11 * fVar11) / (fVar11 + fVar11);
					fVar7 = fVar5 * fVar5 - fVar2 * fVar2;
					fVar14 = 0.0;
					if (0.0 <= fVar7) {
						fVar14 = fVar7;
					}
					fVar14 = SQRT(fVar14);
					UVar15 = UnityEngine_Transform.get_position(a);
					UVar16 = UnityEngine_Transform.get_position(b);
					UVar17 = UnityEngine_Transform.get_position(a);
					UVar18 = UnityEngine_Transform.get_position(a);
					UStack_98.x = (fVar14 * fVar13 + fVar2 * fVar9 + UVar15.x) - UVar18.x;
					UStack_98.y = (fVar14 * fVar6 + fVar2 * fVar12 + UVar15.y) - UVar18.y;
					UStack_98.z = (fVar14 * fVar10 + fVar2 * fVar8 + UVar15.z) - UVar18.z;
					UStack_8c.x = UVar16.x - UVar17.x;
					UStack_8c.y = UVar16.y - UVar17.y;
					UStack_8c.z = UVar16.z - UVar17.z;
					UVar19 = UnityEngine_Quaternion.Internal_FromToRotation(&UStack_8c,&UStack_98);
					fVar6 = UVar19.w;
					fVar4 = UVar19.z;
					fVar2 = UVar19.y;
					fVar14 = UVar19.x;
					UVar19 = UnityEngine_Transform.get_rotation(a);
					fVar10 = UVar19.w;
					fVar5 = UVar19.z;
					fVar3 = UVar19.y;
					fVar7 = UVar19.x;
					UVar19.x = (fVar2 * fVar5 + fVar6 * fVar7 + fVar14 * fVar10) - fVar4 * fVar3;
					UVar19.y = (fVar4 * fVar7 + fVar6 * fVar3 + fVar2 * fVar10) - fVar14 * fVar5;
					UVar19.z = (fVar14 * fVar3 + fVar6 * fVar5 + fVar4 * fVar10) - fVar2 * fVar7;
					UVar19.w = ((fVar6 * fVar10 - fVar14 * fVar7) - fVar2 * fVar3) - fVar4 * fVar5;
					UnityEngine_Transform.set_rotation(a,UVar19);
					UVar15 = UnityEngine_Transform.get_position(c);
					UVar16 = UnityEngine_Transform.get_position(b);
					UVar17 = UnityEngine_Transform.get_position(a);
					UVar18 = UnityEngine_Transform.get_position(b);
					UStack_98.x = (fVar11 * fVar9 + UVar17.x) - UVar18.x;
					UStack_98.y = (fVar11 * fVar12 + UVar17.y) - UVar18.y;
					UStack_98.z = (fVar11 * fVar8 + UVar17.z) - UVar18.z;
					UStack_8c.x = UVar15.x - UVar16.x;
					UStack_8c.y = UVar15.y - UVar16.y;
					UStack_8c.z = UVar15.z - UVar16.z;
					UVar19 = UnityEngine_Quaternion.Internal_FromToRotation(&UStack_8c,&UStack_98);
					fVar8 = UVar19.w;
					fVar3 = UVar19.z;
					fVar7 = UVar19.y;
					fVar11 = UVar19.x;
					UVar19 = UnityEngine_Transform.get_rotation(b);
					fVar9 = UVar19.w;
					fVar4 = UVar19.z;
					fVar2 = UVar19.y;
					fVar14 = UVar19.x;
					value.x = (fVar7 * fVar4 + fVar8 * fVar14 + fVar11 * fVar9) - fVar3 * fVar2;
					value.y = (fVar3 * fVar14 + fVar8 * fVar2 + fVar7 * fVar9) - fVar11 * fVar4;
					value.z = (fVar11 * fVar2 + fVar8 * fVar4 + fVar3 * fVar9) - fVar7 * fVar14;
					value.w = ((fVar8 * fVar9 - fVar11 * fVar14) - fVar7 * fVar2) - fVar3 * fVar4;
					UnityEngine_Transform.set_rotation(b,value);
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		this.scale = 1.0;
		this.modelEyeHeight = 1.69;
		this.bodyBackOffset = 0.1;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}

	private static void .cctor()
	{
		SunsetCourt_VRBodyAvatar_c *pSVar1;
		UnityEngine_Vector3_c *pUVar2;
		System_String_o *pSVar3;
		int iVar4;
		Il2CppRuntimeInterfaceOffsetPair *pIVar5;
		UnityEngine_Quaternion_o UVar6;
		Il2CppClass *pIStack_50;
		float fStack_48;
		UnityEngine_Vector3_o UStack_40;

		pIVar5 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
		UStack_40.x = (float)pIVar5[1].offset;
		UStack_40.y = *(float *)&pIVar5[1].field_0xc;
		UStack_40.z = *(float *)&pIVar5[2].interfaceType;
		pIStack_50 = pIVar5[3].interfaceType;
		fStack_48 = (float)pIVar5[3].offset;
		UVar6 = UnityEngine_Quaternion.Internal_LookRotation(&UStack_40,&pIStack_50);
		pIVar5 = SunsetCourt_VRBodyAvatar_TypeInfo.interfaceOffsets;
		*(float *)&pIVar5.interfaceType = UVar6.x;
		*(float *)((long)&pIVar5.interfaceType + 4) = UVar6.y;
		pUVar2 = UnityEngine_Vector3_TypeInfo;
		pIVar5.offset = (int)UVar6.z;
		*(float *)&pIVar5.field_0xc = UVar6.w;
		pIVar5 = pUVar2.interfaceOffsets;
		UStack_40.x = (float)pIVar5[1].offset;
		UStack_40.y = *(float *)&pIVar5[1].field_0xc;
		UStack_40.z = *(float *)&pIVar5[2].interfaceType;
		pIStack_50 = *(Il2CppClass **)&pIVar5[3].field_0xc;
		fStack_48 = *(float *)((long)&pIVar5[4].interfaceType + 4);
		UVar6 = UnityEngine_Quaternion.Internal_LookRotation(&UStack_40,&pIStack_50);
		pSVar3 = "Speed";
		pSVar1 = SunsetCourt_VRBodyAvatar_TypeInfo;
		pIVar5 = SunsetCourt_VRBodyAvatar_TypeInfo.interfaceOffsets;
		*(float *)&pIVar5[1].interfaceType = UVar6.x;
		*(float *)((long)&pIVar5[1].interfaceType + 4) = UVar6.y;
		pIVar5[1].offset = (int)UVar6.z;
		*(float *)&pIVar5[1].field_0xc = UVar6.w;
		pIVar5 = pSVar1.interfaceOffsets;
		pIVar5[2].interfaceType = 0x3ff333333f3851ec;
		pIVar5[2].offset = 0x3f733333;
		iVar4 = UnityEngine_Animator.StringToHash(pSVar3);
		pSVar3 = "Grounded";
		*(int *)&SunsetCourt_VRBodyAvatar_TypeInfo.interfaceOffsets[2].field_0xc = iVar4;
		iVar4 = UnityEngine_Animator.StringToHash(pSVar3);
		pSVar3 = "VerticalSpeed";
		*(int *)&SunsetCourt_VRBodyAvatar_TypeInfo.interfaceOffsets[3].interfaceType = iVar4;
		iVar4 = UnityEngine_Animator.StringToHash(pSVar3);
		*(int *)((long)&SunsetCourt_VRBodyAvatar_TypeInfo.interfaceOffsets[3].interfaceType + 4) = iVar4;
		return;
	}

	[CompilerGenerated]
	private Transform <Start>g__B|31_0(HumanBodyBones b)
	{
		MethodInfo *pMVar1;
		bool bVar2;
		undefined4 uVar3;
		UnityEngine_Animator_o *pUVar4;
		UnityEngine_Object_o *x;
		long lVar5;
		ulong uVar6;
		System_InvalidOperationException_o *__this_00;
		System_String_o **ppSVar7;
		System_String_o *pSVar8;
		System_String_o *str0;
		System_IndexOutOfRangeException_o *__this_01;
		long *plVar9;
		UnityEngine_Transform_o *pUVar10;
		undefined8 uVar11;
		undefined8 uStack_48;
		undefined8 uStack_40;
		undefined4 uStack_38;

		pUVar4 = this.animator;
		x = FUN_058a80e0(pUVar4);
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(x,null);
		if (bVar2) {
			func_0x02614fe8(&System_InvalidOperationException_TypeInfo);
			__this_00 = func_0x02615454();
			ppSVar7 = &"Avatar is null.";
		}
		else {
			lVar5 = FUN_058a80e0(pUVar4);
			if (lVar5 == 0) {
		LAB_058a7fd4:
				ThrowNullReferenceException();
			}
			uVar6 = FUN_058a81d4();
			if ((uVar6 & 1) == 0) {
				func_0x02614fe8(&System_InvalidOperationException_TypeInfo);
				__this_00 = func_0x02615454();
				ppSVar7 = &"Avatar is not valid.";
			}
			else {
				lVar5 = FUN_058a80e0(pUVar4);
				if (lVar5 == 0) goto LAB_058a7fd4;
				uVar6 = FUN_058a8224();
				if ((uVar6 & 1) != 0) {
					if (0x36 < (uint)b) {
						uStack_48 = func_0x02614fe8(&UnityEngine_HumanBodyBones_TypeInfo);
						uStack_40 = 0xffffffffffffffff;
						uStack_38 = 0x37;
						pSVar8 = System_Enum.ToString(&uStack_48);
						str0 = func_0x02614fe8(&"humanBoneId must be between 0 and ");
						pSVar8 = System_String.Concat(str0,pSVar8);
						func_0x02614fe8(&System_IndexOutOfRangeException_TypeInfo);
						__this_01 = func_0x02615454();
						System_IndexOutOfRangeException.ctor(__this_01,pSVar8);
						uVar11 = func_0x02614fe8(&Method_UnityEngine_Animator_GetBoneTransform__);
						FUN_02615078(__this_01,uVar11);
					}
					uVar3 = FUN_058a8274(b);
					if (pUVar4 != null) {
						lVar5 = pUVar4.m_CachedPtr;
						if (lVar5 == 0) {
							FUN_05931ee8(pUVar4,0);
						}
						if (pcRam00000000063b7808 == (code *)0x0) {
							pcRam00000000063b7808 = (code *)func_0x02614fa0(&UNK_01151410 /* constant table: int[] {1953066581, 1735279993, 778399337, 1835626049} */);
						}
						uVar6 = (*pcRam00000000063b7808)(lVar5,uVar3);
						pMVar1 = Method_UnityEngine_Object_MarshalledUnityObject_Unmarshal<Transform>__;
						if (*(long *)(Method_UnityEngine_Object_MarshalledUnityObject_Unmarshal<Transform>__ + 0x38) == 0) {
							func_0x02650e78(Method_UnityEngine_Object_MarshalledUnityObject_Unmarshal<Transform>__);
						}
						if (uVar6 != 0) {
							if ((uVar6 & 1) == 0) {
								plVar9 = (long *)FUN_048f03d4();
								lVar5 = *plVar9;
							}
							else {
								lVar5 = FUN_047be584(uVar6,0);
							}
							if (lVar5 != 0) {
								uVar11 = **(undefined8 **)(pMVar1 + 0x38);
								pUVar10 = func_0x0261508c(lVar5,uVar11);
								if (pUVar10 != null) {
									return pUVar10;
								}
								FUN_026156ac(lVar5,uVar11);
							}
						}
						return 0x0;
					}
					ThrowNullReferenceException();
				}
				func_0x02614fe8(&System_InvalidOperationException_TypeInfo);
				__this_00 = func_0x02615454();
				ppSVar7 = &"Avatar is not of type humanoid.";
			}
		}
		pSVar8 = func_0x02614fe8(ppSVar7);
		System_InvalidOperationException.ctor(__this_00,pSVar8);
		uVar11 = func_0x02614fe8(&Method_UnityEngine_Animator_GetBoneTransform__);
		FUN_02615078(__this_00,uVar11);
	}
}

