// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: JapanCourt
[DefaultExecutionOrder(40)]
public class HoopRim : MonoBehaviour // TypeDefIndex: 1851
{
	// Fields
	public static readonly List<HoopRim> All; // 0x0
	[CompilerGenerated]
	private static Action<HoopRim, Basketball> Scored; // 0x8
	[Tooltip("Inner radius of the ring (regulation 0.2286 m + tube).")]
	public float radius; // 0x20
	[Tooltip("Radius of the ring's steel tube (m).")]
	public float tube; // 0x24
	[Tooltip("Flat distance from the ring's centre to the court face of the backboard (m).")]
	public float boardGap; // 0x28
	[Tooltip("Half the backboard's width (m).")]
	public float boardHalfWidth; // 0x2C
	[Tooltip("Height of the backboard's top edge over the top of the ring (m).")]
	public float boardTop; // 0x30
	private readonly Dictionary<Basketball, Vector3> prev; // 0x38
	private readonly Dictionary<Basketball, float> lastScore; // 0x40
	private readonly Dictionary<Basketball, float> carried; // 0x48
	private readonly List<Basketball> gone; // 0x50

	// Properties
	public float InnerRadius { get; }

	// Methods

	[CompilerGenerated]
	public static void add_Scored(Action<HoopRim, Basketball> value)
	{
		System_Action_HoopRim__Basketball__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Delegate_o *pSVar5;
		MethodInfo *extraout_x1;
		System_Delegate_o *a;
		Il2CppRuntimeInterfaceOffsetPair *pIVar6;

		if (*(int *)&JapanCourt_HoopRim_TypeInfo.field_0xdc == 0) {
			func_0x02615088(JapanCourt_HoopRim_TypeInfo,method);
		}
		a = *(System_Delegate_o **)&JapanCourt_HoopRim_TypeInfo.interfaceOffsets.offset;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<HoopRim,_Basketball>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x0261508c(pSVar3,System_Action<HoopRim,_Basketball>_TypeInfo);
				if (lVar4 == 0) {
					FUN_026156ac(pSVar3,pSVar1);
				}
			}
			pIVar6 = JapanCourt_HoopRim_TypeInfo.interfaceOffsets;
			pSVar5 = func_0x02708750(a,lVar4,&pIVar6.offset);
			DataMemoryBarrier(2,3);
			pSVar3 = a;
			if (pSVar5 != a) {
				pSVar3 = pSVar5;
			}
			func_0x026166d0(&pIVar6.offset);
			bVar2 = pSVar3 != a;
			a = pSVar3;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public static void remove_Scored(Action<HoopRim, Basketball> value)
	{
		System_Action_HoopRim__Basketball__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Delegate_o *pSVar5;
		MethodInfo *extraout_x1;
		System_Delegate_o *source;
		Il2CppRuntimeInterfaceOffsetPair *pIVar6;

		if (*(int *)&JapanCourt_HoopRim_TypeInfo.field_0xdc == 0) {
			func_0x02615088(JapanCourt_HoopRim_TypeInfo,method);
		}
		source = *(System_Delegate_o **)&JapanCourt_HoopRim_TypeInfo.interfaceOffsets.offset;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<HoopRim,_Basketball>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x0261508c(pSVar3,System_Action<HoopRim,_Basketball>_TypeInfo);
				if (lVar4 == 0) {
					FUN_026156ac(pSVar3,pSVar1);
				}
			}
			pIVar6 = JapanCourt_HoopRim_TypeInfo.interfaceOffsets;
			pSVar5 = func_0x02708750(source,lVar4,&pIVar6.offset);
			DataMemoryBarrier(2,3);
			pSVar3 = source;
			if (pSVar5 != source) {
				pSVar3 = pSVar5;
			}
			func_0x026166d0(&pIVar6.offset);
			bVar2 = pSVar3 != source;
			source = pSVar3;
		} while (bVar2);
		return;
	}

	public float get_InnerRadius()
	{
		return this.radius + (this.radius / -0.234) * 0.0054;
	}

	private void OnEnable()
	{
		uint uVar1;
		MethodInfo *pMVar2;
		Il2CppClass *pIVar3;
		MethodInfo *extraout_x1;
		char *pcVar4;

		if (*(int *)&JapanCourt_HoopRim_TypeInfo.field_0xdc == 0) {
			func_0x02615088(JapanCourt_HoopRim_TypeInfo,method);
		}
		pMVar2 = Method_System_Collections_Generic_List<HoopRim>_Add__;
		pIVar3 = JapanCourt_HoopRim_TypeInfo.interfaceOffsets.interfaceType;
		if (pIVar3 != null) {
			pcVar4 = pIVar3.name;
			*(int *)((long)&pIVar3.namespaze + 4) = *(int *)((long)&pIVar3.namespaze + 4) + 1;
			if (pcVar4 != (char *)0x0) {
				uVar1 = *(uint *)&pIVar3.namespaze;
				if (uVar1 < *(uint *)(pcVar4 + 0x18)) {
					*(uint *)&pIVar3.namespaze = uVar1 + 1;
					pcVar4 = pcVar4 + (long)(int)uVar1 * 8 + 0x20;
					*(JapanCourt_HoopRim_o **)pcVar4 = this;
				}
				else {
					uVar1 = *(uint *)&pIVar3.namespaze;
					FUN_036d462c(pIVar3,uVar1 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(pMVar2 + 0x38) + 0x58) + 0x38) + 0x60));
					pcVar4 = pIVar3.name;
					*(uint *)&pIVar3.namespaze = uVar1 + 1;
					pcVar4 = pcVar4 + (long)(int)uVar1 * 8 + 0x20;
					*(JapanCourt_HoopRim_o **)pcVar4 = this;
				}
				if (iRam00000000065d2fc8 != 0) {
					func_0x027089a0(1L << ((ulong)pcVar4 >> 0xc & 0x3f), ((ulong)pcVar4 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void OnDisable()
	{
		int length;
		Il2CppClass *__this_00;
		System_Collections_Generic_Dictionary_Basketball__float__o *pSVar1;
		System_Int32_array *array;
		MethodInfo *extraout_x1;

		if (*(int *)&JapanCourt_HoopRim_TypeInfo.field_0xdc == 0) {
			func_0x02615088(JapanCourt_HoopRim_TypeInfo,method);
		}
		__this_00 = JapanCourt_HoopRim_TypeInfo.interfaceOffsets.interfaceType;
		if (__this_00 != null) {
			System_Collections_Generic_List<__Canon>.Remove(__this_00,this, Method_System_Collections_Generic_List<HoopRim>_Remove__);
			if (this.prev != null) {
				System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Clear(this.prev, 0x0);
				pSVar1 = this.carried;
				if (pSVar1 != null) {
					length = pSVar1._count;
					if (0 < length) {
						array = pSVar1._buckets;
						if (array == null) {
							ThrowNullReferenceException(0,0);
						}
						System_Array.Clear(array,0,(int)array.Length);
						pSVar1._freeCount = 0;
						pSVar1._count = 0;
						pSVar1._freeList = -1;
						System_Array.Clear(pSVar1._entries,0,length);
					}
					pSVar1._version = pSVar1._version + 1;
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void FixedUpdate()
	{
		uint uVar1;
		MethodInfo *pMVar2;
		System_Int32_array *x;
		bool bVar3;
		bool bVar4;
		bool bVar5;
		bool bVar6;
		int iVar7;
		UnityEngine_Transform_o *pUVar8;
		UnityEngine_Object_o *x_00;
		System_Collections_Generic_Dictionary_KeyCollection_TKey__TValue__o *__this_00;
		long lVar9;
		System_Collections_Generic_List_Basketball__o *pSVar10;
		SunsetCourt_Basketball_array *pSVar11;
		System_Collections_Generic_List_T__o *__this_01;
		System_Collections_Generic_Dictionary_Basketball__float__o *pSVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		UnityEngine_Vector3_o UVar20;
		UnityEngine_Vector3_o UVar21;
		float fStack_118;
		float fStack_10c;
		undefined1 auStack_108 [8];
		void *pvStack_100;
		char cStack_f8;
		undefined7 uStack_f7;
		undefined1 auStack_f0 [32];
		undefined1 auStack_d0 [8];
		void *pvStack_c8;
		System_Int32_array *pSStack_c0;
		float fStack_b4;
		undefined8 uStack_b0;
		float fStack_a8;

		fStack_a8 = 0.0;
		uStack_b0 = 0x0;
		fStack_b4 = 0.0;
		auStack_d0 = (undefined1  [8])0x0;
		pvStack_c8 = (void *)0x0;
		pSStack_c0 = 0x0;
		auStack_f0._0_8_ = 0x0;
		auStack_f0._8_8_ = (void *)0x0;
		auStack_f0._16_8_ = 0x0;
		pUVar8 = UnityEngine_Component.get_transform(this);
		if (pUVar8 != null) {
			UVar20 = UnityEngine_Transform.get_position(pUVar8);
			if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			__this_01 = *(System_Collections_Generic_List_T__o **) &SunsetCourt_Basketball_TypeInfo.interfaceOffsets[1].offset;
			if (__this_01 != null) {
				if (__this_01._size < 1) {
					bVar6 = false;
				}
				else {
					bVar5 = false;
					fStack_10c = -0.03;
					bVar6 = false;
					fStack_118 = 1e-06;
					iVar7 = 0;
					do {
						x_00 =  System_Collections_Generic_List<__Canon>.get_Item(__this_01,iVar7,null);
						if (!bVar6) {
							if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							bVar6 = true;
						}
						bVar3 = UnityEngine_Object.op_Equality(x_00,null);
						if (!bVar3) {
							if (x_00 == null) goto LAB_027968c8;
							bVar3 = UnityEngine_Object.op_Inequality(x_00[2].m_CachedPtr, 0x0);
							if (bVar3) {
								bVar3 = true;
							}
							else {
								bVar3 = *(int *)((long)&x_00[2].monitor + 4) == 2;
							}
							if (x_00[6].monitor == null) goto LAB_027968c8;
							bVar4 = UnityEngine_Rigidbody.get_isKinematic(x_00[6].monitor);
							if (!bVar3 && !bVar4) {
								if (bVar3 || bVar4) {
									pUVar8 = UnityEngine_Component.get_transform(x_00);
									if (pUVar8 == null) goto LAB_027968c8;
									UVar21 = UnityEngine_Transform.get_position(pUVar8);
									fVar19 = UVar21.z;
									fVar18 = UVar21.y;
									fVar17 = UVar21.x;
								}
								else {
									if (x_00[6].monitor == null) goto LAB_027968c8;
									UVar21 = UnityEngine_Rigidbody.get_position(x_00[6].monitor);
									fVar19 = UVar21.z;
									fVar18 = UVar21.y;
									fVar17 = UVar21.x;
								}
								if (((1.5 < ABS(fVar17 - UVar20.x)) || (1.5 < ABS(fVar19 - UVar20.z))) || (1.5 < ABS(fVar18 - UVar20.y))) {
									if (this.prev == null) goto LAB_027968c8;
									System_Collections_Generic_Dictionary<__Canon,_Vector3>.Remove(this.prev, x_00,  Method_System_Collections_Generic_Dictionary<Basketball,_Vector3>_Remove__);
									if (this.lastScore == null) goto LAB_027968c8;
									System_Collections_Generic_Dictionary<__Canon,_float>.Remove( this.lastScore,x_00,  Method_System_Collections_Generic_Dictionary<Basketball,_float>_Remove__);
								}
								else {
									fVar15 = 0.0;
									if (!bVar3) {
										fVar15 = fStack_10c;
									}
									if (this.prev == null) goto LAB_027968c8;
									fVar17 = fVar17 - UVar20.x;
									fVar18 = fVar18 - UVar20.y;
									fVar19 = fVar19 - UVar20.z;
									bVar4 = System_Collections_Generic_Dictionary<__Canon,_Vector3>.TryGetValue( this.prev,x_00, &uStack_b0,  Method_System_Collections_Generic_Dictionary<Basketball,_Vector3>_TryGetValue__);
									fVar16 = fStack_a8;
									if (((bVar4) && (fVar15 < uStack_b0._4_4_)) && (fVar18 <= fVar15)) {
										fVar13 = uStack_b0._4_4_ - fVar18;
										if (uStack_b0._4_4_ - fVar18 <= 1e-06) {
											fVar13 = fStack_118;
										}
										fVar13 = (uStack_b0._4_4_ - fVar15) / fVar13;
										fVar15 = 0.0;
										if ((0.0 <= fVar13) && (fVar15 = fVar13, 1.0 < fVar13)) {
											fVar15 = 1.0;
										}
										fVar13 = (float)uStack_b0;
										if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
											func_0x02615088();
										}
										fVar14 = this.radius;
										if (!bVar3) {
											fVar14 = this.radius + -0.02;
										}
										if (((fVar17 - (float)uStack_b0) * (fVar17 - (float)uStack_b0) + (fVar18 - uStack_b0._4_4_) * (fVar18 - uStack_b0._4_4_) + (fVar19 - fStack_a8) * (fVar19 - fStack_a8) < 1.44) && (fVar13 = fVar13 + (fVar17 - fVar13) * fVar15, fVar16 = fVar16 + (fVar19 - fVar16) * fVar15, SQRT(fVar13 * fVar13 + fVar16 * fVar16) < fVar14)) {
											if (this.lastScore == null) goto LAB_027968c8;
											bVar4 = System_Collections_Generic_Dictionary<__Canon,_float>.ContainsKey( this.lastScore,x_00,  Method_System_Collections_Generic_Dictionary<Basketball,_float>_ContainsKey__);
											if (!bVar4) {
												if (bVar3) {
													if (this.carried == null) goto LAB_027968c8;
													bVar4 = System_Collections_Generic_Dictionary<__Canon,_float>.TryGetValue( this.carried,x_00,&fStack_b4,  Method_System_Collections_Generic_Dictionary<Basketball,_float>_TryGetValue__);
													if ((bVar4) && (fVar15 = UnityEngine_Time.get_time(), fVar15 - fStack_b4 < 2.0)) goto LAB_02796618;
												}
												pSVar12 = this.lastScore;
												fVar15 = UnityEngine_Time.get_time();
												if (pSVar12 == null) goto LAB_027968c8;
												System_Collections_Generic_Dictionary<__Canon,_float>.set_Item(pSVar12, x_00,fVar15,  Method_System_Collections_Generic_Dictionary<Basketball,_float>_set_Item__);
												if (bVar3) {
													pSVar12 = this.carried;
													fVar15 = UnityEngine_Time.get_time();
													if (pSVar12 == null) goto LAB_027968c8;
													System_Collections_Generic_Dictionary<__Canon,_float>.set_Item(pSVar12, x_00,fVar15,  Method_System_Collections_Generic_Dictionary<Basketball,_float>_set_Item__);
												}
												if (!bVar5) {
													if (*(int *)&JapanCourt_HoopRim_TypeInfo.field_0xdc == 0) {
														func_0x02615088();
													}
													bVar5 = true;
												}
												lVar9 = *(long *)&JapanCourt_HoopRim_TypeInfo.interfaceOffsets.offset;
												if (lVar9 != 0) {
													(**(code **)(lVar9 + 0x18)) (*(undefined8 *)(lVar9 + 0x40),this,x_00, *(undefined8 *)(lVar9 + 0x28));
												}
											}
										}
									}
		LAB_02796618:
									if ((0.1 < fVar18) || (fVar18 < -1.2)) {
										if (this.lastScore == null) goto LAB_027968c8;
										System_Collections_Generic_Dictionary<__Canon,_float>.Remove( this.lastScore,x_00,  Method_System_Collections_Generic_Dictionary<Basketball,_float>_Remove__);
									}
									if (this.prev == null) goto LAB_027968c8;
									UVar21.y = fVar18;
									UVar21.x = fVar17;
									UVar21.z = fVar19;
									System_Collections_Generic_Dictionary<__Canon,_Vector3>.set_Item(this.prev, x_00,UVar21,  Method_System_Collections_Generic_Dictionary<Basketball,_Vector3>_set_Item__);
								}
							}
						}
						iVar7 = iVar7 + 1;
					} while (iVar7 < __this_01._size);
				}
				pSVar10 = this.gone;
				if (pSVar10 != null) {
					iVar7 = pSVar10._size;
					pSVar10._size = 0;
					pSVar10._version = pSVar10._version + 1;
					if (0 < iVar7) {
						System_Array.Clear(pSVar10._items,0,iVar7);
					}
					if ((this.prev != null) && (__this_00 = System_Collections_Generic_Dictionary<__Canon,_Vector3>.get_Keys( this.prev,  Method_System_Collections_Generic_Dictionary<Basketball,_Vector3>_get_Keys__), __this_00 != null))
					{
						System_Collections_Generic_Dictionary_KeyCollection<__Canon,_Vector3>.GetEnumerator(auStack_108,__this_00,null);
						pvStack_c8 = pvStack_100;
						pSStack_c0 = CONCAT71(uStack_f7,cStack_f8);
						pvStack_100 = (void *)0x0;
						auStack_d0 = auStack_108;
						cStack_f8 = '\0';
						auStack_108 = (undefined1  [8])auStack_d0;
		LAB_027966fc:
						bVar5 = System_Collections_Generic_Dictionary_KeyCollection_Enumerator<__Canon,_Vector3>.MoveNext(auStack_d0,null);
						x = pSStack_c0;
						if (bVar5) {
							if (!bVar6) {
								if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
									func_0x02615088();
								}
								bVar6 = true;
							}
							bVar5 = UnityEngine_Object.op_Equality(x,null);
							pMVar2 = Method_System_Collections_Generic_List<Basketball>_Add__;
							if (bVar5) {
								pSVar10 = this.gone;
								if (pSVar10 != null) {
									pSVar11 = pSVar10._items;
									pSVar10._version = pSVar10._version + 1;
									if (pSVar11 != null) {
										uVar1 = pSVar10._size;
										if (uVar1 < (uint)pSVar11.Length) {
											pSVar10._size = uVar1 + 1;
											pSVar11[(int)uVar1] = x;
											func_0x02614f88(pSVar11.m_Items + (int)uVar1,x);
										}
										else {
											System_Collections_Generic_List<__Canon>.AddWithResize(pSVar10,x,*(MethodInfo_35D41F4 **)(*(long *)(pMVar2 + 0x38) + 0x58));
										}
										goto LAB_027966fc;
									}
								}
								ThrowNullReferenceException();
							}
							goto LAB_027966fc;
						}
						System_Collections_Generic_Dictionary_KeyCollection_Enumerator<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Dispose(auStack_108,null);
						if (cStack_f8 != '\0') {
		LAB_027968d8:
							FUN_0264fc44();
						}
						if (this.gone != null) {
							System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_108, this.gone, 0x0);
							auStack_f0._8_8_ = pvStack_100;
							auStack_f0._16_8_ = CONCAT71(uStack_f7,cStack_f8);
							pvStack_100 = (void *)0x0;
							auStack_f0._0_8_ = auStack_108;
							cStack_f8 = '\0';
							auStack_108 = (undefined1  [8])auStack_f0;
							while (bVar6 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(auStack_f0, 0x0), bVar6) {
								System_Collections_Generic_Dictionary<__Canon,_Vector3>.Remove(this.prev, auStack_f0._16_8_,  Method_System_Collections_Generic_Dictionary<Basketball,_Vector3>_Remove__);
							}
							System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_108, 0x0);
							if (cStack_f8 != '\0') goto LAB_027968d8;
							if (this.lastScore != null) {
								iVar7 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.get_Count( this.lastScore,null);
								if (0x40 < iVar7) {
									if (this.lastScore == null) goto LAB_027968c8;
									System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Clear( this.lastScore,null);
								}
								if (this.carried != null) {
									iVar7 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.get_Count( this.carried,null);
									if (0x40 < iVar7) {
										if (this.carried == null) goto LAB_027968c8;
										System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Clear( this.carried,null);
									}
									return;
								}
							}
						}
					}
				}
			}
		}
		LAB_027968c8:
		ThrowNullReferenceException();
	}

	private void LateUpdate()
	{
		uint uVar1;
		MethodInfo *pMVar2;
		System_Int32_array *x;
		bool bVar3;
		bool bVar4;
		bool bVar5;
		bool bVar6;
		int iVar7;
		UnityEngine_Transform_o *pUVar8;
		UnityEngine_Object_o *x_00;
		System_Collections_Generic_Dictionary_KeyCollection_TKey__TValue__o *__this_00;
		long lVar9;
		System_Collections_Generic_List_Basketball__o *pSVar10;
		SunsetCourt_Basketball_array *pSVar11;
		System_Collections_Generic_List_T__o *__this_01;
		System_Collections_Generic_Dictionary_Basketball__float__o *pSVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		UnityEngine_Vector3_o UVar20;
		UnityEngine_Vector3_o UVar21;
		float fStack_118;
		float fStack_10c;
		undefined1 auStack_108 [8];
		void *pvStack_100;
		char cStack_f8;
		undefined7 uStack_f7;
		undefined1 auStack_f0 [32];
		undefined1 auStack_d0 [8];
		void *pvStack_c8;
		System_Int32_array *pSStack_c0;
		float fStack_b4;
		undefined8 uStack_b0;
		float fStack_a8;

		fStack_a8 = 0.0;
		uStack_b0 = 0x0;
		fStack_b4 = 0.0;
		auStack_d0 = (undefined1  [8])0x0;
		pvStack_c8 = (void *)0x0;
		pSStack_c0 = 0x0;
		auStack_f0._0_8_ = 0x0;
		auStack_f0._8_8_ = (void *)0x0;
		auStack_f0._16_8_ = 0x0;
		pUVar8 = UnityEngine_Component.get_transform(this);
		if (pUVar8 != null) {
			UVar20 = UnityEngine_Transform.get_position(pUVar8);
			if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			__this_01 = *(System_Collections_Generic_List_T__o **) &SunsetCourt_Basketball_TypeInfo.interfaceOffsets[1].offset;
			if (__this_01 != null) {
				if (__this_01._size < 1) {
					bVar6 = false;
				}
				else {
					bVar5 = false;
					fStack_10c = -0.03;
					bVar6 = false;
					fStack_118 = 1e-06;
					iVar7 = 0;
					do {
						x_00 =  System_Collections_Generic_List<__Canon>.get_Item(__this_01,iVar7,null);
						if (!bVar6) {
							if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							bVar6 = true;
						}
						bVar3 = UnityEngine_Object.op_Equality(x_00,null);
						if (!bVar3) {
							if (x_00 == null) goto LAB_027968c8;
							bVar3 = UnityEngine_Object.op_Inequality(x_00[2].m_CachedPtr, 0x0);
							if (bVar3) {
								bVar3 = true;
							}
							else {
								bVar3 = *(int *)((long)&x_00[2].monitor + 4) == 2;
							}
							if (x_00[6].monitor == null) goto LAB_027968c8;
							bVar4 = UnityEngine_Rigidbody.get_isKinematic(x_00[6].monitor);
							if ((bVar3 | bVar4) == 1) {
								pUVar8 = UnityEngine_Component.get_transform(x_00);
								if (pUVar8 == null) goto LAB_027968c8;
								UVar21 = UnityEngine_Transform.get_position(pUVar8);
								if (((1.5 < ABS(UVar21.x - UVar20.x)) || (1.5 < ABS(UVar21.z - UVar20.z))) || (1.5 < ABS(UVar21.y - UVar20.y))) {
									if (this.prev == null) goto LAB_027968c8;
									System_Collections_Generic_Dictionary<__Canon,_Vector3>.Remove(this.prev, x_00,  Method_System_Collections_Generic_Dictionary<Basketball,_Vector3>_Remove__);
									if (this.lastScore == null) goto LAB_027968c8;
									System_Collections_Generic_Dictionary<__Canon,_float>.Remove( this.lastScore,x_00,  Method_System_Collections_Generic_Dictionary<Basketball,_float>_Remove__);
								}
								else {
									fVar15 = 0.0;
									if (bVar3 == false) {
										fVar15 = fStack_10c;
									}
									if (this.prev == null) goto LAB_027968c8;
									fVar17 = UVar21.x - UVar20.x;
									fVar18 = UVar21.y - UVar20.y;
									fVar19 = UVar21.z - UVar20.z;
									bVar4 = System_Collections_Generic_Dictionary<__Canon,_Vector3>.TryGetValue( this.prev,x_00, &uStack_b0,  Method_System_Collections_Generic_Dictionary<Basketball,_Vector3>_TryGetValue__);
									fVar16 = fStack_a8;
									if (((bVar4) && (fVar15 < uStack_b0._4_4_)) && (fVar18 <= fVar15)) {
										fVar13 = uStack_b0._4_4_ - fVar18;
										if (uStack_b0._4_4_ - fVar18 <= 1e-06) {
											fVar13 = fStack_118;
										}
										fVar13 = (uStack_b0._4_4_ - fVar15) / fVar13;
										fVar15 = 0.0;
										if ((0.0 <= fVar13) && (fVar15 = fVar13, 1.0 < fVar13)) {
											fVar15 = 1.0;
										}
										fVar13 = (float)uStack_b0;
										if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
											func_0x02615088();
										}
										fVar14 = this.radius;
										if (bVar3 == false) {
											fVar14 = this.radius + -0.02;
										}
										if (((fVar17 - (float)uStack_b0) * (fVar17 - (float)uStack_b0) + (fVar18 - uStack_b0._4_4_) * (fVar18 - uStack_b0._4_4_) + (fVar19 - fStack_a8) * (fVar19 - fStack_a8) < 1.44) && (fVar13 = fVar13 + (fVar17 - fVar13) * fVar15, fVar16 = fVar16 + (fVar19 - fVar16) * fVar15, SQRT(fVar13 * fVar13 + fVar16 * fVar16) < fVar14)) {
											if (this.lastScore == null) goto LAB_027968c8;
											bVar4 = System_Collections_Generic_Dictionary<__Canon,_float>.ContainsKey( this.lastScore,x_00,  Method_System_Collections_Generic_Dictionary<Basketball,_float>_ContainsKey__);
											if (!bVar4) {
												if (bVar3 != false) {
													if (this.carried == null) goto LAB_027968c8;
													bVar4 = System_Collections_Generic_Dictionary<__Canon,_float>.TryGetValue( this.carried,x_00,&fStack_b4,  Method_System_Collections_Generic_Dictionary<Basketball,_float>_TryGetValue__);
													if ((bVar4) && (fVar15 = UnityEngine_Time.get_time(), fVar15 - fStack_b4 < 2.0)) goto LAB_02796618;
												}
												pSVar12 = this.lastScore;
												fVar15 = UnityEngine_Time.get_time();
												if (pSVar12 == null) goto LAB_027968c8;
												System_Collections_Generic_Dictionary<__Canon,_float>.set_Item(pSVar12, x_00,fVar15,  Method_System_Collections_Generic_Dictionary<Basketball,_float>_set_Item__);
												if (bVar3 != false) {
													pSVar12 = this.carried;
													fVar15 = UnityEngine_Time.get_time();
													if (pSVar12 == null) goto LAB_027968c8;
													System_Collections_Generic_Dictionary<__Canon,_float>.set_Item(pSVar12, x_00,fVar15,  Method_System_Collections_Generic_Dictionary<Basketball,_float>_set_Item__);
												}
												if (!bVar5) {
													if (*(int *)&JapanCourt_HoopRim_TypeInfo.field_0xdc == 0) {
														func_0x02615088();
													}
													bVar5 = true;
												}
												lVar9 = *(long *)&JapanCourt_HoopRim_TypeInfo.interfaceOffsets.offset;
												if (lVar9 != 0) {
													(**(code **)(lVar9 + 0x18)) (*(undefined8 *)(lVar9 + 0x40),this,x_00, *(undefined8 *)(lVar9 + 0x28));
												}
											}
										}
									}
		LAB_02796618:
									if ((0.1 < fVar18) || (fVar18 < -1.2)) {
										if (this.lastScore == null) goto LAB_027968c8;
										System_Collections_Generic_Dictionary<__Canon,_float>.Remove( this.lastScore,x_00,  Method_System_Collections_Generic_Dictionary<Basketball,_float>_Remove__);
									}
									if (this.prev == null) goto LAB_027968c8;
									UVar21.y = fVar18;
									UVar21.x = fVar17;
									UVar21.z = fVar19;
									System_Collections_Generic_Dictionary<__Canon,_Vector3>.set_Item(this.prev, x_00,UVar21,  Method_System_Collections_Generic_Dictionary<Basketball,_Vector3>_set_Item__);
								}
							}
						}
						iVar7 = iVar7 + 1;
					} while (iVar7 < __this_01._size);
				}
				pSVar10 = this.gone;
				if (pSVar10 != null) {
					iVar7 = pSVar10._size;
					pSVar10._size = 0;
					pSVar10._version = pSVar10._version + 1;
					if (0 < iVar7) {
						System_Array.Clear(pSVar10._items,0,iVar7);
					}
					if ((this.prev != null) && (__this_00 = System_Collections_Generic_Dictionary<__Canon,_Vector3>.get_Keys( this.prev,  Method_System_Collections_Generic_Dictionary<Basketball,_Vector3>_get_Keys__), __this_00 != null))
					{
						System_Collections_Generic_Dictionary_KeyCollection<__Canon,_Vector3>.GetEnumerator(auStack_108,__this_00,null);
						pvStack_c8 = pvStack_100;
						pSStack_c0 = CONCAT71(uStack_f7,cStack_f8);
						pvStack_100 = (void *)0x0;
						auStack_d0 = auStack_108;
						cStack_f8 = '\0';
						auStack_108 = (undefined1  [8])auStack_d0;
		LAB_027966fc:
						bVar5 = System_Collections_Generic_Dictionary_KeyCollection_Enumerator<__Canon,_Vector3>.MoveNext(auStack_d0,null);
						x = pSStack_c0;
						if (bVar5) {
							if (!bVar6) {
								if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
									func_0x02615088();
								}
								bVar6 = true;
							}
							bVar5 = UnityEngine_Object.op_Equality(x,null);
							pMVar2 = Method_System_Collections_Generic_List<Basketball>_Add__;
							if (bVar5) {
								pSVar10 = this.gone;
								if (pSVar10 != null) {
									pSVar11 = pSVar10._items;
									pSVar10._version = pSVar10._version + 1;
									if (pSVar11 != null) {
										uVar1 = pSVar10._size;
										if (uVar1 < (uint)pSVar11.Length) {
											pSVar10._size = uVar1 + 1;
											pSVar11[(int)uVar1] = x;
											func_0x02614f88(pSVar11.m_Items + (int)uVar1,x);
										}
										else {
											System_Collections_Generic_List<__Canon>.AddWithResize(pSVar10,x,*(MethodInfo_35D41F4 **)(*(long *)(pMVar2 + 0x38) + 0x58));
										}
										goto LAB_027966fc;
									}
								}
								ThrowNullReferenceException();
							}
							goto LAB_027966fc;
						}
						System_Collections_Generic_Dictionary_KeyCollection_Enumerator<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Dispose(auStack_108,null);
						if (cStack_f8 != '\0') {
		LAB_027968d8:
							FUN_0264fc44();
						}
						if (this.gone != null) {
							System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_108, this.gone, 0x0);
							auStack_f0._8_8_ = pvStack_100;
							auStack_f0._16_8_ = CONCAT71(uStack_f7,cStack_f8);
							pvStack_100 = (void *)0x0;
							auStack_f0._0_8_ = auStack_108;
							cStack_f8 = '\0';
							auStack_108 = (undefined1  [8])auStack_f0;
							while (bVar6 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(auStack_f0, 0x0), bVar6) {
								System_Collections_Generic_Dictionary<__Canon,_Vector3>.Remove(this.prev, auStack_f0._16_8_,  Method_System_Collections_Generic_Dictionary<Basketball,_Vector3>_Remove__);
							}
							System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_108, 0x0);
							if (cStack_f8 != '\0') goto LAB_027968d8;
							if (this.lastScore != null) {
								iVar7 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.get_Count( this.lastScore,null);
								if (0x40 < iVar7) {
									if (this.lastScore == null) goto LAB_027968c8;
									System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Clear( this.lastScore,null);
								}
								if (this.carried != null) {
									iVar7 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.get_Count( this.carried,null);
									if (0x40 < iVar7) {
										if (this.carried == null) goto LAB_027968c8;
										System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Clear( this.carried,null);
									}
									return;
								}
							}
						}
					}
				}
			}
		}
		LAB_027968c8:
		ThrowNullReferenceException();
	}

	private void Check(bool frame)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		System_Int32_array *x;
		bool bVar3;
		bool bVar4;
		bool bVar5;
		bool bVar6;
		int iVar7;
		UnityEngine_Transform_o *pUVar8;
		UnityEngine_Object_o *x_00;
		System_Collections_Generic_Dictionary_KeyCollection_TKey__TValue__o *__this_00;
		long lVar9;
		System_Collections_Generic_List_Basketball__o *pSVar10;
		SunsetCourt_Basketball_array *pSVar11;
		System_Collections_Generic_List_T__o *__this_01;
		System_Collections_Generic_Dictionary_Basketball__float__o *pSVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		UnityEngine_Vector3_o UVar20;
		UnityEngine_Vector3_o UVar21;
		float fStack_118;
		float fStack_10c;
		undefined1 auStack_108 [8];
		void *pvStack_100;
		char cStack_f8;
		undefined7 uStack_f7;
		undefined1 auStack_f0 [32];
		undefined1 auStack_d0 [8];
		void *pvStack_c8;
		System_Int32_array *pSStack_c0;
		float fStack_b4;
		undefined8 uStack_b0;
		float fStack_a8;

		fStack_a8 = 0.0;
		uStack_b0 = 0x0;
		fStack_b4 = 0.0;
		auStack_d0 = (undefined1  [8])0x0;
		pvStack_c8 = (void *)0x0;
		pSStack_c0 = 0x0;
		auStack_f0._0_8_ = 0x0;
		auStack_f0._8_8_ = (void *)0x0;
		auStack_f0._16_8_ = 0x0;
		pUVar8 = UnityEngine_Component.get_transform(this);
		if (pUVar8 != null) {
			UVar20 = UnityEngine_Transform.get_position(pUVar8);
			if (*(int *)&SunsetCourt_Basketball_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			__this_01 = *(System_Collections_Generic_List_T__o **) &SunsetCourt_Basketball_TypeInfo.interfaceOffsets[1].offset;
			if (__this_01 != null) {
				if (__this_01._size < 1) {
					bVar6 = false;
				}
				else {
					bVar5 = false;
					fStack_10c = -0.03;
					bVar6 = false;
					fStack_118 = 1e-06;
					iVar7 = 0;
					do {
						x_00 =  System_Collections_Generic_List<__Canon>.get_Item(__this_01,iVar7,null);
						if (!bVar6) {
							if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							bVar6 = true;
						}
						bVar3 = UnityEngine_Object.op_Equality(x_00,null);
						if (!bVar3) {
							if (x_00 == null) goto LAB_027968c8;
							bVar3 = UnityEngine_Object.op_Inequality(x_00[2].m_CachedPtr, 0x0);
							if (bVar3) {
								bVar3 = true;
							}
							else {
								bVar3 = *(int *)((long)&x_00[2].monitor + 4) == 2;
							}
							if (x_00[6].monitor == null) goto LAB_027968c8;
							bVar4 = UnityEngine_Rigidbody.get_isKinematic(x_00[6].monitor);
							if ((bool)(bVar3 | bVar4) == frame) {
								if ((bool)(bVar3 | bVar4) == false) {
									if (x_00[6].monitor == null) goto LAB_027968c8;
									UVar21 = UnityEngine_Rigidbody.get_position(x_00[6].monitor);
									fVar19 = UVar21.z;
									fVar18 = UVar21.y;
									fVar17 = UVar21.x;
								}
								else {
									pUVar8 = UnityEngine_Component.get_transform(x_00);
									if (pUVar8 == null) goto LAB_027968c8;
									UVar21 = UnityEngine_Transform.get_position(pUVar8);
									fVar19 = UVar21.z;
									fVar18 = UVar21.y;
									fVar17 = UVar21.x;
								}
								if (((1.5 < ABS(fVar17 - UVar20.x)) || (1.5 < ABS(fVar19 - UVar20.z))) || (1.5 < ABS(fVar18 - UVar20.y))) {
									if (this.prev == null) goto LAB_027968c8;
									System_Collections_Generic_Dictionary<__Canon,_Vector3>.Remove(this.prev, x_00,  Method_System_Collections_Generic_Dictionary<Basketball,_Vector3>_Remove__);
									if (this.lastScore == null) goto LAB_027968c8;
									System_Collections_Generic_Dictionary<__Canon,_float>.Remove( this.lastScore,x_00,  Method_System_Collections_Generic_Dictionary<Basketball,_float>_Remove__);
								}
								else {
									fVar15 = 0.0;
									if (bVar3 == false) {
										fVar15 = fStack_10c;
									}
									if (this.prev == null) goto LAB_027968c8;
									fVar17 = fVar17 - UVar20.x;
									fVar18 = fVar18 - UVar20.y;
									fVar19 = fVar19 - UVar20.z;
									bVar4 = System_Collections_Generic_Dictionary<__Canon,_Vector3>.TryGetValue( this.prev,x_00, &uStack_b0,  Method_System_Collections_Generic_Dictionary<Basketball,_Vector3>_TryGetValue__);
									fVar16 = fStack_a8;
									if (((bVar4) && (fVar15 < uStack_b0._4_4_)) && (fVar18 <= fVar15)) {
										fVar13 = uStack_b0._4_4_ - fVar18;
										if (uStack_b0._4_4_ - fVar18 <= 1e-06) {
											fVar13 = fStack_118;
										}
										fVar13 = (uStack_b0._4_4_ - fVar15) / fVar13;
										fVar15 = 0.0;
										if ((0.0 <= fVar13) && (fVar15 = fVar13, 1.0 < fVar13)) {
											fVar15 = 1.0;
										}
										fVar13 = (float)uStack_b0;
										if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
											func_0x02615088();
										}
										fVar14 = this.radius;
										if (bVar3 == false) {
											fVar14 = this.radius + -0.02;
										}
										if (((fVar17 - (float)uStack_b0) * (fVar17 - (float)uStack_b0) + (fVar18 - uStack_b0._4_4_) * (fVar18 - uStack_b0._4_4_) + (fVar19 - fStack_a8) * (fVar19 - fStack_a8) < 1.44) && (fVar13 = fVar13 + (fVar17 - fVar13) * fVar15, fVar16 = fVar16 + (fVar19 - fVar16) * fVar15, SQRT(fVar13 * fVar13 + fVar16 * fVar16) < fVar14)) {
											if (this.lastScore == null) goto LAB_027968c8;
											bVar4 = System_Collections_Generic_Dictionary<__Canon,_float>.ContainsKey( this.lastScore,x_00,  Method_System_Collections_Generic_Dictionary<Basketball,_float>_ContainsKey__);
											if (!bVar4) {
												if (bVar3 != false) {
													if (this.carried == null) goto LAB_027968c8;
													bVar4 = System_Collections_Generic_Dictionary<__Canon,_float>.TryGetValue( this.carried,x_00,&fStack_b4,  Method_System_Collections_Generic_Dictionary<Basketball,_float>_TryGetValue__);
													if ((bVar4) && (fVar15 = UnityEngine_Time.get_time(), fVar15 - fStack_b4 < 2.0)) goto LAB_02796618;
												}
												pSVar12 = this.lastScore;
												fVar15 = UnityEngine_Time.get_time();
												if (pSVar12 == null) goto LAB_027968c8;
												System_Collections_Generic_Dictionary<__Canon,_float>.set_Item(pSVar12, x_00,fVar15,  Method_System_Collections_Generic_Dictionary<Basketball,_float>_set_Item__);
												if (bVar3 != false) {
													pSVar12 = this.carried;
													fVar15 = UnityEngine_Time.get_time();
													if (pSVar12 == null) goto LAB_027968c8;
													System_Collections_Generic_Dictionary<__Canon,_float>.set_Item(pSVar12, x_00,fVar15,  Method_System_Collections_Generic_Dictionary<Basketball,_float>_set_Item__);
												}
												if (!bVar5) {
													if (*(int *)&JapanCourt_HoopRim_TypeInfo.field_0xdc == 0) {
														func_0x02615088();
													}
													bVar5 = true;
												}
												lVar9 = *(long *)&JapanCourt_HoopRim_TypeInfo.interfaceOffsets.offset;
												if (lVar9 != 0) {
													(**(code **)(lVar9 + 0x18)) (*(undefined8 *)(lVar9 + 0x40),this,x_00, *(undefined8 *)(lVar9 + 0x28));
												}
											}
										}
									}
		LAB_02796618:
									if ((0.1 < fVar18) || (fVar18 < -1.2)) {
										if (this.lastScore == null) goto LAB_027968c8;
										System_Collections_Generic_Dictionary<__Canon,_float>.Remove( this.lastScore,x_00,  Method_System_Collections_Generic_Dictionary<Basketball,_float>_Remove__);
									}
									if (this.prev == null) goto LAB_027968c8;
									UVar21.y = fVar18;
									UVar21.x = fVar17;
									UVar21.z = fVar19;
									System_Collections_Generic_Dictionary<__Canon,_Vector3>.set_Item(this.prev, x_00,UVar21,  Method_System_Collections_Generic_Dictionary<Basketball,_Vector3>_set_Item__);
								}
							}
						}
						iVar7 = iVar7 + 1;
					} while (iVar7 < __this_01._size);
				}
				pSVar10 = this.gone;
				if (pSVar10 != null) {
					iVar7 = pSVar10._size;
					pSVar10._size = 0;
					pSVar10._version = pSVar10._version + 1;
					if (0 < iVar7) {
						System_Array.Clear(pSVar10._items,0,iVar7);
					}
					if ((this.prev != null) && (__this_00 = System_Collections_Generic_Dictionary<__Canon,_Vector3>.get_Keys( this.prev,  Method_System_Collections_Generic_Dictionary<Basketball,_Vector3>_get_Keys__), __this_00 != null))
					{
						System_Collections_Generic_Dictionary_KeyCollection<__Canon,_Vector3>.GetEnumerator(auStack_108,__this_00,null);
						pvStack_c8 = pvStack_100;
						pSStack_c0 = CONCAT71(uStack_f7,cStack_f8);
						pvStack_100 = (void *)0x0;
						auStack_d0 = auStack_108;
						cStack_f8 = '\0';
						auStack_108 = (undefined1  [8])auStack_d0;
		LAB_027966fc:
						bVar5 = System_Collections_Generic_Dictionary_KeyCollection_Enumerator<__Canon,_Vector3>.MoveNext(auStack_d0,null);
						x = pSStack_c0;
						if (bVar5) {
							if (!bVar6) {
								if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
									func_0x02615088();
								}
								bVar6 = true;
							}
							bVar5 = UnityEngine_Object.op_Equality(x,null);
							pMVar2 = Method_System_Collections_Generic_List<Basketball>_Add__;
							if (bVar5) {
								pSVar10 = this.gone;
								if (pSVar10 != null) {
									pSVar11 = pSVar10._items;
									pSVar10._version = pSVar10._version + 1;
									if (pSVar11 != null) {
										uVar1 = pSVar10._size;
										if (uVar1 < (uint)pSVar11.Length) {
											pSVar10._size = uVar1 + 1;
											pSVar11[(int)uVar1] = x;
											func_0x02614f88(pSVar11.m_Items + (int)uVar1,x);
										}
										else {
											System_Collections_Generic_List<__Canon>.AddWithResize(pSVar10,x,*(MethodInfo_35D41F4 **)(*(long *)(pMVar2 + 0x38) + 0x58));
										}
										goto LAB_027966fc;
									}
								}
								ThrowNullReferenceException();
							}
							goto LAB_027966fc;
						}
						System_Collections_Generic_Dictionary_KeyCollection_Enumerator<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Dispose(auStack_108,null);
						if (cStack_f8 != '\0') {
		LAB_027968d8:
							FUN_0264fc44();
						}
						if (this.gone != null) {
							System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_108, this.gone, 0x0);
							auStack_f0._8_8_ = pvStack_100;
							auStack_f0._16_8_ = CONCAT71(uStack_f7,cStack_f8);
							pvStack_100 = (void *)0x0;
							auStack_f0._0_8_ = auStack_108;
							cStack_f8 = '\0';
							auStack_108 = (undefined1  [8])auStack_f0;
							while (bVar6 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(auStack_f0, 0x0), bVar6) {
								System_Collections_Generic_Dictionary<__Canon,_Vector3>.Remove(this.prev, auStack_f0._16_8_,  Method_System_Collections_Generic_Dictionary<Basketball,_Vector3>_Remove__);
							}
							System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_108, 0x0);
							if (cStack_f8 != '\0') goto LAB_027968d8;
							if (this.lastScore != null) {
								iVar7 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.get_Count( this.lastScore,null);
								if (0x40 < iVar7) {
									if (this.lastScore == null) goto LAB_027968c8;
									System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Clear( this.lastScore,null);
								}
								if (this.carried != null) {
									iVar7 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.get_Count( this.carried,null);
									if (0x40 < iVar7) {
										if (this.carried == null) goto LAB_027968c8;
										System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Clear( this.carried,null);
									}
									return;
								}
							}
						}
					}
				}
			}
		}
		LAB_027968c8:
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Collections_Generic_Dictionary_Basketball__Vector3__c *pSVar1;
		System_Collections_Generic_Dictionary_Basketball__Vector3__o *__this_00;
		System_Collections_Generic_Dictionary_Basketball__float__o *pSVar2;
		System_Collections_Generic_List_Basketball__o *__this_01;
		MethodInfo *extraout_x1;

		pSVar1 = System_Collections_Generic_Dictionary<Basketball,_Vector3>_TypeInfo;
		this.boardGap = 0.375;
		this.boardHalfWidth = 0.915;
		this.radius = 0.234;
		this.tube = 0.009;
		this.boardTop = 0.92;
		__this_00 =  func_0x02615454(pSVar1,method);
		System_Collections_Generic_Dictionary<__Canon,_Vector3>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<Basketball,_Vector3>__ctor__);
		this.prev = __this_00;
		func_0x02614f88(&this.prev,__this_00);
		pSVar2 =  func_0x02615454(System_Collections_Generic_Dictionary<Basketball,_float>_TypeInfo);
		System_Collections_Generic_Dictionary<__Canon,_float>.ctor(pSVar2,  Method_System_Collections_Generic_Dictionary<Basketball,_float>__ctor__);
		this.lastScore = pSVar2;
		func_0x02614f88(&this.lastScore,pSVar2);
		pSVar2 =  func_0x02615454(System_Collections_Generic_Dictionary<Basketball,_float>_TypeInfo);
		System_Collections_Generic_Dictionary<__Canon,_float>.ctor(pSVar2,  Method_System_Collections_Generic_Dictionary<Basketball,_float>__ctor__);
		this.carried = pSVar2;
		func_0x02614f88(&this.carried,pSVar2);
		__this_01 =  func_0x02615454(System_Collections_Generic_List<Basketball>_TypeInfo);
		System_Collections_Generic_List<__Canon>.ctor(__this_01, Method_System_Collections_Generic_List<Basketball>__ctor__);
		this.gone = __this_01;
		func_0x02614f88(&this.gone,__this_01);
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}

	private static void .cctor()
	{
		Il2CppClass *this;

		this = func_0x02615454(System_Collections_Generic_List<HoopRim>_TypeInfo);
		System_Collections_Generic_List<__Canon>.ctor(this, Method_System_Collections_Generic_List<HoopRim>__ctor__);
		JapanCourt_HoopRim_TypeInfo.interfaceOffsets.interfaceType = this;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)JapanCourt_HoopRim_TypeInfo.interfaceOffsets >> 0xc & 0x3f), ((ulong)JapanCourt_HoopRim_TypeInfo.interfaceOffsets >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}
}

