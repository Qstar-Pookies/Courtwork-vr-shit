// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[CompilerGenerated]
private struct FxPreviewRoom.<Go>d__27 : IAsyncStateMachine // TypeDefIndex: 2007
{
	// Fields
	public int <>1__state; // 0x0
	public AsyncTaskMethodBuilder <>t__builder; // 0x8
	public string scene; // 0x20
	private AsyncOperation <op>5__2; // 0x28
	private TaskAwaiter <>u__1; // 0x30
	private YieldAwaitable.YieldAwaiter <>u__2; // 0x38

	// Methods

	private void MoveNext()
	{
		bool bVar1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_c *pSVar2;
		bool bVar3;
		bool bVar4;
		bool bVar5;
		System_Threading_Tasks_Task_o *pSVar6;
		SunsetCourt_FxPreviewRoom_c *method_00;
		UnityEngine_AsyncOperation_o *pUVar7;
		MethodInfo *extraout_x1;
		System_String_o *pSVar8;
		Il2CppClass *pIVar9;
		int iVar10;
		System_Runtime_CompilerServices_YieldAwaitable_o aSStack_50 [4];
		System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_o aSStack_4c [4];
		System_Runtime_CompilerServices_TaskAwaiter_o SStack_48;
		uint uStack_38;

		uStack_38 = this.__1__state;
		bVar3 = false;
		SStack_48.m_task = 0x0;
		aSStack_4c[0] = (System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_o)0x0;
		aSStack_50[0] = (System_Runtime_CompilerServices_YieldAwaitable_o)0x0;
		if (uStack_38 < 4) {
		LAB_02a029d0:
			if ((int)uStack_38 < 2) {
				if (uStack_38 == 0) {
					SStack_48.m_task = (this.__u__1).m_task;
					(this.__u__1).m_task = 0x0;
					uStack_38 = 0xffffffff;
					this.__1__state = -1;
		LAB_02a02b60:
					System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_48);
					if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					pIVar9 = SunsetCourt_NetSession_TypeInfo.interfaceOffsets.interfaceType;
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088(UnityEngine_Object_TypeInfo);
					}
					bVar5 = UnityEngine_Object.op_Inequality(pIVar9,null);
					if (bVar5) {
						method_00 = 0x1;
						if (!bVar3) {
							method_00 = SunsetCourt_FxPreviewRoom_TypeInfo;
							if (*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.field_0xdc == 0) {
								method_00 = func_0x02615088();
							}
							bVar3 = true;
						}
						bVar5 = SunsetCourt_FxPreviewRoom.get_InRoom(method_00);
						if (!bVar5) {
							if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							pIVar9 = SunsetCourt_NetSession_TypeInfo.interfaceOffsets.interfaceType;
							pSVar6 = SunsetCourt_NetSession.LeaveForFxRoom(pIVar9);
							SStack_48 = System_Threading_Tasks_Task.GetAwaiter(pSVar6);
							bVar5 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_48);
							if (!bVar5) {
								uStack_38 = 1;
								this.__1__state = 1;
								(this.__u__1).m_task = SStack_48.m_task;
								func_0x02614f88(&this.__u__1,0);
								if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo. field_0xdc == 0) {
									func_0x02615088();
								}
								System_Runtime_CompilerServices_AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter,_FxPreviewRoom_<Go>d__27>(&this.__t__builder,&SStack_48,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_FxPreviewRoom_<Go>d__27>__);
								goto LAB_02a02de8;
							}
							goto LAB_02a02a20;
						}
					}
				}
				else {
					if (uStack_38 != 1) goto LAB_02a02ab8;
					SStack_48.m_task = (this.__u__1).m_task;
					(this.__u__1).m_task = 0x0;
					uStack_38 = 0xffffffff;
					this.__1__state = -1;
		LAB_02a02a20:
					System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_48);
				}
				pSVar8 = this.scene;
				if (*(int *)&UnityEngine_SceneManagement_SceneManager_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				pUVar7 = UnityEngine_SceneManagement_SceneManager.LoadSceneAsync(pSVar8);
				this._op_5__2 = pUVar7;
				func_0x02614f88();
				bVar5 = false;
				bVar1 = false;
				while ((this._op_5__2 != 0x0 && (bVar4 = UnityEngine_AsyncOperation.get_isDone(this._op_5__2), !bVar4))) {
					if ((!bVar5) && (bVar5 = true, *(int *)&System_Threading_Tasks_Task_TypeInfo.field_0xdc == 0)) {
						func_0x02615088();
					}
					aSStack_50[0] = System_Threading_Tasks_Task.Yield();
					aSStack_4c[0] = System_Runtime_CompilerServices_YieldAwaitable.GetAwaiter(aSStack_50);
					if ((!bVar1) && (bVar1 = true, *(int *)&System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_TypeInfo.field_0xdc == 0)) {
						func_0x02615088();
					}
					bVar4 = System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter.get_IsCompleted(aSStack_4c);
					if (!bVar4) {
						this.__1__state = 2;
						pSVar2 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo;
						uStack_38 = 2;
						this.__u__2 = aSStack_4c[0];
						if (*(int *)&pSVar2.field_0xdc == 0) {
							func_0x02615088();
						}
						System_Runtime_CompilerServices_AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<YieldAwaitable_YieldAwaiter,_FxPreviewRoom_<Go>d__27>(&this.__t__builder,aSStack_4c,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<YieldAwaitable_YieldAwaiter,_FxPreviewRoom_<Go>d__27>__);
						goto LAB_02a02de8;
					}
		LAB_02a02e68:
					System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter.GetResult(aSStack_4c);
				}
				if ((!bVar5) && (*(int *)&System_Threading_Tasks_Task_TypeInfo.field_0xdc == 0)) {
					func_0x02615088();
				}
				aSStack_50[0] = System_Threading_Tasks_Task.Yield();
				aSStack_4c[0] = System_Runtime_CompilerServices_YieldAwaitable.GetAwaiter(aSStack_50);
				if ((!bVar1) && (*(int *)&System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_TypeInfo.field_0xdc == 0)) {
					func_0x02615088();
				}
				bVar5 = System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter.get_IsCompleted(aSStack_4c);
				if (bVar5) goto LAB_02a02edc;
				this.__1__state = 3;
				pSVar2 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo;
				uStack_38 = 3;
				this.__u__2 = aSStack_4c[0];
				if (*(int *)&pSVar2.field_0xdc == 0) {
					func_0x02615088();
				}
				System_Runtime_CompilerServices_AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<YieldAwaitable_YieldAwaiter,_FxPreviewRoom_<Go>d__27>(&this.__t__builder,aSStack_4c,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<YieldAwaitable_YieldAwaiter,_FxPreviewRoom_<Go>d__27>__);
		LAB_02a02de8:
				bVar5 = true;
				iVar10 = 0xb;
			}
			else {
				if (uStack_38 == 2) {
					aSStack_4c[0] = this.__u__2;
					this.__u__2 = (System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_o)0x0;
					this.__1__state = -1;
					uStack_38 = 0xffffffff;
					if (*(int *)&System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_TypeInfo. field_0xdc == 0) {
						func_0x02615088();
					}
					bVar5 = false;
					bVar1 = true;
					goto LAB_02a02e68;
				}
				if (uStack_38 != 3) {
		LAB_02a02ab8:
					pSVar6 = SunsetCourt_ScreenFader.Fade(1.0,0.35);
					SStack_48 = System_Threading_Tasks_Task.GetAwaiter(pSVar6);
					bVar5 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_48);
					if (bVar5) goto LAB_02a02b60;
					uStack_38 = 0;
					this.__1__state = 0;
					(this.__u__1).m_task = SStack_48.m_task;
					func_0x02614f88(&this.__u__1,0);
					if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					System_Runtime_CompilerServices_AsyncTaskMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter,_FxPreviewRoom_<Go>d__27>(&this.__t__builder,&SStack_48,this,  Method_System_Runtime_CompilerServices_AsyncTaskMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_FxPreviewRoom_<Go>d__27>__);
					goto LAB_02a02de8;
				}
				aSStack_4c[0] = this.__u__2;
				this.__u__2 = (System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_o)0x0;
				this.__1__state = -1;
				uStack_38 = 0xffffffff;
				if (*(int *)&System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
		LAB_02a02edc:
				System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter.GetResult(aSStack_4c);
				this._op_5__2 = 0x0;
				func_0x02614f88(&this._op_5__2,0);
				bVar5 = false;
				iVar10 = 0x15;
			}
			if ((int)uStack_38 < 0) {
				if ((!bVar3) && (*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.field_0xdc == 0)) {
					func_0x02615088();
				}
				if (*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				*(undefined1 *) ((long)&SunsetCourt_FxPreviewRoom_TypeInfo.interfaceOffsets.interfaceType + 4) = 0;
			}
			if ((iVar10 != 0x15) && (iVar10 != 0)) {
				return;
			}
			SunsetCourt_ScreenFader.Fade(0.0,0.6);
			this.__1__state = -2;
			if (bVar5) goto LAB_02a02fb0;
		}
		else {
			pSVar8 = this.scene;
			if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
				func_0x02615088(UnityEngine_Application_TypeInfo,method);
			}
			bVar3 = UnityEngine_Application.CanStreamedLevelBeLoaded(pSVar8);
			if (bVar3) {
				if (*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar3 = true;
				if (*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				*(undefined1 *) ((long)&SunsetCourt_FxPreviewRoom_TypeInfo.interfaceOffsets.interfaceType + 4) = 1;
				goto LAB_02a029d0;
			}
			pSVar8 = System_String.Concat("[FxRoom] scene not in the build: ",this.scene);
			if (*(int *)&UnityEngine_Debug_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			UnityEngine_Debug.LogWarning(pSVar8);
			this.__1__state = -2;
		}
		if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		LAB_02a02fb0:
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
private sealed class FxPreviewRoom.<Start>d__39 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 2008
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public FxPreviewRoom <>4__this; // 0x20
	private VRPlayerRig <rig>5__2; // 0x28
	private int <i>5__3; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		System_Object.ctor(this);
		this.__1__state = __1__state;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		int iVar1;
		uint uVar2;
		uint uVar3;
		uint uVar4;
		bool bVar5;
		UnityEngine_Transform_o *__this_00;
		System_String_o *message;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *pMVar6;
		Il2CppRuntimeInterfaceOffsetPair *pIVar7;
		long lVar8;
		SunsetCourt_FxPreviewRoom_o *__this_01;
		SunsetCourt_GameMenu_o **ppSVar9;
		SunsetCourt_GameMenu_o *pSVar10;
		long lVar11;
		SunsetCourt_VRPlayerRig_o **ppSVar12;
		SunsetCourt_VRPlayerRig_o *pSVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		UnityEngine_Vector3_o UVar17;

		__this_01 = this.__4__this;
		if (this.__1__state == 1) {
			this.__1__state = -1;
			iVar1 = this._i_5__3 + 1;
			this._i_5__3 = iVar1;
			if (iVar1 < 0xb4) goto LAB_02a0347c;
			pSVar13 = this._rig_5__2;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088(UnityEngine_Object_TypeInfo,method);
			}
		LAB_02a034d8:
			ppSVar12 = &this._rig_5__2;
			bVar5 = UnityEngine_Object.op_Inequality(pSVar13,null);
			if (bVar5) {
				if ((*ppSVar12 == null) || (__this_00 = UnityEngine_Component.get_transform(*ppSVar12), __this_00 == null)) goto LAB_02a0380c;
				UVar17 = UnityEngine_Transform.get_position(__this_00);
				fVar16 = UVar17.z;
				fVar15 = UVar17.y;
				fVar14 = UVar17.x;
				pMVar6 = extraout_x1_02;
			}
			else {
				pIVar7 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
				fVar14 = *(float *)&pIVar7.interfaceType;
				fVar15 = *(float *)((long)&pIVar7.interfaceType + 4);
				fVar16 = (float)pIVar7.offset;
				pMVar6 = extraout_x1_01;
			}
			if (__this_01 != null) {
				UVar17.y = fVar15;
				UVar17.x = fVar14;
				UVar17.z = fVar16;
				SunsetCourt_FxPreviewRoom.PickHoop(__this_01,UVar17,pMVar6);
				bVar5 = UnityEngine_Object.op_Inequality(*ppSVar12,null);
				pMVar6 = extraout_x1_03;
				if ((bVar5) && (bVar5 = UnityEngine_Object.op_Inequality(__this_01.hoop,null), pMVar6 = extraout_x1_04, bVar5)) {
					if (*ppSVar12 == null) goto LAB_02a0380c;
					SunsetCourt_VRPlayerRig.Teleport(*ppSVar12,__this_01.spot,__this_01.face);
					pMVar6 = extraout_x1_05;
				}
				SunsetCourt_FxPreviewRoom.BuildSign(__this_01,pMVar6);
				if (*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				if (*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				if (*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.interfaceOffsets.interfaceType < 1) {
					if (*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					*(undefined4 *)&SunsetCourt_FxPreviewRoom_TypeInfo.interfaceOffsets.interfaceType = 0x3d;
				}
				fVar14 = UnityEngine_Time.get_time();
				__this_01.nextShow = fVar14 + 1.0;
				bVar5 = UnityEngine_Object.op_Inequality(__this_01.menu,null);
				if (bVar5) {
					pSVar10 = __this_01.menu;
					if (pSVar10 == null) goto LAB_02a0380c;
					if (pSVar10._Ready_k__BackingField != false) {
						if (*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						SunsetCourt_GameMenu.ShowShopGreenFx(pSVar10,*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.interfaceOffsets. interfaceType);
					}
				}
				if (*(int *)&SunsetCourt_BallFx_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				lVar11 = *(long *)&SunsetCourt_BallFx_TypeInfo.interfaceOffsets[1].offset;
				if (*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				lVar8 = *(long *)&SunsetCourt_BallFx_TypeInfo.interfaceOffsets[1].offset;
				if ((lVar8 != 0) && (lVar11 != 0)) {
					uVar3 = *(uint *)&SunsetCourt_FxPreviewRoom_TypeInfo.interfaceOffsets.interfaceType;
					uVar4 = *(int *)(lVar8 + 0x18) - 1;
					uVar2 = uVar3;
					if ((int)uVar4 <= (int)uVar3) {
						uVar2 = uVar4;
					}
					uVar4 = 0;
					if (-1 < (int)uVar3) {
						uVar4 = uVar2;
					}
					if (uVar4 < *(uint *)(lVar11 + 0x18)) {
						message = System_String.Concat("[FxRoom] showing ", *(System_String_o **)(lVar11 + (long)(int)uVar4 * 8 + 0x20));
						if (*(int *)&UnityEngine_Debug_TypeInfo.field_0xdc == 0) {
							func_0x02615088(UnityEngine_Debug_TypeInfo);
						}
						UnityEngine_Debug.Log(message);
						return false;
					}
					ThrowIndexOutOfRangeException();
				}
			}
		}
		else {
			if (this.__1__state != 0) {
				return false;
			}
			this._rig_5__2 = 0x0;
			this.__1__state = -1;
			func_0x02614f88(&this._rig_5__2,0);
			this._i_5__3 = 0;
			method = extraout_x1_00;
		LAB_02a0347c:
			ppSVar12 = &this._rig_5__2;
			pSVar13 = *ppSVar12;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088(UnityEngine_Object_TypeInfo,method);
			}
			bVar5 = UnityEngine_Object.op_Equality(pSVar13,null);
			if (!bVar5) {
				if (__this_01 == null) goto LAB_02a0380c;
				bVar5 = UnityEngine_Object.op_Equality(__this_01.menu,null);
				if (!bVar5) {
					if (__this_01.menu == null) goto LAB_02a0380c;
					if (__this_01.menu._Ready_k__BackingField != false) {
						pSVar13 = *ppSVar12;
						goto LAB_02a034d8;
					}
				}
			}
			bVar5 = UnityEngine_Object.op_Equality(*ppSVar12,null);
			if (bVar5) {
				pSVar13 =  UnityEngine_Object.FindAnyObjectByType<__Canon>( Method_UnityEngine_Object_FindAnyObjectByType<VRPlayerRig>__);
				*ppSVar12 = pSVar13;
				func_0x02614f88(ppSVar12,pSVar13);
			}
			if (__this_01 != null) {
				ppSVar9 = &__this_01.menu;
				bVar5 = UnityEngine_Object.op_Equality(*ppSVar9,null);
				if (bVar5) {
					pSVar10 =  UnityEngine_Object.FindAnyObjectByType<__Canon>( Method_UnityEngine_Object_FindAnyObjectByType<GameMenu>__);
					*ppSVar9 = pSVar10;
					func_0x02614f88(ppSVar9,pSVar10);
				}
				this.__2__current = 0x0;
				func_0x02614f88(&this.__2__current,0);
				this.__1__state = 1;
				return true;
			}
		}
		LAB_02a0380c:
		ThrowNullReferenceException();
	}

	[DebuggerHidden]
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current()
	{
		return this.__2__current;
	}

	[DebuggerHidden]
	private void System.Collections.IEnumerator.Reset()
	{
		System_NotSupportedException_o *__this_00;
		undefined8 uVar1;

		func_0x02614fe8(&System_NotSupportedException_TypeInfo);
		__this_00 = func_0x02615454();
		System_NotSupportedException.ctor(__this_00);
		uVar1 = func_0x02614fe8(& Method_SunsetCourt_FxPreviewRoom_<Start>d__39_System_Collections_IEnumerator_Reset__);
		FUN_02615078(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: SunsetCourt
public class FxPreviewRoom : MonoBehaviour // TypeDefIndex: 2009
{
	// Fields
	public const string SceneName = "FxRoom";
	public const string LooksLike = "Rec";
	private const float Every = 10.5;
	[CompilerGenerated]
	private static int <Kind>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <Going>k__BackingField; // 0x4
	private static int backLobby; // 0x8
	private static int backMap; // 0xC
	private static int backMode; // 0x10
	private static string backCode; // 0x18
	[CompilerGenerated]
	private static FxPreviewRoom <I>k__BackingField; // 0x20
	private HoopRim hoop; // 0x20
	private Vector3 spot; // 0x28
	private Vector3 face; // 0x34
	private float nextShow; // 0x40
	private int shownKind; // 0x44
	private TextMeshPro sign; // 0x48
	private TextMeshPro signKind; // 0x50
	private GameMenu menu; // 0x58

	// Properties
	public static bool InRoom { get; }
	public static int Kind { get; set; }
	public static bool Going { get; set; }
	public static FxPreviewRoom I { get; set; }

	// Methods

	public static bool get_InRoom()
	{
		bool bVar1;
		System_String_o *a;
		UnityEngine_SceneManagement_Scene_o UStack_18;

		if (*(int *)&UnityEngine_SceneManagement_SceneManager_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		UStack_18 = UnityEngine_SceneManagement_SceneManager.GetActiveScene();
		a = UnityEngine_SceneManagement_Scene.get_name(&UStack_18);
		bVar1 = System_String.op_Equality(a,"FxRoom");
		if (bVar1) {
			bVar1 = true;
		}
		else {
			bVar1 = System_String.op_Equality(a,"FxRoom_Quest");
		}
		return bVar1;
	}

	[CompilerGenerated]
	public static int get_Kind()
	{
		if (*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return *(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.interfaceOffsets.interfaceType;
	}

	[CompilerGenerated]
	private static void set_Kind(int value)
	{
		MethodInfo *extraout_x1;

		if (*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_FxPreviewRoom_TypeInfo,method);
		}
		*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.interfaceOffsets.interfaceType = value;
		return;
	}

	[CompilerGenerated]
	public static bool get_Going()
	{
		if (*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return (bool)*(undefined1 *) ((long)&SunsetCourt_FxPreviewRoom_TypeInfo.interfaceOffsets.interfaceType + 4);
	}

	[CompilerGenerated]
	private static void set_Going(bool value)
	{
		MethodInfo *extraout_x1;

		if (*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_FxPreviewRoom_TypeInfo,method);
		}
		*(bool *)((long)&SunsetCourt_FxPreviewRoom_TypeInfo.interfaceOffsets.interfaceType + 4) = value;
		return;
	}

	[RuntimeInitializeOnLoadMethod(4)]
	private static void ResetStatics()
	{
		int *piVar1;
		SunsetCourt_FxPreviewRoom_c *pSVar2;
		char cVar3;

		if (*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		cVar3 = cRam000000000639e546;
		*(undefined4 *)&SunsetCourt_FxPreviewRoom_TypeInfo.interfaceOffsets.interfaceType = 0;
		if (cVar3 == '\0') {
			func_0x02614fd4(&SunsetCourt_FxPreviewRoom_TypeInfo);
			cRam000000000639e546 = '\x01';
		}
		if (*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		*(undefined1 *)((long)&SunsetCourt_FxPreviewRoom_TypeInfo.interfaceOffsets.interfaceType + 4) = 0;
		pSVar2 = SunsetCourt_FxPreviewRoom_TypeInfo;
		SunsetCourt_FxPreviewRoom_TypeInfo.interfaceOffsets.offset = -1;
		*(undefined4 *)&pSVar2.interfaceOffsets.field_0xc = 0xffffffff;
		*(undefined4 *)&pSVar2.interfaceOffsets[1].interfaceType = 0;
		*(undefined8 *)&pSVar2.interfaceOffsets[1].offset = 0;
		piVar1 = &pSVar2.interfaceOffsets[1].offset;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)piVar1 >> 0xc & 0x3f), ((ulong)piVar1 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	[RuntimeInitializeOnLoadMethod(1)]
	private static void Hook()
	{
		UnityEngine_Events_UnityAction_Scene__LoadSceneMode__c *pUVar1;
		bool bVar2;
		UnityEngine_Events_UnityAction_Scene__LoadSceneMode__o *value;
		System_Delegate_o *b;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Delegate_o *pSVar5;
		System_Delegate_o *a;
		Il2CppRuntimeInterfaceOffsetPair *pIVar6;

		value =  func_0x02615454(UnityEngine_Events_UnityAction<Scene,_LoadSceneMode>_TypeInfo);
		UnityEngine_Events_UnityAction<Scene,___Il2CppInt32Enum>.ctor(value,0x0, (longlong)Method_SunsetCourt_FxPreviewRoom_OnLoaded__,null);
		if (*(int *)&UnityEngine_SceneManagement_SceneManager_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		UnityEngine_SceneManagement_SceneManager.remove_sceneLoaded(value);
		b =  func_0x02615454(UnityEngine_Events_UnityAction<Scene,_LoadSceneMode>_TypeInfo);
		UnityEngine_Events_UnityAction<Scene,___Il2CppInt32Enum>.ctor(b,0x0, (longlong)Method_SunsetCourt_FxPreviewRoom_OnLoaded__,null);
		if (*(int *)&UnityEngine_SceneManagement_SceneManager_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		a = *(System_Delegate_o **) &UnityEngine_SceneManagement_SceneManager_TypeInfo.interfaceOffsets.offset;
		do {
			pSVar3 = System_Delegate.Combine(a,b);
			pUVar1 = UnityEngine_Events_UnityAction<Scene,_LoadSceneMode>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x0261508c(pSVar3,UnityEngine_Events_UnityAction<Scene,_LoadSceneMode>_TypeInfo);
				if (lVar4 == 0) {
					FUN_026156ac(pSVar3,pUVar1);
				}
			}
			pIVar6 = UnityEngine_SceneManagement_SceneManager_TypeInfo.interfaceOffsets;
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

	[RuntimeInitializeOnLoadMethod(0)]
	private static void AfterFirstScene()
	{
		MethodInfo *pMVar1;
		bool bVar2;
		int iVar3;
		ulong uVar4;
		UnityEngine_SceneManagement_Scene_o scene;
		SunsetCourt_FxPreviewRoom_c *method_00;
		UnityEngine_GameObject_o *this;
		System_Type_o *pSVar5;
		long *plVar6;
		long lVar7;
		longlong *plVar8;
		Il2CppClass *x;
		long lVar9;
		System_RuntimeTypeHandle_o handle;
		long *plStack_28;

		if (*(int *)&UnityEngine_SceneManagement_SceneManager_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		scene = UnityEngine_SceneManagement_SceneManager.GetActiveScene();
		if (*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_FxPreviewRoom_TypeInfo);
		}
		method_00 = SunsetCourt_FxPreviewRoom_TypeInfo;
		if (*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		bVar2 = SunsetCourt_FxPreviewRoom.get_InRoom(method_00);
		if (bVar2) {
			if (*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			x = SunsetCourt_FxPreviewRoom_TypeInfo.interfaceOffsets[2].interfaceType;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Inequality(x,null);
			if (!bVar2) {
				this = func_0x02615454(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(this,"FxPreviewRoom");
				if (*(int *)&UnityEngine_SceneManagement_SceneManager_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				UnityEngine_SceneManagement_SceneManager.MoveGameObjectToScene(this,scene);
				pMVar1 = Method_UnityEngine_GameObject_AddComponent<FxPreviewRoom>__;
				plVar8 = *(longlong **)(Method_UnityEngine_GameObject_AddComponent<FxPreviewRoom>__ + 0x38);
				if (plVar8 == (longlong *)0x0) {
					func_0x02650e78(Method_UnityEngine_GameObject_AddComponent<FxPreviewRoom>__);
					plVar8 = *(longlong **)(pMVar1 + 0x38);
				}
				handle.value = *plVar8;
				if (*(int *)&System_Type_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				pSVar5 = System_Type.GetTypeFromHandle(handle);
				plVar6 = (long *)thunk_FUN_0590d624(this,pSVar5,0);
				lVar7 = *(long *)(*(long *)(pMVar1 + 0x38) + 8);
				if (plVar6 != (long *)0x0) {
					lVar9 = *plVar6;
					uVar4 = func_0x0266fc04(lVar7,lVar9);
					if ((((((uVar4 & 1) == 0) && ((*(ushort *)(lVar9 + 0x12d) >> 0xc & 1) != 0)) && ((*(byte *)(lVar7 + 0x110) >> 5 & 1) != 0)) && ((*(long *)(lVar7 + 0x70) != 0 && (lVar7 = *(long *)(*(long *)(lVar7 + 0x70) + 0x28), lVar7 != 0)))) && ((plStack_28 = (long *)func_0x0266a700(plVar6,lVar7), plStack_28 == (long *)0x0 && ((iVar3 = (*(code *)**(undefined8 **)plVar6[2]) ((undefined8 *)plVar6[2],lVar7,&plStack_28), -1 < iVar3 && (uVar4 = func_0x0266a790(plVar6,lVar7,plStack_28), (uVar4 & 1) == 0)))))) {
						(**(code **)(*plStack_28 + 0x10))();
						func_0x0266a700(plVar6,lVar7);
					}
				}
				return;
			}
		}
		return;
	}

	private static void OnLoaded(Scene s, LoadSceneMode mode)
	{
		MethodInfo *pMVar1;
		bool bVar2;
		int iVar3;
		ulong uVar4;
		SunsetCourt_FxPreviewRoom_c *method_00;
		UnityEngine_GameObject_o *this;
		System_Type_o *pSVar5;
		long *plVar6;
		long lVar7;
		longlong *plVar8;
		Il2CppClass *x;
		long lVar9;
		System_RuntimeTypeHandle_o handle;
		long *plStack_28;

		if (mode == 0) {
			method_00 = SunsetCourt_FxPreviewRoom_TypeInfo;
			if (*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.field_0xdc == 0) {
				method_00 = func_0x02615088();
			}
			bVar2 = SunsetCourt_FxPreviewRoom.get_InRoom(method_00);
			if (bVar2) {
				if (*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				x = SunsetCourt_FxPreviewRoom_TypeInfo.interfaceOffsets[2].interfaceType;
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Inequality(x,null);
				if (!bVar2) {
					this = func_0x02615454(UnityEngine_GameObject_TypeInfo);
					UnityEngine_GameObject.ctor(this,"FxPreviewRoom");
					if (*(int *)&UnityEngine_SceneManagement_SceneManager_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					UnityEngine_SceneManagement_SceneManager.MoveGameObjectToScene(this,s);
					pMVar1 = Method_UnityEngine_GameObject_AddComponent<FxPreviewRoom>__;
					plVar8 = *(longlong **)(Method_UnityEngine_GameObject_AddComponent<FxPreviewRoom>__ + 0x38);
					if (plVar8 == (longlong *)0x0) {
						func_0x02650e78(Method_UnityEngine_GameObject_AddComponent<FxPreviewRoom>__);
						plVar8 = *(longlong **)(pMVar1 + 0x38);
					}
					handle.value = *plVar8;
					if (*(int *)&System_Type_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					pSVar5 = System_Type.GetTypeFromHandle(handle);
					plVar6 = (long *)thunk_FUN_0590d624(this,pSVar5,0);
					lVar7 = *(long *)(*(long *)(pMVar1 + 0x38) + 8);
					if (plVar6 != (long *)0x0) {
						lVar9 = *plVar6;
						uVar4 = func_0x0266fc04(lVar7,lVar9);
						if ((((((uVar4 & 1) == 0) && ((*(ushort *)(lVar9 + 0x12d) >> 0xc & 1) != 0)) && ((*(byte *)(lVar7 + 0x110) >> 5 & 1) != 0)) && ((*(long *)(lVar7 + 0x70) != 0 && (lVar7 = *(long *)(*(long *)(lVar7 + 0x70) + 0x28), lVar7 != 0)))) && ((plStack_28 = (long *)func_0x0266a700(plVar6,lVar7), plStack_28 == (long *)0x0 && ((iVar3 = (*(code *)**(undefined8 **)plVar6[2]) ((undefined8 *)plVar6[2],lVar7,&plStack_28), -1 < iVar3 && (uVar4 = func_0x0266a790(plVar6,lVar7,plStack_28), (uVar4 & 1) == 0)))))) {
							(**(code **)(*plStack_28 + 0x10))();
							func_0x0266a700(plVar6,lVar7);
						}
					}
					return;
				}
			}
		}
		return;
	}

	[CompilerGenerated]
	public static FxPreviewRoom get_I()
	{
		if (*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return  SunsetCourt_FxPreviewRoom_TypeInfo.interfaceOffsets[2].interfaceType;
	}

	[CompilerGenerated]
	private static void set_I(FxPreviewRoom value)
	{
		SunsetCourt_FxPreviewRoom_c *pSVar1;
		MethodInfo *extraout_x1;

		if (*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_FxPreviewRoom_TypeInfo,method);
		}
		pSVar1 = SunsetCourt_FxPreviewRoom_TypeInfo;
		SunsetCourt_FxPreviewRoom_TypeInfo.interfaceOffsets[2].interfaceType = value;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)(pSVar1.interfaceOffsets + 2) >> 0xc & 0x3f), ((ulong)(pSVar1.interfaceOffsets + 2) >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	public static void TakeALook(int kind)
	{
		SunsetCourt_FxPreviewRoom_c *pSVar1;
		bool bVar2;
		int iVar3;
		SunsetCourt_GameMaps_c *method_00;
		System_String_o *pSVar4;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_01;
		Il2CppClass *pIVar5;
		float fVar6;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_78;
		SunsetCourt_FxPreviewRoom__Go_d__27_o SStack_60;

		if (0 < kind) {
			if (*(int *)&SunsetCourt_BallFx_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_BallFx_TypeInfo,method);
			}
			bVar2 = SunsetCourt_BallFx.IsGreenFx(kind);
			if (bVar2) {
				if (*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				if (*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				pSVar1 = SunsetCourt_FxPreviewRoom_TypeInfo;
				*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.interfaceOffsets.interfaceType = kind;
				bVar2 = SunsetCourt_FxPreviewRoom.get_InRoom(pSVar1);
				if (bVar2) {
					if (*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					pIVar5 = SunsetCourt_FxPreviewRoom_TypeInfo.interfaceOffsets[2].interfaceType;
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Inequality(pIVar5,null);
					if (bVar2) {
						if (*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						pIVar5 = SunsetCourt_FxPreviewRoom_TypeInfo.interfaceOffsets[2].interfaceType;
						if (pIVar5 == null) {
		LAB_02a01248:
							ThrowNullReferenceException();
						}
						fVar6 = UnityEngine_Time.get_time();
						*(float *)&pIVar5.element_class = fVar6;
					}
				}
				else {
					if (*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					if (*(char *)((long)&SunsetCourt_FxPreviewRoom_TypeInfo.interfaceOffsets.interfaceType + 4) == '\0') {
						if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						pIVar5 = SunsetCourt_NetSession_TypeInfo.interfaceOffsets.interfaceType;
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088(UnityEngine_Object_TypeInfo);
						}
						bVar2 = UnityEngine_Object.op_Inequality(pIVar5,null);
						pSVar1 = SunsetCourt_FxPreviewRoom_TypeInfo;
						if (bVar2) {
							if (pIVar5 == null) goto LAB_02a01248;
							if (pIVar5.field_0x70 != '\0') {
								return;
							}
						}
						SunsetCourt_FxPreviewRoom_TypeInfo.interfaceOffsets.offset = -1;
						*(undefined8 *)&pSVar1.interfaceOffsets[1].offset = 0;
						func_0x02614f88(&pSVar1.interfaceOffsets[1].offset,0);
						pSVar1 = SunsetCourt_FxPreviewRoom_TypeInfo;
						*(undefined4 *)&SunsetCourt_FxPreviewRoom_TypeInfo.interfaceOffsets.field_0xc = 0xffffffff;
						*(undefined4 *)&pSVar1.interfaceOffsets[1].interfaceType = 0;
						bVar2 = UnityEngine_Object.op_Inequality(pIVar5,null);
						method_01 = extraout_x1_00;
						if (bVar2) {
							if (pIVar5 == null) goto LAB_02a01248;
							bVar2 = SunsetCourt_NetSession.get_IsOnline(pIVar5);
							method_01 = extraout_x1_01;
							if (bVar2) {
								bVar2 = SunsetCourt_NetSession.get_InPrivate(pIVar5);
								pSVar1 = SunsetCourt_FxPreviewRoom_TypeInfo;
								if (bVar2) {
									*(Il2CppClass **)&SunsetCourt_FxPreviewRoom_TypeInfo.interfaceOffsets[1].offset = pIVar5.castClass;
									func_0x02614f88(&pSVar1.interfaceOffsets[1].offset);
									method_00 = SunsetCourt_GameMaps_TypeInfo;
									if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
										method_00 = func_0x02615088();
									}
									iVar3 = SunsetCourt_GameMaps.get_Current(method_00);
									*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.interfaceOffsets.field_0xc = iVar3;
									iVar3 = SunsetCourt_NetSession.get_PrivateMode(pIVar5);
									*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.interfaceOffsets[1].interfaceType = iVar3;
									method_01 = extraout_x1_03;
								}
								else {
									SunsetCourt_FxPreviewRoom_TypeInfo.interfaceOffsets.offset = *(int *)&pIVar5.element_class;
									method_01 = extraout_x1_02;
								}
							}
						}
						pSVar4 = SunsetCourt_FxPreviewRoom.SceneFor("FxRoom",method_01);
						SStack_60.__t__builder.m_builder.m_coreState.m_stateMachine = 0x0;
						SStack_60.__1__state = 0;
						SStack_60._4_4_ = 0;
						SStack_60.__t__builder.m_builder.m_task = 0x0;
						SStack_60.__t__builder.m_builder.m_coreState.m_defaultContextAction = 0x0;
						SStack_60._op_5__2 = 0x0;
						SStack_60.scene = 0x0;
						SStack_60.__u__2 = (System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_o)0x0;
						SStack_60._57_7_ = 0;
						SStack_60.__u__1.m_task = 0x0;
						if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Create(&SStack_78);
						SStack_60.__t__builder.m_builder.m_coreState.m_defaultContextAction = SStack_78.m_builder.m_coreState.m_defaultContextAction;
						SStack_60.__t__builder.m_builder.m_coreState.m_stateMachine = SStack_78.m_builder.m_coreState.m_stateMachine;
						SStack_60.__t__builder.m_builder.m_task = SStack_78.m_builder.m_task;
						func_0x02614f88((ulong)&SStack_60 | 8,0);
						SStack_60.scene = pSVar4;
						func_0x02614f88(&SStack_60.scene,pSVar4);
						SStack_60.__1__state = -1;
						System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Start<FxPreviewRoom_<Go>d__27>( ((ulong)&SStack_60 | 8),&SStack_60,null);
						System_Runtime_CompilerServices_AsyncTaskMethodBuilder.get_Task( ((ulong)&SStack_60 | 8));
						return;
					}
				}
			}
		}
		return;
	}

	public static void Leave()
	{
		uint lobby;
		System_String_o **ppSVar1;
		bool bVar2;
		int iVar3;
		int iVar4;
		System_String_o **ppSVar5;
		System_String_o *pSVar6;
		SunsetCourt_FxPreviewRoom_c *method_00;
		MethodInfo *method_01;
		System_String_o *extraout_x1;
		System_String_o *extraout_x1_00;
		MethodInfo *method_02;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *pMVar7;
		MethodInfo *extraout_x1_03;
		System_String_o *s;
		MethodInfo *in_x5;
		Il2CppRuntimeInterfaceOffsetPair *pIVar8;
		Il2CppClass *this;
		undefined8 unaff_x30;
		undefined1 auStack_c0 [8];
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_b8;
		System_String_o *pSStack_a0;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_98;
		System_String_o *pSStack_80;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_78;
		System_String_o *pSStack_60;
		System_Runtime_CompilerServices_IAsyncStateMachine_o *pSStack_58;
		System_Action_o *pSStack_50;
		System_Threading_Tasks_Task_TResult__o *pSStack_48;
		undefined8 uStack_40;
		undefined8 uStack_38;

		method_00 = SunsetCourt_FxPreviewRoom_TypeInfo;
		if (*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		bVar2 = SunsetCourt_FxPreviewRoom.get_InRoom(method_00);
		if (!bVar2) {
			return;
		}
		if (*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(char *)((long)&SunsetCourt_FxPreviewRoom_TypeInfo.interfaceOffsets.interfaceType + 4) != '\0') {
			return;
		}
		if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		this = SunsetCourt_NetSession_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Inequality(this,null);
		pMVar7 = extraout_x1_01;
		if (bVar2) {
			if ((this.field_0x70 == '\0') && (*(long *)&this.field_0xf8 == 0)) {
				pIVar8 = SunsetCourt_FxPreviewRoom_TypeInfo.interfaceOffsets;
				iVar3 = pIVar8.offset;
				if (-1 < iVar3) {
					if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
						pMVar7 = extraout_x1_02;
					}
					bVar2 = SunsetCourt_GameMaps.Listed(iVar3,pMVar7);
					pIVar8 = SunsetCourt_FxPreviewRoom_TypeInfo.interfaceOffsets;
					if (bVar2) {
						lobby = pIVar8.offset;
						if (0x343 < lobby) {
							return;
						}
						if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar2 = SunsetCourt_GameMaps.Listed(lobby);
						if (!bVar2) {
							return;
						}
						bVar2 = SunsetCourt_NetSession.get_IsOnline(this,method_01);
						if (((bVar2) && (*(uint *)&this.element_class == lobby)) && (bVar2 = System_String.IsNullOrEmpty(this.castClass), bVar2)) {
							return;
						}
						if (this.field_0x80 == '\0') {
							iVar3 = SunsetCourt_GameMaps.MapOfLobby(lobby);
							iVar4 = SunsetCourt_GameMaps.get_Current();
							if (iVar3 == iVar4) {
								pSVar6 = System_Int32.ToString((int)&stack0xffffffffffffffdc);
								pSVar6 = System_String.Concat("P29 LOBBY ",pSVar6);
								SunsetCourt_NetSession.Join(this,pSVar6,false,lobby, 0x0,in_x5);
								return;
							}
							ppSVar1 = (System_String_o **)auStack_c0;
							uStack_40 = unaff_x30;
							SStack_98.m_builder.m_coreState.m_stateMachine = 0x0;
							pSStack_a0 = 0x0;
							SStack_98.m_builder.m_task = 0x0;
							SStack_98.m_builder.m_coreState.m_defaultContextAction = 0x0;
							SStack_78.m_builder.m_coreState.m_stateMachine = 0x0;
							pSStack_80 = 0x0;
							SStack_78.m_builder.m_task = 0x0;
							SStack_78.m_builder.m_coreState.m_defaultContextAction = 0x0;
							pSStack_58 = 0x0;
							pSStack_60 = 0x0;
							pSStack_48 = 0x0;
							pSStack_50 = 0x0;
							if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Create(&SStack_b8);
							ppSVar5 = &pSStack_a0;
							unaff_x30 = 0x285abd4;
						}
						else {
							ppSVar5 = (System_String_o **)&this.field_0x90;
							*ppSVar5 = 0x0;
							*(uint *)&this.field_0x8c = lobby;
							ppSVar1 = (System_String_o **)register0x00000008;
						}
						goto code_r0x02614f88;
					}
				}
				bVar2 = System_String.IsNullOrEmpty(*(System_String_o **)&pIVar8[1].offset);
				pMVar7 = extraout_x1_03;
				if (!bVar2) {
					pIVar8 = SunsetCourt_FxPreviewRoom_TypeInfo.interfaceOffsets;
					iVar3 = *(int *)&pIVar8.field_0xc;
					iVar4 = *(int *)&pIVar8[1].interfaceType;
					s = *(System_String_o **)&pIVar8[1].offset;
					ppSVar1 = (System_String_o **)&uStack_40;
					pSVar6 = s;
					uStack_40 = unaff_x30;
					if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
						pSVar6 = extraout_x1_00;
					}
					pSVar6 = SunsetCourt_NetSession.CleanCode(s,pSVar6);
					if ((pSVar6._stringLength == 0) || ((bVar2 = SunsetCourt_NetSession.get_IsOnline(this,method_02), bVar2 && (bVar2 = System_String.op_Equality(this.castClass,pSVar6), bVar2)))) {
						return;
					}
					if (-1 < iVar3) {
						*(int *)&this.field_0xbc = iVar3;
					}
					if (-1 < iVar4) {
						*(int *)&this.field_0xc0 = iVar4;
					}
					if (this.field_0x80 == '\0') {
						ppSVar1 = &pSStack_a0;
						uStack_40 = 0;
						SStack_78.m_builder.m_coreState.m_stateMachine = 0x0;
						pSStack_80 = 0x0;
						SStack_78.m_builder.m_task = 0x0;
						SStack_78.m_builder.m_coreState.m_defaultContextAction = 0x0;
						pSStack_58 = 0x0;
						pSStack_60 = 0x0;
						pSStack_48 = 0x0;
						pSStack_50 = 0x0;
						if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Create(&SStack_98);
						SStack_78.m_builder.m_coreState.m_defaultContextAction = SStack_98.m_builder.m_coreState.m_defaultContextAction;
						SStack_78.m_builder.m_coreState.m_stateMachine = SStack_98.m_builder.m_coreState.m_stateMachine;
						SStack_78.m_builder.m_task = SStack_98.m_builder.m_task;
						ppSVar5 = &pSStack_80;
						unaff_x30 = 0x285b010;
					}
					else {
						ppSVar5 = (System_String_o **)&this.field_0x90;
						*ppSVar5 = pSVar6;
						unaff_x30 = 0x285ae0c;
					}
					goto code_r0x02614f88;
				}
			}
		}
		SunsetCourt_FxPreviewRoom.SceneFor("LobbyHall",pMVar7);
		pSStack_58 = 0x0;
		pSStack_60 = 0x0;
		pSStack_48 = 0x0;
		pSStack_50 = 0x0;
		uStack_38 = 0;
		uStack_40 = 0;
		if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Create(&SStack_78);
		pSStack_50 = SStack_78.m_builder.m_coreState.m_defaultContextAction;
		pSStack_58 = SStack_78.m_builder.m_coreState.m_stateMachine;
		pSStack_48 = SStack_78.m_builder.m_task;
		ppSVar5 = &pSStack_60;
		unaff_x30 = 0x2a015bc;
		ppSVar1 = &pSStack_80;
		code_r0x02614f88:
		if (iRam00000000065d2fc8 != 0) {
			*(undefined8 *)((long)ppSVar1 + -0x10) = unaff_x30;
			func_0x027089a0(1L << ((ulong)ppSVar5 >> 0xc & 0x3f), ((ulong)ppSVar5 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	[AsyncStateMachine(typeof(FxPreviewRoom.<Go>d__27))]
	private static Task Go(string scene)
	{
		System_Threading_Tasks_Task_o *pSVar1;
		MethodInfo *extraout_x1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder_o SStack_78;
		SunsetCourt_FxPreviewRoom__Go_d__27_o SStack_60;

		SStack_60.__t__builder.m_builder.m_coreState.m_stateMachine = 0x0;
		SStack_60.__1__state = 0;
		SStack_60._4_4_ = 0;
		SStack_60.__t__builder.m_builder.m_task = 0x0;
		SStack_60.__t__builder.m_builder.m_coreState.m_defaultContextAction = 0x0;
		SStack_60._op_5__2 = 0x0;
		SStack_60.scene = 0x0;
		SStack_60.__u__2 = (System_Runtime_CompilerServices_YieldAwaitable_YieldAwaiter_o)0x0;
		SStack_60._57_7_ = 0;
		SStack_60.__u__1.m_task = 0x0;
		if (*(int *)&System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo.field_0xdc == 0) {
			func_0x02615088(System_Runtime_CompilerServices_AsyncTaskMethodBuilder_TypeInfo,method);
		}
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Create(&SStack_78);
		SStack_60.__t__builder.m_builder.m_coreState.m_defaultContextAction = SStack_78.m_builder.m_coreState.m_defaultContextAction;
		SStack_60.__t__builder.m_builder.m_coreState.m_stateMachine = SStack_78.m_builder.m_coreState.m_stateMachine;
		SStack_60.__t__builder.m_builder.m_task = SStack_78.m_builder.m_task;
		func_0x02614f88((ulong)&SStack_60 | 8,0);
		SStack_60.scene = scene;
		func_0x02614f88(&SStack_60.scene,scene);
		SStack_60.__1__state = -1;
		System_Runtime_CompilerServices_AsyncTaskMethodBuilder.Start<FxPreviewRoom_<Go>d__27>(((ulong)&SStack_60 | 8), &SStack_60,null);
		pSVar1 = System_Runtime_CompilerServices_AsyncTaskMethodBuilder.get_Task( ((ulong)&SStack_60 | 8));
		return pSVar1;
	}

	private static string SceneFor(string pc)
	{
		bool bVar1;
		bool bVar2;
		System_String_o *levelName;
		System_String_o *pSVar3;

		levelName = System_String.Concat(pc,"_Quest");
		if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Application_TypeInfo);
		}
		bVar1 = UnityEngine_Application.CanStreamedLevelBeLoaded(levelName);
		bVar2 = UnityEngine_Application.CanStreamedLevelBeLoaded(pc);
		pSVar3 = pc;
		if ((bVar1) && (bVar1 = UnityEngine_Application.get_isMobilePlatform(), pSVar3 = levelName, !bVar1 && ((bVar2 ^ 0xffU) & 1) == 0)) {
			pSVar3 = pc;
		}
		return pSVar3;
	}

	private void Awake()
	{
		SunsetCourt_FxPreviewRoom_c *pSVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;

		if (*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_FxPreviewRoom_TypeInfo,method);
			method = extraout_x1_00;
		}
		if (*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_FxPreviewRoom_TypeInfo,method);
		}
		pSVar1 = SunsetCourt_FxPreviewRoom_TypeInfo;
		SunsetCourt_FxPreviewRoom_TypeInfo.interfaceOffsets[2].interfaceType = this;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)(pSVar1.interfaceOffsets + 2) >> 0xc & 0x3f), ((ulong)(pSVar1.interfaceOffsets + 2) >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	private void OnDestroy()
	{
		SunsetCourt_FxPreviewRoom_c *pSVar1;
		bool bVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		Il2CppClass *x;

		if (*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_FxPreviewRoom_TypeInfo,method);
			method = extraout_x1_00;
		}
		if (*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_FxPreviewRoom_TypeInfo,method);
			method = extraout_x1_02;
		}
		x = SunsetCourt_FxPreviewRoom_TypeInfo.interfaceOffsets[2].interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(x,this);
		if (bVar2) {
			if (*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pSVar1 = SunsetCourt_FxPreviewRoom_TypeInfo;
			SunsetCourt_FxPreviewRoom_TypeInfo.interfaceOffsets[2].interfaceType = 0x0;
			if (iRam00000000065d2fc8 != 0) {
				func_0x027089a0(1L << ((ulong)(pSVar1.interfaceOffsets + 2) >> 0xc & 0x3f), ((ulong)(pSVar1.interfaceOffsets + 2) >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
			}
			return;
		}
		return;
	}

	[IteratorStateMachine(typeof(FxPreviewRoom.<Start>d__39))]
	private IEnumerator Start()
	{
		System_Collections_IEnumerator_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02615454(SunsetCourt_FxPreviewRoom_<Start>d__39_TypeInfo,method);
		System_Object.ctor(__this_00);
		*(undefined4 *)&__this_00.field_0x10 = 0;
		__this_00[1].monitor = this;
		func_0x02614f88(&__this_00[1].monitor,this);
		return __this_00;
	}

	private void PickHoop(Vector3 from)
	{
		bool bVar1;
		bool bVar2;
		Il2CppClass *__this_00;
		UnityEngine_Transform_o *pUVar3;
		MethodInfo *extraout_x1;
		Il2CppRuntimeInterfaceOffsetPair *pIVar4;
		JapanCourt_HoopRim_o *pJVar5;
		float fVar6;
		float fVar7;
		undefined8 uVar8;
		float fVar9;
		float fVar10;
		ulong uVar11;
		float fVar12;
		float fVar13;
		UnityEngine_Vector3_o UVar14;
		UnityEngine_Vector3_o UVar15;
		UnityEngine_Vector3_o origin;
		undefined1 auStack_d8 [8];
		void *pvStack_d0;
		char cStack_c8;
		undefined7 uStack_c7;
		undefined1 auStack_c0 [36];
		float fStack_9c;
		undefined8 uStack_98;
		undefined8 uStack_90;
		undefined8 uStack_88;
		undefined8 uStack_80;
		undefined8 uStack_78;

		auStack_c0._0_8_ = 0x0;
		auStack_c0._8_8_ = (void *)0x0;
		auStack_c0._16_8_ = 0x0;
		uStack_88 = 0;
		uStack_90 = 0;
		uStack_78 = 0;
		uStack_80 = 0;
		uStack_98 = 0;
		stack0xffffffffffffff60 = 0x0;
		if (*(int *)&JapanCourt_HoopRim_TypeInfo.field_0xdc == 0) {
			func_0x02615088(JapanCourt_HoopRim_TypeInfo,method);
		}
		__this_00 = JapanCourt_HoopRim_TypeInfo.interfaceOffsets.interfaceType;
		if (__this_00 != null) {
			System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_d8, __this_00,null);
			auStack_c0._16_8_ = CONCAT71(uStack_c7,cStack_c8);
			bVar2 = false;
			cStack_c8 = '\0';
			auStack_c0._8_8_ = pvStack_d0;
			auStack_c0._0_8_ = auStack_d8;
			pvStack_d0 = (void *)0x0;
			auStack_d8 = (undefined1  [8])auStack_c0;
			fVar7 = 3.4028235e+38;
			while (bVar1 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(auStack_c0, 0x0), uVar8 = auStack_c0._16_8_, bVar1) {
				if (!bVar2) {
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar2 = true;
				}
				bVar1 = UnityEngine_Object.op_Implicit(uVar8);
				if (bVar1) {
					pUVar3 = UnityEngine_Component.get_transform(uVar8);
					UVar14 = UnityEngine_Transform.get_position(pUVar3);
					fVar6 = UVar14.x - from.x;
					fVar9 = UVar14.y - from.y;
					fVar10 = UVar14.z - from.z;
					fVar6 = fVar10 * fVar10 + fVar6 * fVar6 + fVar9 * fVar9;
					if (fVar6 < fVar7) {
						this.hoop = uVar8;
						func_0x02614f88(&this.hoop,uVar8);
						fVar7 = fVar6;
					}
				}
			}
			System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_d8, 0x0);
			if (cStack_c8 != '\0') {
				FUN_0264fc44();
			}
			pJVar5 = this.hoop;
			if ((!bVar2) && (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0)) {
				func_0x02615088();
			}
			bVar2 = UnityEngine_Object.op_Equality(pJVar5,null);
			if (!bVar2) {
				if ((this.hoop == null) || (pUVar3 = UnityEngine_Component.get_transform(this.hoop), pUVar3 == null)) goto LAB_02a01f00;
				UVar14 = UnityEngine_Transform.get_position(pUVar3);
				pJVar5 = this.hoop;
				if (*(int *)&SunsetCourt_RimFlex_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				UVar15 = SunsetCourt_RimFlex.BoardDirection(pJVar5);
				fVar6 = UVar15.z;
				fVar7 = UVar15.x;
				if (0.0001 <= fVar7 * fVar7 + fVar6 * fVar6) {
					fVar6 = -fVar6;
					uVar11 = (ulong)(uint)-fVar7;
				}
				else {
					uVar11 = *(ulong *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[4].offset;
					fVar6 = *(float *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[5].interfaceType;
				}
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				fVar9 = (float)uVar11;
				fVar10 = (float)(uVar11 >> 0x20);
				fVar7 = SQRT(fVar9 * fVar9 + fVar10 * fVar10 + fVar6 * fVar6);
				if (fVar7 <= 1e-05) {
					fVar9 = 0.0;
					fVar10 = 0.0;
					fVar6 = 0.0;
				}
				else {
					fVar6 = fVar6 / fVar7;
					fVar9 = fVar9 / fVar7;
					fVar10 = fVar10 / fVar7;
				}
				uVar8 = NEON_fmov(0x41100000,4);
				pIVar4 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
				fVar13 = UVar14.z + fVar6 * 9.0;
				fVar7 = *(float *)&pIVar4[2].interfaceType;
				fVar12 = UVar14.x + fVar9 * (float)uVar8;
				UVar15 = *((long)&pIVar4[2].interfaceType + 4);
				origin.x = fVar12 + (float)*(undefined8 *)&pIVar4[1].offset * 0.5;
				origin.y = UVar14.y + fVar10 * (float)((ulong)uVar8 >> 0x20) + (float)((ulong)*(undefined8 *)&pIVar4[1].offset >> 0x20) * 0.5;
				if (*(int *)&UnityEngine_Physics_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				origin.z = fVar13 + fVar7 * 0.5;
				bVar2 = UnityEngine_Physics.Raycast(origin,UVar15,(auStack_c0 + 0x20),6.0,-1,1);
				if (!bVar2) {
					fStack_9c = UVar14.y + -3.05;
				}
				(this.spot).z = fVar13;
				(this.face).x = -fVar9;
				(this.spot).x = fVar12;
				(this.spot).y = fStack_9c;
				(this.face).y = -fVar10;
				(this.face).z = -fVar6;
			}
			return;
		}
		LAB_02a01f00:
		ThrowNullReferenceException();
	}

	private void BuildSign()
	{
		bool bVar1;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *parent;
		TMPro_TextMeshPro_o *pTVar3;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		Il2CppRuntimeInterfaceOffsetPair *pIVar4;
		JapanCourt_HoopRim_o *pJVar5;
		undefined8 in_d1;
		undefined4 uVar6;
		float fVar7;
		undefined8 uVar8;
		float fVar9;
		float fVar10;
		UnityEngine_Vector3_o UVar11;
		UnityEngine_Vector3_o UVar12;
		UnityEngine_Quaternion_o value;
		UnityEngine_Color_o c;
		UnityEngine_Color_o c_00;
		UnityEngine_Vector3_o UStack_58;
		UnityEngine_Vector3_o UStack_4c;

		uVar6 = (undefined4)((ulong)in_d1 >> 0x20);
		pJVar5 = this.hoop;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pJVar5,null);
		if (bVar1) {
			return;
		}
		if ((this.hoop != null) && (pUVar2 = UnityEngine_Component.get_transform(this.hoop), pUVar2 != null)) {
			UVar11 = UnityEngine_Transform.get_position(pUVar2);
			pJVar5 = this.hoop;
			if (*(int *)&SunsetCourt_RimFlex_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			UVar12 = SunsetCourt_RimFlex.BoardDirection(pJVar5);
			fVar9 = UVar12.z;
			fVar10 = UVar12.x;
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fVar7 = SQRT(fVar10 * fVar10 + fVar9 * fVar9);
			if (fVar7 <= 1e-05) {
				fVar10 = 0.0;
				fVar7 = 0.0;
				fVar9 = 0.0;
			}
			else {
				fVar9 = fVar9 / fVar7;
				fVar10 = fVar10 / fVar7;
				fVar7 = 0.0 / fVar7;
			}
			__this_00 = func_0x02615454(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(__this_00,"FxRoomSign");
			if (__this_00 != null) {
				pUVar2 = UnityEngine_GameObject.get_transform(__this_00);
				parent = UnityEngine_Component.get_transform(this);
				if (pUVar2 != null) {
					method_00 = 0x0;
					UnityEngine_Transform.SetParent(pUVar2,parent,false);
					uVar8 = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[1].offset;
					UVar12.x = UVar11.x + fVar10 * -0.35 + (float)uVar8 * 2.45;
					UVar12.z = UVar11.z + fVar9 * -0.35 + *(float *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2].interfaceType * 2.45;
					UVar12.y = UVar11.y + fVar7 * -0.35 + (float)((ulong)uVar8 >> 0x20) * 2.45;
					UnityEngine_Transform.set_position(pUVar2,UVar12);
					pIVar4 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
					UStack_58.x = (float)pIVar4[1].offset;
					UStack_58.y = *(float *)&pIVar4[1].field_0xc;
					UStack_58.z = *(float *)&pIVar4[2].interfaceType;
					UStack_4c.z = fVar9;
					UStack_4c.x = fVar10;
					UStack_4c.y = fVar7;
					value = UnityEngine_Quaternion.Internal_LookRotation(&UStack_4c,&UStack_58);
					UnityEngine_Transform.set_rotation(pUVar2,value);
					if (*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					c.b = 0.2;
					c.a = 1.0;
					c.r = 1.0;
					c.g = 0.76;
					pTVar3 = SunsetCourt_FxPreviewRoom.MakeText(pUVar2,"Title","FX ROOM",0.62,c,0.0,method_00);
					this.sign = pTVar3;
					func_0x02614f88();
					c_00.b = 1.0;
					c_00.a = 1.0;
					c_00.r = 1.0;
					c_00.g = 1.0;
					pTVar3 = SunsetCourt_FxPreviewRoom.MakeText(pUVar2,"Kind","",0.34,c_00,-0.62, method_00);
					this.signKind = pTVar3;
					func_0x02614f88(&this.signKind,pTVar3);
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private static TextMeshPro MakeText(Transform parent, string name, string text, float size, Color c, float y)
	{
		undefined1 auVar1 [12];
		bool bVar2;
		UnityEngine_GameObject_o *this;
		UnityEngine_Transform_o *pUVar3;
		TMPro_TextMeshPro_o *__this_00;
		TMPro_TMP_FontAsset_o *pTVar4;
		UnityEngine_RectTransform_o *__this_01;

		this = func_0x02615454(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(this,name);
		if ((this != null) && (pUVar3 = UnityEngine_GameObject.get_transform(this), pUVar3 != null)) {
			UnityEngine_Transform.SetParent(pUVar3,parent,false);
			pUVar3 = UnityEngine_GameObject.get_transform(this);
			if (pUVar3 != null) {
				auVar1._4_8_ = 0;
				auVar1._0_4_ = y;
				UnityEngine_Transform.set_localPosition(pUVar3,(UnityEngine_Vector3_o)(auVar1 << 0x20));
				__this_00 =  UnityEngine_GameObject.AddComponent<__Canon>(this, Method_UnityEngine_GameObject_AddComponent<TextMeshPro>__);
				if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
					func_0x02615088(SunsetCourt_UIKit_TypeInfo);
				}
				pTVar4 = SunsetCourt_UIKit.get_Font();
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Inequality(pTVar4,null);
				if (bVar2) {
					pTVar4 = SunsetCourt_UIKit.get_Font();
					if (__this_00 == null) goto LAB_02a02570;
					TMPro_TMP_Text.set_font(__this_00,pTVar4);
				}
				else if (__this_00 == null) goto LAB_02a02570;
				(*(code *)(__this_00.klass.vtable)._63_get_text.method) (__this_00,text,(__this_00.klass.vtable)._64_set_text.methodPtr);
				TMPro_TMP_Text.set_fontSize(__this_00,size * 10.0);
				(*(code *)(__this_00.klass.vtable)._22_get_color.method) (c.r,c.g,c.b,c.a,__this_00,(__this_00.klass.vtable)._23_set_color.methodPtr);
				TMPro_TMP_Text.set_alignment(__this_00,0x202);
				TMPro_TMP_Text.set_textWrappingMode(__this_00,0);
				__this_01 = TMPro_TMP_Text.get_rectTransform(__this_00);
				if (__this_01 != null) {
					UnityEngine_RectTransform.set_sizeDelta(__this_01,(UnityEngine_Vector2_o)0x3fcccccd41600000);
					TMPro_TMP_Text.set_characterSpacing(__this_00,3.0);
					return __this_00;
				}
			}
		}
		LAB_02a02570:
		ThrowNullReferenceException();
	}

	public void ShowNow()
	{
		float fVar1;

		fVar1 = UnityEngine_Time.get_time();
		this.nextShow = fVar1;
		return;
	}

	private void Update()
	{
		uint uVar1;
		int kind;
		uint uVar2;
		uint uVar3;
		char cVar4;
		bool bVar5;
		SunsetCourt_FxPreviewRoom_c *pSVar6;
		System_String_o *pSVar7;
		MethodInfo *extraout_x1;
		long lVar8;
		TMPro_TextMeshPro_o *pTVar9;
		JapanCourt_HoopRim_o *pJVar10;
		long lVar11;
		float fVar12;

		pJVar10 = this.hoop;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar5 = UnityEngine_Object.op_Equality(pJVar10,null);
		if (((!bVar5) && (0.0 <= this.nextShow)) && (fVar12 = UnityEngine_Time.get_time(), this.nextShow <= fVar12)) {
			fVar12 = UnityEngine_Time.get_time();
			pSVar6 = SunsetCourt_FxPreviewRoom_TypeInfo;
			this.nextShow = fVar12 + 10.5;
			if (*(int *)&pSVar6.field_0xdc == 0) {
				func_0x02615088();
			}
			pSVar6 = SunsetCourt_FxPreviewRoom_TypeInfo;
			if (*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
				cVar4 = cRam000000000639e54a;
				pSVar6 = SunsetCourt_FxPreviewRoom_TypeInfo;
				this.shownKind = *(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.interfaceOffsets.interfaceType;
				if (cVar4 == '\0') {
					func_0x02614fd4(&SunsetCourt_FxPreviewRoom_TypeInfo);
					cRam000000000639e54a = '\x01';
					pSVar6 = SunsetCourt_FxPreviewRoom_TypeInfo;
				}
			}
			else {
				this.shownKind = *(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.interfaceOffsets.interfaceType;
			}
			if (*(int *)&pSVar6.field_0xdc == 0) {
				func_0x02615088();
				pSVar6 = SunsetCourt_FxPreviewRoom_TypeInfo;
			}
			pJVar10 = this.hoop;
			kind = *(int *)&pSVar6.interfaceOffsets.interfaceType;
			if (*(int *)&SunsetCourt_BallFx_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_BallFx_TypeInfo);
			}
			SunsetCourt_BallFx.PlayAtHoop(kind,pJVar10);
			bVar5 = UnityEngine_Object.op_Inequality(this.signKind,null);
			if (bVar5) {
				pTVar9 = this.signKind;
				lVar11 = *(long *)&SunsetCourt_BallFx_TypeInfo.interfaceOffsets[1].offset;
				if (*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				lVar8 = *(long *)&SunsetCourt_BallFx_TypeInfo.interfaceOffsets[1].offset;
				if ((lVar8 != 0) && (lVar11 != 0)) {
					uVar2 = *(uint *)&SunsetCourt_FxPreviewRoom_TypeInfo.interfaceOffsets.interfaceType;
					uVar3 = *(int *)(lVar8 + 0x18) - 1;
					uVar1 = uVar2;
					if ((int)uVar3 <= (int)uVar2) {
						uVar1 = uVar3;
					}
					uVar3 = 0;
					if (-1 < (int)uVar2) {
						uVar3 = uVar1;
					}
					pSVar7 = System_String.Concat("NOW SHOWING  ·  ", *(System_String_o **)(lVar11 + (long)(int)uVar3 * 8 + 0x20));
					if (pTVar9 != null) {
						(*(code *)(pTVar9.klass.vtable)._63_get_text.method) (pTVar9,pSVar7,(pTVar9.klass.vtable)._64_set_text.methodPtr);
						return;
					}
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public void .ctor()
	{
		this.nextShow = -1.0;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}

	private static void .cctor()
	{
		SunsetCourt_FxPreviewRoom_c *pSVar1;

		pSVar1 = SunsetCourt_FxPreviewRoom_TypeInfo;
		SunsetCourt_FxPreviewRoom_TypeInfo.interfaceOffsets.offset = -1;
		*(undefined4 *)&pSVar1.interfaceOffsets.field_0xc = 0xffffffff;
		return;
	}
}

