// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private sealed class VoiceChat.Voice3D // TypeDefIndex: 2428
{
	// Fields
	public GameObject go; // 0x10
	public AudioSource src; // 0x18
	public AudioLowPassFilter lowPass; // 0x20
	public bool squad; // 0x28
	public float retryAt; // 0x2C

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
public enum VoiceChat.State // TypeDefIndex: 2429
{
	// Fields
	public int value__; // 0x0
	public const VoiceChat.State Off = 0;
	public const VoiceChat.State Starting = 1;
	public const VoiceChat.State Ready = 2;
	public const VoiceChat.State Failed = 3;
}

// Namespace: 
private class VoiceChat.Speech // TypeDefIndex: 2430
{
	// Fields
	public bool on; // 0x10
	public bool busy; // 0x11
	public int fails; // 0x14
	public float retryAt; // 0x18
	public float checkAt; // 0x1C
	public string why; // 0x20

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private struct VoiceChat.<EnsureLogin>d__92 : IAsyncStateMachine // TypeDefIndex: 2431
{
	// Fields
	public int <>1__state; // 0x0
	public AsyncTaskMethodBuilder<bool> <>t__builder; // 0x8
	public VoiceChat <>4__this; // 0x20
	private TaskAwaiter <>u__1; // 0x28

	// Methods

	private void MoveNext()
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		System_Action_T__o *pSVar4;
		Unity_Services_Vivox_VivoxConfigurationOptions_o *__this_00;
		Unity_Services_Vivox_LoginOptions_o *__this_01;
		System_String_o *pSVar5;
		System_Collections_Generic_List_T__o *__this_02;
		System_Threading_Tasks_Task_o *pSVar6;
		long *plVar7;
		undefined8 *puVar8;
		MethodInfo *extraout_x1;
		System_Object_array *pSVar9;
		Il2CppImage *pIVar10;
		long lVar11;
		ulong uVar12;
		int *piVar13;
		SunsetCourt_VoiceChat_o *__this_03;
		Il2CppClass *pIVar14;
		System_Runtime_CompilerServices_TaskAwaiter_o SStack_58;

		uVar1 = this.__1__state;
		__this_03 = this.__4__this;
		SStack_58.m_task = 0x0;
		if (1 < uVar1) {
			SunsetCourt_VoiceChat.RequestMic(__this_03,method);
		}
		if (uVar1 == 0) {
			SStack_58.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
		LAB_028867b4:
			System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_58);
			pIVar14 = Unity_Services_Vivox_VivoxService_TypeInfo.interfaceOffsets.interfaceType;
			pIVar10 = pIVar14.image;
			uVar12 = (ulong)*(ushort *)(pIVar10 + 0x126);
			if (uVar12 != 0) {
				piVar13 = (int *)(*(long *)(pIVar10 + 0x90) + 8);
				do {
					if (*(Unity_Services_Vivox_IVivoxService_c **)(piVar13 + -2) == Unity_Services_Vivox_IVivoxService_TypeInfo) {
						pIVar10 = pIVar10 + (long)(*piVar13 + 0x2b) * 0x10 + 0x130;
						goto LAB_02886860;
					}
					uVar12 = uVar12 - 1;
					piVar13 = piVar13 + 4;
				} while (uVar12 != 0);
			}
			pIVar10 = (Il2CppImage *) func_0x0265150c(pIVar14,Unity_Services_Vivox_IVivoxService_TypeInfo,0x2b);
		LAB_02886860:
			plVar7 = (long *)(**(code **)pIVar10)(pIVar14,*(undefined8 *)(pIVar10 + 8));
			lVar11 = *plVar7;
			uVar12 = (ulong)*(ushort *)(lVar11 + 0x126);
			if (uVar12 != 0) {
				piVar13 = (int *)(*(long *)(lVar11 + 0x90) + 8);
				do {
					if (*(Unity_Services_Vivox_IVivoxGlobalAudioSettings_c **)(piVar13 + -2) == Unity_Services_Vivox_IVivoxGlobalAudioSettings_TypeInfo) {
						puVar8 = (undefined8 *)(lVar11 + (long)(*piVar13 + 9) * 0x10 + 0x130);
						goto LAB_028868cc;
					}
					uVar12 = uVar12 - 1;
					piVar13 = piVar13 + 4;
				} while (uVar12 != 0);
			}
			puVar8 = (undefined8 *) func_0x0265150c(plVar7,Unity_Services_Vivox_IVivoxGlobalAudioSettings_TypeInfo,9);
		LAB_028868cc:
			(*(code *)*puVar8)(plVar7,0,puVar8[1]);
			lVar11 = *plVar7;
			uVar12 = (ulong)*(ushort *)(lVar11 + 0x126);
			if (uVar12 != 0) {
				piVar13 = (int *)(*(long *)(lVar11 + 0x90) + 8);
				do {
					if (*(Unity_Services_Vivox_IVivoxGlobalAudioSettings_c **)(piVar13 + -2) == Unity_Services_Vivox_IVivoxGlobalAudioSettings_TypeInfo) {
						puVar8 = (undefined8 *)(lVar11 + (long)(*piVar13 + 3) * 0x10 + 0x130);
						goto LAB_0288692c;
					}
					uVar12 = uVar12 - 1;
					piVar13 = piVar13 + 4;
				} while (uVar12 != 0);
			}
			puVar8 = (undefined8 *) func_0x0265150c(plVar7,Unity_Services_Vivox_IVivoxGlobalAudioSettings_TypeInfo,3);
		LAB_0288692c:
			(*(code *)*puVar8)(plVar7,0,puVar8[1]);
			pIVar14 = Unity_Services_Vivox_VivoxService_TypeInfo.interfaceOffsets.interfaceType;
			pSVar4 = func_0x02615454(System_Action<VivoxParticipant>_TypeInfo);
			System_Action<__Canon>.ctor(pSVar4,__this_03,(longlong)Method_SunsetCourt_VoiceChat_OnAdded__, 0x0);
			pIVar10 = pIVar14.image;
			uVar12 = (ulong)*(ushort *)(pIVar10 + 0x126);
			if (uVar12 != 0) {
				piVar13 = (int *)(*(long *)(pIVar10 + 0x90) + 8);
				do {
					if (*(Unity_Services_Vivox_IVivoxService_c **)(piVar13 + -2) == Unity_Services_Vivox_IVivoxService_TypeInfo) {
						pIVar10 = pIVar10 + (long)(*piVar13 + 0x1a) * 0x10 + 0x130;
						goto LAB_028869f0;
					}
					uVar12 = uVar12 - 1;
					piVar13 = piVar13 + 4;
				} while (uVar12 != 0);
			}
			pIVar10 = (Il2CppImage *) func_0x0265150c(pIVar14,Unity_Services_Vivox_IVivoxService_TypeInfo,0x1a);
		LAB_028869f0:
			(**(code **)pIVar10)(pIVar14,pSVar4,*(undefined8 *)(pIVar10 + 8));
			pIVar14 = Unity_Services_Vivox_VivoxService_TypeInfo.interfaceOffsets.interfaceType;
			pSVar4 = func_0x02615454(System_Action<VivoxParticipant>_TypeInfo);
			System_Action<__Canon>.ctor(pSVar4,__this_03,(longlong)Method_SunsetCourt_VoiceChat_OnRemoved__, 0x0);
			pIVar10 = pIVar14.image;
			uVar12 = (ulong)*(ushort *)(pIVar10 + 0x126);
			if (uVar12 != 0) {
				piVar13 = (int *)(*(long *)(pIVar10 + 0x90) + 8);
				do {
					if (*(Unity_Services_Vivox_IVivoxService_c **)(piVar13 + -2) == Unity_Services_Vivox_IVivoxService_TypeInfo) {
						pIVar10 = pIVar10 + (long)(*piVar13 + 0x1c) * 0x10 + 0x130;
						goto LAB_02886aa0;
					}
					uVar12 = uVar12 - 1;
					piVar13 = piVar13 + 4;
				} while (uVar12 != 0);
			}
			pIVar10 = (Il2CppImage *) func_0x0265150c(pIVar14,Unity_Services_Vivox_IVivoxService_TypeInfo,0x1c);
		LAB_02886aa0:
			(**(code **)pIVar10)(pIVar14,pSVar4,*(undefined8 *)(pIVar10 + 8));
			pIVar14 = Unity_Services_Vivox_VivoxService_TypeInfo.interfaceOffsets.interfaceType;
			pSVar4 = func_0x02615454(System_Action<string>_TypeInfo);
			System_Action<__Canon>.ctor(pSVar4,__this_03, (longlong)Method_SunsetCourt_VoiceChat_OnChannelJoined__,null);
			pIVar10 = pIVar14.image;
			uVar12 = (ulong)*(ushort *)(pIVar10 + 0x126);
			if (uVar12 != 0) {
				piVar13 = (int *)(*(long *)(pIVar10 + 0x90) + 8);
				do {
					if (*(Unity_Services_Vivox_IVivoxService_c **)(piVar13 + -2) == Unity_Services_Vivox_IVivoxService_TypeInfo) {
						pIVar10 = pIVar10 + (long)(*piVar13 + 0x16) * 0x10 + 0x130;
						goto LAB_02886b58;
					}
					uVar12 = uVar12 - 1;
					piVar13 = piVar13 + 4;
				} while (uVar12 != 0);
			}
			pIVar10 = (Il2CppImage *) func_0x0265150c(pIVar14,Unity_Services_Vivox_IVivoxService_TypeInfo,0x16);
		LAB_02886b58:
			(**(code **)pIVar10)(pIVar14,pSVar4,*(undefined8 *)(pIVar10 + 8));
			if (__this_03.transcriptHooked == false) {
				pIVar14 = Unity_Services_Vivox_VivoxService_TypeInfo.interfaceOffsets.interfaceType;
				pSVar4 = func_0x02615454(System_Action<VivoxMessage>_TypeInfo);
				System_Action<__Canon>.ctor(pSVar4,0x0, (longlong)Method_SunsetCourt_VoiceModeration_OnTranscript__, 0x0);
				pIVar10 = pIVar14.image;
				uVar12 = (ulong)*(ushort *)(pIVar10 + 0x126);
				if (uVar12 != 0) {
					piVar13 = (int *)(*(long *)(pIVar10 + 0x90) + 8);
					do {
						if (*(Unity_Services_Vivox_IVivoxService_c **)(piVar13 + -2) == Unity_Services_Vivox_IVivoxService_TypeInfo) {
							pIVar10 = pIVar10 + (long)(*piVar13 + 0x2e) * 0x10 + 0x130;
							goto LAB_02886cf4;
						}
						uVar12 = uVar12 - 1;
						piVar13 = piVar13 + 4;
					} while (uVar12 != 0);
				}
				pIVar10 = (Il2CppImage *) func_0x0265150c(pIVar14,Unity_Services_Vivox_IVivoxService_TypeInfo,0x2e);
		LAB_02886cf4:
				(**(code **)pIVar10)(pIVar14,pSVar4,*(undefined8 *)(pIVar10 + 8));
				__this_03.transcriptHooked = true;
			}
			__this_03.initialized = true;
		LAB_02886d14:
			pIVar14 = Unity_Services_Vivox_VivoxService_TypeInfo.interfaceOffsets.interfaceType;
			pIVar10 = pIVar14.image;
			uVar12 = (ulong)*(ushort *)(pIVar10 + 0x126);
			if (uVar12 != 0) {
				piVar13 = (int *)(*(long *)(pIVar10 + 0x90) + 8);
				do {
					if (*(Unity_Services_Vivox_IVivoxService_c **)(piVar13 + -2) == Unity_Services_Vivox_IVivoxService_TypeInfo) {
						pIVar10 = pIVar10 + (long)(*piVar13 + 0x2c) * 0x10 + 0x130;
						goto LAB_02886d9c;
					}
					uVar12 = uVar12 - 1;
					piVar13 = piVar13 + 4;
				} while (uVar12 != 0);
			}
			pIVar10 = (Il2CppImage *) func_0x0265150c(pIVar14,Unity_Services_Vivox_IVivoxService_TypeInfo,0x2c);
		LAB_02886d9c:
			uVar12 = (**(code **)pIVar10)(pIVar14,*(undefined8 *)(pIVar10 + 8));
			if ((uVar12 & 1) != 0) goto LAB_028871b4;
			pIVar14 = Unity_Services_Vivox_VivoxService_TypeInfo.interfaceOffsets.interfaceType;
			__this_01 =  func_0x02615454(Unity_Services_Vivox_LoginOptions_TypeInfo);
			Unity_Services_Vivox_LoginOptions.ctor(__this_01);
			if (*(int *)&SunsetCourt_PlayerProfile_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pSVar5 = SunsetCourt_PlayerProfile.get_Name();
			*(System_String_o **)(__this_01 + 0x18) = pSVar5;
			func_0x02614f88();
			__this_01[0x20] = (Unity_Services_Vivox_LoginOptions_o)0x0;
			*(undefined4 *)(__this_01 + 0x30) = 5;
			__this_02 =  func_0x02615454(System_Collections_Generic_List<string>_TypeInfo);
			System_Collections_Generic_List<__Canon>.ctor(__this_02, Method_System_Collections_Generic_List<string>__ctor__);
			pSVar5 = "en";
			pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
			if (__this_02 == null) {
		LAB_028872ec:
				ThrowNullReferenceException();
			}
			pSVar9 = __this_02._items;
			__this_02._version = __this_02._version + 1;
			if (pSVar9 == null) goto LAB_028872ec;
			uVar1 = __this_02._size;
			if (uVar1 < (uint)pSVar9.Length) {
				__this_02._size = uVar1 + 1;
				pSVar9[(int)uVar1] = pSVar5;
				func_0x02614f88();
			}
			else {
				System_Collections_Generic_List<__Canon>.AddWithResize(__this_02,pSVar5, *(MethodInfo_35D41F4 **)(*(long *)(pMVar2 + 0x38) + 0x58));
			}
			*(System_Collections_Generic_List_T__o **)(__this_01 + 0x38) = __this_02;
			func_0x02614f88(__this_01 + 0x38,__this_02);
			if (pIVar14 == null) goto LAB_028872ec;
			pIVar10 = pIVar14.image;
			uVar12 = (ulong)*(ushort *)(pIVar10 + 0x126);
			if (uVar12 != 0) {
				piVar13 = (int *)(*(long *)(pIVar10 + 0x90) + 8);
				do {
					if (*(Unity_Services_Vivox_IVivoxService_c **)(piVar13 + -2) == Unity_Services_Vivox_IVivoxService_TypeInfo) {
						pIVar10 = pIVar10 + (long)(*piVar13 + 0x44) * 0x10 + 0x130;
						goto LAB_02886f2c;
					}
					uVar12 = uVar12 - 1;
					piVar13 = piVar13 + 4;
				} while (uVar12 != 0);
			}
			pIVar10 = (Il2CppImage *) func_0x0265150c(pIVar14,Unity_Services_Vivox_IVivoxService_TypeInfo,0x44);
		LAB_02886f2c:
			pSVar6 =  (**(code **)pIVar10)(pIVar14,__this_01,*(undefined8 *)(pIVar10 + 8));
			SStack_58 = System_Threading_Tasks_Task.GetAwaiter(pSVar6);
			bVar3 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_58);
			if (!bVar3) {
				this.__1__state = 1;
				(this.__u__1).m_task = SStack_58.m_task;
				func_0x02614f88(&this.__u__1,0);
				if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter,_VoiceChat_<EnsureLogin>d__92>(&this.__t__builder,&SStack_58,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_VoiceChat_<EnsureLogin>d__92>__);
				return;
			}
		}
		else {
			if (uVar1 != 1) {
				if (__this_03.initialized == false) {
					__this_03._StatusText_k__BackingField = "STARTING VOICE";
					__this_03._Status_k__BackingField = 1;
					func_0x02614f88();
					pIVar14 = Unity_Services_Vivox_VivoxService_TypeInfo.interfaceOffsets.interfaceType;
					__this_00 =  func_0x02615454(Unity_Services_Vivox_VivoxConfigurationOptions_TypeInfo);
					Unity_Services_Vivox_VivoxConfigurationOptions.ctor(__this_00);
					Unity_Services_Vivox_VivoxConfigurationOptions.set_DynamicVoiceProcessingSwitching(__this_00,false);
					Unity_Services_Vivox_VivoxConfigurationOptions.set_MobileRecordingConflictAvoidance(__this_00,false);
					pIVar10 = pIVar14.image;
					uVar12 = (ulong)*(ushort *)(pIVar10 + 0x126);
					if (uVar12 != 0) {
						piVar13 = (int *)(*(long *)(pIVar10 + 0x90) + 8);
						do {
							if (*(Unity_Services_Vivox_IVivoxService_c **)(piVar13 + -2) == Unity_Services_Vivox_IVivoxService_TypeInfo) {
								pIVar10 = pIVar10 + (long)(*piVar13 + 0x42) * 0x10 + 0x130;
								goto LAB_0288726c;
							}
							uVar12 = uVar12 - 1;
							piVar13 = piVar13 + 4;
						} while (uVar12 != 0);
					}
					pIVar10 = (Il2CppImage *) func_0x0265150c(pIVar14,Unity_Services_Vivox_IVivoxService_TypeInfo,0x42);
		LAB_0288726c:
					pSVar6 =  (**(code **)pIVar10)(pIVar14,__this_00,*(undefined8 *)(pIVar10 + 8));
					SStack_58 = System_Threading_Tasks_Task.GetAwaiter(pSVar6);
					bVar3 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_58);
					if (!bVar3) {
						this.__1__state = 0;
						(this.__u__1).m_task = SStack_58.m_task;
						func_0x02614f88(&this.__u__1,0);
						if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo. field_0xdc == 0) {
							func_0x02615088();
						}
						System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.AwaitUnsafeOnCompleted<TaskAwaiter,_VoiceChat_<EnsureLogin>d__92>(&this.__t__builder,&SStack_58,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_AwaitUnsafeOnCompleted<TaskAwaiter,_VoiceChat_<EnsureLogin>d__92>__);
						return;
					}
					goto LAB_028867b4;
				}
				goto LAB_02886d14;
			}
			SStack_58.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
		}
		System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_58);
		pIVar14 = Unity_Services_Vivox_VivoxService_TypeInfo.interfaceOffsets.interfaceType;
		pIVar10 = pIVar14.image;
		uVar12 = (ulong)*(ushort *)(pIVar10 + 0x126);
		if (uVar12 != 0) {
			piVar13 = (int *)(*(long *)(pIVar10 + 0x90) + 8);
			do {
				if (*(Unity_Services_Vivox_IVivoxService_c **)(piVar13 + -2) == Unity_Services_Vivox_IVivoxService_TypeInfo) {
					pIVar10 = pIVar10 + (long)(*piVar13 + 0x4b) * 0x10 + 0x130;
					goto LAB_02886ff0;
				}
				uVar12 = uVar12 - 1;
				piVar13 = piVar13 + 4;
			} while (uVar12 != 0);
		}
		pIVar10 = (Il2CppImage *)func_0x0265150c(pIVar14,Unity_Services_Vivox_IVivoxService_TypeInfo,0x4b);
		LAB_02886ff0:
		(**(code **)pIVar10)(pIVar14,*(undefined8 *)(pIVar10 + 8));
		pIVar14 = Unity_Services_Vivox_VivoxService_TypeInfo.interfaceOffsets.interfaceType;
		pIVar10 = pIVar14.image;
		uVar12 = (ulong)*(ushort *)(pIVar10 + 0x126);
		if (uVar12 != 0) {
			piVar13 = (int *)(*(long *)(pIVar10 + 0x90) + 8);
			do {
				if (*(Unity_Services_Vivox_IVivoxService_c **)(piVar13 + -2) == Unity_Services_Vivox_IVivoxService_TypeInfo) {
					pIVar10 = pIVar10 + (long)(*piVar13 + 0x2b) * 0x10 + 0x130;
					goto LAB_02887078;
				}
				uVar12 = uVar12 - 1;
				piVar13 = piVar13 + 4;
			} while (uVar12 != 0);
		}
		pIVar10 = (Il2CppImage *)func_0x0265150c(pIVar14,Unity_Services_Vivox_IVivoxService_TypeInfo,0x2b);
		LAB_02887078:
		plVar7 = (long *)(**(code **)pIVar10)(pIVar14,*(undefined8 *)(pIVar10 + 8));
		lVar11 = *plVar7;
		uVar12 = (ulong)*(ushort *)(lVar11 + 0x126);
		if (uVar12 != 0) {
			piVar13 = (int *)(*(long *)(lVar11 + 0x90) + 8);
			do {
				if (*(Unity_Services_Vivox_IVivoxGlobalAudioSettings_c **)(piVar13 + -2) == Unity_Services_Vivox_IVivoxGlobalAudioSettings_TypeInfo) {
					puVar8 = (undefined8 *)(lVar11 + (long)(*piVar13 + 1) * 0x10 + 0x130);
					goto LAB_028870e4;
				}
				uVar12 = uVar12 - 1;
				piVar13 = piVar13 + 4;
			} while (uVar12 != 0);
		}
		puVar8 = (undefined8 *) func_0x0265150c(plVar7,Unity_Services_Vivox_IVivoxGlobalAudioSettings_TypeInfo,1);
		LAB_028870e4:
		(*(code *)*puVar8)(plVar7,1,puVar8[1]);
		lVar11 = *plVar7;
		uVar12 = (ulong)*(ushort *)(lVar11 + 0x126);
		if (uVar12 != 0) {
			piVar13 = (int *)(*(long *)(lVar11 + 0x90) + 8);
			do {
				if (*(Unity_Services_Vivox_IVivoxGlobalAudioSettings_c **)(piVar13 + -2) == Unity_Services_Vivox_IVivoxGlobalAudioSettings_TypeInfo) {
					puVar8 = (undefined8 *)(lVar11 + (long)(*piVar13 + 7) * 0x10 + 0x130);
					goto LAB_02887144;
				}
				uVar12 = uVar12 - 1;
				piVar13 = piVar13 + 4;
			} while (uVar12 != 0);
		}
		puVar8 = (undefined8 *) func_0x0265150c(plVar7,Unity_Services_Vivox_IVivoxGlobalAudioSettings_TypeInfo,7);
		LAB_02887144:
		(*(code *)*puVar8)(plVar7,1,puVar8[1]);
		lVar11 = *plVar7;
		uVar12 = (ulong)*(ushort *)(lVar11 + 0x126);
		if (uVar12 != 0) {
			piVar13 = (int *)(*(long *)(lVar11 + 0x90) + 8);
			do {
				if (*(Unity_Services_Vivox_IVivoxGlobalAudioSettings_c **)(piVar13 + -2) == Unity_Services_Vivox_IVivoxGlobalAudioSettings_TypeInfo) {
					puVar8 = (undefined8 *)(lVar11 + (long)(*piVar13 + 0xf) * 0x10 + 0x130);
					goto LAB_028871a4;
				}
				uVar12 = uVar12 - 1;
				piVar13 = piVar13 + 4;
			} while (uVar12 != 0);
		}
		puVar8 = (undefined8 *) func_0x0265150c(plVar7,Unity_Services_Vivox_IVivoxGlobalAudioSettings_TypeInfo,0xf);
		LAB_028871a4:
		(*(code *)*puVar8)(plVar7,1,puVar8[1]);
		LAB_028871b4:
		this.__1__state = -2;
		if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.SetResult(&this.__t__builder,true,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_SetResult__);
		return;
	}

	[DebuggerHidden]
	private void SetStateMachine(IAsyncStateMachine stateMachine)
	{
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_bool__o *pSVar1;
		undefined8 uVar2;
		undefined8 uVar3;
		System_String_o *message;
		System_InvalidOperationException_o *__this_00;

		if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pSVar1 = &this.__t__builder;
		if (stateMachine != null) {
			if ((pSVar1.m_coreState).m_stateMachine == null) {
				(pSVar1.m_coreState).m_stateMachine = stateMachine;
				if (iRam00000000065d2fc8 != 0) {
					func_0x027089a0(1L << ((ulong)pSVar1 >> 0xc & 0x3f), ((ulong)pSVar1 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
				}
				return;
			}
			uVar3 = func_0x02614fe8(&"The builder was not properly initialized.",stateMachine,0);
			message = FUN_048e6f1c(uVar3,0);
			func_0x02614fe8(&System_InvalidOperationException_TypeInfo);
			__this_00 = func_0x02615454();
			System_InvalidOperationException.ctor(__this_00,message);
			uVar3 = func_0x02614fe8(& Method_System_Runtime_CompilerServices_AsyncMethodBuilderCore_SetStateMachine__);
			FUN_02615078(__this_00,uVar3);
		}
		func_0x02614fe8(&System_ArgumentNullException_TypeInfo,0,0);
		uVar3 = func_0x02615454();
		uVar2 = func_0x02614fe8(&"stateMachine");
		FUN_048761ac(uVar3,uVar2,0);
		uVar2 = func_0x02614fe8(& Method_System_Runtime_CompilerServices_AsyncMethodBuilderCore_SetStateMachine__);
		FUN_02615078(uVar3,uVar2);
	}
}

// Namespace: 
[CompilerGenerated]
private struct VoiceChat.<LeaveLobby>d__67 : IAsyncStateMachine // TypeDefIndex: 2432
{
	// Fields
	public int <>1__state; // 0x0
	public AsyncTaskMethodBuilder <>t__builder; // 0x8
	public VoiceChat <>4__this; // 0x20
	private TaskAwaiter <>u__1; // 0x28

	// Methods

	private void MoveNext()
	{
		bool bVar1;
		System_Threading_Tasks_Task_o *pSVar2;
		MethodInfo *method_00;
		MethodInfo *method_01;
		SunsetCourt_VoiceChat_o *__this_00;
		undefined1 auVar3 [16];
		System_Runtime_CompilerServices_TaskAwaiter_o SStack_28;

		auVar3._8_8_ = method;
		auVar3._0_8_ = this;
		__this_00 = this.__4__this;
		SStack_28.m_task = 0x0;
		if (this.__1__state == 0) {
			SStack_28.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
		}
		else {
			if (this.__1__state == 1) {
				SStack_28.m_task = (this.__u__1).m_task;
				(this.__u__1).m_task = 0x0;
				this.__1__state = -1;
				goto LAB_028879d4;
			}
			if (__this_00 == null) {
				ThrowNullReferenceException(auVar3._0_8_,auVar3._8_8_);
			}
			__this_00.wantChannel = 0x0;
			func_0x02614f88(&__this_00.wantChannel,0);
			__this_00.wantSquad = 0x0;
			func_0x02614f88(&__this_00.wantSquad,0);
			pSVar2 = SunsetCourt_VoiceChat.SyncSquad(__this_00,method_00);
			SStack_28 = System_Threading_Tasks_Task.GetAwaiter(pSVar2);
			bVar1 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_28);
			if (!bVar1) {
				this.__1__state = 0;
				(this.__u__1).m_task = SStack_28.m_task;
				func_0x02614f88(&this.__u__1,0);
				if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo.field_0xdc == 0)
				{
					func_0x02615088();
				}
				System_Runtime_CompilerServices_AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter,_VoiceChat_<LeaveLobby>d__67>(&this.__t__builder,&SStack_28,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_VoiceChat_<LeaveLobby>d__67>__);
				return;
			}
		}
		System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_28);
		pSVar2 = SunsetCourt_VoiceChat.Sync(__this_00,method_01);
		SStack_28 = System_Threading_Tasks_Task.GetAwaiter(pSVar2);
		bVar1 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_28);
		if (!bVar1) {
			this.__1__state = 1;
			(this.__u__1).m_task = SStack_28.m_task;
			func_0x02614f88(&this.__u__1,0);
			if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			System_Runtime_CompilerServices_AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter,_VoiceChat_<LeaveLobby>d__67>(&this.__t__builder,&SStack_28,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_VoiceChat_<LeaveLobby>d__67>__);
			return;
		}
		LAB_028879d4:
		System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_28);
		this.__1__state = -2;
		if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.SetResult(&this.__t__builder);
		return;
	}

	[DebuggerHidden]
	private void SetStateMachine(IAsyncStateMachine stateMachine)
	{
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *pSVar1;
		undefined8 uVar2;
		undefined8 uVar3;
		System_String_o *message;
		System_InvalidOperationException_o *__this_00;

		if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pSVar1 = &this.__t__builder;
		if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder<VoidTaskResult>_TypeInfo. field_0xdc == 0) {
			func_0x02615088();
		}
		if (stateMachine != null) {
			if ((pSVar1.m_builder).m_coreState.m_stateMachine == null) {
				(pSVar1.m_builder).m_coreState.m_stateMachine = stateMachine;
				if (iRam00000000065d2fc8 != 0) {
					func_0x027089a0(1L << ((ulong)pSVar1 >> 0xc & 0x3f), ((ulong)pSVar1 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
				}
				return;
			}
			uVar3 = func_0x02614fe8(&"The builder was not properly initialized.",stateMachine,0);
			message = FUN_048e6f1c(uVar3,0);
			func_0x02614fe8(&System_InvalidOperationException_TypeInfo);
			__this_00 = func_0x02615454();
			System_InvalidOperationException.ctor(__this_00,message);
			uVar3 = func_0x02614fe8(& Method_System_Runtime_CompilerServices_AsyncMethodBuilderCore_SetStateMachine__);
			FUN_02615078(__this_00,uVar3);
		}
		func_0x02614fe8(&System_ArgumentNullException_TypeInfo,0,0);
		uVar3 = func_0x02615454();
		uVar2 = func_0x02614fe8(&"stateMachine");
		FUN_048761ac(uVar3,uVar2,0);
		uVar2 = func_0x02614fe8(& Method_System_Runtime_CompilerServices_AsyncMethodBuilderCore_SetStateMachine__);
		FUN_02615078(uVar3,uVar2);
	}
}

// Namespace: 
[CompilerGenerated]
private struct VoiceChat.<NextMic>d__102 : IAsyncStateMachine // TypeDefIndex: 2433
{
	// Fields
	public int <>1__state; // 0x0
	public AsyncVoidMethodBuilder <>t__builder; // 0x8
	public VoiceChat <>4__this; // 0x28
	private TaskAwaiter <>u__1; // 0x30

	// Methods

