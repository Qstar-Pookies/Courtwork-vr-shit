// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
public static class CodeLobbies // TypeDefIndex: 2293
{
	// Fields
	private const string Abc = "ABCDEFGHJKMNPQRSTUVWXYZ23456789";
	public const int NewLength = 6;
	private const string RecentKey = "Courtwork.RecentCodes";
	private const int RecentMax = 4;
	private static readonly string[] Blocked; // 0x0
	private static List<string> recent; // 0x8
	[CompilerGenerated]
	private static int <Version>k__BackingField; // 0x10

	// Properties
	public static int Version { get; set; }
	public static List<string> Recent { get; }

	// Methods

	public static string NewCode()
	{
		long lVar1;
		ushort uVar2;
		int iVar3;
		long lVar4;
		Il2CppClass *pIVar5;
		ulong uVar6;

		lVar4 = func_0x02614ff8(char___TypeInfo,6);
		if (lVar4 != 0) {
			if (0 < *(int *)(lVar4 + 0x18)) {
				uVar6 = 0;
				do {
					if ("ABCDEFGHJKMNPQRSTUVWXYZ23456789" == null) goto LAB_028286b8;
					iVar3 = UnityEngine_Random.Range(0,"ABCDEFGHJKMNPQRSTUVWXYZ23456789"._stringLength);
					if ("ABCDEFGHJKMNPQRSTUVWXYZ23456789" == null) goto LAB_028286b8;
					uVar2 = System_String.get_Chars("ABCDEFGHJKMNPQRSTUVWXYZ23456789",iVar3);
					iVar3 = *(int *)(lVar4 + 0x18);
					*(ushort *)(lVar4 + 0x20 + uVar6 * 2) = uVar2;
					uVar6 = uVar6 + 1;
				} while ((long)uVar6 < (long)iVar3);
			}
			if ((lVar4 == 0) || (*(long *)(lVar4 + 0x18) == 0)) {
				pIVar5 = string_TypeInfo.interfaceOffsets.interfaceType;
			}
			else {
				pIVar5 = func_0x0262c958(*(long *)(lVar4 + 0x18),lVar4,0);
				lVar1 = 0;
				if (*(int *)(lVar4 + 0x18) != 0) {
					lVar1 = lVar4 + 0x20;
				}
				FUN_048d2458((undefined1 *)((long)&pIVar5.name + 4),lVar1,*(int *)(lVar4 + 0x18) << 1,0);
			}
			return pIVar5;
		}
		LAB_028286b8:
		ThrowNullReferenceException();
	}

	private static string Plain(string code)
	{
		ushort *puVar1;
		int iVar2;
		uint uVar3;
		System_Char_array *pSVar4;
		Il2CppClass *pIVar5;
		ulong uVar6;
		ulong uVar7;

		if ((code != null) && (pSVar4 = System_String.ToCharArray(code), pSVar4 != null)) {
			if (0 < (int)pSVar4.Length) {
				uVar6 = 0;
				uVar7 = pSVar4.Length & 0xffffffff;
				do {
					uVar3 = pSVar4[uVar6] - 0x30;
					if ((uVar3 < 9) && ((0x1bbU >> (ulong)(uVar3 & 0x1f) & 1) != 0)) {
						pSVar4[uVar6] = *(ushort *)(&UNK_011b315c /* constant table: int[] {4784207, 4522063, 5439553, 5505103} */ + ((ulong)uVar3 & 0xffff) * 2);
					}
					uVar3 = (uint)pSVar4.Length;
					uVar7 = (ulong)uVar3;
					uVar6 = uVar6 + 1;
				} while ((long)uVar6 < (long)(int)uVar3);
			}
			if ((pSVar4 == null) || (pSVar4.Length == 0)) {
				pIVar5 = string_TypeInfo.interfaceOffsets.interfaceType;
			}
			else {
				pIVar5 = func_0x0262c958(pSVar4.Length,pSVar4,0);
				iVar2 = (int)pSVar4.Length;
				puVar1 = (ushort *)0x0;
				if (iVar2 != 0) {
					puVar1 = pSVar4.m_Items;
				}
				FUN_048d2458((undefined1 *)((long)&pIVar5.name + 4),puVar1,iVar2 << 1,0);
			}
			return pIVar5;
		}
		ThrowNullReferenceException();
	}

