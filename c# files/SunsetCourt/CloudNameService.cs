// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
[Serializable]
private class CloudNameService.Req // TypeDefIndex: 2275
{
	// Fields
	public CloudNameService.P params; // 0x10

	// Methods

	public void .ctor()
	{
		SunsetCourt_CloudNameService_P_o *__this_00;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02615454(SunsetCourt_CloudNameService_P_TypeInfo,method);
		System_Object.ctor(__this_00);
		this.params = __this_00;
		func_0x02614f88(&this.params,__this_00);
		return;
	}
}

// Namespace: 
[Serializable]
private class CloudNameService.P // TypeDefIndex: 2276
{
	// Fields
	public string op; // 0x10
	public string key; // 0x18

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
[Serializable]
private class CloudNameService.Resp // TypeDefIndex: 2277
{
	// Fields
	public CloudNameService.Out output; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
[Serializable]
private class CloudNameService.Out // TypeDefIndex: 2278
{
	// Fields
	public string status; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class CloudNameService.<Send>d__8 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 2279
{
	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public string op; // 0x20
	public string key; // 0x28
	public Action<NameRegistry.Status> done; // 0x30
	private UnityWebRequest <req>5__2; // 0x38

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
		byte *pbVar1;
		UnityEngine_Networking_UnityWebRequest_c *pUVar2;
		ulong uVar3;
		int *piVar4;
		UnityEngine_Networking_UnityWebRequest_o *pUVar5;

		if ((this.__1__state != 1) && (this.__1__state != -3)) {
			return;
		}
		pUVar5 = this._req_5__2;
		this.__1__state = -1;
		if (pUVar5 == null) {
			return;
		}
		pUVar2 = pUVar5.klass;
		uVar3 = (ulong)*(ushort *)&pUVar2.field_0x126;
		if (uVar3 != 0) {
			piVar4 = (int *)(*(long *)&pUVar2.field_0x90 + 8);
			do {
				if (*(System_IDisposable_c **)(piVar4 + -2) == System_IDisposable_TypeInfo) {
					pbVar1 = &pUVar2.typeHierarchyDepth + (long)*piVar4 * 0x10;
					goto LAB_0281a3b0;
				}
				uVar3 = uVar3 - 1;
				piVar4 = piVar4 + 4;
			} while (uVar3 != 0);
		}
		pbVar1 = (byte *)func_0x0265150c(pUVar5,System_IDisposable_TypeInfo,0);
		LAB_0281a3b0:
		(**(code **)pbVar1)(pUVar5,(((UnityEngine_Networking_UnityWebRequest_VTable *)(pbVar1 + 8)). _0_Equals).methodPtr);
		return;
	}