	private void MoveNext()
	{
		bool bVar1;
		int iVar2;
		int iVar3;
		System_Collections_ObjectModel_ReadOnlyCollection_T__o *__this_00;
		System___Canon_o *pSVar4;
		System___Canon_o *pSVar5;
		System_Threading_Tasks_Task_o *__this_01;
		Il2CppImage *pIVar6;
		ulong uVar7;
		int *piVar8;
		Il2CppClass *pIVar9;
		int iVar10;
		undefined1 auVar11 [16];
		System_Runtime_CompilerServices_TaskAwaiter_o SStack_68;

		auVar11._8_8_ = method;
		auVar11._0_8_ = this;
		SStack_68.m_task = 0x0;
		if (this.__1__state == 0) {
			SStack_68.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
		}
		else {
			if (this.__4__this == null) {
				ThrowNullReferenceException(auVar11._0_8_,auVar11._8_8_);
			}
			if (this.__4__this.initialized == false) goto LAB_0288805c;
			pIVar9 = Unity_Services_Vivox_VivoxService_TypeInfo.interfaceOffsets.interfaceType;
			if (pIVar9 == null) {
				ThrowNullReferenceException(auVar11._0_8_,auVar11._8_8_);
			}
			pIVar6 = pIVar9.image;
			uVar7 = (ulong)*(ushort *)(pIVar6 + 0x126);
			if (uVar7 != 0) {
				piVar8 = (int *)(*(long *)(pIVar6 + 0x90) + 8);
				do {
					if (*(Unity_Services_Vivox_IVivoxService_c **)(piVar8 + -2) == Unity_Services_Vivox_IVivoxService_TypeInfo) {
						pIVar6 = pIVar6 + (long)(*piVar8 + 0x35) * 0x10 + 0x130;
						goto LAB_02887d6c;
					}
					uVar7 = uVar7 - 1;
					piVar8 = piVar8 + 4;
				} while (uVar7 != 0);
			}
			pIVar6 = (Il2CppImage *)func_0x0265150c(pIVar9,Unity_Services_Vivox_IVivoxService_TypeInfo,0x35);
		LAB_02887d6c:
			__this_00 =  (**(code **)pIVar6)(pIVar9,*(undefined8 *)(pIVar6 + 8));
			if ((__this_00 == null) || (iVar2 = System_Collections_ObjectModel_ReadOnlyCollection<__Canon>.get_Count(__this_00,  Method_System_Collections_ObjectModel_ReadOnlyCollection<VivoxInputDevice>_get_Count__), iVar2 < 2)) goto LAB_0288805c;
			iVar10 = 0;
			for (iVar2 = 0; iVar3 = System_Collections_ObjectModel_ReadOnlyCollection<__Canon>.get_Count(__this_00,  Method_System_Collections_ObjectModel_ReadOnlyCollection<VivoxInputDevice>_get_Count__), iVar2 < iVar3; iVar2 = iVar2 + 1) {
				pSVar4 = System_Collections_ObjectModel_ReadOnlyCollection<__Canon>.get_Item(__this_00,iVar2,  Method_System_Collections_ObjectModel_ReadOnlyCollection<VivoxInputDevice>_get_Item__);
				pIVar9 = Unity_Services_Vivox_VivoxService_TypeInfo.interfaceOffsets.interfaceType;
				pIVar6 = pIVar9.image;
				uVar7 = (ulong)*(ushort *)(pIVar6 + 0x126);
				if (uVar7 != 0) {
					piVar8 = (int *)(*(long *)(pIVar6 + 0x90) + 8);
					do {
						if (*(Unity_Services_Vivox_IVivoxService_c **)(piVar8 + -2) == Unity_Services_Vivox_IVivoxService_TypeInfo) {
							pIVar6 = pIVar6 + (long)(*piVar8 + 0x37) * 0x10 + 0x130;
							goto LAB_02887e4c;
						}
						uVar7 = uVar7 - 1;
						piVar8 = piVar8 + 4;
					} while (uVar7 != 0);
				}
				pIVar6 = (Il2CppImage *) func_0x0265150c(pIVar9,Unity_Services_Vivox_IVivoxService_TypeInfo,0x37);
		LAB_02887e4c:
				pSVar5 = (**(code **)pIVar6)(pIVar9,*(undefined8 *)(pIVar6 + 8));
				iVar3 = iVar2;
				if (pSVar4 != pSVar5) {
					iVar3 = iVar10;
				}
				iVar10 = iVar3;
			}
			pIVar9 = Unity_Services_Vivox_VivoxService_TypeInfo.interfaceOffsets.interfaceType;
			iVar3 = System_Collections_ObjectModel_ReadOnlyCollection<__Canon>.get_Count(__this_00,  Method_System_Collections_ObjectModel_ReadOnlyCollection<VivoxInputDevice>_get_Count__);
			iVar2 = 0;
			if (iVar3 != 0) {
				iVar2 = (iVar10 + 1) / iVar3;
			}
			pSVar4 = System_Collections_ObjectModel_ReadOnlyCollection<__Canon>.get_Item(__this_00,(iVar10 + 1) - iVar2 * iVar3,  Method_System_Collections_ObjectModel_ReadOnlyCollection<VivoxInputDevice>_get_Item__);
			pIVar6 = pIVar9.image;
			uVar7 = (ulong)*(ushort *)(pIVar6 + 0x126);
			if (uVar7 != 0) {
				piVar8 = (int *)(*(long *)(pIVar6 + 0x90) + 8);
				do {
					if (*(Unity_Services_Vivox_IVivoxService_c **)(piVar8 + -2) == Unity_Services_Vivox_IVivoxService_TypeInfo) {
						pIVar6 = pIVar6 + (long)(*piVar8 + 0x4e) * 0x10 + 0x130;
						goto LAB_02887f0c;
					}
					uVar7 = uVar7 - 1;
					piVar8 = piVar8 + 4;
				} while (uVar7 != 0);
			}
			pIVar6 = (Il2CppImage *)func_0x0265150c(pIVar9,Unity_Services_Vivox_IVivoxService_TypeInfo,0x4e);
		LAB_02887f0c:
			__this_01 =  (**(code **)pIVar6)(pIVar9,pSVar4,*(undefined8 *)(pIVar6 + 8));
			SStack_68 = System_Threading_Tasks_Task.GetAwaiter(__this_01);
			bVar1 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_68);
			if (!bVar1) {
				this.__1__state = 0;
				(this.__u__1).m_task = SStack_68.m_task;
				func_0x02614f88(&this.__u__1,0);
				System_Runtime_CompilerServices_AsyncVoidMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter,_VoiceChat_<NextMic>d__102>(&this.__t__builder,&SStack_68,this,  Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_VoiceChat_<NextMic>d__102>__);
				return;
			}
		}
		System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_68);
		LAB_0288805c:
		this.__1__state = -2;
		System_Runtime_CompilerServices_AsyncVoidMethodBuilder.SetResult(&this.__t__builder);
		return;
	}

	[DebuggerHidden]
	private void SetStateMachine(IAsyncStateMachine stateMachine)
	{
		System_Runtime_CompilerServices_AsyncMethodBuilderCore_o *pSVar1;
		undefined8 uVar2;
		undefined8 uVar3;
		System_String_o *message;
		System_InvalidOperationException_o *__this_00;

		pSVar1 = &(this.__t__builder).m_coreState;
		if (stateMachine == null) {
			func_0x02614fe8(&System_ArgumentNullException_TypeInfo,0,0);
			uVar3 = func_0x02615454();
			uVar2 = func_0x02614fe8(&"stateMachine");
			FUN_048761ac(uVar3,uVar2,0);
			uVar2 = func_0x02614fe8(& Method_System_Runtime_CompilerServices_AsyncMethodBuilderCore_SetStateMachine__);
			FUN_02615078(uVar3,uVar2);
		}
		if (pSVar1.m_stateMachine == null) {
			pSVar1.m_stateMachine = stateMachine;
			if (iRam00000000065d2fc8 != 0) {
				func_0x027089a0(1L << ((ulong)pSVar1 >> 0xc & 0x3f), ((ulong)pSVar1 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
			}
			return;
		}
		uVar3 = func_0x02614fe8(&"The builder was not properly initialized.",stateMachine,0);
		message = FUN_048e6f1c(uVar3,0);
		func_0x02614fe8(&System_InvalidOperationException_TypeInfo);
		__this_00 = func_0x02615454();
		System_InvalidOperationException.ctor(__this_00,message);
		uVar3 = func_0x02614fe8(& Method_System_Runtime_CompilerServices_AsyncMethodBuilderCore_SetStateMachine__);
		FUN_02615078(__this_00,uVar3);
	}
}

// Namespace: 
[CompilerGenerated]
private struct VoiceChat.<Sync>d__69 : IAsyncStateMachine // TypeDefIndex: 2434
{
	// Fields
	public int <>1__state; // 0x0
	public AsyncTaskMethodBuilder <>t__builder; // 0x8
	public VoiceChat <>4__this; // 0x20
	private TaskAwaiter <>u__1; // 0x28
	private string <next>5__2; // 0x30
	private TaskAwaiter<bool> <>u__2; // 0x38

	// Methods

	private void MoveNext()
	{
		bool bVar1;
		System_String_o **ppSVar2;
		System_Threading_Tasks_Task_o *pSVar3;
		System_Threading_Tasks_Task_TResult__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar4;
		MethodInfo *extraout_x1_01;
		MethodInfo *in_x2;
		int iVar5;
		Il2CppImage *pIVar6;
		ulong uVar7;
		int *piVar8;
		System_String_o *pSVar9;
		Il2CppClass *pIVar10;
		System_Runtime_CompilerServices_TaskAwaiter_TResult__o SStack_80;
		System_Runtime_CompilerServices_TaskAwaiter_o SStack_78;
		SunsetCourt_VoiceChat_o *pSStack_70;
		uint uStack_64;

		uStack_64 = this.__1__state;
		pSStack_70 = this.__4__this;
		SStack_80.m_task = 0x0;
		SStack_78.m_task = 0x0;
		if (uStack_64 < 3) {
		LAB_02888270:
			if (uStack_64 == 0) goto LAB_028884e0;
			if (uStack_64 == 1) {
				SStack_80.m_task = (this.__u__2).m_task;
				(this.__u__2).m_task = 0x0;
				uStack_64 = 0xffffffff;
				this.__1__state = -1;
				goto LAB_0288857c;
			}
			if (uStack_64 != 2) goto LAB_02888634;
			SStack_78.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			uStack_64 = 0xffffffff;
			this.__1__state = -1;
			do {
				System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_78);
				pSStack_70.channel = this._next_5__2;
				func_0x02614f88();
				pSStack_70.txChannel = 0x0;
				func_0x02614f88(&pSStack_70.txChannel,0);
				pSStack_70._StatusText_k__BackingField = "VOICE ON";
				pSStack_70._Status_k__BackingField = 2;
				func_0x02614f88();
				SunsetCourt_VoiceChat.WatchSpeech(pSStack_70,this._next_5__2,in_x2);
				pSStack_70.appliedSens = -1;
				pSStack_70.appliedMode = -1;
				pSStack_70.appliedGain = -0x80000000;
				this._next_5__2 = 0x0;
				func_0x02614f88(&this._next_5__2,0);
		LAB_02888634:
				do {
					bVar1 = System_String.op_Inequality(pSStack_70.channel,pSStack_70.wantChannel);
					if (!bVar1) goto LAB_0288864c;
					ppSVar2 = &pSStack_70.channel;
					pSVar9 = *ppSVar2;
					pMVar4 = extraout_x1_01;
					if (pSVar9 != null) {
						*ppSVar2 = 0x0;
						func_0x02614f88(ppSVar2,0);
						pSStack_70.txChannel = 0x0;
						func_0x02614f88(&pSStack_70.txChannel,0);
						pMVar4 = Method_System_Collections_Generic_Dictionary<string,_VoiceChat_Speech>_Remove__;
						System_Collections_Generic_Dictionary<__Canon,___Canon>.Remove(pSStack_70.speech, pSVar9,  Method_System_Collections_Generic_Dictionary<string,_VoiceChat_Speech>_Remove__);
						SunsetCourt_VoiceChat.ClearPeople(pSStack_70,pSVar9,pMVar4);
						if (uStack_64 == 0) {
		LAB_028884e0:
							SStack_78.m_task = (this.__u__1).m_task;
							(this.__u__1).m_task = 0x0;
							uStack_64 = 0xffffffff;
							this.__1__state = -1;
						}
						else {
							pIVar10 = Unity_Services_Vivox_VivoxService_TypeInfo.interfaceOffsets.interfaceType;
							pIVar6 = pIVar10.image;
							uVar7 = (ulong)*(ushort *)(pIVar6 + 0x126);
							if (uVar7 != 0) {
								piVar8 = (int *)(*(long *)(pIVar6 + 0x90) + 8);
								do {
									if (*(Unity_Services_Vivox_IVivoxService_c **)(piVar8 + -2) == Unity_Services_Vivox_IVivoxService_TypeInfo) {
										pIVar6 = pIVar6 + (long)(*piVar8 + 0x4a) * 0x10 + 0x130;
										goto LAB_0288850c;
									}
									uVar7 = uVar7 - 1;
									piVar8 = piVar8 + 4;
								} while (uVar7 != 0);
							}
							pIVar6 = (Il2CppImage *) func_0x0265150c(pIVar10,Unity_Services_Vivox_IVivoxService_TypeInfo,0x4a);
		LAB_0288850c:
							pSVar3 =  (**(code **)pIVar6)(pIVar10,pSVar9,*(undefined8 *)(pIVar6 + 8));
							SStack_78 = System_Threading_Tasks_Task.GetAwaiter(pSVar3);
							bVar1 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_78);
							if (!bVar1) {
								uStack_64 = 0;
								this.__1__state = 0;
								(this.__u__1).m_task = SStack_78.m_task;
								func_0x02614f88(&this.__u__1,0);
								if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo. field_0xdc == 0) {
									func_0x02615088();
								}
								System_Runtime_CompilerServices_AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter,_VoiceChat_<Sync>d__69>(&this.__t__builder,&SStack_78,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_VoiceChat_<Sync>d__69>__);
								goto LAB_02888760;
							}
						}
						System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_78);
						pMVar4 = extraout_x1_00;
					}
				} while (pSStack_70.wantChannel == null);
				__this_00 =  SunsetCourt_VoiceChat.EnsureLogin(pSStack_70,pMVar4);
				SStack_80 = System_Threading_Tasks_Task<__Il2CppFullySharedGenericType>.GetAwaiter(__this_00,null);
				bVar1 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>.get_IsCompleted(&SStack_80,null);
				if (!bVar1) {
					uStack_64 = 1;
					this.__1__state = 1;
					(this.__u__2).m_task = SStack_80.m_task;
					func_0x02614f88(&this.__u__2,0);
					if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					System_Runtime_CompilerServices_AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter<bool>,_VoiceChat_<Sync>d__69>(&this.__t__builder, &SStack_80,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter<bool>,_VoiceChat_<Sync>d__69>__);
					goto LAB_02888760;
				}
		LAB_0288857c:
				bVar1 = System_Runtime_CompilerServices_TaskAwaiter<bool>.GetResult(&SStack_80, 0x0);
				if (!bVar1) {
		LAB_0288864c:
					bVar1 = false;
					iVar5 = 0x15;
					goto LAB_02888764;
				}
				ppSVar2 = &this._next_5__2;
				*ppSVar2 = pSStack_70.wantChannel;
				func_0x02614f88(ppSVar2);
				pSStack_70._StatusText_k__BackingField = "JOINING VOICE";
				pSStack_70._Status_k__BackingField = 1;
				func_0x02614f88();
				pIVar10 = Unity_Services_Vivox_VivoxService_TypeInfo.interfaceOffsets.interfaceType;
				pIVar6 = pIVar10.image;
				pSVar9 = *ppSVar2;
				uVar7 = (ulong)*(ushort *)(pIVar6 + 0x126);
				if (uVar7 != 0) {
					piVar8 = (int *)(*(long *)(pIVar6 + 0x90) + 8);
					do {
						if (*(Unity_Services_Vivox_IVivoxService_c **)(piVar8 + -2) == Unity_Services_Vivox_IVivoxService_TypeInfo) {
							pIVar6 = pIVar6 + (long)(*piVar8 + 0x46) * 0x10 + 0x130;
							goto LAB_02888664;
						}
						uVar7 = uVar7 - 1;
						piVar8 = piVar8 + 4;
					} while (uVar7 != 0);
				}
				pIVar6 = (Il2CppImage *) func_0x0265150c(pIVar10,Unity_Services_Vivox_IVivoxService_TypeInfo,0x46);
		LAB_02888664:
				in_x2 = 0x2;
				pSVar3 =  (**(code **)pIVar6)(pIVar10,pSVar9,2,0,*(undefined8 *)(pIVar6 + 8));
				SStack_78 = System_Threading_Tasks_Task.GetAwaiter(pSVar3);
				bVar1 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_78);
			} while (bVar1);
			uStack_64 = 2;
			this.__1__state = 2;
			(this.__u__1).m_task = SStack_78.m_task;
			func_0x02614f88(&this.__u__1,0);
			if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			System_Runtime_CompilerServices_AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter,_VoiceChat_<Sync>d__69>(&this.__t__builder,&SStack_78,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_VoiceChat_<Sync>d__69>__);
		LAB_02888760:
			bVar1 = true;
			iVar5 = 0xe;
		LAB_02888764:
			if ((int)uStack_64 < 0) {
				pSStack_70.working = false;
			}
			if ((iVar5 != 0) && (iVar5 != 0x15)) {
				return;
			}
			this.__1__state = -2;
			if (bVar1) goto LAB_028887a8;
		}
		else {
			if (pSStack_70 == null) {
				ThrowNullReferenceException(0,method);
			}
			if (pSStack_70.working == false) {
				pSStack_70.working = true;
				goto LAB_02888270;
			}
			this.__1__state = -2;
		}
		if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		LAB_028887a8:
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.SetResult(&this.__t__builder);
		return;
	}

	[DebuggerHidden]
	private void SetStateMachine(IAsyncStateMachine stateMachine)
	{
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *pSVar1;
		undefined8 uVar2;
		undefined8 uVar3;
		System_String_o *message;
		System_InvalidOperationException_o *__this_00;

		if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pSVar1 = &this.__t__builder;
		if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder<VoidTaskResult>_TypeInfo. field_0xdc == 0) {
			func_0x02615088();
		}
		if (stateMachine != null) {
			if ((pSVar1.m_builder).m_coreState.m_stateMachine == null) {
				(pSVar1.m_builder).m_coreState.m_stateMachine = stateMachine;
				if (iRam00000000065d2fc8 != 0) {
					func_0x027089a0(1L << ((ulong)pSVar1 >> 0xc & 0x3f), ((ulong)pSVar1 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
				}
				return;
			}
			uVar3 = func_0x02614fe8(&"The builder was not properly initialized.",stateMachine,0);
			message = FUN_048e6f1c(uVar3,0);
			func_0x02614fe8(&System_InvalidOperationException_TypeInfo);
			__this_00 = func_0x02615454();
			System_InvalidOperationException.ctor(__this_00,message);
			uVar3 = func_0x02614fe8(& Method_System_Runtime_CompilerServices_AsyncMethodBuilderCore_SetStateMachine__);
			FUN_02615078(__this_00,uVar3);
		}
		func_0x02614fe8(&System_ArgumentNullException_TypeInfo,0,0);
		uVar3 = func_0x02615454();
		uVar2 = func_0x02614fe8(&"stateMachine");
		FUN_048761ac(uVar3,uVar2,0);
		uVar2 = func_0x02614fe8(& Method_System_Runtime_CompilerServices_AsyncMethodBuilderCore_SetStateMachine__);
		FUN_02615078(uVar3,uVar2);
	}
}

// Namespace: 
[CompilerGenerated]
private struct VoiceChat.<SyncSquad>d__70 : IAsyncStateMachine // TypeDefIndex: 2435
{
	// Fields
	public int <>1__state; // 0x0
	public AsyncTaskMethodBuilder <>t__builder; // 0x8
	public VoiceChat <>4__this; // 0x20
	private TaskAwaiter <>u__1; // 0x28
	private string <next>5__2; // 0x30

	// Methods

	private void MoveNext()
	{
		bool bVar1;
		bool bVar2;
		System_String_o **ppSVar3;
		System_Threading_Tasks_Task_o *pSVar4;
		int iVar5;
		Il2CppImage *pIVar6;
		ulong uVar7;
		int *piVar8;
		System_String_o *pSVar9;
		Il2CppClass *pIVar10;
		undefined1 auVar11 [16];
		System_Runtime_CompilerServices_TaskAwaiter_o SStack_78;
		SunsetCourt_VoiceChat_o *pSStack_70;
		uint uStack_64;

		auVar11._8_8_ = method;
		auVar11._0_8_ = this;
		uStack_64 = this.__1__state;
		SStack_78.m_task = 0x0;
		pSStack_70 = this.__4__this;
		if (uStack_64 < 2) {
			if (uStack_64 == 0) goto LAB_028bf1e8;
			SStack_78.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			uStack_64 = 0xffffffff;
			this.__1__state = -1;
			goto LAB_028bf5fc;
		}
		if (pSStack_70 == null) {
			ThrowNullReferenceException(auVar11._0_8_,auVar11._8_8_);
		}
		if (pSStack_70.squadWorking != false) {
			this.__1__state = -2;
		LAB_028bf1d4:
			if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
		LAB_028bf3c0:
			System_Runtime_CompilerServices_AsyncTaskMethodBuilder.SetResult(&this.__t__builder);
			return;
		}
		pSStack_70.squadWorking = true;
		LAB_028bf658:
		bVar1 = false;
		bVar2 = System_String.op_Inequality(pSStack_70.squadChannel,pSStack_70.wantSquad);
		if (bVar2) {
			ppSVar3 = &pSStack_70.squadChannel;
			pSVar9 = *ppSVar3;
			if (pSVar9 == null) goto LAB_028bf524;
			*ppSVar3 = 0x0;
			func_0x02614f88(ppSVar3,0);
			pSStack_70.txChannel = 0x0;
			func_0x02614f88(&pSStack_70.txChannel,0);
			System_Collections_Generic_Dictionary<__Canon,___Canon>.Remove(pSStack_70.speech, pSVar9,  Method_System_Collections_Generic_Dictionary<string,_VoiceChat_Speech>_Remove__);
			SunsetCourt_VoiceChat.ClearPeople(pSStack_70,pSVar9);
			if (uStack_64 == 0) {
		LAB_028bf1e8:
				SStack_78.m_task = (this.__u__1).m_task;
				(this.__u__1).m_task = 0x0;
				uStack_64 = 0xffffffff;
				this.__1__state = -1;
		LAB_028bf200:
				System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_78);
				goto LAB_028bf524;
			}
			pIVar10 = Unity_Services_Vivox_VivoxService_TypeInfo.interfaceOffsets.interfaceType;
			pIVar6 = pIVar10.image;
			uVar7 = (ulong)*(ushort *)(pIVar6 + 0x126);
			if (uVar7 != 0) {
				piVar8 = (int *)(*(long *)(pIVar6 + 0x90) + 8);
				do {
					if (*(Unity_Services_Vivox_IVivoxService_c **)(piVar8 + -2) == Unity_Services_Vivox_IVivoxService_TypeInfo) {
						pIVar6 = pIVar6 + (long)(*piVar8 + 0x4a) * 0x10 + 0x130;
						goto LAB_028bf2f8;
					}
					uVar7 = uVar7 - 1;
					piVar8 = piVar8 + 4;
				} while (uVar7 != 0);
			}
			pIVar6 = (Il2CppImage *) func_0x0265150c(pIVar10,Unity_Services_Vivox_IVivoxService_TypeInfo,0x4a);
		LAB_028bf2f8:
			pSVar4 =  (**(code **)pIVar6)(pIVar10,pSVar9,*(undefined8 *)(pIVar6 + 8));
			SStack_78 = System_Threading_Tasks_Task.GetAwaiter(pSVar4);
			bVar1 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_78);
			if (bVar1) goto LAB_028bf200;
			uStack_64 = 0;
			this.__1__state = 0;
			(this.__u__1).m_task = SStack_78.m_task;
			func_0x02614f88(&this.__u__1,0);
			if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			System_Runtime_CompilerServices_AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter,_VoiceChat_<SyncSquad>d__70>(&this.__t__builder,&SStack_78,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_VoiceChat_<SyncSquad>d__70>__);
			goto LAB_028bf378;
		}
		iVar5 = 0x11;
		goto LAB_028bf37c;
		LAB_028bf524:
		if (pSStack_70.wantSquad != null) {
			ppSVar3 = &this._next_5__2;
			*ppSVar3 = pSStack_70.wantSquad;
			func_0x02614f88(ppSVar3);
			pIVar10 = Unity_Services_Vivox_VivoxService_TypeInfo.interfaceOffsets.interfaceType;
			pIVar6 = pIVar10.image;
			pSVar9 = *ppSVar3;
			uVar7 = (ulong)*(ushort *)(pIVar6 + 0x126);
			if (uVar7 != 0) {
				piVar8 = (int *)(*(long *)(pIVar6 + 0x90) + 8);
				do {
					if (*(Unity_Services_Vivox_IVivoxService_c **)(piVar8 + -2) == Unity_Services_Vivox_IVivoxService_TypeInfo) {
						pIVar6 = pIVar6 + (long)(*piVar8 + 0x46) * 0x10 + 0x130;
						goto LAB_028bf5c4;
					}
					uVar7 = uVar7 - 1;
					piVar8 = piVar8 + 4;
				} while (uVar7 != 0);
			}
			pIVar6 = (Il2CppImage *) func_0x0265150c(pIVar10,Unity_Services_Vivox_IVivoxService_TypeInfo,0x46);
		LAB_028bf5c4:
			pSVar4 =  (**(code **)pIVar6)(pIVar10,pSVar9,2,0,*(undefined8 *)(pIVar6 + 8));
			SStack_78 = System_Threading_Tasks_Task.GetAwaiter(pSVar4);
			bVar1 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_78);
			if (!bVar1) {
				uStack_64 = 1;
				this.__1__state = 1;
				(this.__u__1).m_task = SStack_78.m_task;
				func_0x02614f88(&this.__u__1,0);
				if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo.field_0xdc == 0)
				{
					func_0x02615088();
				}
				System_Runtime_CompilerServices_AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter,_VoiceChat_<SyncSquad>d__70>(&this.__t__builder,&SStack_78,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_VoiceChat_<SyncSquad>d__70>__);
		LAB_028bf378:
				bVar1 = true;
				iVar5 = 0xc;
		LAB_028bf37c:
				if ((int)uStack_64 < 0) {
					pSStack_70.squadWorking = false;
				}
				if ((iVar5 != 0) && (iVar5 != 0x11)) {
					return;
				}
				this.__1__state = -2;
				if (bVar1) goto LAB_028bf3c0;
				goto LAB_028bf1d4;
			}
		LAB_028bf5fc:
			System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_78);
			pSStack_70.squadChannel = this._next_5__2;
			func_0x02614f88();
			pSStack_70.txChannel = 0x0;
			func_0x02614f88(&pSStack_70.txChannel,0);
			SunsetCourt_VoiceChat.WatchSpeech(pSStack_70,this._next_5__2);
			this._next_5__2 = 0x0;
			func_0x02614f88(&this._next_5__2,0);
		}
		goto LAB_028bf658;
	}

	[DebuggerHidden]
	private void SetStateMachine(IAsyncStateMachine stateMachine)
	{
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *pSVar1;
		undefined8 uVar2;
		undefined8 uVar3;
		System_String_o *message;
		System_InvalidOperationException_o *__this_00;

		if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pSVar1 = &this.__t__builder;
		if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder<VoidTaskResult>_TypeInfo. field_0xdc == 0) {
			func_0x02615088();
		}
		if (stateMachine != null) {
			if ((pSVar1.m_builder).m_coreState.m_stateMachine == null) {
				(pSVar1.m_builder).m_coreState.m_stateMachine = stateMachine;
				if (iRam00000000065d2fc8 != 0) {
					func_0x027089a0(1L << ((ulong)pSVar1 >> 0xc & 0x3f), ((ulong)pSVar1 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
				}
				return;
			}
			uVar3 = func_0x02614fe8(&"The builder was not properly initialized.",stateMachine,0);
			message = FUN_048e6f1c(uVar3,0);
			func_0x02614fe8(&System_InvalidOperationException_TypeInfo);
			__this_00 = func_0x02615454();
			System_InvalidOperationException.ctor(__this_00,message);
			uVar3 = func_0x02614fe8(& Method_System_Runtime_CompilerServices_AsyncMethodBuilderCore_SetStateMachine__);
			FUN_02615078(__this_00,uVar3);
		}
		func_0x02614fe8(&System_ArgumentNullException_TypeInfo,0,0);
		uVar3 = func_0x02615454();
		uVar2 = func_0x02614fe8(&"stateMachine");
		FUN_048761ac(uVar3,uVar2,0);
		uVar2 = func_0x02614fe8(& Method_System_Runtime_CompilerServices_AsyncMethodBuilderCore_SetStateMachine__);
		FUN_02615078(uVar3,uVar2);
	}
}

// Namespace: 
[CompilerGenerated]
private struct VoiceChat.<SyncTx>d__72 : IAsyncStateMachine // TypeDefIndex: 2436
{
	// Fields
	public int <>1__state; // 0x0
	public AsyncTaskMethodBuilder <>t__builder; // 0x8
	public VoiceChat <>4__this; // 0x20
	private string <next>5__2; // 0x28
	private TaskAwaiter <>u__1; // 0x30

	// Methods

	private void MoveNext()
	{
		bool bVar1;
		System_Threading_Tasks_Task_o *__this_00;
		int iVar2;
		Il2CppImage *pIVar3;
		ulong uVar4;
		int *piVar5;
		Il2CppClass *pIVar6;
		System_String_o **ppSVar7;
		System_String_o *pSVar8;
		undefined1 auVar9 [16];
		System_Runtime_CompilerServices_TaskAwaiter_o SStack_48;
		SunsetCourt_VoiceChat_o *pSStack_40;
		int iStack_34;

		auVar9._8_8_ = method;
		auVar9._0_8_ = this;
		SStack_48.m_task = 0x0;
		iStack_34 = this.__1__state;
		pSStack_40 = this.__4__this;
		if (iStack_34 == 0) {
			SStack_48.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			iStack_34 = -1;
			this.__1__state = -1;
			goto LAB_028bfc3c;
		}
		if (pSStack_40 == null) {
			ThrowNullReferenceException(auVar9._0_8_,auVar9._8_8_);
		}
		if (pSStack_40.txWorking == false) {
			pSStack_40.txWorking = true;
			while (bVar1 = System_String.op_Inequality(pSStack_40.txChannel,pSStack_40.wantTx), bVar1) {
				if (pSStack_40.wantTx == null) break;
				ppSVar7 = &this._next_5__2;
				*ppSVar7 = pSStack_40.wantTx;
				func_0x02614f88(ppSVar7);
				pIVar6 = Unity_Services_Vivox_VivoxService_TypeInfo.interfaceOffsets.interfaceType;
				pIVar3 = pIVar6.image;
				pSVar8 = *ppSVar7;
				uVar4 = (ulong)*(ushort *)(pIVar3 + 0x126);
				if (uVar4 != 0) {
					piVar5 = (int *)(*(long *)(pIVar3 + 0x90) + 8);
					do {
						if (*(Unity_Services_Vivox_IVivoxService_c **)(piVar5 + -2) == Unity_Services_Vivox_IVivoxService_TypeInfo) {
							pIVar3 = pIVar3 + (long)(*piVar5 + 0x73) * 0x10 + 0x130;
							goto LAB_028bfc08;
						}
						uVar4 = uVar4 - 1;
						piVar5 = piVar5 + 4;
					} while (uVar4 != 0);
				}
				pIVar3 = (Il2CppImage *) func_0x0265150c(pIVar6,Unity_Services_Vivox_IVivoxService_TypeInfo,0x73);
		LAB_028bfc08:
				__this_00 =  (**(code **)pIVar3)(pIVar6,1,pSVar8,*(undefined8 *)(pIVar3 + 8));
				SStack_48 = System_Threading_Tasks_Task.GetAwaiter(__this_00);
				bVar1 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_48);
				if (!bVar1) {
					iStack_34 = 0;
					this.__1__state = 0;
					(this.__u__1).m_task = SStack_48.m_task;
					func_0x02614f88(&this.__u__1,0);
					if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar1 = true;
					System_Runtime_CompilerServices_AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter,_VoiceChat_<SyncTx>d__72>(&this.__t__builder,&SStack_48,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_VoiceChat_<SyncTx>d__72>__);
					iVar2 = 9;
					goto LAB_028bfcf0;
				}
		LAB_028bfc3c:
				System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_48);
				pSStack_40.txChannel = this._next_5__2;
				func_0x02614f88();
				this._next_5__2 = 0x0;
				func_0x02614f88(&this._next_5__2,0);
			}
			bVar1 = false;
			iVar2 = 0xd;
		LAB_028bfcf0:
			if (iStack_34 < 0) {
				pSStack_40.txWorking = false;
			}
			if ((iVar2 != 0) && (iVar2 != 0xd)) {
				return;
			}
			this.__1__state = -2;
			if (bVar1) goto LAB_028bfd34;
		}
		else {
			this.__1__state = -2;
		}
		if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		LAB_028bfd34:
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.SetResult(&this.__t__builder);
		return;
	}

	[DebuggerHidden]
	private void SetStateMachine(IAsyncStateMachine stateMachine)
	{
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *pSVar1;
		undefined8 uVar2;
		undefined8 uVar3;
		System_String_o *message;
		System_InvalidOperationException_o *__this_00;

		if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pSVar1 = &this.__t__builder;
		if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder<VoidTaskResult>_TypeInfo. field_0xdc == 0) {
			func_0x02615088();
		}
		if (stateMachine != null) {
			if ((pSVar1.m_builder).m_coreState.m_stateMachine == null) {
				(pSVar1.m_builder).m_coreState.m_stateMachine = stateMachine;
				if (iRam00000000065d2fc8 != 0) {
					func_0x027089a0(1L << ((ulong)pSVar1 >> 0xc & 0x3f), ((ulong)pSVar1 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
				}
				return;
			}
			uVar3 = func_0x02614fe8(&"The builder was not properly initialized.",stateMachine,0);
			message = FUN_048e6f1c(uVar3,0);
			func_0x02614fe8(&System_InvalidOperationException_TypeInfo);
			__this_00 = func_0x02615454();
			System_InvalidOperationException.ctor(__this_00,message);
			uVar3 = func_0x02614fe8(& Method_System_Runtime_CompilerServices_AsyncMethodBuilderCore_SetStateMachine__);
			FUN_02615078(__this_00,uVar3);
		}
		func_0x02614fe8(&System_ArgumentNullException_TypeInfo,0,0);
		uVar3 = func_0x02615454();
		uVar2 = func_0x02614fe8(&"stateMachine");
		FUN_048761ac(uVar3,uVar2,0);
		uVar2 = func_0x02614fe8(& Method_System_Runtime_CompilerServices_AsyncMethodBuilderCore_SetStateMachine__);
		FUN_02615078(uVar3,uVar2);
	}
}