	public static string Problem(string code)
	{
		bool bVar1;
		System_String_o *pSVar2;
		System_String_o *this;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		ulong uVar3;
		System_String_o *value;
		Il2CppClass *pIVar4;
		ulong uVar5;
		undefined4 uStack_34;

		if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_NetSession_TypeInfo,method);
		}
		pSVar2 = SunsetCourt_NetSession.CleanCode(code);
		if (pSVar2 != null) {
			if (pSVar2._stringLength < 3) {
				uStack_34 = 8;
				pSVar2 = System_Int32.ToString((int)&uStack_34);
				pSVar2 = System_String.Concat("A code has 3 to ",pSVar2," letters or numbers.");
			}
			else {
				method_00 = extraout_x1_00;
				if (*(int *)&SunsetCourt_CodeLobbies_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
					method_00 = extraout_x1_01;
				}
				this = SunsetCourt_CodeLobbies.Plain(pSVar2,method_00);
				pIVar4 = SunsetCourt_CodeLobbies_TypeInfo.interfaceOffsets.interfaceType;
				if (pIVar4 == null) goto LAB_028288e8;
				if (0 < (int)pIVar4.namespaze) {
					uVar5 = 0;
					uVar3 = (ulong)pIVar4.namespaze & 0xffffffff;
					do {
						if (this == null) goto LAB_028288e8;
						value = (&(pIVar4.byval_arg).data)[uVar5];
						bVar1 = System_String.Contains(this,value);
						if (bVar1) {
							return "That code isn't allowed. Pick another one.";
						}
						bVar1 = System_String.Contains(pSVar2,value);
						if (bVar1) {
							return "That code isn't allowed. Pick another one.";
						}
						uVar3 = (ulong)*(uint *)&pIVar4.namespaze;
						uVar5 = uVar5 + 1;
					} while ((long)uVar5 < (long)(int)*(uint *)&pIVar4.namespaze);
				}
				pSVar2 = 0x0;
			}
			return pSVar2;
		}
		LAB_028288e8:
		ThrowNullReferenceException();
	}

	public static Task<int> InUse(string code)
	{
		MethodInfo *pMVar1;
		bool bVar2;
		System_String_o *pSVar3;
		System_Threading_Tasks_Task_TResult__o *pSVar4;
		System_Threading_Tasks_Task_int__o *pSVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		long lVar6;
		Il2CppClass *x;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o SStack_88;
		SunsetCourt_NetSession__CodePlayersNow_d__114_o SStack_70;

		if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_NetSession_TypeInfo,method);
			method = extraout_x1_00;
		}
		if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_NetSession_TypeInfo,method);
			method = extraout_x1_02;
		}
		x = SunsetCourt_NetSession_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(x,null);
		if (bVar2) {
			if (*(int *)&System_Threading_Tasks_Task_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pMVar1 = Method_System_Threading_Tasks_Task_FromResult<int>__;
			lVar6 = *(long *)(Method_System_Threading_Tasks_Task_FromResult<int>__ + 0x38);
			if (lVar6 == 0) {
				func_0x02650e78(Method_System_Threading_Tasks_Task_FromResult<int>__);
				lVar6 = *(long *)(pMVar1 + 0x38);
			}
			pSVar5 = func_0x02615454(*(undefined8 *)(lVar6 + 8));
			FUN_03d884ec(pSVar5,0xffffffff,0);
			return pSVar5;
		}
		pSVar3 = SunsetCourt_NetSession.CleanCode(code);
		if (x != null) {
			SStack_70.__u__1.m_task = 0x0;
			SStack_70.__4__this = 0x0;
			SStack_70.code = 0x0;
			SStack_70.__t__builder.m_coreState.m_stateMachine = 0x0;
			SStack_70.__1__state = 0;
			SStack_70._4_4_ = 0;
			SStack_70.__t__builder.m_task = 0x0;
			SStack_70.__t__builder.m_coreState.m_defaultContextAction = 0x0;
			if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder<int>_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>.Create(&SStack_88,null);
			SStack_70.__t__builder.m_coreState.m_defaultContextAction = SStack_88.m_coreState.m_defaultContextAction;
			SStack_70.__t__builder.m_coreState.m_stateMachine = SStack_88.m_coreState.m_stateMachine;
			SStack_70.__t__builder.m_task = SStack_88.m_task;
			func_0x02614f88((ulong)&SStack_70 | 8,0);
			SStack_70.__4__this = x;
			func_0x02614f88(&SStack_70.__4__this,x);
			SStack_70.code = pSVar3;
			func_0x02614f88(&SStack_70.code,pSVar3);
			SStack_70.__1__state = -1;
			System_Runtime_CompilerServices_AsyncTaskMethodBuilder<int>.Start<NetSession_<CodePlayersNow>d__114>( ((ulong)&SStack_70 | 8),&SStack_70,null);
			pSVar4 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder<int>.get_Task( ((ulong)&SStack_70 | 8),  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<int>_get_Task__);
			return pSVar4;
		}
		ThrowNullReferenceException();
	}

	public static string Make(string code, int map, int mode)
	{
		bool bVar1;
		System_String_o *code_00;
		System_String_o *pSVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		System_String_o *pSVar3;
		Il2CppClass *this;

		if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		this = SunsetCourt_NetSession_TypeInfo.interfaceOffsets.interfaceType;
		code_00 = SunsetCourt_NetSession.CleanCode(code);
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(this,null);
		pSVar3 = "";
		if (!bVar1) {
			if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar1 = SunsetCourt_GameMaps.Live(map);
			pSVar3 = "";
			if (bVar1) {
				method_00 = extraout_x1;
				if (*(int *)&SunsetCourt_CodeLobbies_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
					method_00 = extraout_x1_00;
				}
				pSVar2 = SunsetCourt_CodeLobbies.Problem(code_00,method_00);
				pSVar3 = "";
				if (pSVar2 == null) {
					SunsetCourt_NetSession.JoinCode(this,code_00,map,mode);
					pSVar3 = code_00;
				}
			}
		}
		return pSVar3;
	}

	public static void Join(string code)
	{
		bool bVar1;
		System_String_o *pSVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		System_String_o *extraout_x1_02;
		System_String_o *extraout_x1_03;
		System_String_o *method_00;
		MethodInfo *method_01;
		Il2CppClass *this;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_98;
		SunsetCourt_NetSession__JoinCodeAsync_d__97_o SStack_80;

		if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_NetSession_TypeInfo,method);
			method = extraout_x1_00;
		}
		if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_NetSession_TypeInfo,method);
		}
		this = SunsetCourt_NetSession_TypeInfo.interfaceOffsets.interfaceType;
		pSVar2 = SunsetCourt_NetSession.CleanCode(code);
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(this,null);
		if (bVar1) {
			return;
		}
		if (pSVar2 != null) {
			if (pSVar2._stringLength == 0) {
				return;
			}
			if (this != null) {
				method_00 = pSVar2;
				if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
					method_00 = extraout_x1_03;
				}
				pSVar2 = SunsetCourt_NetSession.CleanCode(pSVar2,method_00);
				if (pSVar2 != null) {
					if ((pSVar2._stringLength != 0) && ((bVar1 = SunsetCourt_NetSession.get_IsOnline(this,method_01), !bVar1 || (bVar1 = System_String.op_Equality(this.castClass,pSVar2), !bVar1)))) {
						if (this.field_0x80 == '\0') {
							SStack_80.__u__2.m_task = 0x0;
							SStack_80.__t__builder.m_builder.m_coreState.m_stateMachine = 0x0;
							SStack_80.__1__state = 0;
							SStack_80._4_4_ = 0;
							SStack_80.__t__builder.m_builder.m_task = 0x0;
							SStack_80.__t__builder.m_builder.m_coreState.m_defaultContextAction = 0x0;
							SStack_80.code = 0x0;
							SStack_80.__4__this = 0x0;
							SStack_80.__u__1.m_task = 0x0;
							SStack_80._map_5__2 = 0;
							SStack_80._mode_5__3 = 0;
							if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Create(&SStack_98);
							SStack_80.__t__builder.m_builder.m_coreState.m_defaultContextAction = SStack_98.m_builder.m_coreState.m_defaultContextAction;
							SStack_80.__t__builder.m_builder.m_coreState.m_stateMachine = SStack_98.m_builder.m_coreState.m_stateMachine;
							SStack_80.__t__builder.m_builder.m_task = SStack_98.m_builder.m_task;
							func_0x02614f88((ulong)&SStack_80 | 8,0);
							SStack_80.__4__this = this;
							func_0x02614f88(&SStack_80.__4__this,this);
							SStack_80.code = pSVar2;
							func_0x02614f88(&SStack_80.code,pSVar2);
							SStack_80.__1__state = -1;
							System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Start<NetSession_<JoinCodeAsync>d__97>( ((ulong)&SStack_80 | 8),&SStack_80,null);
							System_Runtime_CompilerServices_AsyncTaskMethodBuilder.get_Task( ((ulong)&SStack_80 | 8));
							return;
						}
						*(System_String_o **)&this.field_0x90 = pSVar2;
						func_0x02614f88(&this.field_0x90,pSVar2);
						*(undefined4 *)&this.field_0x8c = 0xfffffffe;
					}
					return;
				}
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public static int get_Version()
	{
		if (*(int *)&SunsetCourt_CodeLobbies_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return *(int *)&SunsetCourt_CodeLobbies_TypeInfo.interfaceOffsets[1].interfaceType;
	}

	[CompilerGenerated]
	private static void set_Version(int value)
	{
		MethodInfo *extraout_x1;

		if (*(int *)&SunsetCourt_CodeLobbies_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_CodeLobbies_TypeInfo,method);
		}
		*(int *)&SunsetCourt_CodeLobbies_TypeInfo.interfaceOffsets[1].interfaceType = value;
		return;
	}

	public static List<string> get_Recent()
	{
		uint uVar1;
		bool bVar2;
		SunsetCourt_CodeLobbies_c *pSVar3;
		MethodInfo *pMVar4;
		bool bVar5;
		System_Collections_Generic_List_string__o *pSVar6;
		System_Collections_Generic_List_T__o *pSVar7;
		System_String_o *pSVar8;
		System_String_array *pSVar9;
		ulong uVar10;
		System_Object_array *pSVar11;
		ulong uVar12;

		if (*(int *)&SunsetCourt_CodeLobbies_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pSVar6 = *(System_Collections_Generic_List_string__o **) &SunsetCourt_CodeLobbies_TypeInfo.interfaceOffsets.offset;
		if (pSVar6 == null) {
			pSVar7 =  func_0x02615454(System_Collections_Generic_List<string>_TypeInfo);
			System_Collections_Generic_List<__Canon>.ctor(pSVar7,Method_System_Collections_Generic_List<string>__ctor__);
			pSVar3 = SunsetCourt_CodeLobbies_TypeInfo;
			*(System_Collections_Generic_List_T__o **) &SunsetCourt_CodeLobbies_TypeInfo.interfaceOffsets.offset = pSVar7;
			func_0x02614f88(&pSVar3.interfaceOffsets.offset,pSVar7);
			pSVar8 = UnityEngine_PlayerPrefs.GetString("Courtwork.RecentCodes","");
			if ((pSVar8 == null) || (pSVar9 = System_String.Split(pSVar8,0x2c,0), pSVar9 == null)) {
		LAB_02828fe0:
				ThrowNullReferenceException();
			}
			if (0 < (int)pSVar9.Length) {
				bVar2 = false;
				uVar12 = 0;
				uVar10 = pSVar9.Length & 0xffffffff;
				do {
					if (uVar10 <= uVar12) {
		LAB_02828fe4:
						ThrowIndexOutOfRangeException();
					}
					pSVar8 = pSVar9[uVar12];
					if (!bVar2) {
						if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar2 = true;
					}
					pSVar8 = SunsetCourt_NetSession.CleanCode(pSVar8);
					if (pSVar8 == null) goto LAB_02828fe0;
					if (0 < pSVar8._stringLength) {
						pSVar7 = *(System_Collections_Generic_List_T__o **) &SunsetCourt_CodeLobbies_TypeInfo.interfaceOffsets.offset;
						if (pSVar7 == null) goto LAB_02828fe0;
						bVar5 = System_Collections_Generic_List<__Canon>.Contains(pSVar7,pSVar8,  Method_System_Collections_Generic_List<string>_Contains__);
						pMVar4 = Method_System_Collections_Generic_List<string>_Add__;
						if (!bVar5) {
							pSVar7 = *(System_Collections_Generic_List_T__o **) &SunsetCourt_CodeLobbies_TypeInfo.interfaceOffsets.offset;
							if (pSVar7 == null) goto LAB_02828fe0;
							uVar1 = pSVar7._size;
							if ((int)uVar1 < 4) {
								pSVar11 = pSVar7._items;
								pSVar7._version = pSVar7._version + 1;
								if (pSVar11 == null) goto LAB_02828fe0;
								if (uVar1 < (uint)pSVar11.Length) {
									pSVar7._size = uVar1 + 1;
									if ((uint)pSVar11.Length <= uVar1) goto LAB_02828fe4;
									pSVar11[(int)uVar1] = pSVar8;
									func_0x02614f88(pSVar11.m_Items + (int)uVar1,pSVar8);
								}
								else {
									System_Collections_Generic_List<__Canon>.AddWithResize(pSVar7,pSVar8, *(MethodInfo_35D41F4 **)(*(long *)(pMVar4 + 0x38) + 0x58));
								}
							}
						}
					}
					uVar1 = (uint)pSVar9.Length;
					uVar10 = (ulong)uVar1;
					uVar12 = uVar12 + 1;
				} while ((long)uVar12 < (long)(int)uVar1);
			}
			pSVar6 = *(System_Collections_Generic_List_string__o **) &SunsetCourt_CodeLobbies_TypeInfo.interfaceOffsets.offset;
		}
		return pSVar6;
	}

	public static void Remember(string code)
	{
		int iVar1;
		bool bVar2;
		System_String_o *pSVar3;
		SunsetCourt_CodeLobbies_c *method_00;
		System_Collections_Generic_List_string__o *this;
		System_String_o *a;
		MethodInfo *extraout_x1;

		if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_NetSession_TypeInfo,method);
		}
		pSVar3 = SunsetCourt_NetSession.CleanCode(code);
		if (pSVar3 != null) {
			if (pSVar3._stringLength != 0) {
				method_00 = SunsetCourt_CodeLobbies_TypeInfo;
				if (*(int *)&SunsetCourt_CodeLobbies_TypeInfo.field_0xdc == 0) {
					method_00 = func_0x02615088();
				}
				this = SunsetCourt_CodeLobbies.get_Recent(method_00);
				if (this == null) goto LAB_028291f0;
				if (0 < this._size) {
					a =  System_Collections_Generic_List<__Canon>.get_Item(this,0,null);
					bVar2 = System_String.op_Equality(a,pSVar3);
					if (bVar2) {
						return;
					}
				}
				System_Collections_Generic_List<__Canon>.Remove(this,pSVar3, Method_System_Collections_Generic_List<string>_Remove__);
				System_Collections_Generic_List<__Canon>.Insert(this,0,pSVar3, Method_System_Collections_Generic_List<string>_Insert__);
				iVar1 = this._size;
				while (4 < iVar1) {
					System_Collections_Generic_List<__Canon>.RemoveAt(this,iVar1 + -1, 0x0);
					iVar1 = this._size;
				}
				pSVar3 = System_String.Join(",", this);
				UnityEngine_PlayerPrefs.SetString("Courtwork.RecentCodes",pSVar3);
				UnityEngine_PlayerPrefs.Save();
				if (*(int *)&SunsetCourt_CodeLobbies_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				iVar1 = *(int *)&SunsetCourt_CodeLobbies_TypeInfo.interfaceOffsets[1].interfaceType;
				if (*(int *)&SunsetCourt_CodeLobbies_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				*(int *)&SunsetCourt_CodeLobbies_TypeInfo.interfaceOffsets[1].interfaceType = iVar1 + 1;
			}
			return;
		}
		LAB_028291f0:
		ThrowNullReferenceException();
	}

	public static string NameHere()
	{
		int iVar1;
		System_String_o *pSVar2;
		bool bVar3;
		uint uVar4;
		System_String_o *pSVar5;
		System_String_o *pSVar6;
		Il2CppClass *pIVar7;
		Il2CppClass *pIVar8;
		Il2CppClass *pIVar9;
		long lVar10;
		System_String_o **ppSVar11;
		Il2CppClass *pIVar12;
		Il2CppClass *pIVar13;
		Il2CppClass **ppIVar14;

		if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar12 = SunsetCourt_NetSession_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_GameMaps_TypeInfo);
		}
		uVar4 = SunsetCourt_GameMaps.get_Current();
		if ((int)uVar4 < 0) {
		LAB_02829314:
			ppSVar11 = &"COURT";
		}
		else {
			lVar10 = *(long *)&SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[1].offset;
			if (lVar10 == 0) goto LAB_028293a8;
			if ((int)*(uint *)(lVar10 + 0x18) <= (int)uVar4) goto LAB_02829314;
			ppSVar11 = (System_String_o **)(lVar10 + (ulong)uVar4 * 0x58 + 0x28);
		}
		pIVar13 = *ppSVar11;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar3 = UnityEngine_Object.op_Inequality(pIVar12,null);
		pSVar5 = "CODE ";
		ppIVar14 = (Il2CppClass **)&"";
		if (bVar3) {
			if (pIVar12 == null) {
		LAB_028293a8:
				ThrowNullReferenceException();
			}
			bVar3 = SunsetCourt_NetSession.get_InPrivate(pIVar12);
			ppIVar14 = &pIVar12.castClass;
			if (!bVar3) {
				ppIVar14 = (Il2CppClass **)&"";
			}
		}
		pSVar2 = "  ·  ";
		pIVar7 = *ppIVar14;
		pIVar12 = pIVar7;
		pIVar8 = "  ·  ";
		pIVar9 = pIVar13;
		if (((((pSVar5 != null) && (pSVar5._stringLength != 0)) && (pIVar12 = pSVar5, pIVar7 != null)) && ((*(int *)&pIVar7.name != 0 && (pIVar8 = pIVar7, "  ·  " != null)))) && (("  ·  "._stringLength != 0 && ((pIVar9 = "  ·  ", pIVar13 != 0x0 && (*(int *)&pIVar13.name != 0)))))) {
			pSVar6 =  func_0x0262c958(*(int *)&pIVar7.name + pSVar5._stringLength + "  ·  "._stringLength + *(int *)&pIVar13.name);
			FUN_047d481c(pSVar6,0,pSVar5);
			FUN_047d481c(pSVar6,pSVar5._stringLength,pIVar7);
			FUN_047d481c(pSVar6,*(int *)&pIVar7.name + pSVar5._stringLength,pSVar2);
			FUN_047d481c(pSVar6,*(int *)&pIVar7.name + pSVar5._stringLength + pSVar2._stringLength, pIVar13);
			return pSVar6;
		}
		pIVar13 = pIVar8;
		pIVar7 = pIVar9;
		if ((((pIVar12 != null) && (*(int *)&pIVar12.name != 0)) && (pIVar13 = pIVar12, pIVar8 != null)) && (((*(int *)&pIVar8.name != 0 && (pIVar7 = pIVar8, pIVar9 != null)) && (*(int *)&pIVar9.name != 0)))) {
			pSVar5 =  func_0x0262c958(*(int *)&pIVar8.name + *(int *)&pIVar12.name + *(int *)&pIVar9.name);
			FUN_047d481c(pSVar5,0,pIVar12);
			FUN_047d481c(pSVar5,*(undefined4 *)&pIVar12.name,pIVar8);
			FUN_047d481c(pSVar5,*(int *)&pIVar8.name + *(int *)&pIVar12.name,pIVar9);
			return pSVar5;
		}
		if ((pIVar13 == null) || (iVar1 = *(int *)&pIVar13.name, iVar1 == 0)) {
			if ((pIVar7 == null) || (pIVar13 = pIVar7, *(int *)&pIVar7.name == 0)) {
				pIVar13 = string_TypeInfo.interfaceOffsets.interfaceType;
			}
		}
		else if ((pIVar7 != null) && (*(int *)&pIVar7.name != 0)) {
			pIVar12 = func_0x0262c958(*(int *)&pIVar7.name + iVar1);
			FUN_047d481c(pIVar12,0,pIVar13);
			FUN_047d481c(pIVar12,iVar1,pIVar7);
			pIVar13 = pIVar12;
		}
		return pIVar13;
	}

	private static void .cctor()
	{
		long lVar1;
		undefined8 *puVar2;

		lVar1 = func_0x02614ff8(string___TypeInfo,0x35);
		if (lVar1 != 0) {
			if (*(int *)(lVar1 + 0x18) != 0) {
				puVar2 = (undefined8 *)(lVar1 + 0x20);
				*puVar2 = "FUCK";
				if (iRam00000000065d2fc8 != 0) {
					func_0x027089a0(1L << ((ulong)puVar2 >> 0xc & 0x3f), ((ulong)puVar2 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
				}
				return;
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}
}