	private bool MoveNext()
	{
		bool bVar1;
		int iVar2;
		System_String_o *pSVar3;
		UnityEngine_Networking_UnityWebRequest_o *pUVar4;
		System_Text_Encoding_o *pSVar5;
		System_Byte_array *data;
		UnityEngine_Networking_UploadHandler_o *value;
		UnityEngine_Networking_DownloadHandler_o *value_00;
		Unity_Services_Authentication_IAuthenticationService_o *pUVar6;
		undefined8 *puVar7;
		System___Canon_o *pSVar8;
		System_String_o *str3;
		UnityEngine_Networking_UnityWebRequestAsyncOperation_o *pUVar9;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		undefined4 uVar10;
		long lVar11;
		System_Action_NameRegistry_Status__o *pSVar12;
		ulong uVar13;
		int *piVar14;
		undefined1 auVar15 [16];
		SunsetCourt_CloudNameService__Send_d__8_o **ppSStack_58;
		long lStack_50;
		undefined1 uStack_48;
		undefined4 uStack_38;
		longlong lStack_30;
		SunsetCourt_CloudNameService__Send_d__8_o *pSStack_28;
		SunsetCourt_CloudNameService_Req_o *__this_00;

		pSStack_28 = this;
		ppSStack_58 = &pSStack_28;
		lStack_30 = 0;
		uStack_38 = 0;
		lStack_50 = 0;
		uStack_48 = 0;
		if (this.__1__state == 1) {
			this.__1__state = -3;
			auVar15._8_8_ = 0;
			auVar15._0_8_ = method;
			auVar15 = auVar15 << 0x40;
			if (this._req_5__2 != null) {
				iVar2 = UnityEngine_Networking_UnityWebRequest.get_result(this._req_5__2);
				pUVar4 = pSStack_28._req_5__2;
				if (iVar2 == 1) {
					pSVar3 = UnityEngine_Networking_DownloadHandler.get_text(pUVar4.m_DownloadHandler);
					pSVar8 = UnityEngine_JsonUtility.FromJson<__Canon>(pSVar3, Method_UnityEngine_JsonUtility_FromJson<CloudNameService_Resp>__);
					if ((pSVar8 == null) || (*(long *)&pSVar8.field_0x10 == 0)) {
						pSVar3 = 0x0;
					}
					else {
						pSVar3 = *(System_String_o **)(*(long *)&pSVar8.field_0x10 + 0x10);
					}
					bVar1 = System_String.op_Equality(pSVar3,"available");
					if (bVar1) {
						uVar10 = 0;
					}
					else {
						bVar1 = System_String.op_Equality(pSVar3,"yours");
						if (bVar1) {
							uVar10 = 1;
						}
						else {
							bVar1 = System_String.op_Equality(pSVar3,"taken");
							if (bVar1) {
								uVar10 = 2;
							}
							else {
								bVar1 = System_String.op_Equality(pSVar3,"invalid");
								uVar10 = 3;
								if (!bVar1) {
									uVar10 = 4;
								}
							}
						}
					}
				}
				else {
					lStack_30 = UnityEngine_Networking_UnityWebRequest.get_responseCode(pUVar4);
					pSVar3 = System_Int64.ToString((longlong)&lStack_30);
					str3 = UnityEngine_Networking_UnityWebRequest.get_error(pSStack_28._req_5__2);
					pSVar3 = System_String.Concat("[Names] name service: ",pSVar3," ",str3);
					if (*(int *)&UnityEngine_Debug_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					UnityEngine_Debug.LogWarning(pSVar3);
					uVar10 = 4;
				}
				pSVar12 = pSStack_28.done;
				(*(code *)pSVar12.invoke_impl)(pSVar12.method_code,uVar10,pSVar12.method);
				SunsetCourt_CloudNameService_<Send>d__8.<>m__Finally1(pSStack_28,method_00);
				pSStack_28._req_5__2 = 0x0;
				func_0x02614f88(&pSStack_28._req_5__2,0);
				lVar11 = lStack_50;
				if (lStack_50 == 0) {
					return false;
				}
				func_0x022ef20c(&ppSStack_58);
				auVar15 = func_0x0261545c(lVar11);
			}
			ThrowNullReferenceException(auVar15._0_8_,auVar15._8_8_);
		}
		bVar1 = false;
		if (this.__1__state == 0) {
			this.__1__state = -1;
			auVar15 = func_0x02615454(SunsetCourt_CloudNameService_Req_TypeInfo);
			__this_00 = auVar15._0_8_;
			SunsetCourt_CloudNameService_Req.ctor(__this_00,auVar15._8_8_);
			__this_00.params.op = pSStack_28.op;
			func_0x02614f88();
			__this_00.params.key = pSStack_28.key;
			func_0x02614f88();
			if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pSVar3 = UnityEngine_Application.get_cloudProjectId();
			pSVar3 = System_String.Concat("https://cloud-code.services.api.unity.com/v1/projects/",pSVar3,"/scripts/ClaimName");
			pUVar4 =  func_0x02615454(UnityEngine_Networking_UnityWebRequest_TypeInfo);
			UnityEngine_Networking_UnityWebRequest.ctor(pUVar4,pSVar3,"POST");
			pSStack_28._req_5__2 = pUVar4;
			func_0x02614f88(&pSStack_28._req_5__2,pUVar4);
			pUVar4 = pSStack_28._req_5__2;
			pSStack_28.__1__state = -3;
			pSVar5 = System_Text_Encoding.get_UTF8();
			pSVar3 = UnityEngine_JsonUtility.ToJson(__this_00);
			if (pSVar5 == null) {
				ThrowNullReferenceException(pSVar3,pSVar3);
			}
			data =  (**(code **)(*(long *)pSVar5 + 0x270)) (pSVar5,pSVar3,*(undefined8 *)(*(long *)pSVar5 + 0x278));
			value =  func_0x02615454(UnityEngine_Networking_UploadHandlerRaw_TypeInfo);
			UnityEngine_Networking_UploadHandlerRaw.ctor(value,data);
			UnityEngine_Networking_UnityWebRequest.set_uploadHandler(pUVar4,value);
			pUVar4 = pSStack_28._req_5__2;
			value_00 =  func_0x02615454(UnityEngine_Networking_DownloadHandlerBuffer_TypeInfo);
			UnityEngine_Networking_DownloadHandlerBuffer.ctor(value_00);
			UnityEngine_Networking_UnityWebRequest.set_downloadHandler(pUVar4,value_00);
			UnityEngine_Networking_UnityWebRequest.SetRequestHeader(pSStack_28._req_5__2,"Content-Type","application/json");
			pUVar4 = pSStack_28._req_5__2;
			pUVar6 = Unity_Services_Authentication_AuthenticationService.get_Instance();
			lVar11 = *(long *)pUVar6;
			uVar13 = (ulong)*(ushort *)(lVar11 + 0x126);
			if (uVar13 != 0) {
				piVar14 = (int *)(*(long *)(lVar11 + 0x90) + 8);
				do {
					if (*(Unity_Services_Authentication_IAuthenticationService_c **)(piVar14 + -2) == Unity_Services_Authentication_IAuthenticationService_TypeInfo) {
						puVar7 = (undefined8 *)(lVar11 + (long)(*piVar14 + 0x16) * 0x10 + 0x130);
						goto LAB_02819f88;
					}
					uVar13 = uVar13 - 1;
					piVar14 = piVar14 + 4;
				} while (uVar13 != 0);
			}
			puVar7 = (undefined8 *) func_0x0265150c(pUVar6,Unity_Services_Authentication_IAuthenticationService_TypeInfo, 0x16);
		LAB_02819f88:
			pSVar3 = (*(code *)*puVar7)(pUVar6,puVar7[1]);
			pSVar3 = System_String.Concat("Bearer ",pSVar3);
			UnityEngine_Networking_UnityWebRequest.SetRequestHeader(pUVar4,"Authorization",pSVar3);
			UnityEngine_Networking_UnityWebRequest.set_timeout(pSStack_28._req_5__2,10);
			pUVar9 = UnityEngine_Networking_UnityWebRequest.SendWebRequest(pSStack_28._req_5__2);
			pSStack_28.__2__current = pUVar9;
			func_0x02614f88();
			bVar1 = true;
			pSStack_28.__1__state = 1;
		}
		return bVar1;
	}

	private void <>m__Finally1()
	{
		byte *pbVar1;
		UnityEngine_Networking_UnityWebRequest_c *pUVar2;
		ulong uVar3;
		int *piVar4;
		UnityEngine_Networking_UnityWebRequest_o *pUVar5;

		pUVar5 = this._req_5__2;
		this.__1__state = -1;
		if (pUVar5 == null) {
			return;
		}
		pUVar2 = pUVar5.klass;
		uVar3 = (ulong)*(ushort *)&pUVar2.field_0x126;
		if (uVar3 != 0) {
			piVar4 = (int *)(*(long *)&pUVar2.field_0x90 + 8);
			do {
				if (*(System_IDisposable_c **)(piVar4 + -2) == System_IDisposable_TypeInfo) {
					pbVar1 = &pUVar2.typeHierarchyDepth + (long)*piVar4 * 0x10;
					goto LAB_0281a3b0;
				}
				uVar3 = uVar3 - 1;
				piVar4 = piVar4 + 4;
			} while (uVar3 != 0);
		}
		pbVar1 = (byte *)func_0x0265150c(pUVar5,System_IDisposable_TypeInfo,0);
		LAB_0281a3b0:
		(**(code **)pbVar1)(pUVar5,(((UnityEngine_Networking_UnityWebRequest_VTable *)(pbVar1 + 8)). _0_Equals).methodPtr);
		return;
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
		uVar1 = func_0x02614fe8(& Method_SunsetCourt_CloudNameService_<Send>d__8_System_Collections_IEnumerator_Reset__);
		FUN_02615078(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		return this.__2__current;
	}
}

// Namespace: SunsetCourt
public class CloudNameService : NameRegistry.INameService // TypeDefIndex: 2280
{
	// Fields
	private const string Script = "ClaimName";

	// Methods

	public void Check(string key, string playerId, Action<NameRegistry.Status> done)
	{
		System_String_o *op;
		bool bVar1;
		SunsetCourt_NameSync_o *pSVar2;
		Unity_Services_Authentication_IAuthenticationService_o *pUVar3;
		undefined8 *puVar4;
		System_String_o *value;
		System_Collections_IEnumerator_o *method_00;
		undefined8 uVar5;
		undefined8 uVar6;
		System_Action_NameRegistry_Status__o *method_01;
		long lVar7;
		ulong uVar8;
		int *piVar9;

		method_01 = done;
		op = "check";
		pUVar3 = Unity_Services_Authentication_AuthenticationService.get_Instance();
		if (pUVar3 != null) {
			pUVar3 = Unity_Services_Authentication_AuthenticationService.get_Instance();
			lVar7 = *(long *)pUVar3;
			uVar8 = (ulong)*(ushort *)(lVar7 + 0x126);
			if (uVar8 != 0) {
				piVar9 = (int *)(*(long *)(lVar7 + 0x90) + 8);
				do {
					if (*(Unity_Services_Authentication_IAuthenticationService_c **)(piVar9 + -2) == Unity_Services_Authentication_IAuthenticationService_TypeInfo) {
						puVar4 = (undefined8 *)(lVar7 + (long)(*piVar9 + 0x13) * 0x10 + 0x130);
						goto LAB_02819860;
					}
					uVar8 = uVar8 - 1;
					piVar9 = piVar9 + 4;
				} while (uVar8 != 0);
			}
			puVar4 = (undefined8 *) func_0x0265150c(pUVar3,Unity_Services_Authentication_IAuthenticationService_TypeInfo, 0x13);
		LAB_02819860:
			uVar8 = (*(code *)*puVar4)(pUVar3,puVar4[1]);
			if ((uVar8 & 1) != 0) {
				if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				value = UnityEngine_Application.get_cloudProjectId();
				bVar1 = System_String.IsNullOrEmpty(value);
				if (!bVar1) {
					method_00 = SunsetCourt_CloudNameService.Send(op,key,done,method_01);
					pSVar2 = SunsetCourt_NameSync.Ensure(method_00);
					if (method_00 == null) {
						func_0x02614fe8(&System_NullReferenceException_TypeInfo,0,0);
						uVar5 = func_0x02615454();
						uVar6 = func_0x02614fe8(&"routine is null");
						FUN_048aa508(uVar5,uVar6,0);
					}
					else {
						uVar8 = FUN_0590f9dc();
						if ((uVar8 & 1) != 0) {
							lVar7 = pSVar2.m_CachedPtr;
							if (lVar7 == 0) {
								FUN_05931ee8(pSVar2,0);
							}
							if (pcRam00000000063b9cf8 == (code *)0x0) {
								pcRam00000000063b9cf8 = (code *)func_0x02614fa0(&UNK_01136c21 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
							}
							(*pcRam00000000063b9cf8)(lVar7,method_00);
							return;
						}
						func_0x02614fe8(&System_ArgumentException_TypeInfo);
						uVar5 = func_0x02615454();
						uVar6 = func_0x02614fe8(&"Coroutines can only be stopped on a MonoBehaviour");
						FUN_04878030(uVar5,uVar6,0);
					}
					uVar6 = func_0x02614fe8(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
					FUN_02615078(uVar5,uVar6);
				}
			}
		}
		if (done != null) {
			(*(code *)done.invoke_impl)(done.method_code,4,done.method);
			return;
		}
		ThrowNullReferenceException();
	}

	public void Claim(string key, string playerId, Action<NameRegistry.Status> done)
	{
		System_String_o *op;
		bool bVar1;
		SunsetCourt_NameSync_o *pSVar2;
		Unity_Services_Authentication_IAuthenticationService_o *pUVar3;
		undefined8 *puVar4;
		System_String_o *value;
		System_Collections_IEnumerator_o *method_00;
		undefined8 uVar5;
		undefined8 uVar6;
		System_Action_NameRegistry_Status__o *method_01;
		long lVar7;
		ulong uVar8;
		int *piVar9;

		method_01 = done;
		op = "claim";
		pUVar3 = Unity_Services_Authentication_AuthenticationService.get_Instance();
		if (pUVar3 != null) {
			pUVar3 = Unity_Services_Authentication_AuthenticationService.get_Instance();
			lVar7 = *(long *)pUVar3;
			uVar8 = (ulong)*(ushort *)(lVar7 + 0x126);
			if (uVar8 != 0) {
				piVar9 = (int *)(*(long *)(lVar7 + 0x90) + 8);
				do {
					if (*(Unity_Services_Authentication_IAuthenticationService_c **)(piVar9 + -2) == Unity_Services_Authentication_IAuthenticationService_TypeInfo) {
						puVar4 = (undefined8 *)(lVar7 + (long)(*piVar9 + 0x13) * 0x10 + 0x130);
						goto LAB_02819860;
					}
					uVar8 = uVar8 - 1;
					piVar9 = piVar9 + 4;
				} while (uVar8 != 0);
			}
			puVar4 = (undefined8 *) func_0x0265150c(pUVar3,Unity_Services_Authentication_IAuthenticationService_TypeInfo, 0x13);
		LAB_02819860:
			uVar8 = (*(code *)*puVar4)(pUVar3,puVar4[1]);
			if ((uVar8 & 1) != 0) {
				if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				value = UnityEngine_Application.get_cloudProjectId();
				bVar1 = System_String.IsNullOrEmpty(value);
				if (!bVar1) {
					method_00 = SunsetCourt_CloudNameService.Send(op,key,done,method_01);
					pSVar2 = SunsetCourt_NameSync.Ensure(method_00);
					if (method_00 == null) {
						func_0x02614fe8(&System_NullReferenceException_TypeInfo,0,0);
						uVar5 = func_0x02615454();
						uVar6 = func_0x02614fe8(&"routine is null");
						FUN_048aa508(uVar5,uVar6,0);
					}
					else {
						uVar8 = FUN_0590f9dc();
						if ((uVar8 & 1) != 0) {
							lVar7 = pSVar2.m_CachedPtr;
							if (lVar7 == 0) {
								FUN_05931ee8(pSVar2,0);
							}
							if (pcRam00000000063b9cf8 == (code *)0x0) {
								pcRam00000000063b9cf8 = (code *)func_0x02614fa0(&UNK_01136c21 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
							}
							(*pcRam00000000063b9cf8)(lVar7,method_00);
							return;
						}
						func_0x02614fe8(&System_ArgumentException_TypeInfo);
						uVar5 = func_0x02615454();
						uVar6 = func_0x02614fe8(&"Coroutines can only be stopped on a MonoBehaviour");
						FUN_04878030(uVar5,uVar6,0);
					}
					uVar6 = func_0x02614fe8(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
					FUN_02615078(uVar5,uVar6);
				}
			}
		}
		if (done != null) {
			(*(code *)done.invoke_impl)(done.method_code,4,done.method);
			return;
		}
		ThrowNullReferenceException();
	}

	private static void Call(string op, string key, Action<NameRegistry.Status> done)
	{
		bool bVar1;
		SunsetCourt_NameSync_o *pSVar2;
		Unity_Services_Authentication_IAuthenticationService_o *pUVar3;
		undefined8 *puVar4;
		System_String_o *value;
		System_Collections_IEnumerator_o *method_00;
		undefined8 uVar5;
		undefined8 uVar6;
		long lVar7;
		ulong uVar8;
		int *piVar9;

		pUVar3 = Unity_Services_Authentication_AuthenticationService.get_Instance();
		if (pUVar3 != null) {
			pUVar3 = Unity_Services_Authentication_AuthenticationService.get_Instance();
			lVar7 = *(long *)pUVar3;
			uVar8 = (ulong)*(ushort *)(lVar7 + 0x126);
			if (uVar8 != 0) {
				piVar9 = (int *)(*(long *)(lVar7 + 0x90) + 8);
				do {
					if (*(Unity_Services_Authentication_IAuthenticationService_c **)(piVar9 + -2) == Unity_Services_Authentication_IAuthenticationService_TypeInfo) {
						puVar4 = (undefined8 *)(lVar7 + (long)(*piVar9 + 0x13) * 0x10 + 0x130);
						goto LAB_02819860;
					}
					uVar8 = uVar8 - 1;
					piVar9 = piVar9 + 4;
				} while (uVar8 != 0);
			}
			puVar4 = (undefined8 *) func_0x0265150c(pUVar3,Unity_Services_Authentication_IAuthenticationService_TypeInfo, 0x13);
		LAB_02819860:
			uVar8 = (*(code *)*puVar4)(pUVar3,puVar4[1]);
			if ((uVar8 & 1) != 0) {
				if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				value = UnityEngine_Application.get_cloudProjectId();
				bVar1 = System_String.IsNullOrEmpty(value);
				if (!bVar1) {
					method_00 = SunsetCourt_CloudNameService.Send(op,key,done,method);
					pSVar2 = SunsetCourt_NameSync.Ensure(method_00);
					if (method_00 == null) {
						func_0x02614fe8(&System_NullReferenceException_TypeInfo,0,0);
						uVar5 = func_0x02615454();
						uVar6 = func_0x02614fe8(&"routine is null");
						FUN_048aa508(uVar5,uVar6,0);
					}
					else {
						uVar8 = FUN_0590f9dc();
						if ((uVar8 & 1) != 0) {
							lVar7 = pSVar2.m_CachedPtr;
							if (lVar7 == 0) {
								FUN_05931ee8(pSVar2,0);
							}
							if (pcRam00000000063b9cf8 == (code *)0x0) {
								pcRam00000000063b9cf8 = (code *)func_0x02614fa0(&UNK_01136c21 /* constant table: int[] {1953066581, 1735279993, 778399337, 1869508429} */);
							}
							(*pcRam00000000063b9cf8)(lVar7,method_00);
							return;
						}
						func_0x02614fe8(&System_ArgumentException_TypeInfo);
						uVar5 = func_0x02615454();
						uVar6 = func_0x02614fe8(&"Coroutines can only be stopped on a MonoBehaviour");
						FUN_04878030(uVar5,uVar6,0);
					}
					uVar6 = func_0x02614fe8(&Method_UnityEngine_MonoBehaviour_StartCoroutine__);
					FUN_02615078(uVar5,uVar6);
				}
			}
		}
		if (done != null) {
			(*(code *)done.invoke_impl)(done.method_code,4,done.method);
			return;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(CloudNameService.<Send>d__8))]
	private static IEnumerator Send(string op, string key, Action<NameRegistry.Status> done)
	{
		System_Collections_IEnumerator_o *this;

		this =  func_0x02615454(SunsetCourt_CloudNameService_<Send>d__8_TypeInfo);
		System_Object.ctor(this);
		*(undefined4 *)&this.field_0x10 = 0;
		this[1].monitor = op;
		func_0x02614f88(&this[1].monitor,op);
		*(System_String_o **)&this[1].field_0x10 = key;
		func_0x02614f88(&this[1].field_0x10,key);
		this[2].klass = done;
		func_0x02614f88(this + 2,done);
		return this;
	}

	public void .ctor()
	{
		return;
	}
}