// Namespace: 
[CompilerGenerated]
private struct VoiceChat.<WatchSpeechAsync>d__83 : IAsyncStateMachine // TypeDefIndex: 2437
{
	// Fields
	public int <>1__state; // 0x0
	public AsyncTaskMethodBuilder <>t__builder; // 0x8
	public VoiceChat.Speech s; // 0x20
	public string ch; // 0x28
	public VoiceChat <>4__this; // 0x30
	private bool <ok>5__2; // 0x38
	private string <why>5__3; // 0x40
	private TaskAwaiter <>u__1; // 0x48

	// Methods

	private void MoveNext()
	{
		uint uVar1;
		uint uVar2;
		bool bVar3;
		byte bVar4;
		System_Threading_Tasks_Task_o *__this_00;
		System_Collections_Generic_Dictionary_string__VoiceChat_Speech__o *__this_01;
		System_String_array *pSVar5;
		System_String_o **ppSVar6;
		Il2CppImage *pIVar7;
		SunsetCourt_VoiceChat_Speech_o *pSVar8;
		long lVar9;
		ulong uVar10;
		int *piVar11;
		Il2CppClass *pIVar12;
		System_String_o *pSVar13;
		SunsetCourt_VoiceChat_o *pSVar14;
		float fVar15;
		undefined1 auVar16 [16];
		int iStack_64;
		System_Runtime_CompilerServices_TaskAwaiter_o SStack_60;
		SunsetCourt_VoiceChat_Speech_o *pSStack_58;

		auVar16._8_8_ = method;
		auVar16._0_8_ = this;
		pSStack_58 = 0x0;
		SStack_60.m_task = 0x0;
		iStack_64 = 0;
		pSVar14 = this.__4__this;
		if (this.__1__state == 0) {
			SStack_60.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
		}
		else {
			if (this.s == null) {
				ThrowNullReferenceException(auVar16._0_8_,auVar16._8_8_);
			}
			this.s.busy = true;
			this._why_5__3 = 0x0;
			this._ok_5__2 = false;
			func_0x02614f88(&this._why_5__3,0);
			pIVar12 = Unity_Services_Vivox_VivoxService_TypeInfo.interfaceOffsets.interfaceType;
			pIVar7 = pIVar12.image;
			pSVar13 = this.ch;
			uVar10 = (ulong)*(ushort *)(pIVar7 + 0x126);
			if (uVar10 != 0) {
				piVar11 = (int *)(*(long *)(pIVar7 + 0x90) + 8);
				do {
					if (*(Unity_Services_Vivox_IVivoxService_c **)(piVar11 + -2) == Unity_Services_Vivox_IVivoxService_TypeInfo) {
						pIVar7 = pIVar7 + (long)(*piVar11 + 0x66) * 0x10 + 0x130;
						goto LAB_028c0220;
					}
					uVar10 = uVar10 - 1;
					piVar11 = piVar11 + 4;
				} while (uVar10 != 0);
			}
			pIVar7 = (Il2CppImage *) func_0x0265150c(pIVar12,Unity_Services_Vivox_IVivoxService_TypeInfo,0x66);
		LAB_028c0220:
			__this_00 =  (**(code **)pIVar7)(pIVar12,pSVar13,*(undefined8 *)(pIVar7 + 8));
			SStack_60 = System_Threading_Tasks_Task.GetAwaiter(__this_00);
			bVar3 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_60);
			if (!bVar3) {
				this.__1__state = 0;
				(this.__u__1).m_task = SStack_60.m_task;
				func_0x02614f88(&this.__u__1,0);
				if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo.field_0xdc == 0)
				{
					func_0x02615088();
				}
				System_Runtime_CompilerServices_AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter,_VoiceChat_<WatchSpeechAsync>d__83>(&this.__t__builder,&SStack_60,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_VoiceChat_<WatchSpeechAsync>d__83>__);
				return;
			}
		}
		System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_60);
		pIVar12 = Unity_Services_Vivox_VivoxService_TypeInfo.interfaceOffsets.interfaceType;
		pIVar7 = pIVar12.image;
		pSVar13 = this.ch;
		uVar10 = (ulong)*(ushort *)(pIVar7 + 0x126);
		if (uVar10 != 0) {
			piVar11 = (int *)(*(long *)(pIVar7 + 0x90) + 8);
			do {
				if (*(Unity_Services_Vivox_IVivoxService_c **)(piVar11 + -2) == Unity_Services_Vivox_IVivoxService_TypeInfo) {
					pIVar7 = pIVar7 + (long)(*piVar11 + 0x68) * 0x10 + 0x130;
					goto LAB_028c032c;
				}
				uVar10 = uVar10 - 1;
				piVar11 = piVar11 + 4;
			} while (uVar10 != 0);
		}
		pIVar7 = (Il2CppImage *)func_0x0265150c(pIVar12,Unity_Services_Vivox_IVivoxService_TypeInfo,0x68);
		LAB_028c032c:
		bVar4 = (**(code **)pIVar7)(pIVar12,pSVar13,*(undefined8 *)(pIVar7 + 8));
		this._ok_5__2 = (bool)(bVar4 & 1);
		if ((bVar4 & 1) == 0) {
			this._why_5__3 = "not turned on";
			func_0x02614f88();
		}
		this.s.busy = false;
		__this_01 = pSVar14.speech;
		bVar3 = System_Collections_Generic_Dictionary<__Canon,___Canon>.TryGetValue(__this_01, this.ch,(System___Canon_o **)&pSStack_58,  Method_System_Collections_Generic_Dictionary<string,_VoiceChat_Speech>_TryGetValue__);
		if ((bVar3) && (pSStack_58 == this.s)) {
			if (this._ok_5__2 == false) {
				pSStack_58.on = false;
				pSVar8 = this.s;
				fVar15 = UnityEngine_Time.get_unscaledTime();
				if (*(int *)&SunsetCourt_VoiceChat_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				lVar9 = *(long *)&SunsetCourt_VoiceChat_TypeInfo.interfaceOffsets[1].offset;
				uVar1 = this.s.fails;
				uVar2 = *(uint *)(lVar9 + 0x18) - 1;
				if ((int)uVar2 <= (int)uVar1) {
					uVar1 = uVar2;
				}
				pSVar8.retryAt = fVar15 + *(float *)(lVar9 + (long)(int)uVar1 * 4 + 0x20);
				pSVar8 = this.s;
				pSVar8.fails = pSVar8.fails + 1;
				bVar3 = System_String.op_Inequality(this.s.why,this._why_5__3);
				if (bVar3) {
					this.s.why = this._why_5__3;
					func_0x02614f88();
					pSVar5 = func_0x02614ff8(string___TypeInfo,5);
					pSVar5[0] = "[Voice] voice moderation is OFF for ";
					func_0x02614f88();
					pSVar5[1] = this.ch;
					func_0x02614f88();
					pSVar5[2] = ": speech-to-text could not be turned on (";
					func_0x02614f88();
					pSVar5[3] = this._why_5__3;
					func_0x02614f88();
					pSVar5[4] = "). Trying again in 30 s, 60 s, 120 s, then every 5 min.";
					func_0x02614f88();
					pSVar13 = System_String.Concat(pSVar5);
					if (*(int *)&UnityEngine_Debug_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					UnityEngine_Debug.LogWarning(pSVar13);
				}
			}
			else {
				pSVar8 = pSStack_58;
				if (0 < pSStack_58.fails) {
					pSVar5 = func_0x02614ff8(string___TypeInfo,5);
					pSVar5[0] = "[Voice] voice moderation is on for ";
					func_0x02614f88();
					pSVar5[1] = this.ch;
					func_0x02614f88();
					pSVar5[2] = " (speech-to-text answered on try ";
					func_0x02614f88();
					iStack_64 = this.s.fails + 1;
					pSVar13 = System_Int32.ToString((int)&iStack_64);
					pSVar5[3] = pSVar13;
					func_0x02614f88();
					pSVar5[4] = ")";
					func_0x02614f88();
					pSVar13 = System_String.Concat(pSVar5);
					if (*(int *)&UnityEngine_Debug_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					UnityEngine_Debug.Log(pSVar13);
					pSVar8 = this.s;
				}
				pSVar8.on = true;
				this.s.fails = 0;
				ppSVar6 = &this.s.why;
				*ppSVar6 = 0x0;
				func_0x02614f88(ppSVar6,0);
				pSVar8 = this.s;
				fVar15 = UnityEngine_Time.get_unscaledTime();
				pSVar8.checkAt = fVar15 + 10.0;
			}
		}
		this._why_5__3 = 0x0;
		this.__1__state = -2;
		func_0x02614f88(&this._why_5__3,0);
		if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.SetResult(&this.__t__builder);
		return;
	}

	[DebuggerHidden]
	private void SetStateMachine(IAsyncStateMachine stateMachine)
	{
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o *pSVar1;
		undefined8 uVar2;
		undefined8 uVar3;
		System_String_o *message;
		System_InvalidOperationException_o *__this_00;

		if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pSVar1 = &this.__t__builder;
		if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder<VoidTaskResult>_TypeInfo. field_0xdc == 0) {
			func_0x02615088();
		}
		if (stateMachine != null) {
			if ((pSVar1.m_builder).m_coreState.m_stateMachine == null) {
				(pSVar1.m_builder).m_coreState.m_stateMachine = stateMachine;
				if (iRam00000000065d2fc8 != 0) {
					func_0x027089a0(1L << ((ulong)pSVar1 >> 0xc & 0x3f), ((ulong)pSVar1 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
				}
				return;
			}
			uVar3 = func_0x02614fe8(&"The builder was not properly initialized.",stateMachine,0);
			message = FUN_048e6f1c(uVar3,0);
			func_0x02614fe8(&System_InvalidOperationException_TypeInfo);
			__this_00 = func_0x02615454();
			System_InvalidOperationException.ctor(__this_00,message);
			uVar3 = func_0x02614fe8(& Method_System_Runtime_CompilerServices_AsyncMethodBuilderCore_SetStateMachine__);
			FUN_02615078(__this_00,uVar3);
		}
		func_0x02614fe8(&System_ArgumentNullException_TypeInfo,0,0);
		uVar3 = func_0x02615454();
		uVar2 = func_0x02614fe8(&"stateMachine");
		FUN_048761ac(uVar3,uVar2,0);
		uVar2 = func_0x02614fe8(& Method_System_Runtime_CompilerServices_AsyncMethodBuilderCore_SetStateMachine__);
		FUN_02615078(uVar3,uVar2);
	}
}

// Namespace: SunsetCourt
public class VoiceChat : MonoBehaviour // TypeDefIndex: 2438
{
	// Fields
	public const float VoiceFar = 30;
	private readonly Dictionary<string, VoiceChat.Voice3D> voices; // 0x20
	private static AnimationCurve gameRolloff; // 0x0
	private static AnimationCurve squadRolloff; // 0x8
	[CompilerGenerated]
	private static VoiceChat <I>k__BackingField; // 0x10
	[CompilerGenerated]
	private VoiceChat.State <Status>k__BackingField; // 0x28
	[CompilerGenerated]
	private string <StatusText>k__BackingField; // 0x30
	[CompilerGenerated]
	private float <LocalLevel>k__BackingField; // 0x38
	[CompilerGenerated]
	private bool <Transmitting>k__BackingField; // 0x3C
	private bool initialized; // 0x3D
	private bool permissionAsked; // 0x3E
	private string lobbyKey; // 0x40
	private string channel; // 0x48
	private string wantChannel; // 0x50
	private string squadChannel; // 0x58
	private string wantSquad; // 0x60
	private string txChannel; // 0x68
	private string wantTx; // 0x70
	private bool working; // 0x78
	private bool squadWorking; // 0x79
	private bool txWorking; // 0x7A
	private readonly Dictionary<string, VivoxParticipant> people; // 0x80
	private readonly Dictionary<string, float> levels; // 0x88
	private readonly Dictionary<string, float> frameLevel; // 0x90
	private readonly HashSet<string> muted; // 0x98
	private PlayerProfile.MicMode appliedMode; // 0xA0
	private int appliedGain; // 0xA4
	private int appliedSens; // 0xA8
	private bool pttHeld; // 0xAC
	private bool transcriptHooked; // 0xAD
	private float retrySquadAt; // 0xB0
	private readonly Dictionary<string, VoiceChat.Speech> speech; // 0xB8
	private static readonly float[] SpeechRetry; // 0x18
	private float nextSpeechTick; // 0xC0
	private readonly Dictionary<string, long> silenced; // 0xC8
	private readonly List<string> silenceOver; // 0xD0
	private float nextStrayCheck; // 0xD8
	private readonly HashSet<string> outsiders; // 0xE0
	private readonly List<string> strayList; // 0xE8
	private float nextVolumeCheck; // 0xF0
	private float nextOutsiderCheck; // 0xF4
	public const float TalkFloor = 0.45;
	private string sqLobby; // 0xF8
	private string sqName; // 0x100
	private uint sqKey; // 0x108
	private VRPlayerRig myRig; // 0x110
	private CourtworkAvatar myAvatar; // 0x118
	private NameTag myTag; // 0x120

	// Properties
	private static AnimationCurve GameRolloff { get; }
	private static AnimationCurve SquadRolloff { get; }
	public static VoiceChat I { get; set; }
	public VoiceChat.State Status { get; set; }
	public string StatusText { get; set; }
	public float LocalLevel { get; set; }
	public bool Transmitting { get; set; }
	public string MicName { get; }
	public bool SquadReady { get; }
	public bool TalkingToSquad { get; }
	public bool SpeechOn { get; }
	public bool InVoice { get; }
	private static long NowMs { get; }
	public bool PushToTalkHeld { get; }

	// Methods

	private static AnimationCurve get_GameRolloff()
	{
		System_ValueTuple_float__float__array *points;
		MethodInfo *method_00;
		Il2CppClass *pIVar1;
		System_ValueTuple_float__float__o SStack_50;
		System_ValueTuple_float__float__o SStack_48;
		System_ValueTuple_float__float__o SStack_40;
		System_ValueTuple_float__float__o SStack_38;
		System_ValueTuple_float__float__o SStack_30;
		System_ValueTuple_float__float__o SStack_28;
		System_ValueTuple_float__float__o SStack_18;

		if (*(int *)&SunsetCourt_VoiceChat_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar1 = SunsetCourt_VoiceChat_TypeInfo.interfaceOffsets.interfaceType;
		if (pIVar1 != null) {
			return pIVar1;
		}
		points =  func_0x02614ff8(System_ValueTuple<float,_float>___TypeInfo,7);
		SStack_18.Item1 = 0.0;
		SStack_18.Item2 = 0.0;
		System_ValueTuple<float,_float>.ctor(&SStack_18,0.0,1.0,null);
		if ((int)points.Length != 0) {
			points[0] = SStack_18;
			SStack_28.Item1 = 0.0;
			SStack_28.Item2 = 0.0;
			System_ValueTuple<float,_float>.ctor(&SStack_28,2.5,1.0,null);
			if ((points.Length & 0xfffffffe) != 0) {
				points[1] = SStack_28;
				SStack_30.Item1 = 0.0;
				SStack_30.Item2 = 0.0;
				System_ValueTuple<float,_float>.ctor(&SStack_30,5.0,0.76,null);
				if (2 < (uint)points.Length) {
					points[2] = SStack_30;
					SStack_38.Item1 = 0.0;
					SStack_38.Item2 = 0.0;
					System_ValueTuple<float,_float>.ctor(&SStack_38,9.0,0.5,null);
					if ((points.Length & 0xfffffffc) != 0) {
						points[3] = SStack_38;
						SStack_40.Item1 = 0.0;
						SStack_40.Item2 = 0.0;
						System_ValueTuple<float,_float>.ctor(&SStack_40,14.0,0.3,null);
						if (4 < (uint)points.Length) {
							points[4] = SStack_40;
							SStack_48.Item1 = 0.0;
							SStack_48.Item2 = 0.0;
							System_ValueTuple<float,_float>.ctor(&SStack_48,21.0,0.13,null);
							if (5 < (uint)points.Length) {
								points[5] = SStack_48;
								SStack_50.Item1 = 0.0;
								SStack_50.Item2 = 0.0;
								System_ValueTuple<float,_float>.ctor(&SStack_50,30.0,0.0,null);
								if (6 < (uint)points.Length) {
									points[6] = SStack_50;
									pIVar1 = SunsetCourt_VoiceChat.Curve(points,method_00);
									SunsetCourt_VoiceChat_TypeInfo.interfaceOffsets.interfaceType = pIVar1;
									func_0x02614f88(SunsetCourt_VoiceChat_TypeInfo.interfaceOffsets,pIVar1);
									return pIVar1;
								}
							}
						}
					}
				}
			}
		}
		ThrowIndexOutOfRangeException();
	}

	private static AnimationCurve get_SquadRolloff()
	{
		SunsetCourt_VoiceChat_c *pSVar1;
		UnityEngine_AnimationCurve_o *pUVar2;

		if (*(int *)&SunsetCourt_VoiceChat_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pUVar2 = *(UnityEngine_AnimationCurve_o **) &SunsetCourt_VoiceChat_TypeInfo.interfaceOffsets.offset;
		if (pUVar2 == null) {
			pUVar2 = UnityEngine_AnimationCurve.Constant(0.0,1.0,1.0);
			pSVar1 = SunsetCourt_VoiceChat_TypeInfo;
			*(UnityEngine_AnimationCurve_o **)&SunsetCourt_VoiceChat_TypeInfo.interfaceOffsets.offset = pUVar2;
			func_0x02614f88(&pSVar1.interfaceOffsets.offset,pUVar2);
		}
		return pUVar2;
	}

	private static AnimationCurve Curve(ValueTuple<float, float>[] points)
	{
		UnityEngine_AnimationCurve_o *this;
		UnityEngine_Keyframe_array *value;
		MethodInfo *extraout_x1;
		ulong uVar1;
		UnityEngine_Keyframe_array *pUVar2;
		uint uVar3;
		ulong uVar4;
		float *pfVar5;
		UnityEngine_Keyframe_o UStack_70;
		UnityEngine_Keyframe_o UStack_50;

		this =  func_0x02615454(UnityEngine_AnimationCurve_TypeInfo,method);
		UnityEngine_AnimationCurve.ctor(this);
		if (points != null) {
			if (0 < (int)points.Length) {
				uVar4 = 0;
				uVar1 = points.Length & 0xffffffff;
				pfVar5 = &points[0].Item2;
				do {
					if (uVar1 <= uVar4) goto LAB_0287ff20;
					UStack_50.m_Time = 0.0;
					UStack_50.m_Value = 0.0;
					UStack_50.m_InTangent = 0.0;
					UStack_50.m_OutTangent = 0.0;
					UStack_50.m_OutWeight = 0.0;
					UStack_50.m_WeightedMode = 0;
					UStack_50.m_InWeight = 0.0;
					UnityEngine_Keyframe.ctor(&UStack_50,((pfVar5 + -1)).Item1 / 30.0, *pfVar5);
					if (this == null) goto LAB_0287ff24;
					UStack_70.m_OutWeight = UStack_50.m_OutWeight;
					UStack_70.m_InWeight = UStack_50.m_InWeight;
					UStack_70.m_InTangent = UStack_50.m_InTangent;
					UStack_70.m_Time = UStack_50.m_Time;
					UStack_70.m_Value = UStack_50.m_Value;
					UStack_70.m_OutTangent = UStack_50.m_OutTangent;
					UStack_70.m_WeightedMode = UStack_50.m_WeightedMode;
					UnityEngine_AnimationCurve.AddKey(this,&UStack_70);
					uVar3 = (uint)points.Length;
					uVar1 = (ulong)uVar3;
					uVar4 = uVar4 + 1;
					pfVar5 = pfVar5 + 2;
				} while ((long)uVar4 < (long)(int)uVar3);
			}
			if ((this != null) && (value = UnityEngine_AnimationCurve.get_keys(this), value != null)) {
				if (0 < (int)*(ulong *)(value + 0x18)) {
					uVar4 = 0;
					pUVar2 = value + 0x20;
					uVar1 = *(ulong *)(value + 0x18) & 0xffffffff;
					do {
						uVar3 = (uint)uVar1;
						if (uVar4 != 0) {
							if ((uVar1 <= uVar4) || (uVar3 <= (int)uVar4 - 1U)) {
		LAB_0287ff20:
								ThrowIndexOutOfRangeException();
							}
							*(float *)(pUVar2 + 8) = ((float)((ulong)*(undefined8 *)pUVar2 >> 0x20) - (float)((ulong)*(undefined8 *)(pUVar2 + -0x1c) >> 0x20)) / ((float)*(undefined8 *)pUVar2 - (float)*(undefined8 *)(pUVar2 + -0x1c));
							uVar3 = *(uint *)(value + 0x18);
						}
						if ((long)uVar4 < (long)(int)(uVar3 - 1)) {
							if (uVar3 <= (int)uVar4 + 1U) goto LAB_0287ff20;
							*(float *)(pUVar2 + 0xc) = ((float)((ulong)*(undefined8 *)(pUVar2 + 0x1c) >> 0x20) - (float)((ulong)*(undefined8 *)pUVar2 >> 0x20)) / ((float)*(undefined8 *)(pUVar2 + 0x1c) - (float)*(undefined8 *)pUVar2);
						}
						uVar1 = (ulong)*(uint *)(value + 0x18);
						uVar4 = uVar4 + 1;
						pUVar2 = pUVar2 + 0x1c;
					} while ((long)uVar4 < (long)(int)*(uint *)(value + 0x18));
				}
				UnityEngine_AnimationCurve.set_keys(this,value);
				return this;
			}
		}
		LAB_0287ff24:
		ThrowNullReferenceException();
	}

	public bool IsSpatial(string playerId)
	{
		bool bVar1;
		System_Int32_array *__this_00;
		bool bVar2;
		bool bVar3;
		System_String_o *value;
		UnityEngine_Object_o *x;
		undefined1 auStack_98 [8];
		undefined8 uStack_90;
		char cStack_88;
		undefined7 uStack_87;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSStack_80;
		int iStack_78;
		int iStack_74;
		undefined1 auStack_70 [16];
		System_Int32_array *pSStack_60;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSStack_58;
		int iStack_50;
		int iStack_4c;

		System_Collections_Generic_Dictionary<__Canon,___Canon>.GetEnumerator(auStack_98, this.voices, 0x0);
		pSStack_60 = CONCAT71(uStack_87,cStack_88);
		bVar1 = false;
		cStack_88 = '\0';
		auStack_70._8_8_ = uStack_90;
		auStack_70._0_8_ = auStack_98;
		pSStack_58 = pSStack_80;
		iStack_50 = iStack_78;
		iStack_4c = iStack_74;
		uStack_90._0_4_ = 0;
		uStack_90._4_4_ = 0;
		auStack_98 = (undefined1  [8])auStack_70;
		do {
			do {
				bVar2 = System_Collections_Generic_Dictionary_Enumerator<__Canon,___Canon>.MoveNext( auStack_70,null);
				__this_00 = pSStack_60;
				if (!bVar2) goto LAB_028800c4;
				x = pSStack_58.bounds;
				if (!bVar1) {
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar1 = true;
				}
				bVar3 = UnityEngine_Object.op_Inequality(x,null);
			} while (!bVar3);
			value = System_String.Concat("|",playerId);
			bVar3 = System_String.EndsWith(__this_00,value);
		} while (!bVar3);
		LAB_028800c4:
		System_Collections_Generic_Dictionary_Enumerator<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Dispose(auStack_98, 0x0);
		if (cStack_88 == '\0') {
			return bVar2;
		}
		FUN_0264fc44();
	}

	private void LateUpdate()
	{
		bool bVar1;
		bool bVar2;
		System_Int32_array *key;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *__this_00;
		bool bVar3;
		bool bVar4;
		int iVar5;
		UnityEngine_Camera_o *x;
		UnityEngine_Transform_o *pUVar6;
		Il2CppClass *pIVar7;
		System_String_o *pSVar8;
		SunsetCourt_NetPlayer_o *x_00;
		SunsetCourt_VoiceChat_Voice3D_o *value;
		MethodInfo *method_00;
		SunsetCourt_CourtworkAvatar_o *__this_01;
		UnityEngine_AudioSource_o *pUVar9;
		System_Collections_Generic_Dictionary_string__VoiceChat_Voice3D__o *__this_02;
		float fVar10;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		UnityEngine_Vector3_o UVar19;
		UnityEngine_Vector3_o UVar20;
		Il2CppClass *pIStack_138;
		undefined1 auStack_100 [8];
		undefined8 uStack_f8;
		char cStack_f0;
		undefined7 uStack_ef;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSStack_e8;
		int iStack_e0;
		int iStack_dc;
		SunsetCourt_VoiceChat_Voice3D_o *pSStack_d8;
		undefined1 auStack_d0 [8];
		void *pvStack_c8;
		System_Int32_array *pSStack_c0;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSStack_b8;
		undefined8 uStack_b0;

		uStack_b0._0_4_ = 0;
		uStack_b0._4_4_ = 0;
		pSStack_d8 = 0x0;
		pvStack_c8 = (void *)0x0;
		auStack_d0 = (undefined1  [8])0x0;
		pSStack_b8 = 0x0;
		pSStack_c0 = 0x0;
		if (this.initialized != false) {
			if (this.people == null) goto LAB_02880ae4;
			iVar5 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.get_Count(this.people, 0x0);
			if (iVar5 != 0) {
				x = SunsetCourt_HeadCam.Get();
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088(UnityEngine_Object_TypeInfo);
				}
				bVar3 = UnityEngine_Object.op_Equality(x,null);
				if (!bVar3) {
					if ((x != null) && (pUVar6 = UnityEngine_Component.get_transform(x), pUVar6 != null)) {
						UVar19 = UnityEngine_Transform.get_position(pUVar6);
						pUVar6 = UnityEngine_Component.get_transform(x);
						if (pUVar6 != null) {
							UVar20 = UnityEngine_Transform.get_forward(pUVar6);
							fVar10 = UVar20.z;
							fVar11 = UVar20.x;
							fVar15 = fVar11 * fVar11 + fVar10 * fVar10;
							if (fVar15 <= 0.0001) {
								pIStack_138 = *(Il2CppClass **) &UnityEngine_Vector3_TypeInfo.interfaceOffsets[4].offset;
								fVar10 = *(float *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[5].interfaceType;
							}
							else {
								if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
									func_0x02615088();
								}
								fVar15 = SQRT(fVar15);
								if (fVar15 <= 1e-05) {
									pIStack_138 = UnityEngine_Vector3_TypeInfo.interfaceOffsets.interfaceType;
									fVar10 = (float)UnityEngine_Vector3_TypeInfo.interfaceOffsets.offset;
								}
								else {
									fVar10 = fVar10 / fVar15;
									pIStack_138 = CONCAT44(0.0 / fVar15,fVar11 / fVar15);
								}
							}
							fVar11 = UnityEngine_Time.get_unscaledTime();
							if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							bVar3 = UnityEngine_Object.op_Inequality( SunsetCourt_NetSession_TypeInfo.interfaceOffsets.interfaceType, 0x0);
							if (bVar3) {
								if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
									func_0x02615088();
								}
								pIVar7 = SunsetCourt_NetSession_TypeInfo.interfaceOffsets.interfaceType;
								if (pIVar7 == null) goto LAB_02880ae4;
								bVar3 = SunsetCourt_NetSession.get_IsOnline(pIVar7);
							}
							else {
								bVar3 = false;
							}
							if (*(int *)&SunsetCourt_PlayerProfile_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							fVar12 = SunsetCourt_PlayerProfile.get_VoiceVolume();
							fVar15 = 0.0;
							if ((0.0 <= fVar12) && (fVar15 = fVar12, 1.5 < fVar12)) {
								fVar15 = 1.5;
							}
							if (this.people != null) {
								System_Collections_Generic_Dictionary<__Canon,___Canon>.GetEnumerator( auStack_100, this.people, 0x0);
								pvStack_c8 = uStack_f8;
								pSStack_c0 = CONCAT71(uStack_ef,cStack_f0);
								cStack_f0 = '\0';
								uStack_f8._0_4_ = 0;
								uStack_f8._4_4_ = 0;
								auStack_d0 = auStack_100;
								pSStack_b8 = pSStack_e8;
								bVar1 = false;
								bVar2 = false;
								uStack_b0._0_4_ = iStack_e0;
								uStack_b0._4_4_ = iStack_dc;
								auStack_100 = (undefined1  [8])auStack_d0;
								fVar12 = 1.0;
								if (fVar15 <= 1.0) {
									fVar12 = fVar15;
								}
		LAB_02880564:
								do {
									bVar4 = System_Collections_Generic_Dictionary_Enumerator<__Canon,___Canon>.MoveNext(auStack_d0,null);
									__this_00 = pSStack_b8;
									key = pSStack_c0;
									if (!bVar4) {
										System_Collections_Generic_Dictionary_Enumerator<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Dispose( auStack_100,null);
										if (cStack_f0 == '\0') {
											return;
										}
										FUN_0264fc44();
									}
								} while (((pSStack_b8 == null) || (pSVar8 = Unity_Services_Vivox_VivoxParticipant.get_PlayerId(pSStack_b8), pSVar8 == null)) || (bVar4 = Unity_Services_Vivox_VivoxParticipant.get_IsSelf(__this_00), bVar4));
								if (bVar3 == false) {
									x_00 = 0x0;
								}
								else {
									pSVar8 = Unity_Services_Vivox_VivoxParticipant.get_PlayerId(__this_00);
									if (!bVar1) {
										if (*(int *)&SunsetCourt_NetPlayer_TypeInfo.field_0xdc == 0) {
											func_0x02615088();
										}
										bVar1 = true;
									}
									x_00 = SunsetCourt_NetPlayer.FindByAuth(pSVar8);
								}
								method_00 = Method_System_Collections_Generic_Dictionary<string,_VoiceChat_Voice3D>_TryGetValue__;
								System_Collections_Generic_Dictionary<__Canon,___Canon>.TryGetValue(this.voices, key,(System___Canon_o **)&pSStack_d8,  Method_System_Collections_Generic_Dictionary<string,_VoiceChat_Voice3D>_TryGetValue__);
								if ((pSStack_d8 == null) || (bVar4 = UnityEngine_Object.op_Equality(pSStack_d8.go, 0x0), bVar4)) goto LAB_02880620;
								goto LAB_028806e4;
							}
						}
					}
		LAB_02880ae4:
					ThrowNullReferenceException();
				}
			}
		}
		return;
		LAB_02880620:
		bVar4 = UnityEngine_Object.op_Equality(x_00,null);
		if (bVar4) goto LAB_02880564;
		if (pSStack_d8 == null) {
			__this_02 = this.voices;
			value =  func_0x02615454(SunsetCourt_VoiceChat_Voice3D_TypeInfo);
			System_Object.ctor(value);
			pSStack_d8 = value;
			method_00 = Method_System_Collections_Generic_Dictionary<string,_VoiceChat_Voice3D>_set_Item__;
			System_Collections_Generic_Dictionary<__Canon,___Canon>.set_Item(__this_02, key,value,  Method_System_Collections_Generic_Dictionary<string,_VoiceChat_Voice3D>_set_Item__);
		}
		else if (fVar11 < pSStack_d8.retryAt) goto LAB_02880564;
		pSStack_d8.retryAt = fVar11 + 3.0;
		bVar4 = SunsetCourt_VoiceChat.MakeVoice(this,__this_00,pSStack_d8, method_00);
		if (!bVar4) goto LAB_02880564;
		LAB_028806e4:
		pSVar8 = Unity_Services_Vivox_VivoxParticipant.get_PlayerId(__this_00);
		pUVar9 = pSStack_d8.src;
		if (0.001 < fVar15) {
			if (!bVar2) {
				if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar2 = true;
			}
			if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if ((*(char *)((long)&SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[1].interfaceType + 5) == '\0') && (bVar4 = UnityEngine_Object.op_Equality(x_00,null), !bVar4)) {
				if (*(char *)&x_00.shownAt == '\0') {
					bVar4 = System_Collections_Generic_HashSet<__Canon>.Contains(this.muted, pSVar8,  Method_System_Collections_Generic_HashSet<string>_Contains__);
					if (!bVar4) {
						bVar4 = System_Collections_Generic_HashSet<__Canon>.Contains(this.outsiders, pSVar8,  Method_System_Collections_Generic_HashSet<string>_Contains__);
						if (!bVar4) {
							bVar4 = System_Collections_Generic_Dictionary<__Canon,_long>.ContainsKey( this.silenced,pSVar8,  Method_System_Collections_Generic_Dictionary<string,_long>_ContainsKey__);
							goto LAB_028807e4;
						}
					}
				}
			}
		}
		bVar4 = true;
		LAB_028807e4:
		if (pUVar9 != null) {
			UnityEngine_AudioSource.set_mute(pUVar9,bVar4);
			UnityEngine_AudioSource.set_volume(pSStack_d8.src,fVar12);
			bVar4 = UnityEngine_Object.op_Inequality(x_00,null);
			if (bVar4) {
				__this_01 = x_00.ownAvatar;
			}
			else {
				__this_01 = 0x0;
			}
			pUVar9 = pSStack_d8.src;
			bVar4 = UnityEngine_Object.op_Inequality(__this_01,null);
			if (pUVar9 != null) {
				fVar17 = 1.0;
				if (!bVar4) {
					fVar17 = 0.0;
				}
				UnityEngine_AudioSource.set_spatialBlend(pUVar9,fVar17);
				bVar4 = UnityEngine_Object.op_Equality(__this_01,null);
				if (!bVar4) {
					pUVar6 = UnityEngine_GameObject.get_transform(pSStack_d8.go);
					UVar20 = UnityEngine_Transform.get_position(__this_01);
					UnityEngine_Transform.set_position(pUVar6,UVar20);
					UVar20 = UnityEngine_Transform.get_position(__this_01);
					if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					fVar18 = 0.0;
					fVar14 = UVar20.x - UVar19.x;
					fVar16 = UVar20.z - UVar19.z;
					fVar17 = fVar14 * fVar14 + fVar16 * fVar16;
					if (0.01 < fVar17) {
						if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						fVar17 = SQRT(fVar17);
						if (fVar17 <= 1e-05) {
							pIVar7 = UnityEngine_Vector3_TypeInfo.interfaceOffsets.interfaceType;
							fVar13 = (float)UnityEngine_Vector3_TypeInfo.interfaceOffsets.offset;
						}
						else {
							fVar13 = fVar16 / fVar17;
							pIVar7 = CONCAT44(0.0 / fVar17,fVar14 / fVar17);
						}
						fVar17 = fVar10 * fVar13 + SUB84(pIStack_138,0) * SUB84(pIVar7,0) + (float)((ulong)pIStack_138 >> 0x20) * (float)((ulong)pIVar7 >> 0x20);
						if ((fVar17 <= 0.0) && (fVar18 = 1.0, -1.0 <= fVar17)) {
							fVar18 = -fVar17;
						}
					}
					fVar17 = fVar18 * -17800.0 + 22000.0;
					if (pSStack_d8.squad == false) {
						fVar18 = UVar20.y - UVar19.y;
						fVar16 = (SQRT(fVar16 * fVar16 + fVar14 * fVar14 + fVar18 * fVar18) + -10.0) / 20.0;
						fVar14 = 0.0;
						if ((0.0 <= fVar16) && (fVar14 = 1.0, fVar16 <= 1.0)) {
							fVar14 = fVar16;
						}
						fVar14 = fVar14 * -16000.0 + 22000.0;
						if (fVar14 <= fVar17) {
							fVar17 = fVar14;
						}
					}
					UnityEngine_AudioLowPassFilter.set_cutoffFrequency(pSStack_d8.lowPass,fVar17);
				}
				goto LAB_02880564;
			}
		}
		ThrowNullReferenceException();
	}

	private bool MakeVoice(VivoxParticipant p, VoiceChat.Voice3D v)
	{
		bool bVar1;
		System_String_o *pSVar2;
		UnityEngine_Object_o *x;
		UnityEngine_Object_o *x_00;
		UnityEngine_Object_o *x_01;
		SunsetCourt_VoiceChat_c *pSVar3;
		UnityEngine_AnimationCurve_o *curve;
		UnityEngine_AudioLowPassFilter_o *pUVar4;
		MethodInfo *method_00;
		UnityEngine_AudioLowPassFilter_o **ppUVar5;

		pSVar2 = Unity_Services_Vivox_VivoxParticipant.get_PlayerId(p);
		pSVar2 = System_String.Concat("Voice ",pSVar2);
		x =  Unity_Services_Vivox_VivoxParticipant.CreateVivoxParticipantTap(p,pSVar2,true);
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar1) {
			x_00 =  UnityEngine_GameObject.GetComponent<__Canon>(x,  Method_UnityEngine_GameObject_GetComponent<VivoxParticipantTap>__);
			x_01 =  UnityEngine_GameObject.GetComponent<__Canon>(x,  Method_UnityEngine_GameObject_GetComponent<AudioSource>__);
			bVar1 = UnityEngine_Object.op_Equality(x_00,null);
			if ((!bVar1) && (bVar1 = UnityEngine_Object.op_Equality(x_01,null), !bVar1)) {
				if (-1 < *(int *)((long)&x_00[1].monitor + 4)) {
					UnityEngine_Object.DontDestroyOnLoad(x);
					pSVar2 = Unity_Services_Vivox_VivoxParticipant.get_ChannelName(p);
					bVar1 = System_String.op_Equality(pSVar2,this.squadChannel);
					v.squad = bVar1;
					if (x_01 != null) {
						UnityEngine_AudioSource.set_spatialBlend(x_01,1.0);
						UnityEngine_AudioSource.set_spatialize(x_01,false);
						UnityEngine_AudioSource.set_dopplerLevel(x_01,0.0);
						UnityEngine_AudioSource.set_spread(x_01,35.0);
						UnityEngine_AudioSource.set_rolloffMode(x_01,2);
						UnityEngine_AudioSource.set_maxDistance(x_01,30.0);
						if (v.squad == false) {
							pSVar3 = SunsetCourt_VoiceChat_TypeInfo;
							if (*(int *)&SunsetCourt_VoiceChat_TypeInfo.field_0xdc == 0) {
								pSVar3 = func_0x02615088();
							}
							curve = SunsetCourt_VoiceChat.get_GameRolloff(pSVar3);
						}
						else {
							pSVar3 = SunsetCourt_VoiceChat_TypeInfo;
							if (*(int *)&SunsetCourt_VoiceChat_TypeInfo.field_0xdc == 0) {
								pSVar3 = func_0x02615088();
							}
							curve = SunsetCourt_VoiceChat.get_SquadRolloff(pSVar3);
						}
						UnityEngine_AudioSource.SetCustomCurve(x_01,0,curve);
						UnityEngine_AudioSource.set_priority(x_01,0x10);
						UnityEngine_AudioSource.set_ignoreListenerVolume(x_01,true);
						method_00 = 0x0;
						UnityEngine_AudioSource.set_bypassReverbZones(x_01,true);
						UnityEngine_AudioSource.set_reverbZoneMix(x_01,0.0);
						v.go = x;
						func_0x02614f88(&v.go,x);
						v.src = x_01;
						func_0x02614f88(&v.src,x_01);
						pUVar4 =  UnityEngine_GameObject.AddComponent<__Canon>(x,  Method_UnityEngine_GameObject_AddComponent<AudioLowPassFilter>__);
						ppUVar5 = &v.lowPass;
						*ppUVar5 = pUVar4;
						func_0x02614f88(ppUVar5);
						if (*ppUVar5 != null) {
							UnityEngine_AudioLowPassFilter.set_cutoffFrequency(*ppUVar5,22000.0);
							SunsetCourt_VoiceChat.ApplyVolume(p,true,method_00);
							return true;
						}
						ThrowNullReferenceException();
					}
					ThrowNullReferenceException();
				}
			}
			Unity_Services_Vivox_VivoxParticipant.DestroyVivoxParticipantTap(p);
		}
		return false;
	}

	private bool Tapped(VivoxParticipant p)
	{
		bool bVar1;
		System_String_o *key;
		Unity_Services_Vivox_VivoxParticipant_o *extraout_x1;
		Unity_Services_Vivox_VivoxParticipant_o *extraout_x1_00;
		Unity_Services_Vivox_VivoxParticipant_o *method_00;
		UnityEngine_Object_o *x;
		System_Collections_Generic_Dictionary_string__VoiceChat_Voice3D__o *__this_00;
		System___Canon_o *pSStack_28;

		method_00 = p;
		__this_00 = this.voices;
		pSStack_28 = 0x0;
		if (*(int *)&SunsetCourt_VoiceChat_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method_00 = extraout_x1_00;
		}
		key = SunsetCourt_VoiceChat.Key(p,method_00);
		if (__this_00 != null) {
			bVar1 = System_Collections_Generic_Dictionary<__Canon,___Canon>.TryGetValue(__this_00, key,&pSStack_28,  Method_System_Collections_Generic_Dictionary<string,_VoiceChat_Voice3D>_TryGetValue__);
			if (bVar1) {
				if (pSStack_28 == null) goto LAB_028813f4;
				x = *(UnityEngine_Object_o **)&pSStack_28.field_0x10;
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
			}
			else {
				bVar1 = false;
			}
			return bVar1;
		}
		LAB_028813f4:
		ThrowNullReferenceException();
	}

	private void ForgetVoice(string key)
	{
		bool bVar1;
		UnityEngine_Object_o *x;
		System___Canon_o *pSStack_28;

		pSStack_28 = 0x0;
		if (this.voices != null) {
			bVar1 = System_Collections_Generic_Dictionary<__Canon,___Canon>.TryGetValue(this.voices, key,&pSStack_28,  Method_System_Collections_Generic_Dictionary<string,_VoiceChat_Voice3D>_TryGetValue__);
			if (!bVar1) {
				return;
			}
			if (pSStack_28 != null) {
				x = *(UnityEngine_Object_o **)&pSStack_28.field_0x10;
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar1 = UnityEngine_Object.op_Inequality(x,null);
				if (bVar1) {
					if (pSStack_28 == null) goto LAB_02881558;
					UnityEngine_Object.Destroy(*(UnityEngine_Object_o **)&pSStack_28.field_0x10);
				}
				if (this.voices != null) {
					System_Collections_Generic_Dictionary<__Canon,___Canon>.Remove(this.voices, key,  Method_System_Collections_Generic_Dictionary<string,_VoiceChat_Voice3D>_Remove__);
					return;
				}
			}
		}
		LAB_02881558:
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public static VoiceChat get_I()
	{
		if (*(int *)&SunsetCourt_VoiceChat_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return  SunsetCourt_VoiceChat_TypeInfo.interfaceOffsets[1].interfaceType;
	}

	[CompilerGenerated]
	private static void set_I(VoiceChat value)
	{
		SunsetCourt_VoiceChat_c *pSVar1;
		MethodInfo *extraout_x1;

		if (*(int *)&SunsetCourt_VoiceChat_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_VoiceChat_TypeInfo,method);
		}
		pSVar1 = SunsetCourt_VoiceChat_TypeInfo;
		SunsetCourt_VoiceChat_TypeInfo.interfaceOffsets[1].interfaceType = value;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)(pSVar1.interfaceOffsets + 1) >> 0xc & 0x3f), ((ulong)(pSVar1.interfaceOffsets + 1) >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	[CompilerGenerated]
	public VoiceChat.State get_Status()
	{
		return this._Status_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Status(VoiceChat.State value)
	{
		this._Status_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public string get_StatusText()
	{
		return this._StatusText_k__BackingField;
	}

	[CompilerGenerated]
	private void set_StatusText(string value)
	{
		System_String_o **ppSVar1;

		ppSVar1 = &this._StatusText_k__BackingField;
		*ppSVar1 = value;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)ppSVar1 >> 0xc & 0x3f), ((ulong)ppSVar1 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	[CompilerGenerated]
	public float get_LocalLevel()
	{
		return this._LocalLevel_k__BackingField;
	}

	[CompilerGenerated]
	private void set_LocalLevel(float value)
	{
		this._LocalLevel_k__BackingField = value;
		return;
	}

	[CompilerGenerated]
	public bool get_Transmitting()
	{
		return this._Transmitting_k__BackingField;
	}

	[CompilerGenerated]
	private void set_Transmitting(bool value)
	{
		this._Transmitting_k__BackingField = value;
		return;
	}

	public string get_MicName()
	{
		long lVar1;
		undefined8 *puVar2;
		System_String_o *pSVar3;
		MethodInfo *extraout_x1;
		Il2CppImage *pIVar4;
		ulong uVar5;
		int *piVar6;
		Il2CppClass *pIVar7;
		long *plVar8;

		if (this.initialized == false) {
			return "DEFAULT";
		}
		pIVar7 = Unity_Services_Vivox_VivoxService_TypeInfo.interfaceOffsets.interfaceType;
		if (pIVar7 != null) {
			pIVar4 = pIVar7.image;
			uVar5 = (ulong)*(ushort *)(pIVar4 + 0x126);
			if (uVar5 != 0) {
				piVar6 = (int *)(*(long *)(pIVar4 + 0x90) + 8);
				do {
					if (*(Unity_Services_Vivox_IVivoxService_c **)(piVar6 + -2) == Unity_Services_Vivox_IVivoxService_TypeInfo) {
						pIVar4 = pIVar4 + (long)(*piVar6 + 0x37) * 0x10 + 0x130;
						goto LAB_02881730;
					}
					uVar5 = uVar5 - 1;
					piVar6 = piVar6 + 4;
				} while (uVar5 != 0);
			}
			pIVar4 = (Il2CppImage *)func_0x0265150c(pIVar7,Unity_Services_Vivox_IVivoxService_TypeInfo,0x37);
		LAB_02881730:
			lVar1 = (**(code **)pIVar4)(pIVar7,*(undefined8 *)(pIVar4 + 8));
			if (lVar1 == 0) {
				return "DEFAULT";
			}
			pIVar7 = Unity_Services_Vivox_VivoxService_TypeInfo.interfaceOffsets.interfaceType;
			if (pIVar7 != null) {
				pIVar4 = pIVar7.image;
				uVar5 = (ulong)*(ushort *)(pIVar4 + 0x126);
				if (uVar5 != 0) {
					piVar6 = (int *)(*(long *)(pIVar4 + 0x90) + 8);
					do {
						if (*(Unity_Services_Vivox_IVivoxService_c **)(piVar6 + -2) == Unity_Services_Vivox_IVivoxService_TypeInfo) {
							pIVar4 = pIVar4 + (long)(*piVar6 + 0x37) * 0x10 + 0x130;
							goto LAB_028817d8;
						}
						uVar5 = uVar5 - 1;
						piVar6 = piVar6 + 4;
					} while (uVar5 != 0);
				}
				pIVar4 = (Il2CppImage *) func_0x0265150c(pIVar7,Unity_Services_Vivox_IVivoxService_TypeInfo,0x37);
		LAB_028817d8:
				lVar1 = (**(code **)pIVar4)(pIVar7,*(undefined8 *)(pIVar4 + 8));
				if (lVar1 != 0) {
					plVar8 = *(long **)(lVar1 + 0x18);
					lVar1 = *plVar8;
					uVar5 = (ulong)*(ushort *)(lVar1 + 0x126);
					if (uVar5 != 0) {
						piVar6 = (int *)(*(long *)(lVar1 + 0x90) + 8);
						do {
							if (*(Unity_Services_Vivox_IAudioDevice_c **)(piVar6 + -2) == Unity_Services_Vivox_IAudioDevice_TypeInfo) {
								puVar2 = (undefined8 *)(lVar1 + (long)*piVar6 * 0x10 + 0x130);
								goto LAB_055e64d4;
							}
							uVar5 = uVar5 - 1;
							piVar6 = piVar6 + 4;
						} while (uVar5 != 0);
					}
					puVar2 = (undefined8 *)func_0x0265150c(plVar8,Unity_Services_Vivox_IAudioDevice_TypeInfo,0);
		LAB_055e64d4:
					pSVar3 = (*(code *)*puVar2)(plVar8,puVar2[1]);
					return pSVar3;
				}
			}
		}
		ThrowNullReferenceException();
	}

	public bool get_SquadReady()
	{
		return this.squadChannel != 0x0;
	}

	public bool get_TalkingToSquad()
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		System_String_o *pSVar4;
		long lVar5;
		undefined8 uVar6;
		ulong uVar7;
		ulong uVar8;
		System_String_o *pSVar9;
		long lVar10;

		pSVar9 = this.squadChannel;
		if (pSVar9 == null) {
			return false;
		}
		pSVar4 = this.txChannel;
		if (pSVar4 == pSVar9) {
			return true;
		}
		if (pSVar4 == null) {
			return false;
		}
		if (pSVar9 != null) {
			if (pSVar4._stringLength != pSVar9._stringLength) {
				return false;
			}
			lVar10 = (long)pSVar4._stringLength << 1;
			puVar1 = &pSVar4._firstChar;
			puVar2 = &pSVar9._firstChar;
			if (puVar1 != puVar2) {
				lVar5 = FUN_048f03bc(0,0,lVar10,0);
				uVar6 = FUN_048f03c8(lVar10,0);
				uVar7 = FUN_048f03d4(uVar6,0);
				if (7 < uVar7) {
					lVar10 = FUN_048f03e8(uVar6,8,0);
					while( true ) {
						uVar7 = FUN_048f03d4(lVar10,0);
						uVar8 = FUN_048f03d4(lVar5,0);
						if (uVar7 <= uVar8) {
							return *(long *)((long)puVar1 + lVar10) == *(long *)((long)puVar2 + lVar10);
						}
						uVar7 = FUN_048fe85c(*(undefined8 *)((long)puVar1 + lVar5), *(undefined8 *)((long)puVar2 + lVar5),0);
						if ((uVar7 & 1) != 0) break;
						lVar5 = FUN_048f03e0(lVar5,8,0);
					}
					return false;
				}
				uVar7 = FUN_048f03d4(uVar6,0);
				uVar8 = FUN_048f03d4(lVar5,0);
				if (uVar8 < uVar7) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar5) == *(char *)((long)puVar2 + lVar5);
						if (!bVar3) {
							return bVar3;
						}
						lVar5 = FUN_048f03e0(lVar5,1,0);
						uVar7 = FUN_048f03d4(uVar6,0);
						uVar8 = FUN_048f03d4(lVar5,0);
					} while (uVar8 < uVar7);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}

	[RuntimeInitializeOnLoadMethod(4)]
	private static void ResetStatics()
	{
		SunsetCourt_VoiceChat_c *pSVar1;

		if (*(int *)&SunsetCourt_VoiceChat_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&SunsetCourt_VoiceChat_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pSVar1 = SunsetCourt_VoiceChat_TypeInfo;
		SunsetCourt_VoiceChat_TypeInfo.interfaceOffsets[1].interfaceType = 0x0;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)(pSVar1.interfaceOffsets + 1) >> 0xc & 0x3f), ((ulong)(pSVar1.interfaceOffsets + 1) >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	private void Awake()
	{
		SunsetCourt_VoiceChat_c *pSVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;

		if (*(int *)&SunsetCourt_VoiceChat_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_VoiceChat_TypeInfo,method);
			method = extraout_x1_00;
		}
		if (*(int *)&SunsetCourt_VoiceChat_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_VoiceChat_TypeInfo,method);
		}
		pSVar1 = SunsetCourt_VoiceChat_TypeInfo;
		SunsetCourt_VoiceChat_TypeInfo.interfaceOffsets[1].interfaceType = this;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)(pSVar1.interfaceOffsets + 1) >> 0xc & 0x3f), ((ulong)(pSVar1.interfaceOffsets + 1) >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	private void OnDestroy()
	{
		SunsetCourt_VoiceChat_c *pSVar1;
		bool bVar2;
		System_Action_T__o *pSVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		Il2CppImage *pIVar4;
		ulong uVar5;
		int *piVar6;
		Il2CppClass *pIVar7;

		if (*(int *)&SunsetCourt_VoiceChat_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_VoiceChat_TypeInfo,method);
			method = extraout_x1_00;
		}
		if (*(int *)&SunsetCourt_VoiceChat_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_VoiceChat_TypeInfo,method);
			method = extraout_x1_02;
		}
		pIVar7 = SunsetCourt_VoiceChat_TypeInfo.interfaceOffsets[1].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(pIVar7,this);
		if (bVar2) {
			if (*(int *)&SunsetCourt_VoiceChat_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pSVar1 = SunsetCourt_VoiceChat_TypeInfo;
			SunsetCourt_VoiceChat_TypeInfo.interfaceOffsets[1].interfaceType = 0x0;
			func_0x02614f88(pSVar1.interfaceOffsets + 1,0);
		}
		if (this.initialized != false) {
			pIVar7 = Unity_Services_Vivox_VivoxService_TypeInfo.interfaceOffsets.interfaceType;
			pSVar3 = func_0x02615454(System_Action<VivoxParticipant>_TypeInfo);
			System_Action<__Canon>.ctor(pSVar3,this,(longlong)Method_SunsetCourt_VoiceChat_OnAdded__, 0x0);
			pIVar4 = pIVar7.image;
			uVar5 = (ulong)*(ushort *)(pIVar4 + 0x126);
			if (uVar5 != 0) {
				piVar6 = (int *)(*(long *)(pIVar4 + 0x90) + 8);
				do {
					if (*(Unity_Services_Vivox_IVivoxService_c **)(piVar6 + -2) == Unity_Services_Vivox_IVivoxService_TypeInfo) {
						pIVar4 = pIVar4 + (long)(*piVar6 + 0x1b) * 0x10 + 0x130;
						goto LAB_02881b8c;
					}
					uVar5 = uVar5 - 1;
					piVar6 = piVar6 + 4;
				} while (uVar5 != 0);
			}
			pIVar4 = (Il2CppImage *)func_0x0265150c(pIVar7,Unity_Services_Vivox_IVivoxService_TypeInfo,0x1b);
		LAB_02881b8c:
			(**(code **)pIVar4)(pIVar7,pSVar3,*(undefined8 *)(pIVar4 + 8));
			pIVar7 = Unity_Services_Vivox_VivoxService_TypeInfo.interfaceOffsets.interfaceType;
			pSVar3 = func_0x02615454(System_Action<VivoxParticipant>_TypeInfo);
			System_Action<__Canon>.ctor(pSVar3,this,(longlong)Method_SunsetCourt_VoiceChat_OnRemoved__, 0x0);
			pIVar4 = pIVar7.image;
			uVar5 = (ulong)*(ushort *)(pIVar4 + 0x126);
			if (uVar5 != 0) {
				piVar6 = (int *)(*(long *)(pIVar4 + 0x90) + 8);
				do {
					if (*(Unity_Services_Vivox_IVivoxService_c **)(piVar6 + -2) == Unity_Services_Vivox_IVivoxService_TypeInfo) {
						pIVar4 = pIVar4 + (long)(*piVar6 + 0x1d) * 0x10 + 0x130;
						goto LAB_02881c3c;
					}
					uVar5 = uVar5 - 1;
					piVar6 = piVar6 + 4;
				} while (uVar5 != 0);
			}
			pIVar4 = (Il2CppImage *)func_0x0265150c(pIVar7,Unity_Services_Vivox_IVivoxService_TypeInfo,0x1d);
		LAB_02881c3c:
			(**(code **)pIVar4)(pIVar7,pSVar3,*(undefined8 *)(pIVar4 + 8));
			pIVar7 = Unity_Services_Vivox_VivoxService_TypeInfo.interfaceOffsets.interfaceType;
			pSVar3 = func_0x02615454(System_Action<string>_TypeInfo);
			System_Action<__Canon>.ctor(pSVar3,this, (longlong)Method_SunsetCourt_VoiceChat_OnChannelJoined__,null);
			pIVar4 = pIVar7.image;
			uVar5 = (ulong)*(ushort *)(pIVar4 + 0x126);
			if (uVar5 != 0) {
				piVar6 = (int *)(*(long *)(pIVar4 + 0x90) + 8);
				do {
					if (*(Unity_Services_Vivox_IVivoxService_c **)(piVar6 + -2) == Unity_Services_Vivox_IVivoxService_TypeInfo) {
						pIVar4 = pIVar4 + (long)(*piVar6 + 0x17) * 0x10 + 0x130;
						goto LAB_02881cf4;
					}
					uVar5 = uVar5 - 1;
					piVar6 = piVar6 + 4;
				} while (uVar5 != 0);
			}
			pIVar4 = (Il2CppImage *)func_0x0265150c(pIVar7,Unity_Services_Vivox_IVivoxService_TypeInfo,0x17);
		LAB_02881cf4:
			(**(code **)pIVar4)(pIVar7,pSVar3,*(undefined8 *)(pIVar4 + 8));
			if (this.transcriptHooked != false) {
				pIVar7 = Unity_Services_Vivox_VivoxService_TypeInfo.interfaceOffsets.interfaceType;
				pSVar3 = func_0x02615454(System_Action<VivoxMessage>_TypeInfo);
				System_Action<__Canon>.ctor(pSVar3,0x0, (longlong)Method_SunsetCourt_VoiceModeration_OnTranscript__, 0x0);
				pIVar4 = pIVar7.image;
				uVar5 = (ulong)*(ushort *)(pIVar4 + 0x126);
				if (uVar5 != 0) {
					piVar6 = (int *)(*(long *)(pIVar4 + 0x90) + 8);
					do {
						if (*(Unity_Services_Vivox_IVivoxService_c **)(piVar6 + -2) == Unity_Services_Vivox_IVivoxService_TypeInfo) {
							pIVar4 = pIVar4 + (long)(*piVar6 + 0x2f) * 0x10 + 0x130;
							goto LAB_02881db4;
						}
						uVar5 = uVar5 - 1;
						piVar6 = piVar6 + 4;
					} while (uVar5 != 0);
				}
				pIVar4 = (Il2CppImage *) func_0x0265150c(pIVar7,Unity_Services_Vivox_IVivoxService_TypeInfo,0x2f);
		LAB_02881db4:
				(**(code **)pIVar4)(pIVar7,pSVar3,*(undefined8 *)(pIVar4 + 8));
			}
		}
		return;
	}

	public void JoinLobby(string sessionId)
	{
		System_String_o *pSVar1;
		System_String_o *extraout_x1;
		System_String_o *extraout_x1_00;
		System_String_o **ppSVar2;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_78;
		undefined8 uStack_60;
		System_Runtime_CompilerServices_IAsyncStateMachine_o *pSStack_58;
		System_Action_o *pSStack_50;
		System_Threading_Tasks_Task_TResult__o *pSStack_48;
		SunsetCourt_VoiceChat_o *pSStack_40;
		System_Runtime_CompilerServices_TaskAwaiter_o SStack_38;

		pSVar1 = sessionId;
		if (*(int *)&SunsetCourt_VoiceChat_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			pSVar1 = extraout_x1_00;
		}
		pSVar1 = SunsetCourt_VoiceChat.Clean(sessionId,pSVar1);
		pSVar1 = System_String.Concat("cw_",pSVar1);
		ppSVar2 = &this.lobbyKey;
		*ppSVar2 = pSVar1;
		func_0x02614f88(ppSVar2,pSVar1);
		this.wantChannel = *ppSVar2;
		func_0x02614f88();
		pSStack_58 = 0x0;
		uStack_60._0_4_ = 0;
		uStack_60._4_4_ = 0;
		pSStack_48 = 0x0;
		pSStack_50 = 0x0;
		SStack_38.m_task = 0x0;
		pSStack_40 = 0x0;
		if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Create(&SStack_78);
		pSStack_50 = SStack_78.m_builder.m_coreState.m_defaultContextAction;
		pSStack_58 = SStack_78.m_builder.m_coreState.m_stateMachine;
		pSStack_48 = SStack_78.m_builder.m_task;
		func_0x02614f88((ulong)&uStack_60 | 8,0);
		pSStack_40 = this;
		func_0x02614f88(&pSStack_40,this);
		uStack_60._0_4_ = -1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Start<VoiceChat_<Sync>d__69>(((ulong)&uStack_60 | 8), &uStack_60,null);
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.get_Task(((ulong)&uStack_60 | 8));
		return;
	}

	[AsyncStateMachine(typeof(VoiceChat.<LeaveLobby>d__67))]
	public Task LeaveLobby()
	{
		System_Threading_Tasks_Task_o *pSVar1;
		MethodInfo *extraout_x1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_68;
		SunsetCourt_VoiceChat__LeaveLobby_d__67_o SStack_50;

		SStack_50.__t__builder.m_builder.m_task = 0x0;
		SStack_50.__t__builder.m_builder.m_coreState.m_defaultContextAction = 0x0;
		SStack_50.__u__1.m_task = 0x0;
		SStack_50.__4__this = 0x0;
		SStack_50.__t__builder.m_builder.m_coreState.m_stateMachine = 0x0;
		SStack_50.__1__state = 0;
		SStack_50._4_4_ = 0;
		if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo.field_0xdc == 0) {
			func_0x02615088(System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo,method);
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Create(&SStack_68);
		SStack_50.__t__builder.m_builder.m_coreState.m_defaultContextAction = SStack_68.m_builder.m_coreState.m_defaultContextAction;
		SStack_50.__t__builder.m_builder.m_coreState.m_stateMachine = SStack_68.m_builder.m_coreState.m_stateMachine;
		SStack_50.__t__builder.m_builder.m_task = SStack_68.m_builder.m_task;
		func_0x02614f88((ulong)&SStack_50 | 8,0);
		SStack_50.__4__this = this;
		func_0x02614f88(&SStack_50.__4__this,this);
		SStack_50.__1__state = -1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Start<VoiceChat_<LeaveLobby>d__67>(((ulong)&SStack_50 | 8), &SStack_50,null);
		pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder.get_Task( ((ulong)&SStack_50 | 8));
		return pSVar1;
	}

	private static string Clean(string s)
	{
		bool bVar1;
		bool bVar2;
		ushort uVar3;
		System_Text_StringBuilder_o *this;
		System_String_o *pSVar4;
		int index;

		this = func_0x02615454(System_Text_StringBuilder_TypeInfo);
		System_Text_StringBuilder.ctor(this);
		if (s != null) {
			if (0 < s._stringLength) {
				bVar1 = false;
				index = 0;
				do {
					uVar3 = System_String.get_Chars(s,index);
					if (!bVar1) {
						if (*(int *)&char_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar1 = true;
					}
					bVar2 = System_Char.IsLetterOrDigit(uVar3);
					if (((bVar2) || (uVar3 == 0x5f)) || (uVar3 == 0x2d)) {
						uVar3 = System_Char.ToLowerInvariant(uVar3);
						if (this == null) goto LAB_0288202c;
						System_Text_StringBuilder.Append(this,uVar3);
					}
					index = index + 1;
				} while (index < s._stringLength);
			}
			if (this != null) {
				pSVar4 =  (*(code *)(this.klass.vtable)._2_GetHashCode.method) (this,(this.klass.vtable)._3_ToString.methodPtr);
				return pSVar4;
			}
		}
		LAB_0288202c:
		ThrowNullReferenceException();
	}

	[AsyncStateMachine(typeof(VoiceChat.<Sync>d__69))]
	private Task Sync()
	{
		System_Threading_Tasks_Task_o *pSVar1;
		MethodInfo *extraout_x1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_78;
		SunsetCourt_VoiceChat__Sync_d__69_o SStack_60;

		SStack_60.__t__builder.m_builder.m_coreState.m_stateMachine = 0x0;
		SStack_60.__1__state = 0;
		SStack_60._4_4_ = 0;
		SStack_60.__t__builder.m_builder.m_task = 0x0;
		SStack_60.__t__builder.m_builder.m_coreState.m_defaultContextAction = 0x0;
		SStack_60.__u__1.m_task = 0x0;
		SStack_60.__4__this = 0x0;
		SStack_60.__u__2.m_task = 0x0;
		SStack_60._next_5__2 = 0x0;
		if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo.field_0xdc == 0) {
			func_0x02615088(System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo,method);
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Create(&SStack_78);
		SStack_60.__t__builder.m_builder.m_coreState.m_defaultContextAction = SStack_78.m_builder.m_coreState.m_defaultContextAction;
		SStack_60.__t__builder.m_builder.m_coreState.m_stateMachine = SStack_78.m_builder.m_coreState.m_stateMachine;
		SStack_60.__t__builder.m_builder.m_task = SStack_78.m_builder.m_task;
		func_0x02614f88((ulong)&SStack_60 | 8,0);
		SStack_60.__4__this = this;
		func_0x02614f88(&SStack_60.__4__this,this);
		SStack_60.__1__state = -1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Start<VoiceChat_<Sync>d__69>(((ulong)&SStack_60 | 8), &SStack_60,null);
		pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder.get_Task( ((ulong)&SStack_60 | 8));
		return pSVar1;
	}

	[AsyncStateMachine(typeof(VoiceChat.<SyncSquad>d__70))]
	private Task SyncSquad()
	{
		System_Threading_Tasks_Task_o *pSVar1;
		MethodInfo *extraout_x1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_78;
		SunsetCourt_VoiceChat__SyncSquad_d__70_o SStack_60;

		SStack_60._next_5__2 = 0x0;
		SStack_60.__t__builder.m_builder.m_task = 0x0;
		SStack_60.__t__builder.m_builder.m_coreState.m_defaultContextAction = 0x0;
		SStack_60.__u__1.m_task = 0x0;
		SStack_60.__4__this = 0x0;
		SStack_60.__t__builder.m_builder.m_coreState.m_stateMachine = 0x0;
		SStack_60.__1__state = 0;
		SStack_60._4_4_ = 0;
		if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo.field_0xdc == 0) {
			func_0x02615088(System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo,method);
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Create(&SStack_78);
		SStack_60.__t__builder.m_builder.m_coreState.m_defaultContextAction = SStack_78.m_builder.m_coreState.m_defaultContextAction;
		SStack_60.__t__builder.m_builder.m_coreState.m_stateMachine = SStack_78.m_builder.m_coreState.m_stateMachine;
		SStack_60.__t__builder.m_builder.m_task = SStack_78.m_builder.m_task;
		func_0x02614f88((ulong)&SStack_60 | 8,0);
		SStack_60.__4__this = this;
		func_0x02614f88(&SStack_60.__4__this,this);
		SStack_60.__1__state = -1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Start<VoiceChat_<SyncSquad>d__70>(((ulong)&SStack_60 | 8), &SStack_60,null);
		pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder.get_Task( ((ulong)&SStack_60 | 8));
		return pSVar1;
	}

	[AsyncStateMachine(typeof(VoiceChat.<SyncTx>d__72))]
	private Task SyncTx()
	{
		System_Threading_Tasks_Task_o *pSVar1;
		MethodInfo *extraout_x1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_78;
		SunsetCourt_VoiceChat__SyncTx_d__72_o SStack_60;

		SStack_60.__u__1.m_task = 0x0;
		SStack_60.__t__builder.m_builder.m_task = 0x0;
		SStack_60.__t__builder.m_builder.m_coreState.m_defaultContextAction = 0x0;
		SStack_60._next_5__2 = 0x0;
		SStack_60.__4__this = 0x0;
		SStack_60.__t__builder.m_builder.m_coreState.m_stateMachine = 0x0;
		SStack_60.__1__state = 0;
		SStack_60._4_4_ = 0;
		if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo.field_0xdc == 0) {
			func_0x02615088(System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo,method);
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Create(&SStack_78);
		SStack_60.__t__builder.m_builder.m_coreState.m_defaultContextAction = SStack_78.m_builder.m_coreState.m_defaultContextAction;
		SStack_60.__t__builder.m_builder.m_coreState.m_stateMachine = SStack_78.m_builder.m_coreState.m_stateMachine;
		SStack_60.__t__builder.m_builder.m_task = SStack_78.m_builder.m_task;
		func_0x02614f88((ulong)&SStack_60 | 8,0);
		SStack_60.__4__this = this;
		func_0x02614f88(&SStack_60.__4__this,this);
		SStack_60.__1__state = -1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Start<VoiceChat_<SyncTx>d__72>(((ulong)&SStack_60 | 8), &SStack_60,null);
		pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder.get_Task( ((ulong)&SStack_60 | 8));
		return pSVar1;
	}

	public bool get_SpeechOn()
	{
		Il2CppObject *a;
		bool bVar1;
		bool bVar2;
		System_Collections_Generic_Dictionary_Enumerator_TKey__TValue__o SStack_50;

		SStack_50._getEnumeratorRetType = 0;
		SStack_50._36_4_ = 0;
		SStack_50._version = 0;
		SStack_50._index = 0;
		SStack_50._dictionary = 0x0;
		SStack_50._current.value = 0x0;
		SStack_50._current.key = 0x0;
		System_Collections_Generic_Dictionary<__Canon,___Canon>.GetEnumerator(&SStack_50,this.speech, 0x0);
		while (bVar1 = System_Collections_Generic_Dictionary_Enumerator<__Canon,___Canon>.MoveNext(&SStack_50,null), a = SStack_50._current.key, bVar1) {
			if ((*(char *)&SStack_50._current.value[1].klass != '\0') && ((bVar2 = System_String.op_Equality(SStack_50._current.key,this.channel), bVar2 || (bVar2 = System_String.op_Equality(a,this.squadChannel), bVar2)))) break;
		}
		System_Collections_Generic_Dictionary_Enumerator<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Dispose(&SStack_50,null);
		return bVar1;
	}

	public bool get_InVoice()
	{
		if (this.channel != null) {
			return this._Status_k__BackingField == 2;
		}
		return false;
	}

	private void OnChannelJoined(string ch)
	{
		bool bVar1;
		SunsetCourt_VoiceChat_Speech_o *value;
		MethodInfo *method_00;
		System_Collections_Generic_Dictionary_string__VoiceChat_Speech__o *__this_00;
		SunsetCourt_VoiceChat_Speech_o *pSStack_28;

		bVar1 = System_String.IsNullOrEmpty(ch);
		if ((bVar1) || ((((bVar1 = System_String.op_Equality(ch,this.channel), !bVar1 && (bVar1 = System_String.op_Equality(ch,this.squadChannel), !bVar1)) && (bVar1 = System_String.op_Equality(ch,this.wantChannel), !bVar1)) && (bVar1 = System_String.op_Equality(ch,this.wantSquad), !bVar1)))) {
			return;
		}
		pSStack_28 = 0x0;
		bVar1 = System_String.IsNullOrEmpty(ch);
		if (bVar1) {
			return;
		}
		if (this.speech != null) {
			method_00 = Method_System_Collections_Generic_Dictionary<string,_VoiceChat_Speech>_TryGetValue__;
			bVar1 = System_Collections_Generic_Dictionary<__Canon,___Canon>.TryGetValue(this.speech, ch,(System___Canon_o **)&pSStack_28,  Method_System_Collections_Generic_Dictionary<string,_VoiceChat_Speech>_TryGetValue__);
			if (!bVar1) {
				__this_00 = this.speech;
				value =  func_0x02615454(SunsetCourt_VoiceChat_Speech_TypeInfo);
				System_Object.ctor(value);
				pSStack_28 = value;
				if (__this_00 == null) goto LAB_02882640;
				method_00 = Method_System_Collections_Generic_Dictionary<string,_VoiceChat_Speech>_set_Item__;
				System_Collections_Generic_Dictionary<__Canon,___Canon>.set_Item(__this_00, ch,value,  Method_System_Collections_Generic_Dictionary<string,_VoiceChat_Speech>_set_Item__);
			}
			if (pSStack_28 != null) {
				if (pSStack_28.on != false) {
					return;
				}
				if (pSStack_28.busy != false) {
					return;
				}
				SunsetCourt_VoiceChat.WatchSpeechAsync(this,ch,pSStack_28,method_00);
				return;
			}
		}
		LAB_02882640:
		ThrowNullReferenceException();
	}

	private void WatchSpeech(string ch)
	{
		bool bVar1;
		SunsetCourt_VoiceChat_Speech_o *value;
		MethodInfo *method_00;
		System_Collections_Generic_Dictionary_string__VoiceChat_Speech__o *__this_00;
		SunsetCourt_VoiceChat_Speech_o *pSStack_28;

		pSStack_28 = 0x0;
		bVar1 = System_String.IsNullOrEmpty(ch);
		if (bVar1) {
			return;
		}
		if (this.speech != null) {
			method_00 = Method_System_Collections_Generic_Dictionary<string,_VoiceChat_Speech>_TryGetValue__;
			bVar1 = System_Collections_Generic_Dictionary<__Canon,___Canon>.TryGetValue(this.speech, ch,(System___Canon_o **)&pSStack_28,  Method_System_Collections_Generic_Dictionary<string,_VoiceChat_Speech>_TryGetValue__);
			if (!bVar1) {
				__this_00 = this.speech;
				value =  func_0x02615454(SunsetCourt_VoiceChat_Speech_TypeInfo);
				System_Object.ctor(value);
				pSStack_28 = value;
				if (__this_00 == null) goto LAB_02882640;
				method_00 = Method_System_Collections_Generic_Dictionary<string,_VoiceChat_Speech>_set_Item__;
				System_Collections_Generic_Dictionary<__Canon,___Canon>.set_Item(__this_00, ch,value,  Method_System_Collections_Generic_Dictionary<string,_VoiceChat_Speech>_set_Item__);
			}
			if (pSStack_28 != null) {
				if (pSStack_28.on != false) {
					return;
				}
				if (pSStack_28.busy != false) {
					return;
				}
				SunsetCourt_VoiceChat.WatchSpeechAsync(this,ch,pSStack_28,method_00);
				return;
			}
		}
		LAB_02882640:
		ThrowNullReferenceException();
	}

	[AsyncStateMachine(typeof(VoiceChat.<WatchSpeechAsync>d__83))]
	private Task WatchSpeechAsync(string ch, VoiceChat.Speech s)
	{
		System_Threading_Tasks_Task_o *pSVar1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_98;
		SunsetCourt_VoiceChat__WatchSpeechAsync_d__83_o SStack_80;

		SStack_80.__t__builder.m_builder.m_task = 0x0;
		SStack_80.__t__builder.m_builder.m_coreState.m_defaultContextAction = 0x0;
		SStack_80.ch = 0x0;
		SStack_80.s = 0x0;
		SStack_80._ok_5__2 = false;
		SStack_80._57_7_ = 0;
		SStack_80.__4__this = 0x0;
		SStack_80.__u__1.m_task = 0x0;
		SStack_80._why_5__3 = 0x0;
		SStack_80.__t__builder.m_builder.m_coreState.m_stateMachine = 0x0;
		SStack_80.__1__state = 0;
		SStack_80._4_4_ = 0;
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
		SStack_80.ch = ch;
		func_0x02614f88(&SStack_80.ch,ch);
		SStack_80.s = s;
		func_0x02614f88(&SStack_80.s,s);
		SStack_80.__1__state = -1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Start<VoiceChat_<WatchSpeechAsync>d__83>(((ulong)&SStack_80 | 8), &SStack_80,null);
		pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder.get_Task( ((ulong)&SStack_80 | 8));
		return pSVar1;
	}

	private void TickSpeech()
	{
		char cVar1;
		void *pvVar2;
		System_Int32_array *a;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSVar3;
		System_Int32_array *pSVar4;
		bool bVar5;
		MethodInfo *in_x2;
		Il2CppImage *pIVar6;
		ulong uVar7;
		int *piVar8;
		System_Int32_array *ch;
		System_Int32_array *a_00;
		Il2CppClass *pIVar9;
		float fVar10;
		undefined1 auStack_d8 [8];
		void *pvStack_d0;
		char cStack_c8;
		undefined7 uStack_c7;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSStack_c0;
		int iStack_b8;
		int iStack_b4;
		undefined4 uStack_a8;
		undefined1 auStack_a0 [8];
		void *pvStack_98;
		System_Int32_array *pSStack_90;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSStack_88;
		undefined8 uStack_80;

		uStack_80._0_4_ = 0;
		uStack_80._4_4_ = 0;
		uStack_a8 = 0;
		pvStack_98 = (void *)0x0;
		auStack_a0 = (undefined1  [8])0x0;
		pSStack_88 = 0x0;
		pSStack_90 = 0x0;
		fVar10 = UnityEngine_Time.get_unscaledTime();
		if (fVar10 < this.nextSpeechTick) {
			return;
		}
		this.nextSpeechTick = fVar10 + 1.0;
		if (this.speech != null) {
			System_Collections_Generic_Dictionary<__Canon,___Canon>.GetEnumerator(auStack_d8, this.speech, 0x0);
			pSStack_90 = CONCAT71(uStack_c7,cStack_c8);
			pvStack_98 = pvStack_d0;
			auStack_a0 = auStack_d8;
			pSStack_88 = pSStack_c0;
			uStack_80._0_4_ = iStack_b8;
			uStack_80._4_4_ = iStack_b4;
			pvStack_d0 = (void *)0x0;
			cStack_c8 = '\0';
			ch = 0x0;
			pSVar4 = 0x0;
			auStack_d8 = (undefined1  [8])auStack_a0;
		LAB_02882828:
			a_00 = pSVar4;
			bVar5 = System_Collections_Generic_Dictionary_Enumerator<__Canon,___Canon>.MoveNext( auStack_a0,null);
			pSVar3 = pSStack_88;
			a = pSStack_90;
			pvVar2 = pvStack_d0;
			if (bVar5) {
				in_x2 = 0x0;
				bVar5 = System_String.op_Inequality(pSStack_90,this.channel);
				if (bVar5) goto code_r0x02882850;
				goto LAB_02882864;
			}
			System_Collections_Generic_Dictionary_Enumerator<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Dispose(auStack_d8, 0x0);
			if (pvVar2 == (void *)0x0) {
				if (cStack_c8 == '\0') {
					if (a_00 != null) {
						in_x2 = 0x0;
						bVar5 = System_String.op_Inequality(a_00,this.wantChannel);
						if (bVar5) {
							in_x2 = 0x0;
							bVar5 = System_String.op_Inequality(a_00,this.wantSquad);
							if (bVar5) {
								if (this.speech == null) goto LAB_02882a54;
								in_x2 = Method_System_Collections_Generic_Dictionary<string,_VoiceChat_Speech>_Remove__;
								System_Collections_Generic_Dictionary<__Canon,___Canon>.Remove(this.speech, a_00,  Method_System_Collections_Generic_Dictionary<string,_VoiceChat_Speech>_Remove__);
							}
						}
					}
					if (ch == null) {
						return;
					}
					SunsetCourt_VoiceChat.WatchSpeech(this,ch,in_x2);
					return;
				}
			}
			else {
				func_0x0261545c(pvVar2);
			}
			FUN_0264fc44();
		}
		LAB_02882a54:
		ThrowNullReferenceException();
		code_r0x02882850:
		in_x2 = 0x0;
		bVar5 = System_String.op_Inequality(a,this.squadChannel);
		pSVar4 = a;
		if (!bVar5) {
		LAB_02882864:
			cVar1 = cRam000000000639dc16;
			pSVar4 = a_00;
			if (*(char *)&pSVar3.bounds != '\0') {
				if (fVar10 < *(float *)((long)&pSVar3.Length + 4)) goto LAB_02882828;
				*(float *)((long)&pSVar3.Length + 4) = fVar10 + 10.0;
				if (cVar1 == '\0') {
					func_0x02614fd4(&Unity_Services_Vivox_VivoxService_TypeInfo);
					cRam000000000639dc16 = '\x01';
				}
				pIVar9 = Unity_Services_Vivox_VivoxService_TypeInfo.interfaceOffsets.interfaceType;
				pIVar6 = pIVar9.image;
				uVar7 = (ulong)*(ushort *)(pIVar6 + 0x126);
				if (uVar7 != 0) {
					piVar8 = (int *)(*(long *)(pIVar6 + 0x90) + 8);
					do {
						if (*(Unity_Services_Vivox_IVivoxService_c **)(piVar8 + -2) == Unity_Services_Vivox_IVivoxService_TypeInfo) {
							pIVar6 = pIVar6 + (long)(*piVar8 + 0x68) * 0x10 + 0x130;
							goto LAB_028828f4;
						}
						uVar7 = uVar7 - 1;
						piVar8 = piVar8 + 4;
					} while (uVar7 != 0);
				}
				pIVar6 = (Il2CppImage *) func_0x0265150c(pIVar9,Unity_Services_Vivox_IVivoxService_TypeInfo,0x68);
		LAB_028828f4:
				in_x2 = *(MethodInfo **)(pIVar6 + 8);
				uVar7 = (**(code **)pIVar6)(pIVar9,a);
				if ((uVar7 & 1) == 0) {
					*(undefined1 *)&pSVar3.bounds = 0;
					*(float *)&pSVar3.Length = fVar10;
				}
				else if (*(char *)&pSVar3.bounds != '\0') goto LAB_02882828;
			}
			if (((*(char *)((long)&pSVar3.bounds + 1) == '\0') && (ch == null)) && (ch = 0x0, *(float *)&pSVar3.Length <= fVar10)) {
				ch = a;
			}
		}
		goto LAB_02882828;
	}

	private static long get_NowMs()
	{
		longlong lVar1;
		System_DateTimeOffset_o SStack_30;

		if (*(int *)&System_DateTimeOffset_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		SStack_30 = System_DateTimeOffset.get_UtcNow();
		lVar1 = System_DateTimeOffset.ToUnixTimeMilliseconds(&SStack_30);
		return lVar1;
	}

	public void Silence(string playerId, int mins)
	{
		bool bVar1;
		int iVar2;
		SunsetCourt_VoiceChat_c *method_00;
		longlong lVar3;
		MethodInfo *method_01;
		long value;
		longlong lStack_28;

		lStack_28 = 0;
		bVar1 = System_String.IsNullOrEmpty(playerId);
		if (bVar1) {
			return;
		}
		if (this.silenced != null) {
			iVar2 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.get_Count(this.silenced, 0x0);
			if (0xff < iVar2) {
				if (this.silenced == null) goto LAB_02882d0c;
				bVar1 = System_Collections_Generic_Dictionary<__Canon,_long>.ContainsKey(this.silenced, playerId,  Method_System_Collections_Generic_Dictionary<string,_long>_ContainsKey__);
				if (!bVar1) {
					if (this.silenced == null) goto LAB_02882d0c;
					System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Clear(this.silenced, 0x0);
				}
			}
			method_00 = SunsetCourt_VoiceChat_TypeInfo;
			if (*(int *)&SunsetCourt_VoiceChat_TypeInfo.field_0xdc == 0) {
				method_00 = func_0x02615088();
			}
			lVar3 = SunsetCourt_VoiceChat.get_NowMs(method_00);
			if (0x275f < mins) {
				mins = 0x2760;
			}
			if (mins < 2) {
				mins = 1;
			}
			if (this.silenced != null) {
				value = lVar3 + (ulong)(uint)mins * 60000;
				method_01 = Method_System_Collections_Generic_Dictionary<string,_long>_TryGetValue__;
				bVar1 = System_Collections_Generic_Dictionary<__Canon,_long>.TryGetValue(this.silenced, playerId,&lStack_28,  Method_System_Collections_Generic_Dictionary<string,_long>_TryGetValue__);
				if ((!bVar1) || (lStack_28 < value)) {
					if (this.silenced == null) goto LAB_02882d0c;
					method_01 = Method_System_Collections_Generic_Dictionary<string,_long>_set_Item__;
					System_Collections_Generic_Dictionary<__Canon,_long>.set_Item(this.silenced, playerId,value,  Method_System_Collections_Generic_Dictionary<string,_long>_set_Item__);
				}
				if (this.outsiders != null) {
					System_Collections_Generic_HashSet<__Canon>.Add(this.outsiders, playerId, Method_System_Collections_Generic_HashSet<string>_Add__);
					SunsetCourt_VoiceChat.MuteAll(this,playerId,true,method_01);
					return;
				}
			}
		}
		LAB_02882d0c:
		ThrowNullReferenceException();
	}

	private void MuteAll(string playerId, bool mute)
	{
		long lVar1;
		System_Int32_array *__this_00;
		bool bVar2;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_01;
		System_String_o *a;
		undefined1 auStack_88 [8];
		long lStack_80;
		char cStack_78;
		undefined7 uStack_77;
		undefined4 uStack_68;
		undefined1 auStack_60 [16];
		System_Int32_array *pSStack_50;

		uStack_68 = 0;
		if ((this.people != null) && (__this_01 = System_Collections_Generic_Dictionary<__Canon,___Canon>.get_Values( this.people,  Method_System_Collections_Generic_Dictionary<string,_VivoxParticipant>_get_Values__), __this_01 != null))
		{
			System_Collections_Generic_Dictionary_ValueCollection<__Canon,___Canon>.GetEnumerator( auStack_88,__this_01,null);
			auStack_60._8_8_ = lStack_80;
			pSStack_50 = CONCAT71(uStack_77,cStack_78);
			lStack_80 = 0;
			auStack_60._0_8_ = auStack_88;
			cStack_78 = '\0';
			auStack_88 = (undefined1  [8])auStack_60;
			while (bVar2 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<__Canon,___Canon>.MoveNext(auStack_60,null), __this_00 = pSStack_50, lVar1 = lStack_80, bVar2) {
				if ((pSStack_50 != null) && (bVar2 = Unity_Services_Vivox_VivoxParticipant.get_IsSelf(pSStack_50), !bVar2)) {
					a = Unity_Services_Vivox_VivoxParticipant.get_PlayerId(__this_00);
					bVar2 = System_String.op_Inequality(a,playerId);
					if (!bVar2) {
						if (mute) {
							Unity_Services_Vivox_VivoxParticipant.MutePlayerLocally(__this_00);
						}
						else {
							Unity_Services_Vivox_VivoxParticipant.UnmutePlayerLocally(__this_00);
						}
					}
				}
			}
			System_Collections_Generic_Dictionary_ValueCollection_Enumerator<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Dispose( auStack_88,null);
			if (lVar1 == 0) {
				if (cStack_78 == '\0') {
					return;
				}
			}
			else {
				func_0x0261545c(lVar1);
			}
			FUN_0264fc44();
		}
		ThrowNullReferenceException();
	}

	public Task<bool> EnsureReady()
	{
		System_Threading_Tasks_Task_TResult__o *pSVar1;
		MethodInfo *extraout_x1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o SStack_68;
		SunsetCourt_VoiceChat__EnsureLogin_d__92_o SStack_50;

		SStack_50.__u__1.m_task = 0x0;
		SStack_50.__4__this = 0x0;
		SStack_50.__t__builder.m_coreState.m_stateMachine = 0x0;
		SStack_50.__1__state = 0;
		SStack_50._4_4_ = 0;
		SStack_50.__t__builder.m_task = 0x0;
		SStack_50.__t__builder.m_coreState.m_defaultContextAction = 0x0;
		if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo.field_0xdc == 0) {
			func_0x02615088(System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo,method);
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>.Create(&SStack_68,null);
		SStack_50.__t__builder.m_coreState.m_defaultContextAction = SStack_68.m_coreState.m_defaultContextAction;
		SStack_50.__t__builder.m_coreState.m_stateMachine = SStack_68.m_coreState.m_stateMachine;
		SStack_50.__t__builder.m_task = SStack_68.m_task;
		func_0x02614f88((ulong)&SStack_50 | 8,0);
		SStack_50.__4__this = this;
		func_0x02614f88(&SStack_50.__4__this,this);
		SStack_50.__1__state = -1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.Start<VoiceChat_<EnsureLogin>d__92>( ((ulong)&SStack_50 | 8),&SStack_50,null);
		pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.get_Task( ((ulong)&SStack_50 | 8),  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_get_Task__);
		return pSVar1;
	}

	[AsyncStateMachine(typeof(VoiceChat.<EnsureLogin>d__92))]
	private Task<bool> EnsureLogin()
	{
		System_Threading_Tasks_Task_TResult__o *pSVar1;
		MethodInfo *extraout_x1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TResult__o SStack_68;
		SunsetCourt_VoiceChat__EnsureLogin_d__92_o SStack_50;

		SStack_50.__u__1.m_task = 0x0;
		SStack_50.__4__this = 0x0;
		SStack_50.__t__builder.m_coreState.m_stateMachine = 0x0;
		SStack_50.__1__state = 0;
		SStack_50._4_4_ = 0;
		SStack_50.__t__builder.m_task = 0x0;
		SStack_50.__t__builder.m_coreState.m_defaultContextAction = 0x0;
		if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo.field_0xdc == 0) {
			func_0x02615088(System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_TypeInfo,method);
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder<__Il2CppFullySharedGenericType>.Create(&SStack_68,null);
		SStack_50.__t__builder.m_coreState.m_defaultContextAction = SStack_68.m_coreState.m_defaultContextAction;
		SStack_50.__t__builder.m_coreState.m_stateMachine = SStack_68.m_coreState.m_stateMachine;
		SStack_50.__t__builder.m_task = SStack_68.m_task;
		func_0x02614f88((ulong)&SStack_50 | 8,0);
		SStack_50.__4__this = this;
		func_0x02614f88(&SStack_50.__4__this,this);
		SStack_50.__1__state = -1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.Start<VoiceChat_<EnsureLogin>d__92>( ((ulong)&SStack_50 | 8),&SStack_50,null);
		pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>.get_Task( ((ulong)&SStack_50 | 8),  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder<bool>_get_Task__);
		return pSVar1;
	}

	private void RequestMic()
	{
		System_String_o *pSVar1;
		bool bVar2;
		System_String_array *pSVar3;
		undefined8 *puVar4;
		undefined8 uVar5;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		long lVar6;
		ulong uVar7;
		int *piVar8;
		long *plVar9;

		if (this.permissionAsked == false) {
			this.permissionAsked = true;
			bVar2 = UnityEngine_Android_Permission.HasUserAuthorizedPermission("android.permission.RECORD_AUDIO");
			if (!bVar2) {
				UnityEngine_Android_Permission.RequestUserPermission("android.permission.RECORD_AUDIO");
			}
			pSVar3 = UnityEngine_Microphone.get_devices();
			if (*(char *)((long)&pSVar3.Length + 3) < '\0') {
				if (*(int *)&UnityEngine_Debug_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				pSVar1 = "no mic";
				uVar5 = 0;
				if (*(int *)&UnityEngine_Debug_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
					uVar5 = extraout_x1_00;
				}
				if (*(int *)&UnityEngine_Debug_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				plVar9 = *(long **)&UnityEngine_Debug_TypeInfo.interfaceOffsets.offset;
				lVar6 = *plVar9;
				uVar7 = (ulong)*(ushort *)(lVar6 + 0x126);
				if (uVar7 != 0) {
					piVar8 = (int *)(*(long *)(lVar6 + 0x90) + 8);
					do {
						if (*(UnityEngine_ILogger_c **)(piVar8 + -2) == UnityEngine_ILogger_TypeInfo) {
							puVar4 = (undefined8 *)(lVar6 + (long)(*piVar8 + 3) * 0x10 + 0x130);
							goto LAB_058cdfac;
						}
						uVar7 = uVar7 - 1;
						piVar8 = piVar8 + 4;
					} while (uVar7 != 0);
				}
				puVar4 = (undefined8 *)func_0x0265150c(plVar9,UnityEngine_ILogger_TypeInfo,3);
		LAB_058cdfac:
				(*(code *)*puVar4)(plVar9,3,pSVar1,puVar4[1]);
				return;
			}
		}
		return;
	}

	private static string Key(VivoxParticipant p)
	{
		int iVar1;
		System_String_o *pSVar2;
		Il2CppClass *pIVar3;
		Il2CppClass *pIVar4;
		System_String_o *pSVar5;
		Il2CppClass *pIVar6;
		Il2CppClass *pIVar7;
		undefined1 auVar8 [16];

		auVar8._8_8_ = method;
		auVar8._0_8_ = p;
		if (p != null) {
			pIVar3 =  Unity_Services_Vivox_VivoxParticipant.get_ChannelName(p);
			pIVar4 = Unity_Services_Vivox_VivoxParticipant.get_PlayerId(p);
			pSVar2 = "|";
			pIVar7 = "|";
			pIVar6 = pIVar4;
			if (((((pIVar3 != null) && (*(int *)&pIVar3.name != 0)) && (pIVar7 = pIVar3, "|" != null)) && (("|"._stringLength != 0 && (pIVar6 = "|", pIVar4 != null)))) && (*(int *)&pIVar4.name != 0)) {
				pSVar5 =  func_0x0262c958("|"._stringLength + *(int *)&pIVar3.name + *(int *)&pIVar4.name,"|",pIVar4,0);
				FUN_047d481c(pSVar5,0,pIVar3);
				FUN_047d481c(pSVar5,*(undefined4 *)&pIVar3.name,pSVar2);
				FUN_047d481c(pSVar5,pSVar2._stringLength + *(int *)&pIVar3.name,pIVar4);
				return pSVar5;
			}
			if ((pIVar7 == null) || (iVar1 = *(int *)&pIVar7.name, iVar1 == 0)) {
				if ((pIVar6 == null) || (pIVar7 = pIVar6, *(int *)&pIVar6.name == 0)) {
					pIVar7 = string_TypeInfo.interfaceOffsets.interfaceType;
				}
			}
			else if ((pIVar6 != null) && (*(int *)&pIVar6.name != 0)) {
				pIVar3 = func_0x0262c958(*(int *)&pIVar6.name + iVar1,pIVar6,pIVar4,0);
				FUN_047d481c(pIVar3,0,pIVar7);
				FUN_047d481c(pIVar3,iVar1,pIVar6);
				pIVar7 = pIVar3;
			}
			return pIVar7;
		}
		ThrowNullReferenceException(auVar8._0_8_,auVar8._8_8_);
	}

	private void OnAdded(VivoxParticipant p)
	{
		bool bVar1;
		int iVar2;
		System_String_o *pSVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_01;
		int volume;
		System_Collections_Generic_Dictionary_string__long__o *__this_00;
		System_Collections_Generic_Dictionary_string__VivoxParticipant__o *__this_01;
		System_Collections_Generic_HashSet_string__o *pSVar4;
		float fVar5;
		float fVar6;
		double dVar7;
		double dVar8;
		double dStack_38;

		if (p == null) {
		LAB_02883308:
			ThrowNullReferenceException();
		}
		pSVar3 = Unity_Services_Vivox_VivoxParticipant.get_ChannelName(p);
		bVar1 = System_String.op_Inequality(pSVar3,this.channel);
		method_00 = extraout_x1;
		if (bVar1) {
			pSVar3 = Unity_Services_Vivox_VivoxParticipant.get_ChannelName(p);
			bVar1 = System_String.op_Inequality(pSVar3,this.squadChannel);
			method_00 = extraout_x1_00;
			if (bVar1) {
				pSVar3 = Unity_Services_Vivox_VivoxParticipant.get_ChannelName(p);
				bVar1 = System_String.op_Inequality(pSVar3,this.wantChannel);
				method_00 = extraout_x1_01;
				if (bVar1) {
					pSVar3 = Unity_Services_Vivox_VivoxParticipant.get_ChannelName(p);
					bVar1 = System_String.op_Inequality(pSVar3,this.wantSquad);
					method_00 = extraout_x1_02;
					if (bVar1) {
						bVar1 = Unity_Services_Vivox_VivoxParticipant.get_IsSelf(p);
						if (bVar1) {
							return;
						}
						Unity_Services_Vivox_VivoxParticipant.MutePlayerLocally(p);
						return;
					}
				}
			}
		}
		__this_01 = this.people;
		if (*(int *)&SunsetCourt_VoiceChat_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method_00 = extraout_x1_03;
		}
		pSVar3 = SunsetCourt_VoiceChat.Key(p,method_00);
		if (__this_01 == null) goto LAB_02883308;
		System_Collections_Generic_Dictionary<__Canon,___Canon>.set_Item(__this_01, pSVar3,p,  Method_System_Collections_Generic_Dictionary<string,_VivoxParticipant>_set_Item__);
		bVar1 = Unity_Services_Vivox_VivoxParticipant.get_IsSelf(p);
		if (bVar1) {
			return;
		}
		pSVar4 = this.outsiders;
		pSVar3 = Unity_Services_Vivox_VivoxParticipant.get_PlayerId(p);
		if (pSVar4 == null) goto LAB_02883308;
		System_Collections_Generic_HashSet<__Canon>.Remove(pSVar4,pSVar3, Method_System_Collections_Generic_HashSet<string>_Remove__);
		pSVar4 = this.muted;
		pSVar3 = Unity_Services_Vivox_VivoxParticipant.get_PlayerId(p);
		if (pSVar4 == null) goto LAB_02883308;
		bVar1 = System_Collections_Generic_HashSet<__Canon>.Contains(pSVar4,pSVar3,  Method_System_Collections_Generic_HashSet<string>_Contains__);
		if (bVar1) goto LAB_028832e8;
		__this_00 = this.silenced;
		pSVar3 = Unity_Services_Vivox_VivoxParticipant.get_PlayerId(p);
		if (__this_00 == null) goto LAB_02883308;
		bVar1 = System_Collections_Generic_Dictionary<__Canon,_long>.ContainsKey(__this_00, pSVar3,  Method_System_Collections_Generic_Dictionary<string,_long>_ContainsKey__);
		if (bVar1) {
		LAB_028832e8:
			Unity_Services_Vivox_VivoxParticipant.MutePlayerLocally(p);
		}
		else {
			pSVar3 = Unity_Services_Vivox_VivoxParticipant.get_PlayerId(p);
			bVar1 = SunsetCourt_Social.Blocks(pSVar3,method_01);
			if (bVar1) goto LAB_028832e8;
		}
		if (p == null) {
			return;
		}
		bVar1 = Unity_Services_Vivox_VivoxParticipant.get_IsSelf(p);
		if (bVar1) {
			return;
		}
		if (*(int *)&SunsetCourt_PlayerProfile_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		fVar5 = SunsetCourt_PlayerProfile.get_VoiceVolume();
		fVar6 = 0.01;
		if ((0.01 <= fVar5) && (fVar6 = fVar5, 2.0 < fVar5)) {
			fVar6 = 2.0;
		}
		fVar6 = (float)func_0x05c33b40(fVar6);
		dVar8 = (double)(fVar6 * 20.0);
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		dVar7 = (double)func_0x05c33aa0(dVar8,&dStack_38);
		if (0.0 <= fVar6 * 20.0) {
			if (dVar7 != 0.5) {
				dStack_38 = (double)(long)(dVar8 + 0.5);
				goto LAB_02881238;
			}
			dVar8 = 1.0;
		}
		else {
			if (dVar7 != -0.5) {
				dStack_38 = (double)(long)(dVar8 + -0.5);
				goto LAB_02881238;
			}
			dVar8 = -1.0;
		}
		if (((long)dStack_38 & 1U) != 0) {
			dStack_38 = dStack_38 + dVar8;
		}
		LAB_02881238:
		volume = (int)dStack_38;
		if (0x31 < volume) {
			volume = 0x32;
		}
		if (volume < -0x31) {
			volume = -0x32;
		}
		iVar2 = Unity_Services_Vivox_VivoxParticipant.get_LocalVolume(p);
		if (iVar2 != volume) {
			Unity_Services_Vivox_VivoxParticipant.SetLocalVolume(p,volume);
		}
		return;
	}

	private static void ApplyVolume(VivoxParticipant p, bool tapped)
	{
		bool bVar1;
		int iVar2;
		int volume;
		float fVar3;
		float fVar4;
		double dVar5;
		double dVar6;
		double dStack_38;

		if (p == null) {
			return;
		}
		bVar1 = Unity_Services_Vivox_VivoxParticipant.get_IsSelf(p);
		if (bVar1) {
			return;
		}
		if (*(int *)&SunsetCourt_PlayerProfile_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		fVar3 = SunsetCourt_PlayerProfile.get_VoiceVolume();
		fVar4 = 0.01;
		if ((0.01 <= fVar3) && (fVar4 = fVar3, 2.0 < fVar3)) {
			fVar4 = 2.0;
		}
		fVar3 = 1.0;
		if (1.0 <= fVar4 || !tapped) {
			fVar3 = fVar4;
		}
		fVar4 = (float)func_0x05c33b40(fVar3);
		dVar6 = (double)(fVar4 * 20.0);
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		dVar5 = (double)func_0x05c33aa0(dVar6,&dStack_38);
		if (0.0 <= fVar4 * 20.0) {
			if (dVar5 != 0.5) {
				dStack_38 = (double)(long)(dVar6 + 0.5);
				goto LAB_02881238;
			}
			dVar6 = 1.0;
		}
		else {
			if (dVar5 != -0.5) {
				dStack_38 = (double)(long)(dVar6 + -0.5);
				goto LAB_02881238;
			}
			dVar6 = -1.0;
		}
		if (((long)dStack_38 & 1U) != 0) {
			dStack_38 = dStack_38 + dVar6;
		}
		LAB_02881238:
		volume = (int)dStack_38;
		if (0x31 < volume) {
			volume = 0x32;
		}
		if (volume < -0x31) {
			volume = -0x32;
		}
		iVar2 = Unity_Services_Vivox_VivoxParticipant.get_LocalVolume(p);
		if (iVar2 != volume) {
			Unity_Services_Vivox_VivoxParticipant.SetLocalVolume(p,volume);
		}
		return;
	}

	private void OnRemoved(VivoxParticipant p)
	{
		bool bVar1;
		System_String_o *pSVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar3;
		MethodInfo *method_00;
		System_Collections_Generic_Dictionary_string__VivoxParticipant__o *__this_00;

		if (p != null) {
			pSVar2 = Unity_Services_Vivox_VivoxParticipant.get_PlayerId(p);
			if (pSVar2 != null) {
				__this_00 = this.people;
				pMVar3 = extraout_x1;
				if (*(int *)&SunsetCourt_VoiceChat_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
					pMVar3 = extraout_x1_00;
				}
				pSVar2 = SunsetCourt_VoiceChat.Key(p,pMVar3);
				if (__this_00 == null) goto LAB_028834b8;
				pMVar3 = Method_System_Collections_Generic_Dictionary<string,_VivoxParticipant>_Remove__;
				System_Collections_Generic_Dictionary<__Canon,___Canon>.Remove(__this_00, pSVar2,  Method_System_Collections_Generic_Dictionary<string,_VivoxParticipant>_Remove__);
				pSVar2 = SunsetCourt_VoiceChat.Key(p,method_00);
				SunsetCourt_VoiceChat.ForgetVoice(this,pSVar2,pMVar3);
				bVar1 = Unity_Services_Vivox_VivoxParticipant.get_IsSelf(p);
				if (!bVar1) {
					Unity_Services_Vivox_VivoxParticipant.DestroyVivoxParticipantTap(p);
				}
			}
			return;
		}
		LAB_028834b8:
		ThrowNullReferenceException();
	}

	private void ClearPeople(string ch)
	{
		uint uVar1;
		undefined8 key;
		System_Int32_array *item;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *__this_00;
		bool bVar2;
		System_Collections_Generic_List_T__o *__this_01;
		System_String_o *a;
		long *plVar3;
		undefined8 extraout_x1;
		MethodInfo *pMVar4;
		System_Object_array *pSVar5;
		void *pvVar6;
		int iVar7;
		undefined1 auStack_d8 [8];
		void *pvStack_d0;
		char cStack_c8;
		undefined7 uStack_c7;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSStack_c0;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *pSStack_b8;
		undefined4 uStack_a8;
		undefined1 auStack_a0 [32];
		undefined1 auStack_80 [8];
		void *pvStack_78;
		System_Int32_array *pSStack_70;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSStack_68;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *pSStack_60;

		pSStack_60 = 0x0;
		auStack_a0._0_8_ = 0x0;
		auStack_a0._8_8_ = (void *)0x0;
		auStack_a0._16_8_ = 0x0;
		uStack_a8 = 0;
		pvStack_78 = (void *)0x0;
		auStack_80 = (undefined1  [8])0x0;
		pSStack_68 = 0x0;
		pSStack_70 = 0x0;
		__this_01 =  func_0x02615454(System_Collections_Generic_List<string>_TypeInfo);
		System_Collections_Generic_List<__Canon>.ctor(__this_01,Method_System_Collections_Generic_List<string>__ctor__);
		if (this.people != null) {
			System_Collections_Generic_Dictionary<__Canon,___Canon>.GetEnumerator(auStack_d8, this.people, 0x0);
			pvStack_78 = pvStack_d0;
			pSStack_70 = CONCAT71(uStack_c7,cStack_c8);
			pvStack_d0 = (void *)0x0;
			auStack_80 = auStack_d8;
			pSStack_68 = pSStack_c0;
			pSStack_60 = pSStack_b8;
			cStack_c8 = '\0';
			auStack_d8 = (undefined1  [8])auStack_80;
		LAB_02883620:
			bVar2 = System_Collections_Generic_Dictionary_Enumerator<__Canon,___Canon>.MoveNext( auStack_80,null);
			__this_00 = pSStack_68;
			item = pSStack_70;
			if (bVar2) {
				if (pSStack_68 != null) goto code_r0x02883638;
				goto LAB_02883654;
			}
			iVar7 = 6;
			pvVar6 = pvStack_d0;
			while (System_Collections_Generic_Dictionary_Enumerator<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Dispose(auStack_d8,null), pvVar6 != (void *)0x0) {
				func_0x0261545c(pvVar6);
				if ((int)extraout_x1 == 2) {
					func_0x05c339b0(iVar7);
					cStack_c8 = '\x01';
					func_0x05c339c0();
					iVar7 = 0;
					pvVar6 = pvStack_d0;
				}
				else {
					if ((int)extraout_x1 != 1) {
						func_0x022eded8(extraout_x1,auStack_d8);
						FUN_02708c2c(iVar7);
					}
					plVar3 = (long *)func_0x05c339b0(iVar7);
					pvVar6 = (void *)*plVar3;
					pvStack_d0 = pvVar6;
					func_0x05c339c0();
					iVar7 = 0;
				}
			}
			if (cStack_c8 != '\0') {
		LAB_02883834:
				FUN_0264fc44();
			}
			if ((iVar7 == 6) || (iVar7 == 0)) {
				if (__this_01 == null) goto LAB_02883830;
				System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_d8,__this_01, 0x0);
				auStack_a0._8_8_ = pvStack_d0;
				auStack_a0._16_8_ = CONCAT71(uStack_c7,cStack_c8);
				pvStack_d0 = (void *)0x0;
				auStack_a0._0_8_ = auStack_d8;
				cStack_c8 = '\0';
				auStack_d8 = (undefined1  [8])auStack_a0;
				while (bVar2 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(auStack_a0, 0x0), key = auStack_a0._16_8_, bVar2) {
					pMVar4 = Method_System_Collections_Generic_Dictionary<string,_VivoxParticipant>_Remove__;
					System_Collections_Generic_Dictionary<__Canon,___Canon>.Remove(this.people, auStack_a0._16_8_,  Method_System_Collections_Generic_Dictionary<string,_VivoxParticipant>_Remove__);
					SunsetCourt_VoiceChat.ForgetVoice(this,key,pMVar4);
				}
				System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_d8, 0x0);
				if (cStack_c8 != '\0') goto LAB_02883834;
				if ((this.channel == null) && (this.squadChannel == null)) {
					if (this.levels == null) goto LAB_02883830;
					System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Clear(this.levels, 0x0);
				}
			}
			return;
		}
		LAB_02883830:
		ThrowNullReferenceException();
		code_r0x02883638:
		a = Unity_Services_Vivox_VivoxParticipant.get_ChannelName(pSStack_68);
		bVar2 = System_String.op_Inequality(a,ch);
		if (!bVar2) {
		LAB_02883654:
			pMVar4 = Method_System_Collections_Generic_List<string>_Add__;
			if (__this_01 != null) {
				pSVar5 = __this_01._items;
				__this_01._version = __this_01._version + 1;
				if (pSVar5 != null) {
					uVar1 = __this_01._size;
					if (uVar1 < (uint)pSVar5.Length) {
						__this_01._size = uVar1 + 1;
						pSVar5[(int)uVar1] = &item.obj;
						func_0x02614f88(pSVar5.m_Items + (int)uVar1,item);
					}
					else {
						System_Collections_Generic_List<__Canon>.AddWithResize(__this_01,item, *(MethodInfo_35D41F4 **)(*(long *)(pMVar4 + 0x38) + 0x58));
					}
					if ((__this_00 != null) && (bVar2 = Unity_Services_Vivox_VivoxParticipant.get_IsSelf(__this_00), !bVar2)) {
						Unity_Services_Vivox_VivoxParticipant.DestroyVivoxParticipantTap(__this_00);
					}
					goto LAB_02883620;
				}
			}
			ThrowNullReferenceException();
		}
		goto LAB_02883620;
	}

	public bool IsMuted(NetPlayer np)
	{
		uint uVar1;
		uint uVar2;
		MethodInfo *pMVar3;
		bool bVar4;
		int iVar5;
		System_String_o *pSVar6;
		MethodInfo **ppMVar7;
		System_InvalidOperationException_o *__this_00;
		long lVar8;
		System_Int32_array *pSVar9;
		ulonglong uVar10;
		System_Collections_Generic_IEqualityComparer_T__c *pSVar11;
		ulong uVar12;
		int *piVar13;
		System_Collections_Generic_HashSet_string__o *pSVar14;
		System_Collections_Generic_IEqualityComparer_T__o *pSVar15;
		Il2CppObject *pIVar16;
		System_Collections_Generic_HashSet_Slot_T__array *pSVar17;
		int iVar18;

		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar4 = UnityEngine_Object.op_Inequality(np,null);
		if (!bVar4) {
			return false;
		}
		if (np != null) {
			pSVar14 = this.muted;
			pSVar6 = SunsetCourt_NetPlayer.get_AuthId(np);
			pMVar3 = Method_System_Collections_Generic_HashSet<string>_Contains__;
			if (pSVar14 != null) {
				if (pSVar14._buckets != null) {
					iVar5 = FUN_045d6e5c(pSVar14,pSVar6, *(undefined8 *) (*(long *)(Method_System_Collections_Generic_HashSet<string>_Contains__ + 0x38) + 0x98));
					pSVar9 = pSVar14._buckets;
					if (pSVar9 == null) {
		LAB_045d2270:
						ThrowNullReferenceException();
					}
					uVar2 = (uint)pSVar9.Length;
					iVar18 = 0;
					if (uVar2 != 0) {
						iVar18 = iVar5 / (int)uVar2;
					}
					uVar1 = iVar5 - iVar18 * uVar2;
					if (uVar2 <= uVar1) {
		LAB_045d2230:
						ThrowIndexOutOfRangeException();
					}
					uVar2 = pSVar9[uVar1] - 1;
					if (-1 < (int)uVar2) {
						pSVar17 = pSVar14._slots;
						if (pSVar17 == null) goto LAB_045d2270;
						uVar10 = pSVar17.Length;
						iVar18 = 0;
						do {
							if ((uint)uVar10 <= uVar2) goto LAB_045d2230;
							if (pSVar17[uVar2].hashCode == iVar5) {
								pSVar15 = pSVar14._comparer;
								if (pSVar15 == null) goto LAB_045d2270;
								pIVar16 = pSVar17[uVar2].value;
								lVar8 = *(long *)(*(long *)(pMVar3 + 0x38) + 0xa0);
								if ((*(ushort *)(lVar8 + 0x12d) & 1) == 0) {
									lVar8 = func_0x02650e4c(lVar8);
								}
								pSVar11 = pSVar15.klass;
								uVar12 = (ulong)*(ushort *)&pSVar11.field_0x126;
								if (uVar12 != 0) {
									piVar13 = (int *)(*(long *)&pSVar11.field_0x90 + 8);
									do {
										if (*(long *)(piVar13 + -2) == lVar8) {
											ppMVar7 = &pSVar11.vtable[(long)*piVar13 + -1].method;
											goto LAB_045d21d0;
										}
										uVar12 = uVar12 - 1;
										piVar13 = piVar13 + 4;
									} while (uVar12 != 0);
								}
								ppMVar7 = (MethodInfo **)func_0x0265150c(pSVar15,lVar8,0);
		LAB_045d21d0:
								uVar12 = (*(code *)*ppMVar7)(pSVar15,pIVar16,pSVar6,ppMVar7[1]);
								if ((uVar12 & 1) != 0) {
									return true;
								}
								uVar10 = pSVar17.Length;
							}
							if ((int)(uint)uVar10 <= iVar18) {
								func_0x02614fe8(&System_InvalidOperationException_TypeInfo);
								__this_00 = func_0x02615454();
								pSVar6 = func_0x02614fe8(&"Operations that change non-concurrent collections must have exclusive access. A concurrent update was performed on this collection and corrupted its state. The collection's state is no longer correct.");
								System_InvalidOperationException.ctor(__this_00,pSVar6);
								FUN_02615078(__this_00,pMVar3);
							}
							if ((uint)uVar10 <= uVar2) goto LAB_045d2230;
							uVar2 = pSVar17[uVar2].next;
							iVar18 = iVar18 + 1;
						} while (-1 < (int)uVar2);
					}
				}
				return false;
			}
		}
		ThrowNullReferenceException();
	}

	public void ToggleMute(NetPlayer np)
	{
		long lVar1;
		System_Int32_array *__this_00;
		bool bVar2;
		bool bVar3;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_01;
		System_String_o *a;
		System_String_o *pSVar4;
		System_Collections_Generic_HashSet_string__o *__this_02;
		undefined1 auStack_88 [8];
		long lStack_80;
		char cStack_78;
		undefined7 uStack_77;
		undefined4 uStack_68;
		undefined1 auStack_60 [16];
		System_Int32_array *pSStack_50;

		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar2 = UnityEngine_Object.op_Equality(np,null);
		if (bVar2) {
			return;
		}
		if (np != null) {
			pSVar4 = SunsetCourt_NetPlayer.get_AuthId(np);
			bVar2 = System_String.IsNullOrEmpty(pSVar4);
			if (bVar2) {
				return;
			}
			pSVar4 = SunsetCourt_NetPlayer.get_AuthId(np);
			if (this.muted != null) {
				bVar2 = System_Collections_Generic_HashSet<__Canon>.Contains(this.muted, pSVar4,  Method_System_Collections_Generic_HashSet<string>_Contains__);
				__this_02 = this.muted;
				if (bVar2) {
					if (__this_02 != null) {
						System_Collections_Generic_HashSet<__Canon>.Remove(__this_02,pSVar4, Method_System_Collections_Generic_HashSet<string>_Remove__);
						if (this.outsiders != null) {
							bVar3 = System_Collections_Generic_HashSet<__Canon>.Contains(this.outsiders, pSVar4,  Method_System_Collections_Generic_HashSet<string>_Contains__);
							if (bVar3) {
								return;
							}
							goto SunsetCourt_VoiceChat__MuteAll;
						}
					}
				}
				else if (__this_02 != null) {
					System_Collections_Generic_HashSet<__Canon>.Add(__this_02,pSVar4, Method_System_Collections_Generic_HashSet<string>_Add__);
		SunsetCourt_VoiceChat__MuteAll:
					uStack_68 = 0;
					if ((this.people != null) && (__this_01 = System_Collections_Generic_Dictionary<__Canon,___Canon>.get_Values( this.people,  Method_System_Collections_Generic_Dictionary<string,_VivoxParticipant>_get_Values__), __this_01 != null)) {
						System_Collections_Generic_Dictionary_ValueCollection<__Canon,___Canon>.GetEnumerator(auStack_88,__this_01,null);
						auStack_60._8_8_ = lStack_80;
						pSStack_50 = CONCAT71(uStack_77,cStack_78);
						lStack_80 = 0;
						auStack_60._0_8_ = auStack_88;
						cStack_78 = '\0';
						auStack_88 = (undefined1  [8])auStack_60;
						while (bVar3 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<__Canon,___Canon>.MoveNext(auStack_60,null), __this_00 = pSStack_50, lVar1 = lStack_80, bVar3) {
							if ((pSStack_50 != null) && (bVar3 = Unity_Services_Vivox_VivoxParticipant.get_IsSelf(pSStack_50), !bVar3)) {
								a = Unity_Services_Vivox_VivoxParticipant.get_PlayerId(__this_00);
								bVar3 = System_String.op_Inequality(a,pSVar4);
								if (!bVar3) {
									if (((bVar2 ^ 0xffU) & 1) == 0) {
										Unity_Services_Vivox_VivoxParticipant.UnmutePlayerLocally(__this_00);
									}
									else {
										Unity_Services_Vivox_VivoxParticipant.MutePlayerLocally(__this_00);
									}
								}
							}
						}
						System_Collections_Generic_Dictionary_ValueCollection_Enumerator<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Dispose(auStack_88,null);
						if (lVar1 == 0) {
							if (cStack_78 == '\0') {
								return;
							}
						}
						else {
							func_0x0261545c(lVar1);
						}
						FUN_0264fc44();
					}
					ThrowNullReferenceException();
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static void ToggleSquadChat()
	{
		int iVar1;
		bool bVar2;
		bool bVar3;
		uint uVar4;
		UnityEngine_AudioClip_array *pUVar5;
		SunsetCourt_Sfx_c *pSVar6;
		UnityEngine_Object_o *x;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *pMVar7;
		uint uVar8;
		Il2CppClass *pIVar9;
		long lVar10;
		float fVar11;
		float fVar12;

		pIVar9 = SunsetCourt_Social_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pMVar7 = 0x0;
		bVar2 = UnityEngine_Object.op_Inequality(pIVar9,null);
		if (bVar2) {
			pIVar9 = SunsetCourt_Social_TypeInfo.interfaceOffsets.interfaceType;
			bVar2 = 0 < *(int *)&pIVar9.namespaze;
		}
		else {
			bVar2 = false;
		}
		if (*(int *)&SunsetCourt_PlayerProfile_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar3 = SunsetCourt_PlayerProfile.get_SquadChat();
		if (bVar3 || bVar2) {
			bVar2 = SunsetCourt_PlayerProfile.get_SquadChat();
			SunsetCourt_PlayerProfile.set_SquadChat((bool)((bVar2 ^ 0xffU) & 1));
			bVar2 = SunsetCourt_PlayerProfile.get_SquadChat();
			uVar8 = 0x24;
			if (!bVar2) {
				uVar8 = 0x25;
			}
			if (*(int *)&SunsetCourt_Sfx_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fVar11 = 0.5;
			pMVar7 = (ulong)uVar8;
		}
		else {
			pIVar9 = SunsetCourt_Social_TypeInfo.interfaceOffsets.interfaceType;
			if (pIVar9 != null) {
				SunsetCourt_Social.Info(pIVar9,"JOIN A SQUAD TO USE SQUAD CHAT",pMVar7);
			}
			if (*(int *)&SunsetCourt_Sfx_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pMVar7 = 0xc;
			fVar11 = 0.4;
		}
		pSVar6 = SunsetCourt_Sfx_TypeInfo;
		if (*(int *)&SunsetCourt_Sfx_TypeInfo.field_0xdc == 0) {
			pSVar6 = func_0x02615088();
		}
		x = SunsetCourt_Sfx.Source(pSVar6);
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(x,null);
		if (bVar2) {
			return;
		}
		UnityEngine_AudioSource.set_spatialBlend(x,0.0);
		UnityEngine_AudioSource.set_reverbZoneMix(x,0.0);
		uVar8 = (uint)pMVar7;
		method_00 = pMVar7;
		if (*(int *)&SunsetCourt_Sfx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method_00 = extraout_x1_00;
		}
		pUVar5 = SunsetCourt_Sfx.Set(uVar8,method_00);
		if (pUVar5 == null) goto LAB_02930044;
		uVar4 = UnityEngine_Random.Range(0,(int)pUVar5.Length);
		fVar12 = 0.0;
		if ((0.0 <= fVar11) && (fVar12 = fVar11, 1.0 < fVar11)) {
			fVar12 = 1.0;
		}
		fVar11 = 0.03;
		if ((uVar8 < 0x32) && ((1L << (long)pMVar7 & 0x200001b000000U) != 0)) {
			if (SunsetCourt_Sfx_TypeInfo.interfaceOffsets[4].interfaceType == null) {
				pIVar9 =  func_0x02614ff8(int___TypeInfo, *(undefined4 *) &SunsetCourt_Sfx_TypeInfo.interfaceOffsets.interfaceType);
				pSVar6 = SunsetCourt_Sfx_TypeInfo;
				SunsetCourt_Sfx_TypeInfo.interfaceOffsets[4].interfaceType = pIVar9;
				func_0x02614f88(pSVar6.interfaceOffsets + 4,pIVar9);
			}
			iVar1 = (int)pUVar5.Length;
			if (iVar1 < 2) {
				pIVar9 = SunsetCourt_Sfx_TypeInfo.interfaceOffsets[4].interfaceType;
				if (pIVar9 == null) goto LAB_02930044;
			}
			else {
				uVar4 = UnityEngine_Random.Range(0,iVar1 + -1);
				pIVar9 = SunsetCourt_Sfx_TypeInfo.interfaceOffsets[4].interfaceType;
				if (pIVar9 == null) goto LAB_02930044;
				if (*(uint *)&pIVar9.namespaze <= uVar8) goto LAB_02930048;
				if (*(int *)((long)&(pIVar9.byval_arg).data + (long)pMVar7 * 4) <= (int)uVar4) {
					uVar4 = uVar4 + 1;
				}
			}
			if (*(uint *)&pIVar9.namespaze <= uVar8) goto LAB_02930048;
			*(uint *)((long)&(pIVar9.byval_arg).data + (long)pMVar7 * 4) = uVar4;
			fVar11 = UnityEngine_Random.Range(0.8,1.0);
			fVar12 = fVar12 * fVar11;
			fVar11 = 0.06;
		}
		if (uVar4 < (uint)pUVar5.Length) {
			if (x != null) {
				UnityEngine_AudioSource.set_clip(x,pUVar5[(int)uVar4]);
				UnityEngine_AudioSource.set_volume(x, fVar12 * *(float *)&SunsetCourt_Sfx_TypeInfo.interfaceOffsets[2].field_0xc);
				fVar11 = UnityEngine_Random.Range(1.0 - fVar11,fVar11 + 1.0);
				UnityEngine_AudioSource.set_pitch(x,fVar11 * 1.0);
				if (x != null) {
					lVar10 = x.m_CachedPtr;
					if (lVar10 == 0) {
						FUN_05931e58(x,"source",0);
					}
					if (pcRam00000000063b7a40 == (code *)0x0) {
						pcRam00000000063b7a40 = (code *)func_0x02614fa0(&UNK_011966dd /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
					}
					(*pcRam00000000063b7a40)(lVar10,0);
					return;
				}
				FUN_059c2a60(0,"source",0);
				ThrowNullReferenceException();
			}
		LAB_02930044:
			ThrowNullReferenceException();
		}
		LAB_02930048:
		ThrowIndexOutOfRangeException();
	}

	[AsyncStateMachine(typeof(VoiceChat.<NextMic>d__102))]
	public void NextMic()
	{
		System_Runtime_CompilerServices_AsyncVoidMethodBuilder_o SStack_80;
		SunsetCourt_VoiceChat__NextMic_d__102_o SStack_60;

		SStack_60.__u__1.m_task = 0x0;
		SStack_60.__t__builder.m_coreState.m_defaultContextAction = 0x0;
		SStack_60.__t__builder.m_coreState.m_stateMachine = 0x0;
		SStack_60.__4__this = 0x0;
		SStack_60.__t__builder.m_task = 0x0;
		SStack_60.__t__builder.m_synchronizationContext = 0x0;
		SStack_60.__1__state = 0;
		SStack_60._4_4_ = 0;
		System_Runtime_CompilerServices_AsyncVoidMethodBuilder.Create(&SStack_80);
		SStack_60.__t__builder.m_coreState.m_stateMachine = SStack_80.m_coreState.m_stateMachine;
		SStack_60.__t__builder.m_synchronizationContext = SStack_80.m_synchronizationContext;
		SStack_60.__t__builder.m_task = SStack_80.m_task;
		SStack_60.__t__builder.m_coreState.m_defaultContextAction = SStack_80.m_coreState.m_defaultContextAction;
		func_0x02614f88((ulong)&SStack_60 | 8,0);
		SStack_60.__4__this = this;
		func_0x02614f88(&SStack_60.__4__this,this);
		SStack_60.__1__state = -1;
		System_Runtime_CompilerServices_AsyncVoidMethodBuilder.Start<VoiceChat_<NextMic>d__102>(((ulong)&SStack_60 | 8), &SStack_60,null);
		return;
	}

	private void LeaveStrayChannels()
	{
		int length;
		uint uVar1;
		char cVar2;
		System_Object_array *ch;
		bool bVar3;
		bool bVar4;
		System_Collections_ObjectModel_ReadOnlyDictionary_TKey__TValue__o *__this_00;
		System_Collections_Generic_IEnumerator_KeyValuePair_TKey__TValue___o *pSVar5;
		undefined8 *puVar6;
		System_String_o *pSVar7;
		MethodInfo *pMVar8;
		Il2CppImage *pIVar9;
		long lVar10;
		System_String_array *pSVar11;
		ulong uVar12;
		int *piVar13;
		Il2CppClass *pIVar14;
		System_Collections_Generic_List_string__o *__this_01;
		System_Collections_Generic_List_T__c *pSVar15;
		float fVar16;
		undefined1 auStack_a8 [8];
		void *pvStack_a0;
		char cStack_98;
		undefined7 uStack_97;
		undefined4 uStack_88;
		undefined1 auStack_80 [8];
		void *pvStack_78;
		System_Object_array *pSStack_70;
		System_Collections_Generic_IEnumerator_KeyValuePair_TKey__TValue___o *pSStack_58;

		pSStack_58 = 0x0;
		auStack_80 = (undefined1  [8])0x0;
		pvStack_78 = (void *)0x0;
		pSStack_70 = 0x0;
		uStack_88 = 0;
		fVar16 = UnityEngine_Time.get_unscaledTime();
		if (((this.nextStrayCheck <= fVar16) && (this.working == false)) && (this.squadWorking == false)) {
			fVar16 = UnityEngine_Time.get_unscaledTime();
			cVar2 = cRam000000000639dc16;
			this.nextStrayCheck = fVar16 + 2.0;
			if (cVar2 == '\0') {
				func_0x02614fd4(&Unity_Services_Vivox_VivoxService_TypeInfo);
				cRam000000000639dc16 = '\x01';
			}
			pIVar14 = Unity_Services_Vivox_VivoxService_TypeInfo.interfaceOffsets.interfaceType;
			pIVar9 = pIVar14.image;
			uVar12 = (ulong)*(ushort *)(pIVar9 + 0x126);
			if (uVar12 != 0) {
				piVar13 = (int *)(*(long *)(pIVar9 + 0x90) + 8);
				do {
					if (*(Unity_Services_Vivox_IVivoxService_c **)(piVar13 + -2) == Unity_Services_Vivox_IVivoxService_TypeInfo) {
						pIVar9 = pIVar9 + (long)(*piVar13 + 0x33) * 0x10 + 0x130;
						goto LAB_02883f80;
					}
					uVar12 = uVar12 - 1;
					piVar13 = piVar13 + 4;
				} while (uVar12 != 0);
			}
			pIVar9 = (Il2CppImage *) func_0x0265150c(pIVar14,Unity_Services_Vivox_IVivoxService_TypeInfo,0x33);
		LAB_02883f80:
			__this_00 =  (**(code **)pIVar9)(pIVar14,*(undefined8 *)(pIVar9 + 8));
			if (__this_00 != null) {
				__this_01 = this.strayList;
				length = __this_01._size;
				__this_01._size = 0;
				__this_01._version = __this_01._version + 1;
				if (0 < length) {
					System_Array.Clear(__this_01._items,0,length);
				}
				pSVar5 = System_Collections_ObjectModel_ReadOnlyDictionary<__Canon,___Canon>.GetEnumerator(__this_00,  Method_System_Collections_ObjectModel_ReadOnlyDictionary<string,_ReadOnlyCollection<VivoxParticipant>>_GetEnumerator__);
				auStack_a8 = (undefined1  [8])&stack0xffffffffffffffa8;
				pvStack_a0 = (void *)0x0;
				cStack_98 = '\0';
				do {
					pSStack_58 = pSVar5;
					lVar10 = *(long *)pSVar5;
					uVar12 = (ulong)*(ushort *)(lVar10 + 0x126);
					if (uVar12 != 0) {
						piVar13 = (int *)(*(long *)(lVar10 + 0x90) + 8);
						do {
							if (*(System_Collections_IEnumerator_c **)(piVar13 + -2) == System_Collections_IEnumerator_TypeInfo) {
								puVar6 = (undefined8 *)(lVar10 + (long)*piVar13 * 0x10 + 0x130);
								goto LAB_02884050;
							}
							uVar12 = uVar12 - 1;
							piVar13 = piVar13 + 4;
						} while (uVar12 != 0);
					}
					puVar6 = (undefined8 *)func_0x0265150c(pSVar5,System_Collections_IEnumerator_TypeInfo,0);
		LAB_02884050:
					uVar12 = (*(code *)*puVar6)(pSVar5,puVar6[1]);
					pSVar5 = pSStack_58;
					if ((uVar12 & 1) == 0) {
						pSVar15 = *(System_Collections_Generic_List_T__c **)auStack_a8;
						if (pSVar15 == null) goto LAB_02884278;
						pIVar9 = pSVar15.image;
						uVar12 = (ulong)*(ushort *)(pIVar9 + 0x126);
						if (uVar12 == 0) goto LAB_02884250;
						piVar13 = (int *)(*(long *)(pIVar9 + 0x90) + 8);
						goto LAB_02884238;
					}
					lVar10 = *(long *)pSStack_58;
					uVar12 = (ulong)*(ushort *)(lVar10 + 0x126);
					if (uVar12 != 0) {
						piVar13 = (int *)(*(long *)(lVar10 + 0x90) + 8);
						do {
							if (*(System_Collections_Generic_IEnumerator_KeyValuePair_string__ReadOnlyCollection_VivoxParticipant____c **)(piVar13 + -2) == System_Collections_Generic_IEnumerator<KeyValuePair<string,_ReadOnlyCollection<VivoxParticipant>>>_TypeInfo) {
								puVar6 = (undefined8 *)(lVar10 + (long)*piVar13 * 0x10 + 0x130);
								goto LAB_028840b4;
							}
							uVar12 = uVar12 - 1;
							piVar13 = piVar13 + 4;
						} while (uVar12 != 0);
					}
					puVar6 = (undefined8 *) func_0x0265150c(pSStack_58, System_Collections_Generic_IEnumerator<KeyValuePair<string,_ReadOnlyCollection<VivoxParticipant>>>_TypeInfo,0);
		LAB_028840b4:
					pSVar7 = (*(code *)*puVar6)(pSVar5,puVar6[1]);
					bVar3 = System_String.op_Inequality(pSVar7,this.channel);
					pSVar5 = pSStack_58;
					if (((bVar3) && (bVar3 = System_String.op_Inequality(pSVar7,this.squadChannel), pSVar5 = pSStack_58, bVar3)) && ((bVar3 = System_String.op_Inequality(pSVar7,this.wantChannel), pSVar5 = pSStack_58, bVar3 && (bVar3 = System_String.op_Inequality(pSVar7,this.wantSquad), pMVar8 = Method_System_Collections_Generic_List<string>_Add__, pSVar5 = pSStack_58, bVar3)))) {
						pSVar11 = __this_01._items;
						__this_01._version = __this_01._version + 1;
						uVar1 = __this_01._size;
						if (uVar1 < (uint)pSVar11.Length) {
							__this_01._size = uVar1 + 1;
							pSVar11[(int)uVar1] = pSVar7;
							func_0x02614f88(pSVar11.m_Items + (int)uVar1,pSVar7);
							pSVar5 = pSStack_58;
						}
						else {
							System_Collections_Generic_List<__Canon>.AddWithResize(__this_01,pSVar7, *(MethodInfo_35D41F4 **)(*(long *)(pMVar8 + 0x38) + 0x58));
							pSVar5 = pSStack_58;
						}
					}
				} while( true );
			}
		}
		return;
		while( true ) {
			uVar12 = uVar12 - 1;
			piVar13 = piVar13 + 4;
			if (uVar12 == 0) break;
		LAB_02884238:
			if (*(System_IDisposable_c **)(piVar13 + -2) == System_IDisposable_TypeInfo) {
				pIVar9 = pIVar9 + (long)*piVar13 * 0x10 + 0x130;
				goto LAB_0288426c;
			}
		}
		LAB_02884250:
		pIVar9 = (Il2CppImage *)func_0x0265150c(pSVar15,System_IDisposable_TypeInfo,0);
		LAB_0288426c:
		(**(code **)pIVar9)(pSVar15,*(undefined8 *)(pIVar9 + 8));
		LAB_02884278:
		if (pvStack_a0 == (void *)0x0) {
			if (cStack_98 == '\0') {
				System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_a8, __this_01,null);
				pSStack_70 = CONCAT71(uStack_97,cStack_98);
				bVar3 = false;
				pvStack_78 = pvStack_a0;
				auStack_80 = auStack_a8;
				pvStack_a0 = (void *)0x0;
				cStack_98 = '\0';
				auStack_a8 = (undefined1  [8])auStack_80;
				do {
					bVar4 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(auStack_80, 0x0);
					ch = pSStack_70;
					if (!bVar4) {
						System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_a8, 0x0);
						if (pvStack_a0 == (void *)0x0) {
							if (cStack_98 == '\0') {
								return;
							}
						}
						else {
							func_0x0261545c();
						}
						FUN_0264fc44();
					}
					pMVar8 = 0x0;
					pSVar7 = System_String.Concat("[Voice] leaving stray channel ",pSStack_70);
					if (!bVar3) {
						if (*(int *)&UnityEngine_Debug_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar3 = true;
					}
					UnityEngine_Debug.Log(pSVar7);
					SunsetCourt_VoiceChat.ClearPeople(this,ch,pMVar8);
					pIVar14 = Unity_Services_Vivox_VivoxService_TypeInfo.interfaceOffsets.interfaceType;
					pIVar9 = pIVar14.image;
					uVar12 = (ulong)*(ushort *)(pIVar9 + 0x126);
					if (uVar12 != 0) {
						piVar13 = (int *)(*(long *)(pIVar9 + 0x90) + 8);
						do {
							if (*(Unity_Services_Vivox_IVivoxService_c **)(piVar13 + -2) == Unity_Services_Vivox_IVivoxService_TypeInfo) {
								pIVar9 = pIVar9 + (long)(*piVar13 + 0x4a) * 0x10 + 0x130;
								goto LAB_0288439c;
							}
							uVar12 = uVar12 - 1;
							piVar13 = piVar13 + 4;
						} while (uVar12 != 0);
					}
					pIVar9 = (Il2CppImage *) func_0x0265150c(pIVar14,Unity_Services_Vivox_IVivoxService_TypeInfo,0x4a);
		LAB_0288439c:
					(**(code **)pIVar9)(pIVar14,ch,*(undefined8 *)(pIVar9 + 8));
				} while( true );
			}
		}
		else {
			func_0x0261545c();
		}
		FUN_0264fc44();
	}

	private void MuteOutsiders()
	{
		uint uVar1;
		bool bVar2;
		bool bVar3;
		bool bVar4;
		bool bVar5;
		undefined8 __this_00;
		bool bVar6;
		bool bVar7;
		bool bVar8;
		int iVar9;
		SunsetCourt_VoiceChat_c *method_00;
		longlong lVar10;
		System___Canon_o *key;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *__this_01;
		System_String_o *pSVar11;
		SunsetCourt_NetPlayer_o *np;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar12;
		MethodInfo *method_01;
		MethodInfo *in_x3;
		System_Collections_Generic_List_string__o *pSVar13;
		System_String_array *pSVar14;
		Il2CppClass *pIVar15;
		System_Collections_Generic_Dictionary_string__long__o *pSVar16;
		ulonglong clientId;
		ulonglong clientId_00;
		System_Collections_Generic_HashSet_string__o *pSVar17;
		undefined1 auStack_d8 [8];
		void *pvStack_d0;
		char cStack_c8;
		undefined7 uStack_c7;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSStack_c0;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *pSStack_b8;
		undefined1 auStack_b0 [32];
		undefined1 auStack_90 [8];
		void *pvStack_88;
		System_Int32_array *pSStack_80;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSStack_78;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *pSStack_70;

		pSStack_70 = 0x0;
		auStack_b0._0_8_ = 0x0;
		auStack_b0._8_8_ = (void *)0x0;
		auStack_b0._16_8_ = 0x0;
		pvStack_88 = (void *)0x0;
		auStack_90 = (undefined1  [8])0x0;
		pSStack_78 = 0x0;
		pSStack_80 = 0x0;
		if (this.silenced != null) {
			iVar9 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.get_Count(this.silenced, 0x0);
			if (iVar9 < 1) {
		LAB_02884820:
				if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				pIVar15 = SunsetCourt_NetSession_TypeInfo.interfaceOffsets.interfaceType;
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088(UnityEngine_Object_TypeInfo);
				}
				bVar6 = UnityEngine_Object.op_Inequality(pIVar15,null);
				if (bVar6) {
					if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					pIVar15 = SunsetCourt_NetSession_TypeInfo.interfaceOffsets.interfaceType;
					if (pIVar15 == null) goto LAB_0288481c;
					bVar6 = SunsetCourt_NetSession.get_IsOnline(pIVar15);
				}
				else {
					bVar6 = false;
				}
				if ((this.people != null) && (__this_01 = System_Collections_Generic_Dictionary<__Canon,___Canon>.get_Values( this.people,  Method_System_Collections_Generic_Dictionary<string,_VivoxParticipant>_get_Values__), __this_01 != null))
				{
					System_Collections_Generic_Dictionary_ValueCollection<__Canon,___Canon>.GetEnumerator(auStack_d8,__this_01,null);
					auStack_b0._16_8_ = CONCAT71(uStack_c7,cStack_c8);
					bVar2 = false;
					bVar3 = false;
					bVar4 = false;
					bVar5 = false;
					auStack_b0._8_8_ = pvStack_d0;
					auStack_b0._0_8_ = auStack_d8;
					pvStack_d0 = (void *)0x0;
					cStack_c8 = '\0';
					auStack_d8 = (undefined1  [8])auStack_b0;
					while (bVar7 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<__Canon,___Canon>.MoveNext(auStack_b0,null), __this_00 = auStack_b0._16_8_, bVar7) {
						if (((auStack_b0._16_8_ != null) && (bVar7 = Unity_Services_Vivox_VivoxParticipant.get_IsSelf(auStack_b0._16_8_), !bVar7)) && (pSVar11 = Unity_Services_Vivox_VivoxParticipant.get_PlayerId(__this_00), pSVar11 != null)) {
							if (bVar6 == false) {
		LAB_02884ad0:
								bVar7 = false;
							}
							else {
								pSVar11 = Unity_Services_Vivox_VivoxParticipant.get_PlayerId(__this_00);
								if (!bVar2) {
									if (*(int *)&SunsetCourt_NetPlayer_TypeInfo.field_0xdc == 0) {
										func_0x02615088();
									}
									bVar2 = true;
								}
								np = SunsetCourt_NetPlayer.FindByAuth(pSVar11);
								pSVar11 = Unity_Services_Vivox_VivoxParticipant.get_ChannelName(__this_00);
								bVar7 = System_String.op_Equality(pSVar11,this.channel);
								if (!bVar7) {
									pSVar11 = Unity_Services_Vivox_VivoxParticipant.get_ChannelName(__this_00);
									bVar7 = System_String.op_Equality(pSVar11,this.squadChannel);
									if (!bVar7) goto LAB_02884ad0;
								}
								bVar7 = UnityEngine_Object.op_Inequality(np,null);
								if (!bVar7) goto LAB_02884ad0;
								if (*(char *)&np.shownAt != '\0') goto LAB_02884ad0;
								clientId._0_4_ = (np._NPic)._data._data509;
								clientId._4_4_ = (np._NPic)._data._data510;
								if (!bVar3) {
									if (*(int *)&SunsetCourt_PeerWatch_TypeInfo.field_0xdc == 0) {
										func_0x02615088();
									}
									bVar3 = true;
								}
								bVar7 = SunsetCourt_PeerWatch.IsQuarantined(clientId);
								if (bVar7) goto LAB_02884ad0;
								clientId_00._0_4_ = (np._NPic)._data._data509;
								clientId_00._4_4_ = (np._NPic)._data._data510;
								pMVar12 = extraout_x1;
								if (!bVar4) {
									if (*(int *)&SunsetCourt_ServerLink_TypeInfo.field_0xdc == 0) {
										func_0x02615088();
										pMVar12 = extraout_x1_00;
									}
									bVar4 = true;
								}
								bVar7 = SunsetCourt_ServerLink.IsMuted(clientId_00,pMVar12);
								if (bVar7) goto LAB_02884ad0;
								pSVar16 = this.silenced;
								pSVar11 = Unity_Services_Vivox_VivoxParticipant.get_PlayerId(__this_00);
								bVar7 = System_Collections_Generic_Dictionary<__Canon,_long>.ContainsKey(pSVar16, pSVar11,  Method_System_Collections_Generic_Dictionary<string,_long>_ContainsKey__);
								if ((bVar7) || (bVar7 = SunsetCourt_Social.Blocks(np,method_01), bVar7)) goto LAB_02884ad0;
								bVar7 = SunsetCourt_NetPlayer.get_StaffInvisible(np);
								if (bVar7) {
									if (!bVar5) {
										if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
											func_0x02615088();
										}
										bVar5 = true;
									}
									bVar7 = SunsetCourt_StaffMods.get_ViewerIsStaff();
								}
								else {
									bVar7 = true;
								}
							}
							pSVar17 = this.outsiders;
							pSVar11 = Unity_Services_Vivox_VivoxParticipant.get_PlayerId(__this_00);
							bVar8 = System_Collections_Generic_HashSet<__Canon>.Contains(pSVar17, pSVar11,  Method_System_Collections_Generic_HashSet<string>_Contains__);
							if (bVar7 == false && !bVar8) {
								pSVar17 = this.outsiders;
								pSVar11 = Unity_Services_Vivox_VivoxParticipant.get_PlayerId(__this_00);
								System_Collections_Generic_HashSet<__Canon>.Add(pSVar17, pSVar11,  Method_System_Collections_Generic_HashSet<string>_Add__);
								pSVar11 = Unity_Services_Vivox_VivoxParticipant.get_PlayerId(__this_00);
								SunsetCourt_VoiceChat.MuteAll(this,pSVar11,true,in_x3);
							}
							else if ((bVar7 & bVar8) != 0) {
								pSVar17 = this.outsiders;
								pSVar11 = Unity_Services_Vivox_VivoxParticipant.get_PlayerId(__this_00);
								System_Collections_Generic_HashSet<__Canon>.Remove(pSVar17, pSVar11,  Method_System_Collections_Generic_HashSet<string>_Remove__);
								pSVar17 = this.muted;
								pSVar11 = Unity_Services_Vivox_VivoxParticipant.get_PlayerId(__this_00);
								bVar7 = System_Collections_Generic_HashSet<__Canon>.Contains(pSVar17, pSVar11,  Method_System_Collections_Generic_HashSet<string>_Contains__);
								if (!bVar7) {
									pSVar11 = Unity_Services_Vivox_VivoxParticipant.get_PlayerId(__this_00);
									SunsetCourt_VoiceChat.MuteAll(this,pSVar11,false,in_x3);
								}
							}
						}
					}
					System_Collections_Generic_Dictionary_ValueCollection_Enumerator<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Dispose(auStack_d8,null);
					if (cStack_c8 == '\0') {
						return;
					}
		LAB_02884c44:
					FUN_0264fc44();
				}
			}
			else {
				method_00 = SunsetCourt_VoiceChat_TypeInfo;
				if (*(int *)&SunsetCourt_VoiceChat_TypeInfo.field_0xdc == 0) {
					method_00 = func_0x02615088();
				}
				lVar10 = SunsetCourt_VoiceChat.get_NowMs(method_00);
				pSVar13 = this.silenceOver;
				if (pSVar13 != null) {
					iVar9 = pSVar13._size;
					pSVar13._size = 0;
					pSVar13._version = pSVar13._version + 1;
					if (0 < iVar9) {
						in_x3 = 0x0;
						System_Array.Clear(pSVar13._items,0,iVar9);
					}
					if (this.silenced != null) {
						System_Collections_Generic_Dictionary<__Canon,_long>.GetEnumerator(auStack_d8, this.silenced, 0x0);
						pvStack_88 = pvStack_d0;
						pSStack_80 = CONCAT71(uStack_c7,cStack_c8);
						pvStack_d0 = (void *)0x0;
						auStack_90 = auStack_d8;
						pSStack_78 = pSStack_c0;
						pSStack_70 = pSStack_b8;
						cStack_c8 = '\0';
						auStack_d8 = (undefined1  [8])auStack_90;
		LAB_02884724:
						bVar6 = System_Collections_Generic_Dictionary_Enumerator<__Canon,_long>.MoveNext( auStack_90,null);
						pMVar12 = Method_System_Collections_Generic_List<string>_Add__;
						if (bVar6) {
							if ((long)pSStack_78 <= lVar10) {
								pSVar13 = this.silenceOver;
								if (pSVar13 != null) {
									pSVar14 = pSVar13._items;
									pSVar13._version = pSVar13._version + 1;
									if (pSVar14 != null) {
										uVar1 = pSVar13._size;
										if (uVar1 < (uint)pSVar14.Length) {
											pSVar13._size = uVar1 + 1;
											pSVar14[(int)uVar1] = pSStack_80;
											func_0x02614f88();
										}
										else {
											System_Collections_Generic_List<__Canon>.AddWithResize(pSVar13, pSStack_80, *(MethodInfo_35D41F4 **)(*(long *)(pMVar12 + 0x38) + 0x58));
										}
										goto LAB_02884724;
									}
								}
								ThrowNullReferenceException();
							}
							goto LAB_02884724;
						}
						System_Collections_Generic_Dictionary_Enumerator<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Dispose(auStack_d8, 0x0);
						if (cStack_c8 != '\0') goto LAB_02884c44;
						pSVar13 = this.silenceOver;
						if (pSVar13 != null) {
							iVar9 = 0;
							do {
								if (pSVar13._size <= iVar9) goto LAB_02884820;
								pSVar16 = this.silenced;
								key = System_Collections_Generic_List<__Canon>.get_Item(pSVar13,iVar9, 0x0);
								if (pSVar16 == null) break;
								System_Collections_Generic_Dictionary<__Canon,_long>.Remove(pSVar16,key,  Method_System_Collections_Generic_Dictionary<string,_long>_Remove__);
								pSVar13 = this.silenceOver;
								iVar9 = iVar9 + 1;
							} while (pSVar13 != null);
						}
					}
				}
			}
		}
		LAB_0288481c:
		ThrowNullReferenceException();
	}

	private void Update()
	{
		bool bVar1;
		System_Collections_Generic_Dictionary_KeyCollection_TKey__TValue__o *pSVar2;
		undefined8 a;
		System_Int32_array *pSVar3;
		bool bVar4;
		bool bVar5;
		bool bVar6;
		System_Collections_Generic_Dictionary_ValueCollection_TKey__TValue__o *pSVar7;
		System_String_o *pSVar8;
		SunsetCourt_NetPlayer_o *pSVar9;
		SunsetCourt_VRPlayerRig_o *x;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_05;
		MethodInfo *method_06;
		MethodInfo *in_x2;
		SunsetCourt_AvatarPose_o *pSVar10;
		System_String_o *pSVar11;
		Il2CppClass *__this_00;
		UnityEngine_Object_o *x_00;
		int index;
		ulonglong clientId;
		System_Collections_Generic_Dictionary_string__float__o *pSVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		double dVar17;
		float fVar18;
		undefined1 auStack_120 [8];
		System_Collections_Generic_Dictionary_KeyCollection_TKey__TValue__o *pSStack_118;
		char cStack_110;
		undefined7 uStack_10f;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSStack_108;
		int iStack_100;
		int iStack_fc;
		float fStack_f4;
		undefined1 auStack_f0 [24];
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSStack_d8;
		undefined8 uStack_d0;
		float fStack_c4;
		undefined1 auStack_c0 [8];
		System_Collections_Generic_Dictionary_KeyCollection_TKey__TValue__o *pSStack_b8;
		System_Int32_array *pSStack_b0;

		auStack_c0 = (undefined1  [8])0x0;
		pSStack_b8 = 0x0;
		pSStack_b0 = 0x0;
		fStack_c4 = 0.0;
		uStack_d0._0_4_ = 0;
		uStack_d0._4_4_ = 0;
		auStack_f0._8_8_ = 0x0;
		auStack_f0._0_8_ = 0x0;
		pSStack_d8 = 0x0;
		auStack_f0._16_8_ = 0x0;
		fStack_f4 = 0.0;
		if ((((this.initialized != false) && (SunsetCourt_VoiceChat.LeaveStrayChannels(this,method), this.initialized != false)) && (this.channel != null)) && (this._Status_k__BackingField == 2)) {
			SunsetCourt_VoiceChat.ApplySettings(this,method_00);
			SunsetCourt_VoiceChat.UpdateSquad(this,method_01);
			SunsetCourt_VoiceChat.TickSpeech(this,method_02);
			fVar13 = UnityEngine_Time.get_unscaledTime();
			if (this.nextOutsiderCheck <= fVar13) {
				fVar13 = UnityEngine_Time.get_unscaledTime();
				this.nextOutsiderCheck = fVar13 + 0.25;
				SunsetCourt_VoiceChat.MuteOutsiders(this,method_03);
			}
			fVar13 = UnityEngine_Time.get_unscaledDeltaTime();
			if (this.frameLevel != null) {
				System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Clear(this.frameLevel, 0x0);
				if ((this.people != null) && (pSVar7 = System_Collections_Generic_Dictionary<__Canon,___Canon>.get_Values( this.people,  Method_System_Collections_Generic_Dictionary<string,_VivoxParticipant>_get_Values__), pSVar7 != null)) {
					System_Collections_Generic_Dictionary_ValueCollection<__Canon,___Canon>.GetEnumerator(auStack_120,pSVar7,null);
					pSStack_b8 = pSStack_118;
					pSStack_b0 = CONCAT71(uStack_10f,cStack_110);
					pSStack_118 = 0x0;
					auStack_c0 = auStack_120;
					pSVar11 = 0x0;
					cStack_110 = '\0';
					auStack_120 = (undefined1  [8])auStack_c0;
					while (bVar4 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<__Canon,___Canon>.MoveNext(auStack_c0,null), pSVar3 = pSStack_b0, bVar4) {
						if ((pSStack_b0 != null) && (pSVar8 = Unity_Services_Vivox_VivoxParticipant.get_PlayerId(pSStack_b0), pSVar8 != null)) {
							dVar17 = Unity_Services_Vivox_VivoxParticipant.get_AudioEnergy(pSVar3);
							bVar4 = Unity_Services_Vivox_VivoxParticipant.get_SpeechDetected(pSVar3);
							fVar18 = 0.0;
							if (bVar4 || 0.075 < (float)dVar17) {
								fVar18 = ((float)dVar17 + -0.05) * 2.6;
								fVar16 = 0.0;
								if ((0.0 <= fVar18) && (fVar16 = fVar18, 1.0 < fVar18)) {
									fVar16 = 1.0;
								}
								fVar18 = 0.45;
								if (0.45 <= fVar16) {
									fVar18 = fVar16;
								}
							}
							bVar4 = Unity_Services_Vivox_VivoxParticipant.get_IsSelf(pSVar3);
							fVar16 = fVar18;
							if (bVar4) {
								pSVar11 = Unity_Services_Vivox_VivoxParticipant.get_PlayerId(pSVar3);
								fVar16 = 0.0;
								if (this._Transmitting_k__BackingField != false) {
									fVar16 = fVar18;
								}
							}
							pSVar12 = this.frameLevel;
							pSVar8 = Unity_Services_Vivox_VivoxParticipant.get_PlayerId(pSVar3);
							if (pSVar12 == null) goto LAB_02885608;
							System_Collections_Generic_Dictionary<__Canon,_float>.TryGetValue(pSVar12, pSVar8,&fStack_c4,  Method_System_Collections_Generic_Dictionary<string,_float>_TryGetValue__);
							pSVar12 = this.frameLevel;
							pSVar8 = Unity_Services_Vivox_VivoxParticipant.get_PlayerId(pSVar3);
							fVar18 = fStack_c4;
							if (fStack_c4 <= fVar16) {
								fVar18 = fVar16;
							}
							in_x2 = Method_System_Collections_Generic_Dictionary<string,_float>_set_Item__;
							System_Collections_Generic_Dictionary<__Canon,_float>.set_Item(pSVar12, pSVar8,fVar18,  Method_System_Collections_Generic_Dictionary<string,_float>_set_Item__);
						}
					}
					System_Collections_Generic_Dictionary_ValueCollection_Enumerator<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Dispose(auStack_120,null);
					if (cStack_110 != '\0') {
		LAB_028855fc:
						FUN_0264fc44();
					}
					if (this.frameLevel != null) {
						System_Collections_Generic_Dictionary<__Canon,_float>.GetEnumerator(auStack_120,this.frameLevel, 0x0);
						auStack_f0._16_8_ = CONCAT71(uStack_10f,cStack_110);
						bVar1 = false;
						bVar6 = false;
						bVar4 = false;
						uStack_d0._0_4_ = iStack_100;
						uStack_d0._4_4_ = iStack_fc;
						auStack_f0._8_8_ = pSStack_118;
						auStack_f0._0_8_ = auStack_120;
						pSStack_d8 = pSStack_108;
						pSStack_118 = 0x0;
						cStack_110 = '\0';
						auStack_120 = (undefined1  [8])auStack_f0;
						while (bVar5 = System_Collections_Generic_Dictionary_Enumerator<__Canon,_float>.MoveNext(auStack_f0,null), a = auStack_f0._16_8_, pSVar2 = pSStack_118, bVar5) {
							fVar16 = pSStack_d8._0_4_;
							bVar5 = System_Collections_Generic_Dictionary<__Canon,_float>.TryGetValue( this.levels,auStack_f0._16_8_,&fStack_f4,  Method_System_Collections_Generic_Dictionary<string,_float>_TryGetValue__);
							fVar18 = fStack_f4;
							fVar14 = 32.0;
							if (fVar16 <= fStack_f4) {
								fVar14 = 8.0;
							}
							fVar15 = (float)func_0x05c33a20(-(fVar14 * fVar13),bVar5);
							fVar15 = 1.0 - fVar15;
							fVar14 = 0.0;
							if ((0.0 <= fVar15) && (fVar14 = fVar15, 1.0 < fVar15)) {
								fVar14 = 1.0;
							}
							fVar18 = fVar18 + (fVar16 - fVar18) * fVar14;
							bVar5 = false;
							if ((fVar18 < 0.005) && (bVar5 = false, !NAN(fVar16))) {
								bVar5 = fVar16 == 0.0;
							}
							fStack_f4 = 0.0;
							if (!bVar5) {
								fStack_f4 = fVar18;
							}
							System_Collections_Generic_Dictionary<__Canon,_float>.set_Item(this.levels, a,fStack_f4,  Method_System_Collections_Generic_Dictionary<string,_float>_set_Item__);
							in_x2 = 0x0;
							bVar5 = System_String.op_Equality(a,pSVar11);
							if (bVar5) {
								this._LocalLevel_k__BackingField = fStack_f4;
								SunsetCourt_VoiceChat.ApplyLocalTalk(this,fStack_f4,method_04);
							}
							else {
								if (!bVar4) {
									if (*(int *)&SunsetCourt_NetPlayer_TypeInfo.field_0xdc == 0) {
										func_0x02615088();
									}
									bVar4 = true;
								}
								pSVar9 = SunsetCourt_NetPlayer.FindByAuth(a);
								if (!bVar6) {
									if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
										func_0x02615088();
									}
									bVar6 = true;
								}
								in_x2 = 0x0;
								bVar5 = UnityEngine_Object.op_Inequality(pSVar9,null);
								if (bVar5) {
									in_x2 = Method_System_Collections_Generic_HashSet<string>_Contains__;
									bVar5 = System_Collections_Generic_HashSet<__Canon>.Contains(this.muted, a,  Method_System_Collections_Generic_HashSet<string>_Contains__);
									if (bVar5) {
		LAB_0288531c:
										fVar18 = 0.0;
									}
									else {
										in_x2 = Method_System_Collections_Generic_HashSet<string>_Contains__;
										bVar5 = System_Collections_Generic_HashSet<__Canon>.Contains(this.outsiders, a,  Method_System_Collections_Generic_HashSet<string>_Contains__);
										if (bVar5) goto LAB_0288531c;
										fVar18 = 0.0;
										if (*(char *)&pSVar9.shownAt == '\0') {
											clientId._0_4_ = (pSVar9._NPic)._data._data509;
											clientId._4_4_ = (pSVar9._NPic)._data._data510;
											method_05 = extraout_x1_00;
											if (!bVar1) {
												if (*(int *)&SunsetCourt_ServerLink_TypeInfo.field_0xdc == 0) {
													func_0x02615088();
													method_05 = extraout_x1_01;
												}
												bVar1 = true;
											}
											bVar5 = SunsetCourt_ServerLink.IsMuted(clientId,method_05);
											fVar18 = 0.0;
											if (!bVar5) {
												fVar18 = fStack_f4;
											}
										}
									}
									(pSVar9.authSeen)._data._data58 = (uint)fVar18;
								}
							}
						}
						System_Collections_Generic_Dictionary_Enumerator<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Dispose(auStack_120,null);
						if (pSVar2 != null)
						{
							func_0x0261545c(pSVar2);
		LAB_02885608:
							ThrowNullReferenceException();
						}
						if (cStack_110 != '\0') goto LAB_028855fc;
						if ((!bVar4) && (*(int *)&SunsetCourt_NetPlayer_TypeInfo.field_0xdc == 0)) {
							func_0x02615088();
						}
						__this_00 = SunsetCourt_NetPlayer_TypeInfo.interfaceOffsets.interfaceType;
						if (__this_00 != null) {
							if (0 < *(int *)&__this_00.namespaze) {
								index = 0;
								do {
									pSVar9 =  System_Collections_Generic_List<__Canon>.get_Item(__this_00,index, 0x0);
									if (!bVar6) {
										if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
											func_0x02615088();
										}
										bVar6 = true;
									}
									in_x2 = 0x0;
									bVar4 = UnityEngine_Object.op_Equality(pSVar9,null);
									if (!bVar4) {
										if (pSVar9 == null) goto LAB_028855f8;
										if ((*(char *)((long)&(pSVar9._NPic)._data._data508 + 2) == '\0') && (0.0 < (float)(pSVar9.authSeen)._data._data58)) {
											pSVar11 = SunsetCourt_NetPlayer.get_AuthId(pSVar9);
											bVar4 = System_String.IsNullOrEmpty(pSVar11);
											if (!bVar4) {
												pSVar12 = this.frameLevel;
												pSVar11 = SunsetCourt_NetPlayer.get_AuthId(pSVar9);
												if (pSVar12 == null) goto LAB_028855f8;
												in_x2 = Method_System_Collections_Generic_Dictionary<string,_float>_ContainsKey__;
												bVar4 = System_Collections_Generic_Dictionary<__Canon,_float>.ContainsKey( pSVar12,pSVar11,  Method_System_Collections_Generic_Dictionary<string,_float>_ContainsKey__);
												if (bVar4) goto LAB_028854b4;
											}
											fVar16 = (float)(pSVar9.authSeen)._data._data58;
											fVar18 = -(fVar13 * 4.0);
											if (0.0 <= 0.0 - fVar16) {
												fVar18 = fVar13 * 4.0;
											}
											fVar18 = fVar16 + fVar18;
											if (ABS(0.0 - fVar16) <= fVar13 * 4.0) {
												fVar18 = 0.0;
											}
											(pSVar9.authSeen)._data._data58 = (uint)fVar18;
										}
									}
		LAB_028854b4:
									index = index + 1;
								} while (index < *(int *)&__this_00.namespaze);
							}
							fVar13 = UnityEngine_Time.get_unscaledTime();
							if (this.nextVolumeCheck <= fVar13) {
								fVar13 = UnityEngine_Time.get_unscaledTime();
								this.nextVolumeCheck = fVar13 + 1.0;
								if ((this.people == null) || (pSVar7 = System_Collections_Generic_Dictionary<__Canon,___Canon>.get_Values( this.people,  Method_System_Collections_Generic_Dictionary<string,_VivoxParticipant>_get_Values__), pSVar7 ==  0x0)) goto LAB_028855f8;
								System_Collections_Generic_Dictionary_ValueCollection<__Canon,___Canon>.GetEnumerator(auStack_120,pSVar7,null);
								pSStack_b8 = pSStack_118;
								pSStack_b0 = CONCAT71(uStack_10f,cStack_110);
								pSStack_118 =  0x0;
								bVar4 = false;
								auStack_c0 = auStack_120;
								cStack_110 = '\0';
								auStack_120 = (undefined1  [8])auStack_c0;
								while (bVar6 = System_Collections_Generic_Dictionary_ValueCollection_Enumerator<__Canon,___Canon>.MoveNext(auStack_c0,null), pSVar3 = pSStack_b0, bVar6) {
									if (((pSStack_b0 != null) && (bVar6 = Unity_Services_Vivox_VivoxParticipant.get_IsSelf(pSStack_b0), !bVar6)) && (pSVar11 = Unity_Services_Vivox_VivoxParticipant.get_PlayerId(pSVar3), pSVar11 != null)) {
										bVar6 = SunsetCourt_VoiceChat.Tapped(this,pSVar3,in_x2);
										if (!bVar4) {
											if (*(int *)&SunsetCourt_VoiceChat_TypeInfo.field_0xdc == 0) {
												func_0x02615088();
											}
											bVar4 = true;
										}
										SunsetCourt_VoiceChat.ApplyVolume(pSVar3,bVar6,in_x2);
									}
								}
								System_Collections_Generic_Dictionary_ValueCollection_Enumerator<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Dispose(auStack_120,null);
								if (cStack_110 != '\0') goto LAB_028855fc;
							}
							return;
						}
					}
				}
			}
		LAB_028855f8:
			ThrowNullReferenceException();
		}
		fVar16 = this._LocalLevel_k__BackingField;
		fVar18 = UnityEngine_Time.get_unscaledDeltaTime();
		fVar13 = -(fVar18 * 4.0);
		if (0.0 <= 0.0 - fVar16) {
			fVar13 = fVar18 * 4.0;
		}
		fVar13 = fVar16 + fVar13;
		if (ABS(0.0 - fVar16) <= fVar18 * 4.0) {
			fVar13 = 0.0;
		}
		this._LocalLevel_k__BackingField = fVar13;
		if (*(int *)&SunsetCourt_NetPlayer_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&SunsetCourt_NetPlayer_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		x_00 = *(UnityEngine_Object_o **)&SunsetCourt_NetPlayer_TypeInfo.interfaceOffsets[2].offset;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar4 = UnityEngine_Object.op_Inequality(x_00,null);
		x = 0x0;
		if (bVar4) {
			x = SunsetCourt_VoiceChat.Rig(this,method_06);
		}
		bVar4 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar4) {
			bVar4 = UnityEngine_Object.op_Inequality(this.myAvatar,null);
			if (bVar4) {
				if ((this.myAvatar == null) || (pSVar10 = this.myAvatar.pose, pSVar10 == null)) goto LAB_0288593c;
				pSVar10.talk = 0.0;
			}
			bVar4 = UnityEngine_Object.op_Inequality(this.myTag,null);
			if (bVar4) {
				if (this.myTag == null) {
		LAB_0288593c:
					ThrowNullReferenceException();
				}
				this.myTag.talk = 0.0;
			}
		}
		return;
	}

	private void UpdateSquad()
	{
		bool bVar1;
		bool bVar2;
		uint key;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *in_x3;
		Il2CppClass *pIVar3;
		System_String_o *pSVar4;
		float fVar5;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_78;
		undefined8 uStack_60;
		System_Runtime_CompilerServices_IAsyncStateMachine_o *pSStack_58;
		System_Action_o *pSStack_50;
		System_Threading_Tasks_Task_TResult__o *pSStack_48;
		SunsetCourt_VoiceChat_o *pSStack_40;
		System_String_o *pSStack_38;

		pIVar3 = SunsetCourt_Social_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pIVar3,null);
		if (bVar1) {
			pIVar3 = SunsetCourt_Social_TypeInfo.interfaceOffsets.interfaceType;
			if (1 < *(int *)&pIVar3.namespaze) {
				if ((this.lobbyKey == null) || (bVar1 = System_String.op_Equality(this.channel,this.lobbyKey), !bVar1)) {
					pSVar4 = 0x0;
				}
				else {
					pSVar4 = this.lobbyKey;
					if (*(int *)&SunsetCourt_NetPlayer_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					key = SunsetCourt_NetPlayer.get_LocalSquadKey();
					pSVar4 = SunsetCourt_VoiceChat.SquadChannelName(this,pSVar4,key,in_x3);
				}
				bVar1 = true;
				goto LAB_02885f70;
			}
		}
		if (*(int *)&SunsetCourt_PlayerProfile_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = SunsetCourt_PlayerProfile.get_SquadChat();
		if (bVar1) {
			SunsetCourt_PlayerProfile.set_SquadChat(false);
		}
		bVar1 = false;
		pSVar4 = 0x0;
		LAB_02885f70:
		bVar2 = System_String.op_Inequality(pSVar4,this.wantSquad);
		if ((bVar2) && ((pSVar4 == 0x0 || (fVar5 = UnityEngine_Time.get_unscaledTime(), this.retrySquadAt <= fVar5)))) {
			this.wantSquad = pSVar4;
			func_0x02614f88(&this.wantSquad,pSVar4);
			SunsetCourt_VoiceChat.SyncSquad(this,method_00);
		}
		if ((bVar1) && (*(int *)&SunsetCourt_PlayerProfile_TypeInfo.field_0xdc == 0)) {
			func_0x02615088();
		}
		bVar1 = SunsetCourt_PlayerProfile.get_SquadChat();
		if ((!bVar1) || (pSVar4 = this.squadChannel, pSVar4 == null)) {
			pSVar4 = this.channel;
		}
		this.wantTx = pSVar4;
		func_0x02614f88(&this.wantTx);
		bVar1 = System_String.op_Inequality(this.wantTx,this.txChannel);
		if ((bVar1) && (this.txWorking == false)) {
			pSStack_48 = 0x0;
			pSStack_50 = 0x0;
			pSStack_38 = 0x0;
			pSStack_40 = 0x0;
			pSStack_58 = 0x0;
			uStack_60._0_4_ = 0;
			uStack_60._4_4_ = 0;
			if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Create(&SStack_78);
			pSStack_50 = SStack_78.m_builder.m_coreState.m_defaultContextAction;
			pSStack_58 = SStack_78.m_builder.m_coreState.m_stateMachine;
			pSStack_48 = SStack_78.m_builder.m_task;
			func_0x02614f88((ulong)&uStack_60 | 8,0);
			pSStack_40 = this;
			func_0x02614f88(&pSStack_40,this);
			uStack_60._0_4_ = -1;
			System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Start<VoiceChat_<SyncTx>d__72>(((ulong)&uStack_60 | 8), &uStack_60,null);
			System_Runtime_CompilerServices_AsyncTaskMethodBuilder.get_Task(((ulong)&uStack_60 | 8));
			return;
		}
		return;
	}

	private string SquadChannelName(string lobby, uint key)
	{
		System_String_o *pSVar1;
		uint uStack_34;

		uStack_34 = key;
		pSVar1 = this.sqName;
		if (((pSVar1 == null) || (this.sqKey != key)) || (this.sqLobby != lobby))
		{
			this.sqLobby = lobby;
			func_0x02614f88(&this.sqLobby,lobby);
			pSVar1 = "x8";
			this.sqKey = key;
			pSVar1 = System_UInt32.ToString((uint)&uStack_34,pSVar1);
			pSVar1 = System_String.Concat(lobby,"_sq",pSVar1);
			this.sqName = pSVar1;
			func_0x02614f88(&this.sqName,pSVar1);
			pSVar1 = this.sqName;
		}
		return pSVar1;
	}

	private void ApplyLocalTalk(float lv)
	{
		bool bVar1;
		SunsetCourt_VRPlayerRig_o *x;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		SunsetCourt_AvatarPose_o *pSVar2;
		UnityEngine_Object_o *x_00;

		if (*(int *)&SunsetCourt_NetPlayer_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_NetPlayer_TypeInfo,method);
			method = extraout_x1_00;
		}
		if (*(int *)&SunsetCourt_NetPlayer_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_NetPlayer_TypeInfo,method);
			method = extraout_x1_02;
		}
		x_00 = *(UnityEngine_Object_o **)&SunsetCourt_NetPlayer_TypeInfo.interfaceOffsets[2].offset;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x_00,null);
		x = 0x0;
		if (bVar1) {
			x = SunsetCourt_VoiceChat.Rig(this,method_00);
		}
		bVar1 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar1) {
			bVar1 = UnityEngine_Object.op_Inequality(this.myAvatar,null);
			if (bVar1) {
				if ((this.myAvatar == null) || (pSVar2 = this.myAvatar.pose, pSVar2 == null)) goto LAB_0288593c;
				pSVar2.talk = lv;
			}
			bVar1 = UnityEngine_Object.op_Inequality(this.myTag,null);
			if (bVar1) {
				if (this.myTag == null) {
		LAB_0288593c:
					ThrowNullReferenceException();
				}
				this.myTag.talk = lv;
			}
		}
		return;
	}

	private VRPlayerRig Rig()
	{
		bool bVar1;
		SunsetCourt_CourtworkAvatar_o *pSVar2;
		SunsetCourt_NameTag_o *pSVar3;
		MethodInfo *extraout_x1;
		SunsetCourt_VRPlayerRig_o *pSVar4;

		pSVar4 = this.myRig;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pSVar4,null);
		if (bVar1) {
			pSVar4 =  UnityEngine_Object.FindAnyObjectByType<__Canon>( Method_UnityEngine_Object_FindAnyObjectByType<VRPlayerRig>__);
			this.myRig = pSVar4;
			func_0x02614f88(&this.myRig,pSVar4);
			bVar1 = UnityEngine_Object.op_Inequality(this.myRig,null);
			if (bVar1) {
				if (this.myRig != null) {
					pSVar2 =  UnityEngine_Component.GetComponent<__Canon>(this.myRig,  Method_UnityEngine_Component_GetComponent<CourtworkAvatar>__);
					this.myAvatar = pSVar2;
					func_0x02614f88(&this.myAvatar,pSVar2);
					if (this.myRig != null) {
						pSVar3 =  UnityEngine_Component.GetComponent<__Canon>(this.myRig,  Method_UnityEngine_Component_GetComponent<NameTag>__);
						this.myTag = pSVar3;
						func_0x02614f88(&this.myTag,pSVar3);
						goto LAB_02886218;
					}
				}
				ThrowNullReferenceException();
			}
		}
		LAB_02886218:
		return this.myRig;
	}

	private void ApplySettings()
	{
		undefined4 uVar1;
		undefined4 uVar2;
		char cVar3;
		bool bVar4;
		bool bVar5;
		int iVar6;
		Il2CppClass *pIVar7;
		UnityEngine_InputSystem_Controls_KeyControl_o *__this_00;
		SunsetCourt_ServerLink_c *method_00;
		MethodInfo *extraout_x1;
		undefined8 uVar8;
		undefined4 uVar9;
		Il2CppImage *pIVar10;
		int iVar11;
		ulong uVar12;
		undefined4 uVar13;
		int *piVar14;

		if (*(int *)&SunsetCourt_PlayerProfile_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_PlayerProfile_TypeInfo,method);
		}
		iVar6 = SunsetCourt_PlayerProfile.get_Mic();
		pIVar7 = UnityEngine_InputSystem_Keyboard_TypeInfo.interfaceOffsets.interfaceType;
		if (pIVar7 == null) {
			bVar4 = false;
		}
		else {
			__this_00 = UnityEngine_InputSystem_Keyboard.get_vKey(pIVar7);
			if (__this_00 == null) goto LAB_02885dec;
			bVar4 = UnityEngine_InputSystem_Controls_ButtonControl.get_isPressed(__this_00);
		}
		this.pttHeld = bVar4;
		if (iVar6 == 0) {
			bVar4 = true;
		}
		else if (iVar6 != 1) {
			bVar4 = false;
		}
		method_00 = SunsetCourt_ServerLink_TypeInfo;
		if (*(int *)&SunsetCourt_ServerLink_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		bVar5 = SunsetCourt_ServerLink.get_SelfMuted(method_00);
		if (bVar5) {
		LAB_02885a84:
			bVar4 = false;
			if (this._Transmitting_k__BackingField != false) goto LAB_02885ab4;
		LAB_02885aa8:
			if (iVar6 != this.appliedMode) goto LAB_02885ab4;
		}
		else {
			if (*(int *)&SunsetCourt_VoiceModeration_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar5 = SunsetCourt_VoiceModeration.get_InputBlocked();
			if (bVar5) goto LAB_02885a84;
			if (bVar4 == (this._Transmitting_k__BackingField != false)) goto LAB_02885aa8;
		LAB_02885ab4:
			if ((iVar6 == 1) && (this.appliedMode == 1)) {
				iVar11 = 0x24;
				if (bVar4 == false) {
					iVar11 = 0x25;
				}
				if (*(int *)&SunsetCourt_Sfx_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				SunsetCourt_Sfx.Play2D(iVar11,0.2,1.0);
			}
			if (bVar4 == false) {
				pIVar7 = Unity_Services_Vivox_VivoxService_TypeInfo.interfaceOffsets.interfaceType;
				if (pIVar7 == null) goto LAB_02885dec;
				pIVar10 = pIVar7.image;
				uVar12 = (ulong)*(ushort *)(pIVar10 + 0x126);
				if (uVar12 != 0) {
					piVar14 = (int *)(*(long *)(pIVar10 + 0x90) + 8);
					do {
						if (*(Unity_Services_Vivox_IVivoxService_c **)(piVar14 + -2) == Unity_Services_Vivox_IVivoxService_TypeInfo) {
							iVar11 = *piVar14 + 0x58;
							goto LAB_02885c0c;
						}
						uVar12 = uVar12 - 1;
						piVar14 = piVar14 + 4;
					} while (uVar12 != 0);
				}
				uVar8 = 0x58;
			}
			else {
				pIVar7 = Unity_Services_Vivox_VivoxService_TypeInfo.interfaceOffsets.interfaceType;
				if (pIVar7 == null) goto LAB_02885dec;
				pIVar10 = pIVar7.image;
				uVar12 = (ulong)*(ushort *)(pIVar10 + 0x126);
				if (uVar12 != 0) {
					piVar14 = (int *)(*(long *)(pIVar10 + 0x90) + 8);
		LAB_02885b5c:
					if (*(Unity_Services_Vivox_IVivoxService_c **)(piVar14 + -2) != Unity_Services_Vivox_IVivoxService_TypeInfo) goto code_r0x02885b68;
					iVar11 = *piVar14 + 0x59;
		LAB_02885c0c:
					pIVar10 = pIVar10 + (long)iVar11 * 0x10 + 0x130;
					goto LAB_02885c14;
				}
		LAB_02885b74:
				uVar8 = 0x59;
			}
			pIVar10 = (Il2CppImage *) func_0x0265150c(pIVar7,Unity_Services_Vivox_IVivoxService_TypeInfo,uVar8);
		LAB_02885c14:
			(**(code **)pIVar10)(pIVar7,*(undefined8 *)(pIVar10 + 8));
			this.appliedMode = iVar6;
			this._Transmitting_k__BackingField = bVar4;
		}
		iVar6 = SunsetCourt_PlayerProfile.get_MicGain();
		if (iVar6 != this.appliedGain) {
			pIVar7 = Unity_Services_Vivox_VivoxService_TypeInfo.interfaceOffsets.interfaceType;
			if (pIVar7 == null) goto LAB_02885dec;
			pIVar10 = pIVar7.image;
			uVar12 = (ulong)*(ushort *)(pIVar10 + 0x126);
			if (uVar12 != 0) {
				piVar14 = (int *)(*(long *)(pIVar10 + 0x90) + 8);
				do {
					if (*(Unity_Services_Vivox_IVivoxService_c **)(piVar14 + -2) == Unity_Services_Vivox_IVivoxService_TypeInfo) {
						pIVar10 = pIVar10 + (long)(*piVar14 + 0x50) * 0x10 + 0x130;
						goto LAB_02885cd0;
					}
					uVar12 = uVar12 - 1;
					piVar14 = piVar14 + 4;
				} while (uVar12 != 0);
			}
			pIVar10 = (Il2CppImage *) func_0x0265150c(pIVar7,Unity_Services_Vivox_IVivoxService_TypeInfo,0x50);
		LAB_02885cd0:
			(**(code **)pIVar10)(pIVar7,iVar6,*(undefined8 *)(pIVar10 + 8));
			this.appliedGain = iVar6;
		}
		iVar6 = SunsetCourt_PlayerProfile.get_MicSensitivity();
		cVar3 = cRam000000000639dc16;
		if (iVar6 == this.appliedSens) {
			return;
		}
		uVar9 = 0x240;
		if (iVar6 != 1) {
			uVar9 = 0xa0;
		}
		uVar13 = 0x2b;
		if (iVar6 != 1) {
			uVar13 = 0x44;
		}
		this.appliedSens = iVar6;
		uVar1 = 0x960;
		if (iVar6 != 0) {
			uVar1 = uVar9;
		}
		uVar2 = 0x19;
		if (iVar6 != 0) {
			uVar2 = uVar13;
		}
		if (cVar3 == '\0') {
			func_0x02614fd4(uVar9,&Unity_Services_Vivox_VivoxService_TypeInfo);
			cRam000000000639dc16 = '\x01';
		}
		pIVar7 = Unity_Services_Vivox_VivoxService_TypeInfo.interfaceOffsets.interfaceType;
		if (pIVar7 != null) {
			pIVar10 = pIVar7.image;
			uVar12 = (ulong)*(ushort *)(pIVar10 + 0x126);
			if (uVar12 != 0) {
				piVar14 = (int *)(*(long *)(pIVar10 + 0x90) + 8);
				do {
					if (*(Unity_Services_Vivox_IVivoxService_c **)(piVar14 + -2) == Unity_Services_Vivox_IVivoxService_TypeInfo) {
						pIVar10 = pIVar10 + (long)(*piVar14 + 0x55) * 0x10 + 0x130;
						goto LAB_02885dc8;
					}
					uVar12 = uVar12 - 1;
					piVar14 = piVar14 + 4;
				} while (uVar12 != 0);
			}
			pIVar10 = (Il2CppImage *) func_0x0265150c(pIVar7,Unity_Services_Vivox_IVivoxService_TypeInfo,0x55);
		LAB_02885dc8:
			(**(code **)pIVar10)(pIVar7,0x4b0,uVar1,uVar2,*(undefined8 *)(pIVar10 + 8));
			return;
		}
		LAB_02885dec:
		ThrowNullReferenceException();
		code_r0x02885b68:
		uVar12 = uVar12 - 1;
		piVar14 = piVar14 + 4;
		if (uVar12 == 0) goto LAB_02885b74;
		goto LAB_02885b5c;
	}

	public bool get_PushToTalkHeld()
	{
		return this.pttHeld;
	}

	public void .ctor()
	{
		System_Collections_Generic_Dictionary_string__VoiceChat_Speech__c *pSVar1;
		System_Collections_Generic_Dictionary_string__VoiceChat_Voice3D__o *__this_00;
		System_Collections_Generic_Dictionary_string__VivoxParticipant__o *__this_01;
		System_Collections_Generic_Dictionary_string__float__o *pSVar2;
		System_Collections_Generic_HashSet_string__o *pSVar3;
		System_Collections_Generic_Dictionary_string__VoiceChat_Speech__o *__this_02;
		System_Collections_Generic_Dictionary_string__long__o *__this_03;
		System_Collections_Generic_List_string__o *pSVar4;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02615454(System_Collections_Generic_Dictionary<string,_VoiceChat_Voice3D>_TypeInfo,method);
		System_Collections_Generic_Dictionary<__Canon,___Canon>.ctor(__this_00,  Method_System_Collections_Generic_Dictionary<string,_VoiceChat_Voice3D>__ctor__);
		this.voices = __this_00;
		func_0x02614f88(&this.voices,__this_00);
		this._StatusText_k__BackingField = "VOICE OFF";
		func_0x02614f88();
		__this_01 =  func_0x02615454(System_Collections_Generic_Dictionary<string,_VivoxParticipant>_TypeInfo);
		System_Collections_Generic_Dictionary<__Canon,___Canon>.ctor(__this_01,  Method_System_Collections_Generic_Dictionary<string,_VivoxParticipant>__ctor__);
		this.people = __this_01;
		func_0x02614f88(&this.people,__this_01);
		pSVar2 =  func_0x02615454(System_Collections_Generic_Dictionary<string,_float>_TypeInfo);
		System_Collections_Generic_Dictionary<__Canon,_float>.ctor(pSVar2,  Method_System_Collections_Generic_Dictionary<string,_float>__ctor__);
		this.levels = pSVar2;
		func_0x02614f88(&this.levels,pSVar2);
		pSVar2 =  func_0x02615454(System_Collections_Generic_Dictionary<string,_float>_TypeInfo);
		System_Collections_Generic_Dictionary<__Canon,_float>.ctor(pSVar2,  Method_System_Collections_Generic_Dictionary<string,_float>__ctor__);
		this.frameLevel = pSVar2;
		func_0x02614f88(&this.frameLevel,pSVar2);
		pSVar3 =  func_0x02615454(System_Collections_Generic_HashSet<string>_TypeInfo);
		System_Collections_Generic_HashSet<__Canon>.ctor(pSVar3, Method_System_Collections_Generic_HashSet<string>__ctor__);
		this.muted = pSVar3;
		func_0x02614f88(&this.muted,pSVar3);
		this.appliedSens = -1;
		pSVar1 = System_Collections_Generic_Dictionary<string,_VoiceChat_Speech>_TypeInfo;
		this.appliedMode = -1;
		this.appliedGain = -0x80000000;
		__this_02 =  func_0x02615454(pSVar1);
		System_Collections_Generic_Dictionary<__Canon,___Canon>.ctor(__this_02,  Method_System_Collections_Generic_Dictionary<string,_VoiceChat_Speech>__ctor__);
		this.speech = __this_02;
		func_0x02614f88(&this.speech,__this_02);
		__this_03 =  func_0x02615454(System_Collections_Generic_Dictionary<string,_long>_TypeInfo);
		System_Collections_Generic_Dictionary<__Canon,_long>.ctor(__this_03,  Method_System_Collections_Generic_Dictionary<string,_long>__ctor__);
		this.silenced = __this_03;
		func_0x02614f88(&this.silenced,__this_03);
		pSVar4 =  func_0x02615454(System_Collections_Generic_List<string>_TypeInfo);
		System_Collections_Generic_List<__Canon>.ctor(pSVar4, Method_System_Collections_Generic_List<string>__ctor__);
		this.silenceOver = pSVar4;
		func_0x02614f88(&this.silenceOver,pSVar4);
		pSVar3 =  func_0x02615454(System_Collections_Generic_HashSet<string>_TypeInfo);
		System_Collections_Generic_HashSet<__Canon>.ctor(pSVar3, Method_System_Collections_Generic_HashSet<string>__ctor__);
		this.outsiders = pSVar3;
		func_0x02614f88(&this.outsiders,pSVar3);
		pSVar4 =  func_0x02615454(System_Collections_Generic_List<string>_TypeInfo);
		System_Collections_Generic_List<__Canon>.ctor(pSVar4, Method_System_Collections_Generic_List<string>__ctor__);
		this.strayList = pSVar4;
		func_0x02614f88(&this.strayList,pSVar4);
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}

	private static void .cctor()
	{
		int *piVar1;
		SunsetCourt_VoiceChat_c *pSVar2;
		long *plVar3;
		undefined8 uVar4;

		plVar3 = (long *)func_0x02614ff8(float___TypeInfo,4);
		if (plVar3 == (long *)0x0) {
			uVar4 = func_0x02615498(&UNK_0118a677 /* constant table: int[] {1634890337, 1699151993, 1751336308, 1718960751} */);
		}
		else {
			if (plVar3[3] * (ulong)*(uint *)(*plVar3 + 0xfc) < 0x11) {
				func_0x05c33a00(plVar3 + 4,_DAT_06081bf0);
				pSVar2 = SunsetCourt_VoiceChat_TypeInfo;
				*(long **)&SunsetCourt_VoiceChat_TypeInfo.interfaceOffsets[1].offset = plVar3;
				piVar1 = &pSVar2.interfaceOffsets[1].offset;
				if (iRam00000000065d2fc8 != 0) {
					func_0x027089a0(1L << ((ulong)piVar1 >> 0xc & 0x3f), ((ulong)piVar1 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
				}
				return;
			}
			uVar4 = func_0x02615494(&UNK_011247a7 /* constant table: int[] {1818585446, 1634230116, 1701602414, 1851867904} */,&UNK_0111ef14 /* constant table: int[] {1818585414, 1869488228, 1634476148, 543516530} */);
		}
		FUN_02615078(uVar4,0);
	}
}

