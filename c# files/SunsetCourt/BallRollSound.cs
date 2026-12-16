// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private class BallRollSound.Attacher : MonoBehaviour // TypeDefIndex: 1968
{
	// Fields
	private float next; // 0x20

	// Methods

	private void Update()
	{
		bool bVar1;
		bool bVar2;
		SunsetCourt_Basketball_c *pSVar3;
		UnityEngine_Object_o *x;
		UnityEngine_GameObject_o *__this_00;
		System_Collections_Generic_List_T__o *__this_01;
		int index;
		float fVar4;
		System___Canon_o *pSStack_48;

		pSStack_48 = 0x0;
		fVar4 = UnityEngine_Time.get_unscaledTime();
		if (this.next <= fVar4) {
			fVar4 = UnityEngine_Time.get_unscaledTime();
			pSVar3 = SunsetCourt_Basketball_TypeInfo;
			this.next = fVar4 + 0.5;
			if (*(int *)&pSVar3.field_0xdc == 0) {
				func_0x02615088();
				pSVar3 = SunsetCourt_Basketball_TypeInfo;
			}
			__this_01 = *(System_Collections_Generic_List_T__o **)&pSVar3.interfaceOffsets[1].offset;
			if (__this_01 == null) {
		LAB_029dba48:
				ThrowNullReferenceException();
			}
			if (0 < __this_01._size) {
				bVar1 = false;
				index = 0;
				do {
					x =  System_Collections_Generic_List<__Canon>.get_Item(__this_01,index,null);
					if (!bVar1) {
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar1 = true;
					}
					bVar2 = UnityEngine_Object.op_Inequality(x,null);
					if (bVar2) {
						if (x == null) goto LAB_029dba48;
						bVar2 = UnityEngine_Behaviour.get_isActiveAndEnabled(x);
						if ((bVar2) && (bVar2 = UnityEngine_Component.TryGetComponent<__Canon>(x,&pSStack_48,  Method_UnityEngine_Component_TryGetComponent<BallRollSound>__), !bVar2)) {
							__this_00 = UnityEngine_Component.get_gameObject(x);
							if (__this_00 == null) goto LAB_029dba48;
							UnityEngine_GameObject.AddComponent<__Canon>(__this_00,  Method_UnityEngine_GameObject_AddComponent<BallRollSound>__);
						}
					}
					index = index + 1;
				} while (index < __this_01._size);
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

// Namespace: SunsetCourt
public class BallRollSound : MonoBehaviour // TypeDefIndex: 1969
{
	// Fields
	private static AudioClip clip; // 0x0
	private AudioSource src; // 0x20
	private Rigidbody rb; // 0x28
	private float radius; // 0x30
	private float level; // 0x34

	// Methods

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Boot()
	{
		MethodInfo *pMVar1;
		int iVar2;
		ulong uVar3;
		UnityEngine_Object_o *this;
		System_Type_o *pSVar4;
		long *plVar5;
		long lVar6;
		longlong *plVar7;
		long lVar8;
		System_RuntimeTypeHandle_o handle;
		long *plStack_28;

		this = func_0x02615454(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(this,"BallRollSounds");
		UnityEngine_Object.set_hideFlags(this,1);
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		UnityEngine_Object.DontDestroyOnLoad(this);
		pMVar1 = Method_UnityEngine_GameObject_AddComponent<BallRollSound_Attacher>__;
		plVar7 = *(longlong **) (Method_UnityEngine_GameObject_AddComponent<BallRollSound_Attacher>__ + 0x38);
		if (plVar7 == (longlong *)0x0) {
			func_0x02650e78(Method_UnityEngine_GameObject_AddComponent<BallRollSound_Attacher>__);
			plVar7 = *(longlong **)(pMVar1 + 0x38);
		}
		handle.value = *plVar7;
		if (*(int *)&System_Type_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pSVar4 = System_Type.GetTypeFromHandle(handle);
		plVar5 = (long *)thunk_FUN_0590d624(this,pSVar4,0);
		lVar6 = *(long *)(*(long *)(pMVar1 + 0x38) + 8);
		if (plVar5 != (long *)0x0) {
			lVar8 = *plVar5;
			uVar3 = func_0x0266fc04(lVar6,lVar8);
			if ((((((uVar3 & 1) == 0) && ((*(ushort *)(lVar8 + 0x12d) >> 0xc & 1) != 0)) && ((*(byte *)(lVar6 + 0x110) >> 5 & 1) != 0)) && ((*(long *)(lVar6 + 0x70) != 0 && (lVar6 = *(long *)(*(long *)(lVar6 + 0x70) + 0x28), lVar6 != 0)))) && ((plStack_28 = (long *)func_0x0266a700(plVar5,lVar6), plStack_28 == (long *)0x0 && ((iVar2 = (*(code *)**(undefined8 **)plVar5[2])((undefined8 *)plVar5[2],lVar6,&plStack_28), -1 < iVar2 && (uVar3 = func_0x0266a790(plVar5,lVar6,plStack_28), (uVar3 & 1) == 0)))))) {
				(**(code **)(*plStack_28 + 0x10))();
				func_0x0266a700(plVar5,lVar6);
			}
		}
		return;
	}

	private void Start()
	{
		bool bVar1;
		UnityEngine_Rigidbody_o *pUVar2;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_GameObject_o *__this_01;
		UnityEngine_AudioSource_o *pUVar3;
		MethodInfo *extraout_x1;
		UnityEngine_AudioSource_o **ppUVar4;
		Il2CppClass *pIVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;
		UnityEngine_SphereCollider_o *pUStack_38;

		pUStack_38 = 0x0;
		pIVar5 = SunsetCourt_BallRollSound_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pIVar5,null);
		if (bVar1) {
			pIVar5 =  UnityEngine_Resources.Load<__Canon>("Ambience/BallRoll", Method_UnityEngine_Resources_Load<AudioClip>__);
			SunsetCourt_BallRollSound_TypeInfo.interfaceOffsets.interfaceType = pIVar5;
			func_0x02614f88(SunsetCourt_BallRollSound_TypeInfo.interfaceOffsets,pIVar5);
		}
		pUVar2 =  UnityEngine_Component.GetComponent<__Canon>(this, Method_UnityEngine_Component_GetComponent<Rigidbody>__);
		this.rb = pUVar2;
		func_0x02614f88();
		bVar1 = UnityEngine_Component.TryGetComponent<__Canon>(this,(System___Canon_o **)&pUStack_38,  Method_UnityEngine_Component_TryGetComponent<SphereCollider>__);
		if (bVar1) {
			if (pUStack_38 == null) goto LAB_029db4a4;
			fVar6 = UnityEngine_SphereCollider.get_radius(pUStack_38);
			__this_00 = UnityEngine_Component.get_transform(this);
			if (__this_00 == null) goto LAB_029db4a4;
			UVar7 = UnityEngine_Transform.get_lossyScale(__this_00);
			this.radius = fVar6 * UVar7.x;
		}
		__this_01 = UnityEngine_Component.get_gameObject(this);
		if (__this_01 != null) {
			pUVar3 =  UnityEngine_GameObject.AddComponent<__Canon>(__this_01,  Method_UnityEngine_GameObject_AddComponent<AudioSource>__);
			ppUVar4 = &this.src;
			*ppUVar4 = pUVar3;
			func_0x02614f88(ppUVar4,pUVar3);
			if (*ppUVar4 != null) {
				UnityEngine_AudioSource.set_clip(*ppUVar4, SunsetCourt_BallRollSound_TypeInfo.interfaceOffsets.interfaceType);
				if (*ppUVar4 != null) {
					UnityEngine_AudioSource.set_loop(*ppUVar4,true);
					if (*ppUVar4 != null) {
						UnityEngine_AudioSource.set_playOnAwake(*ppUVar4,false);
						if (*ppUVar4 != null) {
							UnityEngine_AudioSource.set_spatialBlend(*ppUVar4,1.0);
							if (*ppUVar4 != null) {
								UnityEngine_AudioSource.set_rolloffMode(*ppUVar4,0);
								if (*ppUVar4 != null) {
									UnityEngine_AudioSource.set_minDistance(*ppUVar4,1.2);
									if (*ppUVar4 != null) {
										UnityEngine_AudioSource.set_maxDistance(*ppUVar4,25.0);
										if (*ppUVar4 != null) {
											UnityEngine_AudioSource.set_dopplerLevel(*ppUVar4,0.0);
											if (*ppUVar4 != null) {
												UnityEngine_AudioSource.set_priority(*ppUVar4,0xa0);
												if (*ppUVar4 != null) {
													UnityEngine_AudioSource.set_volume(*ppUVar4,0.0);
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
		LAB_029db4a4:
		ThrowNullReferenceException();
	}

	private void FixedUpdate()
	{
		bool bVar1;
		UnityEngine_AudioSource_o *pUVar2;
		Il2CppClass *__this_00;
		MethodInfo *extraout_x1;
		long lVar3;
		UnityEngine_Object_o *x;
		float fVar4;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		UnityEngine_Vector3_o UVar9;
		UnityEngine_Vector3_o origin;

		x = this.rb;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if ((bVar1) || (bVar1 = UnityEngine_Object.op_Equality( SunsetCourt_BallRollSound_TypeInfo.interfaceOffsets.interfaceType, 0x0), bVar1)) {
			return;
		}
		if (this.rb != null) {
			bVar1 = UnityEngine_Rigidbody.get_isKinematic(this.rb);
			fVar5 = 0.0;
			if (bVar1) {
				fVar6 = 0.0;
			}
			else {
				if (this.rb == null) goto LAB_029db8ac;
				UVar9 = UnityEngine_Rigidbody.get_linearVelocity(this.rb);
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				fVar6 = SQRT(UVar9.x * UVar9.x + UVar9.z * UVar9.z);
				if ((0.12 < fVar6) && (ABS(UVar9.y) < 0.6)) {
					if (this.rb == null) goto LAB_029db8ac;
					origin = UnityEngine_Rigidbody.get_position(this.rb);
					fVar8 = this.radius;
					UVar9 = * ((long)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2].interfaceType + 4);
					if (*(int *)&UnityEngine_Physics_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar1 = UnityEngine_Physics.Raycast(origin,UVar9,fVar8 + 0.025,-1,1);
					if (bVar1) {
						fVar5 = 1.0;
						if (fVar6 / 5.0 <= 1.0) {
							fVar5 = fVar6 / 5.0;
						}
					}
				}
			}
			fVar7 = this.level;
			fVar4 = UnityEngine_Time.get_fixedDeltaTime();
			pUVar2 = this.src;
			fVar8 = -(fVar4 * 6.0);
			if (0.0 <= fVar5 - fVar7) {
				fVar8 = fVar4 * 6.0;
			}
			fVar8 = fVar7 + fVar8;
			if (ABS(fVar5 - fVar7) <= fVar4 * 6.0) {
				fVar8 = fVar5;
			}
			this.level = fVar8;
			if (fVar8 <= 0.005) {
				if (pUVar2 != null) {
					bVar1 = UnityEngine_AudioSource.get_isPlaying(pUVar2);
					if (!bVar1) {
						return;
					}
					pUVar2 = this.src;
					if (pUVar2 != null) {
						lVar3 = pUVar2.m_CachedPtr;
						if (lVar3 != 0) {
							if (pcRam00000000063b7a58 == (code *)0x0) {
								pcRam00000000063b7a58 = (code *)func_0x02614fa0(&UNK_0119ba69 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
							}
							(*pcRam00000000063b7a58)(lVar3,1);
							return;
						}
						FUN_05931ee8(pUVar2,0);
					}
				}
			}
			else if (pUVar2 != null) {
				bVar1 = UnityEngine_AudioSource.get_isPlaying(pUVar2);
				if (!bVar1) {
					__this_00 = SunsetCourt_BallRollSound_TypeInfo.interfaceOffsets.interfaceType;
					if (__this_00 == null) goto LAB_029db8ac;
					pUVar2 = this.src;
					fVar5 = UnityEngine_AudioClip.get_length(__this_00);
					fVar5 = UnityEngine_Random.Range(0.0,fVar5 * 0.9);
					if (pUVar2 == null) goto LAB_029db8ac;
					UnityEngine_AudioSource.set_time(pUVar2,fVar5);
					if (this.src == null) goto LAB_029db8ac;
					UnityEngine_AudioSource.Play(this.src);
				}
				pUVar2 = this.src;
				fVar5 = this.level;
				if (*(int *)&SunsetCourt_Sfx_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				if (*(int *)&SunsetCourt_Sfx_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				if (pUVar2 != null) {
					UnityEngine_AudioSource.set_volume(pUVar2,SQRT(fVar5) * 0.55 * *(float *)&SunsetCourt_Sfx_TypeInfo.interfaceOffsets[2].field_0xc);
					pUVar2 = this.src;
					fVar6 = fVar6 / 6.0;
					fVar5 = 0.0;
					if ((0.0 <= fVar6) && (fVar5 = fVar6, 1.0 < fVar6)) {
						fVar5 = 1.0;
					}
					if (pUVar2 != null) {
						if (pUVar2 == null) {
							FUN_059c2a60(0,"source",0);
							ThrowNullReferenceException();
						}
						lVar3 = pUVar2.m_CachedPtr;
						if (lVar3 != 0) {
							if (pcRam00000000063b7a38 == (code *)0x0) {
								pcRam00000000063b7a38 = (code *)func_0x02614fa0(&UNK_011a5af8 /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
							}
							(*pcRam00000000063b7a38)(fVar5 * 0.45 + 0.75,lVar3);
							return;
						}
						FUN_05931e58(pUVar2,"source",0);
					}
				}
			}
		}
		LAB_029db8ac:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		this.radius = 0.12;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}
}

