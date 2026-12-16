// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private sealed class FoamDarts.Shot // TypeDefIndex: 2003
{
	// Fields
	public Transform t; // 0x10
	public Vector3 pos; // 0x18
	public Vector3 vel; // 0x24
	public Quaternion rot; // 0x30
	public float born; // 0x40
	public float spin; // 0x44
	public bool rocket; // 0x48
	public bool resting; // 0x49
	public bool live; // 0x4A
	public CourtworkAvatar shooter; // 0x50
	public float bodyAfter; // 0x58

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: SunsetCourt
public sealed class FoamDarts : MonoBehaviour // TypeDefIndex: 2004
{
	// Fields
	private const int MaxDarts = 48;
	private const int MaxRockets = 6;
	private const float Lifetime = 7;
	private const float ShrinkTime = 0.4;
	private static FoamDarts I; // 0x0
	private readonly List<FoamDarts.Shot> darts; // 0x20
	private readonly List<FoamDarts.Shot> rockets; // 0x28
	private static readonly RaycastHit[] hits; // 0x8
	private static readonly List<CourtworkAvatar> bodies; // 0x10
	private static VRPlayerRig localRig; // 0x18
	private float soundAfter; // 0x30

	// Properties
	public static int Live { get; }

	// Methods

	[RuntimeInitializeOnLoadMethod(4)]
	private static void ResetStatics()
	{
		UnityEngine_Events_UnityAction_Scene__LoadSceneMode__c *pUVar1;
		SunsetCourt_FoamDarts_c *pSVar2;
		bool bVar3;
		UnityEngine_Events_UnityAction_Scene__LoadSceneMode__o *value;
		System_Delegate_o *b;
		System_Delegate_o *pSVar4;
		long lVar5;
		System_Delegate_o *pSVar6;
		System_Delegate_o *a;
		Il2CppRuntimeInterfaceOffsetPair *pIVar7;

		if (*(int *)&SunsetCourt_FoamDarts_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		SunsetCourt_FoamDarts_TypeInfo.interfaceOffsets.interfaceType = 0x0;
		func_0x02614f88(SunsetCourt_FoamDarts_TypeInfo.interfaceOffsets,0);
		pSVar2 = SunsetCourt_FoamDarts_TypeInfo;
		*(undefined8 *)&SunsetCourt_FoamDarts_TypeInfo.interfaceOffsets[1].offset = 0;
		func_0x02614f88(&pSVar2.interfaceOffsets[1].offset,0);
		value =  func_0x02615454(UnityEngine_Events_UnityAction<Scene,_LoadSceneMode>_TypeInfo);
		UnityEngine_Events_UnityAction<Scene,___Il2CppInt32Enum>.ctor(value,0x0, (longlong)Method_SunsetCourt_FoamDarts_OnScene__,null);
		if (*(int *)&UnityEngine_SceneManagement_SceneManager_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		UnityEngine_SceneManagement_SceneManager.remove_sceneLoaded(value);
		b =  func_0x02615454(UnityEngine_Events_UnityAction<Scene,_LoadSceneMode>_TypeInfo);
		UnityEngine_Events_UnityAction<Scene,___Il2CppInt32Enum>.ctor(b,0x0, (longlong)Method_SunsetCourt_FoamDarts_OnScene__,null);
		if (*(int *)&UnityEngine_SceneManagement_SceneManager_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		a = *(System_Delegate_o **) &UnityEngine_SceneManagement_SceneManager_TypeInfo.interfaceOffsets.offset;
		do {
			pSVar4 = System_Delegate.Combine(a,b);
			pUVar1 = UnityEngine_Events_UnityAction<Scene,_LoadSceneMode>_TypeInfo;
			if (pSVar4 == null) {
				lVar5 = 0;
			}
			else {
				lVar5 = func_0x0261508c(pSVar4,UnityEngine_Events_UnityAction<Scene,_LoadSceneMode>_TypeInfo);
				if (lVar5 == 0) {
					FUN_026156ac(pSVar4,pUVar1);
				}
			}
			pIVar7 = UnityEngine_SceneManagement_SceneManager_TypeInfo.interfaceOffsets;
			pSVar6 = func_0x02708750(a,lVar5,&pIVar7.offset);
			DataMemoryBarrier(2,3);
			pSVar4 = a;
			if (pSVar6 != a) {
				pSVar4 = pSVar6;
			}
			func_0x026166d0(&pIVar7.offset);
			bVar3 = pSVar4 != a;
			a = pSVar4;
		} while (bVar3);
		return;
	}

	private static void OnScene(Scene s, LoadSceneMode m)
	{
		bool bVar1;
		System_Collections_Generic_List_T__o *pSVar2;
		ulong uVar3;
		ulong extraout_x1;
		ulong extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *method_01;
		Il2CppClass *pIVar4;
		undefined1 auStack_58 [8];
		void *pvStack_50;
		char cStack_48;
		undefined7 uStack_47;
		System_Collections_Generic_List_T__c *pSStack_40;
		void *pvStack_38;
		System_Object_array *pSStack_30;

		uVar3 = (ulong)(uint)m;
		if (*(int *)&SunsetCourt_FoamDarts_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			uVar3 = extraout_x1_00;
		}
		pvStack_38 = (void *)0x0;
		pSStack_40 = 0x0;
		pSStack_30 = 0x0;
		if (*(int *)&SunsetCourt_FoamDarts_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar4 = SunsetCourt_FoamDarts_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(pIVar4,null);
		if (bVar1) {
			return;
		}
		pIVar4 = SunsetCourt_FoamDarts_TypeInfo.interfaceOffsets.interfaceType;
		if ((pIVar4 != null) && (pSVar2 = (pIVar4.byval_arg).data, pSVar2 != null)) {
			System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_58,pSVar2, 0x0);
			pvStack_38 = pvStack_50;
			pSStack_30 = CONCAT71(uStack_47,cStack_48);
			pvStack_50 = (void *)0x0;
			pSStack_40 = auStack_58;
			cStack_48 = '\0';
			auStack_58 = (undefined1  [8])&stack0xffffffffffffffc0;
			while (bVar1 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext( &stack0xffffffffffffffc0,null), bVar1) {
				SunsetCourt_FoamDarts.Hide(pSStack_30,method_00);
			}
			System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_58, 0x0);
			if (cStack_48 == '\0') {
				pIVar4 = SunsetCourt_FoamDarts_TypeInfo.interfaceOffsets.interfaceType;
				if ((pIVar4 == null) || (pSVar2 = *(System_Collections_Generic_List_T__o **)&(pIVar4.byval_arg).bits, pSVar2 == null)) goto LAB_029fd190;
				System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_58,pSVar2, 0x0);
				pvStack_38 = pvStack_50;
				pSStack_30 = CONCAT71(uStack_47,cStack_48);
				pvStack_50 = (void *)0x0;
				pSStack_40 = auStack_58;
				cStack_48 = '\0';
				auStack_58 = (undefined1  [8])&stack0xffffffffffffffc0;
				while (bVar1 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext( &stack0xffffffffffffffc0,null), bVar1) {
					SunsetCourt_FoamDarts.Hide(pSStack_30,method_01);
				}
				System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_58, 0x0);
				if (cStack_48 == '\0') {
					return;
				}
			}
			FUN_0264fc44();
		}
		LAB_029fd190:
		ThrowNullReferenceException();
	}

	public static void Clear()
	{
		bool bVar1;
		System_Collections_Generic_List_T__o *pSVar2;
		MethodInfo *method_00;
		MethodInfo *method_01;
		Il2CppClass *pIVar3;
		undefined1 auStack_58 [8];
		void *pvStack_50;
		char cStack_48;
		undefined7 uStack_47;
		System_Collections_Generic_List_T__c *pSStack_40;
		void *pvStack_38;
		System_Object_array *pSStack_30;

		pvStack_38 = (void *)0x0;
		pSStack_40 = 0x0;
		pSStack_30 = 0x0;
		if (*(int *)&SunsetCourt_FoamDarts_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar3 = SunsetCourt_FoamDarts_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(pIVar3,null);
		if (bVar1) {
			return;
		}
		pIVar3 = SunsetCourt_FoamDarts_TypeInfo.interfaceOffsets.interfaceType;
		if ((pIVar3 != null) && (pSVar2 = (pIVar3.byval_arg).data, pSVar2 != null)) {
			System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_58,pSVar2, 0x0);
			pvStack_38 = pvStack_50;
			pSStack_30 = CONCAT71(uStack_47,cStack_48);
			pvStack_50 = (void *)0x0;
			pSStack_40 = auStack_58;
			cStack_48 = '\0';
			auStack_58 = (undefined1  [8])&stack0xffffffffffffffc0;
			while (bVar1 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext( &stack0xffffffffffffffc0,null), bVar1) {
				SunsetCourt_FoamDarts.Hide(pSStack_30,method_00);
			}
			System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_58, 0x0);
			if (cStack_48 == '\0') {
				pIVar3 = SunsetCourt_FoamDarts_TypeInfo.interfaceOffsets.interfaceType;
				if ((pIVar3 == null) || (pSVar2 = *(System_Collections_Generic_List_T__o **)&(pIVar3.byval_arg).bits, pSVar2 == null)) goto LAB_029fd190;
				System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_58,pSVar2, 0x0);
				pvStack_38 = pvStack_50;
				pSStack_30 = CONCAT71(uStack_47,cStack_48);
				pvStack_50 = (void *)0x0;
				pSStack_40 = auStack_58;
				cStack_48 = '\0';
				auStack_58 = (undefined1  [8])&stack0xffffffffffffffc0;
				while (bVar1 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext( &stack0xffffffffffffffc0,null), bVar1) {
					SunsetCourt_FoamDarts.Hide(pSStack_30,method_01);
				}
				System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_58, 0x0);
				if (cStack_48 == '\0') {
					return;
				}
			}
			FUN_0264fc44();
		}
		LAB_029fd190:
		ThrowNullReferenceException();
	}

	public static int get_Live()
	{
		bool bVar1;
		System_Collections_Generic_List_T__o *pSVar2;
		int iVar3;
		Il2CppClass *pIVar4;
		undefined1 auStack_58 [8];
		void *pvStack_50;
		char cStack_48;
		undefined7 uStack_47;
		System_Collections_Generic_List_T__c *pSStack_40;
		void *pvStack_38;
		System_Object_array *pSStack_30;

		pvStack_38 = (void *)0x0;
		pSStack_40 = 0x0;
		pSStack_30 = 0x0;
		if (*(int *)&SunsetCourt_FoamDarts_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar4 = SunsetCourt_FoamDarts_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(pIVar4,null);
		if (bVar1) {
			return 0;
		}
		pIVar4 = SunsetCourt_FoamDarts_TypeInfo.interfaceOffsets.interfaceType;
		if ((pIVar4 != null) && (pSVar2 = (pIVar4.byval_arg).data, pSVar2 != null)) {
			System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_58,pSVar2, 0x0);
			pvStack_38 = pvStack_50;
			pSStack_30 = CONCAT71(uStack_47,cStack_48);
			iVar3 = 0;
			pvStack_50 = (void *)0x0;
			pSStack_40 = auStack_58;
			cStack_48 = '\0';
			auStack_58 = (undefined1  [8])&stack0xffffffffffffffc0;
			while (bVar1 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext( &stack0xffffffffffffffc0,null), bVar1) {
				iVar3 = iVar3 + (uint)*(byte *)((long)pSStack_30.m_Items + 0x2a);
			}
			System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_58, 0x0);
			if (cStack_48 == '\0') {
				pIVar4 = SunsetCourt_FoamDarts_TypeInfo.interfaceOffsets.interfaceType;
				if ((pIVar4 == null) || (pSVar2 = *(System_Collections_Generic_List_T__o **)&(pIVar4.byval_arg).bits, pSVar2 == null)) goto LAB_029fd4fc;
				System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_58,pSVar2, 0x0);
				pvStack_38 = pvStack_50;
				pSStack_30 = CONCAT71(uStack_47,cStack_48);
				pvStack_50 = (void *)0x0;
				pSStack_40 = auStack_58;
				cStack_48 = '\0';
				auStack_58 = (undefined1  [8])&stack0xffffffffffffffc0;
				while (bVar1 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext( &stack0xffffffffffffffc0,null), bVar1) {
					iVar3 = iVar3 + (uint)*(byte *)((long)pSStack_30.m_Items + 0x2a);
				}
				System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_58, 0x0);
				if (cStack_48 == '\0') {
					return iVar3;
				}
			}
			FUN_0264fc44();
		}
		LAB_029fd4fc:
		ThrowNullReferenceException();
	}

	private static void Hide(FoamDarts.Shot d)
	{
		bool bVar1;
		UnityEngine_GameObject_o *pUVar2;
		UnityEngine_Transform_o *x;
		long lVar3;

		if (d != null) {
			d.shooter = 0x0;
			d.live = false;
			func_0x02614f88(&d.shooter,0);
			x = d.t;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar1 = UnityEngine_Object.op_Inequality(x,null);
			if (!bVar1) {
				return;
			}
			if ((d.t != null) && (pUVar2 = UnityEngine_Component.get_gameObject(d.t), pUVar2 != null)) {
				if (pUVar2 == null) {
					ThrowNullReferenceException(0,0,0);
				}
				lVar3 = pUVar2.m_CachedPtr;
				if (lVar3 == 0) {
					FUN_05931ee8(pUVar2,0);
				}
				if (pcRam00000000063b9c08 == (code *)0x0) {
					pcRam00000000063b9c08 = (code *)func_0x02614fa0(&UNK_0119c57f /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
				}
				(*pcRam00000000063b9c08)(lVar3,0);
				return;
			}
		}
		ThrowNullReferenceException();
	}

	public static void Launch(Vector3 origin, Vector3 dir, BlasterSpec spec, CourtworkAvatar shooter)
	{
		long lVar1;
		uint uVar2;
		UnityEngine_Vector3_c *pUVar3;
		MethodInfo *pMVar4;
		bool bVar5;
		UnityEngine_Object_o *pUVar6;
		System_Object_array *item;
		UnityEngine_Transform_o *pUVar7;
		UnityEngine_GameObject_o *this;
		MethodInfo *method_00;
		int iVar8;
		System_Object_array *pSVar9;
		Il2CppClass *pIVar10;
		System_Collections_Generic_List_T__o *__this_00;
		Il2CppArrayBounds **ppIVar11;
		float fVar12;
		float fVar13;
		UnityEngine_Quaternion_o UVar14;
		undefined1 auStack_c8 [8];
		void *pvStack_c0;
		char cStack_b8;
		undefined7 uStack_b7;
		undefined1 auStack_b0 [40];
		uint uStack_88;

		fVar13 = dir.z;
		if (*(int *)&SunsetCourt_FoamDarts_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar10 = SunsetCourt_FoamDarts_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar5 = UnityEngine_Object.op_Equality(pIVar10,null);
		if (bVar5) {
			pUVar6 = func_0x02615454(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(pUVar6,"FoamDarts");
			UnityEngine_Object.DontDestroyOnLoad(pUVar6);
			if (pUVar6 == null) goto LAB_029fd788;
			pIVar10 =  UnityEngine_GameObject.AddComponent<__Canon>(pUVar6,  Method_UnityEngine_GameObject_AddComponent<FoamDarts>__);
			SunsetCourt_FoamDarts_TypeInfo.interfaceOffsets.interfaceType = pIVar10;
			func_0x02614f88(SunsetCourt_FoamDarts_TypeInfo.interfaceOffsets,pIVar10);
		}
		pIVar10 = SunsetCourt_FoamDarts_TypeInfo.interfaceOffsets.interfaceType;
		if (pIVar10 == null) {
		LAB_029fd788:
			ThrowNullReferenceException();
		}
		auStack_b0._0_8_ = 0x0;
		auStack_b0._8_8_ = (void *)0x0;
		auStack_b0._16_8_ = 0x0;
		if (spec == null) goto LAB_029fdbb4;
		bVar5 = spec.rocket != false;
		lVar1 = 0x20;
		if (bVar5) {
			lVar1 = 0x28;
		}
		__this_00 = *(System_Collections_Generic_List_T__o **)((long)&pIVar10.image + lVar1);
		iVar8 = 0x30;
		if (bVar5) {
			iVar8 = 6;
		}
		if (__this_00 == null) goto LAB_029fdbb4;
		System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_c8,__this_00, 0x0);
		auStack_b0._8_8_ = pvStack_c0;
		auStack_b0._16_8_ = CONCAT71(uStack_b7,cStack_b8);
		pvStack_c0 = (void *)0x0;
		auStack_b0._0_8_ = auStack_c8;
		cStack_b8 = '\0';
		auStack_c8 = (undefined1  [8])auStack_b0;
		do {
			bVar5 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(auStack_b0, 0x0);
			if (!bVar5) {
				item = 0x0;
				break;
			}
			item = auStack_b0._16_8_;
		} while (*(char *)((long)(auStack_b0._16_8_ + 0x20) + 0x2a) != '\0');
		System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_c8,null);
		if (cStack_b8 != '\0') {
		LAB_029fdbb8:
			FUN_0264fc44();
		}
		if (item == null) {
			if (iVar8 <= __this_00._size) {
				item =  System_Collections_Generic_List<__Canon>.get_Item(__this_00,0,null);
				System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_c8,__this_00, 0x0);
				auStack_b0._8_8_ = pvStack_c0;
				auStack_b0._16_8_ = CONCAT71(uStack_b7,cStack_b8);
				pvStack_c0 = (void *)0x0;
				auStack_b0._0_8_ = auStack_c8;
				cStack_b8 = '\0';
				auStack_c8 = (undefined1  [8])auStack_b0;
				while (bVar5 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(auStack_b0, 0x0), bVar5) {
					if (*(float *)((Il2CppObject **)(auStack_b0._16_8_ + 0x20) + 4) < *(float *)(item.m_Items + 4)) {
						item = auStack_b0._16_8_;
					}
				}
				System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_c8, 0x0);
				if (cStack_b8 != '\0') goto LAB_029fdbb8;
				if (item != null) goto LAB_029fd9ec;
			}
			item = func_0x02615454(SunsetCourt_FoamDarts_Shot_TypeInfo);
			System_Object.ctor(item);
			pMVar4 = Method_System_Collections_Generic_List<FoamDarts_Shot>_Add__;
			pSVar9 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			if (pSVar9 == null) goto LAB_029fdbb4;
			uVar2 = __this_00._size;
			if (uVar2 < (uint)pSVar9.Length) {
				__this_00._size = uVar2 + 1;
				pSVar9[(int)uVar2] = item;
				func_0x02614f88(pSVar9.m_Items + (int)uVar2,item);
			}
			else {
				System_Collections_Generic_List<__Canon>.AddWithResize(__this_00,item, *(MethodInfo_35D41F4 **)(*(long *)(pMVar4 + 0x38) + 0x58));
			}
			if (item == null) goto LAB_029fdbb4;
		}
		LAB_029fd9ec:
		ppIVar11 = &item.bounds;
		pUVar6 = *ppIVar11;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar5 = UnityEngine_Object.op_Equality(pUVar6,null);
		if (bVar5) {
			if (spec.rocket == false) {
				pUVar7 = SunsetCourt_FoamDarts.MakeDart(pIVar10,method_00);
			}
			else {
				pUVar7 = SunsetCourt_FoamDarts.MakeRocket(pIVar10,method_00);
			}
			*ppIVar11 = (Il2CppArrayBounds *)pUVar7;
			func_0x02614f88(ppIVar11,pUVar7);
		}
		bVar5 = UnityEngine_Object.op_Equality(*ppIVar11,null);
		if (bVar5) {
			return;
		}
		bVar5 = spec.rocket;
		item[6] = shooter;
		*(bool *)(item.m_Items + 5) = bVar5;
		func_0x02614f88(item.m_Items + 6,shooter);
		fVar12 = UnityEngine_Time.get_time();
		*(float *)(item.m_Items + 4) = fVar12;
		*(undefined2 *)((long)item.m_Items + 0x29) = 0x100;
		*(undefined4 *)(item.m_Items + 7) = 0;
		*(undefined4 *)((long)item.m_Items + 0x24) = 0;
		fVar12 = spec.speed;
		*(float *)((long)item.m_Items + 4) = dir.x * fVar12;
		*(float *)(item.m_Items + 1) = dir.y * fVar12;
		*(float *)((long)item.m_Items + 0xc) = fVar13 * fVar12;
		pUVar3 = UnityEngine_Vector3_TypeInfo;
		auStack_c8 = dir._0_8_;
		pvStack_c0 = (void *)CONCAT44(pvStack_c0._4_4_,fVar13);
		fVar12 = *(float *)(&UNK_01109c40 /* constant table: float[] {0.085, 0.045, 0.3, 0.55} or int[] {1034818683, 1027101164, 1050253722, 1057803469} */ + (ulong)(spec.rocket == false) * 4);
		*(float *)&item.Length = origin.x + dir.x * fVar12;
		*(float *)((long)&item.Length + 4) = origin.y + dir.y * fVar12;
		*(float *)item.m_Items = origin.z + fVar13 * fVar12;
		auStack_b0._32_8_ = *(undefined8 *)&pUVar3.interfaceOffsets[1].offset;
		uStack_88 = *(uint *)&pUVar3.interfaceOffsets[2].interfaceType;
		UVar14 = UnityEngine_Quaternion.Internal_LookRotation(auStack_c8, (auStack_b0 + 0x20));
		pUVar7 = item.bounds;
		*(float *)(item.m_Items + 2) = UVar14.x;
		*(float *)((long)item.m_Items + 0x14) = UVar14.y;
		*(float *)(item.m_Items + 3) = UVar14.z;
		*(float *)((long)item.m_Items + 0x1c) = UVar14.w;
		if (pUVar7 != null) {
			UnityEngine_Transform.set_localScale(pUVar7,* &UnityEngine_Vector3_TypeInfo.interfaceOffsets.field_0xc);
			if (*ppIVar11 != null) {
				UnityEngine_Transform.SetPositionAndRotation(*ppIVar11,*&item.Length, *(item.m_Items + 2));
				if ((item.bounds != null) && (this = UnityEngine_Component.get_gameObject(item.bounds), this != null)) {
					UnityEngine_GameObject.SetActive(this,true);
					return;
				}
			}
		}
		LAB_029fdbb4:
		ThrowNullReferenceException();
	}

	private void Add(Vector3 origin, Vector3 dir, BlasterSpec spec, CourtworkAvatar shooter)
	{
		long lVar1;
		uint uVar2;
		UnityEngine_Vector3_c *pUVar3;
		MethodInfo *pMVar4;
		bool bVar5;
		System_Object_array *item;
		UnityEngine_Transform_o *pUVar6;
		UnityEngine_GameObject_o *__this_00;
		MethodInfo *method_00;
		int iVar7;
		System_Object_array *pSVar8;
		System_Collections_Generic_List_T__o *__this_01;
		Il2CppArrayBounds **ppIVar9;
		UnityEngine_Object_o *x;
		float fVar10;
		float fVar11;
		UnityEngine_Quaternion_o UVar12;
		undefined1 auStack_c8 [8];
		void *pvStack_c0;
		char cStack_b8;
		undefined7 uStack_b7;
		undefined1 auStack_b0 [40];
		uint uStack_88;

		fVar11 = dir.z;
		auStack_b0._0_8_ = 0x0;
		auStack_b0._8_8_ = (void *)0x0;
		auStack_b0._16_8_ = 0x0;
		if (spec == null) goto LAB_029fdbb4;
		bVar5 = spec.rocket != false;
		lVar1 = 0x20;
		if (bVar5) {
			lVar1 = 0x28;
		}
		__this_01 = *(System_Collections_Generic_List_T__o **)((long)&this.klass + lVar1);
		iVar7 = 0x30;
		if (bVar5) {
			iVar7 = 6;
		}
		if (__this_01 == null) goto LAB_029fdbb4;
		System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_c8,__this_01, 0x0);
		auStack_b0._8_8_ = pvStack_c0;
		auStack_b0._16_8_ = CONCAT71(uStack_b7,cStack_b8);
		pvStack_c0 = (void *)0x0;
		auStack_b0._0_8_ = auStack_c8;
		cStack_b8 = '\0';
		auStack_c8 = (undefined1  [8])auStack_b0;
		do {
			bVar5 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(auStack_b0, 0x0);
			if (!bVar5) {
				item = 0x0;
				break;
			}
			item = auStack_b0._16_8_;
		} while (*(char *)((long)(auStack_b0._16_8_ + 0x20) + 0x2a) != '\0');
		System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_c8,null);
		if (cStack_b8 != '\0') {
		LAB_029fdbb8:
			FUN_0264fc44();
		}
		if (item == null) {
			if (iVar7 <= __this_01._size) {
				item =  System_Collections_Generic_List<__Canon>.get_Item(__this_01,0,null);
				System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_c8,__this_01, 0x0);
				auStack_b0._8_8_ = pvStack_c0;
				auStack_b0._16_8_ = CONCAT71(uStack_b7,cStack_b8);
				pvStack_c0 = (void *)0x0;
				auStack_b0._0_8_ = auStack_c8;
				cStack_b8 = '\0';
				auStack_c8 = (undefined1  [8])auStack_b0;
				while (bVar5 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(auStack_b0, 0x0), bVar5) {
					if (*(float *)((Il2CppObject **)(auStack_b0._16_8_ + 0x20) + 4) < *(float *)(item.m_Items + 4)) {
						item = auStack_b0._16_8_;
					}
				}
				System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_c8, 0x0);
				if (cStack_b8 != '\0') goto LAB_029fdbb8;
				if (item != null) goto LAB_029fd9ec;
			}
			item = func_0x02615454(SunsetCourt_FoamDarts_Shot_TypeInfo);
			System_Object.ctor(item);
			pMVar4 = Method_System_Collections_Generic_List<FoamDarts_Shot>_Add__;
			pSVar8 = __this_01._items;
			__this_01._version = __this_01._version + 1;
			if (pSVar8 == null) goto LAB_029fdbb4;
			uVar2 = __this_01._size;
			if (uVar2 < (uint)pSVar8.Length) {
				__this_01._size = uVar2 + 1;
				pSVar8[(int)uVar2] = item;
				func_0x02614f88(pSVar8.m_Items + (int)uVar2,item);
			}
			else {
				System_Collections_Generic_List<__Canon>.AddWithResize(__this_01,item, *(MethodInfo_35D41F4 **)(*(long *)(pMVar4 + 0x38) + 0x58));
			}
			if (item == null) goto LAB_029fdbb4;
		}
		LAB_029fd9ec:
		ppIVar9 = &item.bounds;
		x = *ppIVar9;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar5 = UnityEngine_Object.op_Equality(x,null);
		if (bVar5) {
			if (spec.rocket == false) {
				pUVar6 = SunsetCourt_FoamDarts.MakeDart(this,method_00);
			}
			else {
				pUVar6 = SunsetCourt_FoamDarts.MakeRocket(this,method_00);
			}
			*ppIVar9 = (Il2CppArrayBounds *)pUVar6;
			func_0x02614f88(ppIVar9,pUVar6);
		}
		bVar5 = UnityEngine_Object.op_Equality(*ppIVar9,null);
		if (bVar5) {
			return;
		}
		bVar5 = spec.rocket;
		item[6] = shooter;
		*(bool *)(item.m_Items + 5) = bVar5;
		func_0x02614f88(item.m_Items + 6,shooter);
		fVar10 = UnityEngine_Time.get_time();
		*(float *)(item.m_Items + 4) = fVar10;
		*(undefined2 *)((long)item.m_Items + 0x29) = 0x100;
		*(undefined4 *)(item.m_Items + 7) = 0;
		*(undefined4 *)((long)item.m_Items + 0x24) = 0;
		fVar10 = spec.speed;
		*(float *)((long)item.m_Items + 4) = dir.x * fVar10;
		*(float *)(item.m_Items + 1) = dir.y * fVar10;
		*(float *)((long)item.m_Items + 0xc) = fVar11 * fVar10;
		pUVar3 = UnityEngine_Vector3_TypeInfo;
		auStack_c8 = dir._0_8_;
		pvStack_c0 = (void *)CONCAT44(pvStack_c0._4_4_,fVar11);
		fVar10 = *(float *)(&UNK_01109c40 /* constant table: float[] {0.085, 0.045, 0.3, 0.55} or int[] {1034818683, 1027101164, 1050253722, 1057803469} */ + (ulong)(spec.rocket == false) * 4);
		*(float *)&item.Length = origin.x + dir.x * fVar10;
		*(float *)((long)&item.Length + 4) = origin.y + dir.y * fVar10;
		*(float *)item.m_Items = origin.z + fVar11 * fVar10;
		auStack_b0._32_8_ = *(undefined8 *)&pUVar3.interfaceOffsets[1].offset;
		uStack_88 = *(uint *)&pUVar3.interfaceOffsets[2].interfaceType;
		UVar12 = UnityEngine_Quaternion.Internal_LookRotation(auStack_c8, (auStack_b0 + 0x20));
		pUVar6 = item.bounds;
		*(float *)(item.m_Items + 2) = UVar12.x;
		*(float *)((long)item.m_Items + 0x14) = UVar12.y;
		*(float *)(item.m_Items + 3) = UVar12.z;
		*(float *)((long)item.m_Items + 0x1c) = UVar12.w;
		if (pUVar6 != null) {
			UnityEngine_Transform.set_localScale(pUVar6,* &UnityEngine_Vector3_TypeInfo.interfaceOffsets.field_0xc);
			if (*ppIVar9 != null) {
				UnityEngine_Transform.SetPositionAndRotation(*ppIVar9,*&item.Length, *(item.m_Items + 2));
				if ((item.bounds != null) && (__this_00 = UnityEngine_Component.get_gameObject(item.bounds), __this_00 != null)) {
					UnityEngine_GameObject.SetActive(__this_00,true);
					return;
				}
			}
		}
		LAB_029fdbb4:
		ThrowNullReferenceException();
	}

	private Transform MakeDart()
	{
		MethodInfo *pMVar1;
		bool bVar2;
		UnityEngine_Object_o *pUVar3;
		UnityEngine_Transform_o *pUVar4;
		ulong uVar5;
		long *plVar6;
		long lVar7;
		undefined8 uVar8;

		pUVar3 =  UnityEngine_Resources.Load<__Canon>("Blasters/Dart", Method_UnityEngine_Resources_Load<GameObject>__);
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar2 = UnityEngine_Object.op_Equality(pUVar3,null);
		if (bVar2) {
			return 0x0;
		}
		pUVar4 = UnityEngine_Component.get_transform(this);
		pUVar3 =  UnityEngine_Object.Instantiate<__Canon>(pUVar3,pUVar4,false, Method_UnityEngine_Object_Instantiate<GameObject>__);
		UnityEngine_Object.set_name(pUVar3,"FoamDart");
		if (pUVar3 != null) {
			lVar7 = pUVar3.m_CachedPtr;
			if (lVar7 == 0) {
				FUN_05931ee8(pUVar3,0);
			}
			if (pcRam00000000063b9bf0 == (code *)0x0) {
				pcRam00000000063b9bf0 = (code *)func_0x02614fa0(&UNK_0115212f /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
			}
			uVar5 = (*pcRam00000000063b9bf0)(lVar7);
			pMVar1 = Method_UnityEngine_Object_MarshalledUnityObject_Unmarshal<Transform>__;
			if (*(long *)(Method_UnityEngine_Object_MarshalledUnityObject_Unmarshal<Transform>__ + 0x38) == 0) {
				func_0x02650e78(Method_UnityEngine_Object_MarshalledUnityObject_Unmarshal<Transform>__);
			}
			if (uVar5 != 0) {
				if ((uVar5 & 1) == 0) {
					plVar6 = (long *)FUN_048f03d4();
					lVar7 = *plVar6;
				}
				else {
					lVar7 = FUN_047be584(uVar5,0);
				}
				if (lVar7 != 0) {
					uVar8 = **(undefined8 **)(pMVar1 + 0x38);
					pUVar4 = func_0x0261508c(lVar7,uVar8);
					if (pUVar4 != null) {
						return pUVar4;
					}
					FUN_026156ac(lVar7,uVar8);
				}
			}
			return 0x0;
		}
		ThrowNullReferenceException();
	}

	private Transform MakeRocket()
	{
		uint uVar1;
		bool bVar2;
		SunsetCourt_BlasterSpec_o *pSVar3;
		System_String_o *pSVar4;
		UnityEngine_Object_o *x;
		System___Canon_array *pSVar5;
		UnityEngine_GameObject_o *pUVar6;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Transform_o *pUVar7;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Mesh_o *pUVar8;
		UnityEngine_MeshFilter_o *__this_02;
		UnityEngine_Renderer_o *__this_03;
		UnityEngine_Material_array *value;
		MethodInfo *extraout_x1;
		Il2CppRuntimeInterfaceOffsetPair *pIVar9;
		UnityEngine_Object_o *x_00;
		long lVar10;
		UnityEngine_Object_o *x_01;
		UnityEngine_Transform_o *__this_04;
		float fVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		UnityEngine_Vector3_o UVar23;
		UnityEngine_Quaternion_o value_00;
		UnityEngine_Bounds_o UStack_1f8;
		UnityEngine_Matrix4x4_o UStack_1e0;
		UnityEngine_Matrix4x4_o UStack_1a0;
		UnityEngine_Matrix4x4_o UStack_160;
		UnityEngine_Matrix4x4_o UStack_120;
		UnityEngine_Matrix4x4_o UStack_e0;
		UnityEngine_Matrix4x4_o UStack_a0;

		UStack_a0.m20 = 0.0;
		UStack_a0.m30 = 0.0;
		UStack_a0.m00 = 0.0;
		UStack_a0.m10 = 0.0;
		UStack_a0.m21 = 0.0;
		UStack_a0.m31 = 0.0;
		UStack_a0.m01 = 0.0;
		UStack_a0.m11 = 0.0;
		UStack_a0.m22 = 0.0;
		UStack_a0.m32 = 0.0;
		UStack_a0.m02 = 0.0;
		UStack_a0.m12 = 0.0;
		UStack_a0.m23 = 0.0;
		UStack_a0.m33 = 0.0;
		UStack_a0.m03 = 0.0;
		UStack_a0.m13 = 0.0;
		if (*(int *)&SunsetCourt_BlasterSpec_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_BlasterSpec_TypeInfo,method);
		}
		pSVar3 = SunsetCourt_BlasterSpec.Of(3);
		if (pSVar3 != null) {
			pSVar4 = System_String.Concat("Blasters/",pSVar3.key,"View");
			x =  UnityEngine_Resources.Load<__Canon>(pSVar4,Method_UnityEngine_Resources_Load<GameObject>__);
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088(UnityEngine_Object_TypeInfo);
			}
			bVar2 = UnityEngine_Object.op_Equality(x,null);
			if (bVar2) {
				return 0x0;
			}
			if ((x != null) && (pSVar5 = UnityEngine_GameObject.GetComponentsInChildren<__Canon>(x,true,  Method_UnityEngine_GameObject_GetComponentsInChildren<Transform>__), pSVar5 != null)) {
				uVar1 = (uint)pSVar5.Length;
				if (0 < (int)uVar1) {
					lVar10 = 0;
					do {
						__this_04 = pSVar5[lVar10];
						if (__this_04 == null) goto LAB_029fe3a4;
						pSVar4 = UnityEngine_Object.get_name(__this_04);
						bVar2 = System_String.op_Equality(pSVar4,"Rocket");
						if (bVar2) {
							bVar2 = UnityEngine_Object.op_Inequality(__this_04,null);
							x_01 = 0x0;
							if (bVar2) {
								x_01 =  UnityEngine_Component.GetComponent<__Canon>(__this_04,  Method_UnityEngine_Component_GetComponent<MeshFilter>__);
							}
							bVar2 = UnityEngine_Object.op_Inequality(__this_04,null);
							if (bVar2) {
								x_00 =  UnityEngine_Component.GetComponent<__Canon>(__this_04,  Method_UnityEngine_Component_GetComponent<MeshRenderer>__);
							}
							else {
								x_00 = 0x0;
							}
							goto LAB_029fe014;
						}
						uVar1 = (uint)pSVar5.Length;
						lVar10 = lVar10 + 1;
					} while ((int)lVar10 < (int)uVar1);
				}
				bVar2 = UnityEngine_Object.op_Inequality(0x0,null);
				if (!bVar2) {
					bVar2 = UnityEngine_Object.op_Inequality(0x0,null);
					x_01 = 0x0;
					__this_04 = 0x0;
					x_00 = 0x0;
					if (!bVar2) {
		LAB_029fe014:
						bVar2 = UnityEngine_Object.op_Equality(x_01,null);
						if ((bVar2) || (bVar2 = UnityEngine_Object.op_Equality(x_00,null), bVar2)) {
							return 0x0;
						}
						pUVar6 = func_0x02615454(UnityEngine_GameObject_TypeInfo);
						UnityEngine_GameObject.ctor(pUVar6,"FoamRocket");
						if (pUVar6 != null) {
							__this_00 = UnityEngine_GameObject.get_transform(pUVar6);
							pUVar7 = UnityEngine_Component.get_transform(this);
							if (__this_00 != null) {
								UnityEngine_Transform.SetParent(__this_00,pUVar7,false);
								pUVar6 = func_0x02615454(UnityEngine_GameObject_TypeInfo);
								UnityEngine_GameObject.ctor(pUVar6,"Mesh");
								if ((pUVar6 != null) && (pUVar7 = UnityEngine_GameObject.get_transform(pUVar6), pUVar7 != null)) {
									UnityEngine_Transform.SetParent(pUVar7,__this_00,false);
									__this_01 = UnityEngine_GameObject.get_transform(x);
									if ((__this_01 != null) && (UnityEngine_Transform.get_worldToLocalMatrix(&UStack_e0,__this_01), __this_04 != null)) {
										UnityEngine_Transform.get_localToWorldMatrix(&UStack_120,__this_04);
										UStack_1a0.m20 = UStack_e0.m20;
										UStack_1a0.m30 = UStack_e0.m30;
										UStack_1a0.m00 = UStack_e0.m00;
										UStack_1a0.m10 = UStack_e0.m10;
										UStack_1a0.m21 = UStack_e0.m21;
										UStack_1a0.m31 = UStack_e0.m31;
										UStack_1a0.m01 = UStack_e0.m01;
										UStack_1a0.m11 = UStack_e0.m11;
										UStack_1a0.m22 = UStack_e0.m22;
										UStack_1a0.m32 = UStack_e0.m32;
										UStack_1a0.m02 = UStack_e0.m02;
										UStack_1a0.m12 = UStack_e0.m12;
										UStack_1a0.m23 = UStack_e0.m23;
										UStack_1a0.m33 = UStack_e0.m33;
										UStack_1a0.m03 = UStack_e0.m03;
										UStack_1a0.m13 = UStack_e0.m13;
										UStack_1e0.m20 = UStack_120.m20;
										UStack_1e0.m30 = UStack_120.m30;
										UStack_1e0.m00 = UStack_120.m00;
										UStack_1e0.m10 = UStack_120.m10;
										UStack_1e0.m21 = UStack_120.m21;
										UStack_1e0.m31 = UStack_120.m31;
										UStack_1e0.m01 = UStack_120.m01;
										UStack_1e0.m11 = UStack_120.m11;
										UStack_1e0.m22 = UStack_120.m22;
										UStack_1e0.m32 = UStack_120.m32;
										UStack_1e0.m02 = UStack_120.m02;
										UStack_1e0.m12 = UStack_120.m12;
										UStack_1e0.m23 = UStack_120.m23;
										UStack_1e0.m33 = UStack_120.m33;
										UStack_1e0.m03 = UStack_120.m03;
										UStack_1e0.m13 = UStack_120.m13;
										func_0x02793410(&UStack_160,&UStack_1a0,&UStack_1e0,0);
										UStack_a0.m20 = UStack_160.m20;
										UStack_a0.m30 = UStack_160.m30;
										UStack_a0.m00 = UStack_160.m00;
										UStack_a0.m10 = UStack_160.m10;
										UStack_a0.m21 = UStack_160.m21;
										UStack_a0.m31 = UStack_160.m31;
										UStack_a0.m01 = UStack_160.m01;
										UStack_a0.m11 = UStack_160.m11;
										UStack_a0.m22 = UStack_160.m22;
										UStack_a0.m32 = UStack_160.m32;
										UStack_a0.m02 = UStack_160.m02;
										UStack_a0.m12 = UStack_160.m12;
										UStack_a0.m23 = UStack_160.m23;
										UStack_a0.m33 = UStack_160.m33;
										UStack_a0.m03 = UStack_160.m03;
										UStack_a0.m13 = UStack_160.m13;
										if ((x_01 != null) && (pUVar8 = UnityEngine_MeshFilter.get_sharedMesh(x_01), pUVar8 != null)) {
											UnityEngine_Mesh.get_bounds(&UStack_1f8,pUVar8);
											fVar15 = UStack_a0.m00;
											fVar16 = UStack_a0.m10;
											fVar17 = UStack_a0.m01;
											fVar18 = UStack_a0.m11;
											fVar19 = UStack_a0.m02;
											fVar20 = UStack_a0.m12;
											fVar22 = UStack_a0.m23 + UStack_1f8.m_Center.x * UStack_a0.m20 + UStack_1f8.m_Center.y * UStack_a0.m21 + UStack_1f8.m_Center.z * UStack_a0.m22;
											fVar12 = UStack_a0.m03;
											fVar14 = UStack_a0.m13;
											value_00 = UnityEngine_Matrix4x4.GetRotation(&UStack_a0);
											UnityEngine_Transform.set_localRotation(pUVar7,value_00);
											UVar23 = UnityEngine_Matrix4x4.GetLossyScale(&UStack_a0);
											UnityEngine_Transform.set_localScale(pUVar7,UVar23);
											pIVar9 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
											fVar11 = *(float *)&pIVar9.interfaceType;
											fVar13 = *(float *)((long)&pIVar9.interfaceType + 4);
											fVar21 = (float)pIVar9.offset;
											UVar23.x = (UStack_a0.m03 + UStack_a0.m00 * fVar11 + UStack_a0.m01 * fVar13 + UStack_a0.m02 * fVar21) - (fVar12 + fVar15 * UStack_1f8.m_Center.x + fVar17 * UStack_1f8.m_Center.y + fVar19 * UStack_1f8.m_Center.z);
											UVar23.z = (UStack_a0.m23 + fVar11 * UStack_a0.m20 + fVar13 * UStack_a0.m21 + fVar21 * UStack_a0.m22) - fVar22;
											UVar23.y = (UStack_a0.m13 + UStack_a0.m10 * fVar11 + UStack_a0.m11 * fVar13 + UStack_a0.m12 * fVar21) - (fVar14 + fVar16 * UStack_1f8.m_Center.x + fVar18 * UStack_1f8.m_Center.y + fVar20 * UStack_1f8.m_Center.z);
											UnityEngine_Transform.set_localPosition(pUVar7,UVar23);
											pUVar6 = UnityEngine_Component.get_gameObject(pUVar7);
											if (pUVar6 != null) {
												__this_02 =  UnityEngine_GameObject.AddComponent<__Canon>(pUVar6,

																										Method_UnityEngine_GameObject_AddComponent<MeshFilter>__);
												pUVar8 = UnityEngine_MeshFilter.get_sharedMesh(x_01);
												if (__this_02 != null) {
													UnityEngine_MeshFilter.set_sharedMesh(__this_02,pUVar8);
													pUVar6 = UnityEngine_Component.get_gameObject(pUVar7);
													if (((pUVar6 != null) && (__this_03 =  UnityEngine_GameObject.AddComponent<__Canon>(pUVar6,

																										Method_UnityEngine_GameObject_AddComponent<MeshRenderer>__), x_00 != null)) && (value = UnityEngine_Renderer.get_sharedMaterials(x_00), __this_03 != null)) {
														UnityEngine_Renderer.set_sharedMaterials(__this_03,value);
														return __this_00;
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
		LAB_029fe3a4:
		ThrowNullReferenceException();
	}

	private void Update()
	{
		int length;
		int iVar1;
		bool bVar2;
		bool bVar3;
		SunsetCourt_FoamDarts_c *pSVar4;
		System___Canon_o *pSVar5;
		MethodInfo *method_00;
		Il2CppClass *pIVar6;
		UnityEngine_Object_o *x;
		float now;
		float fVar7;
		undefined1 auStack_68 [8];
		void *pvStack_60;
		char cStack_58;
		undefined7 uStack_57;
		System_Collections_Generic_List_T__c *pSStack_50;
		void *pvStack_48;
		System_Object_array *pSStack_40;

		pSStack_50 = 0x0;
		pvStack_48 = (void *)0x0;
		pSStack_40 = 0x0;
		now = UnityEngine_Time.get_time();
		fVar7 = UnityEngine_Time.get_deltaTime();
		if (this.darts != null) {
			fVar7 = (float)NEON_fminnm(fVar7,0x3d4ccccd);
			System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_68, this.darts,null);
			pvStack_48 = pvStack_60;
			pSStack_40 = CONCAT71(uStack_57,cStack_58);
			bVar2 = false;
			pvStack_60 = (void *)0x0;
			pSStack_50 = auStack_68;
			cStack_58 = '\0';
			auStack_68 = (undefined1  [8])&stack0xffffffffffffffb0;
			while (bVar3 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext( &stack0xffffffffffffffb0,null), bVar3) {
				bVar2 = *(char *)((long)pSStack_40.m_Items + 0x2a) != '\0' || bVar2;
			}
			System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_68, 0x0);
			if (cStack_58 != '\0') {
		LAB_029fe73c:
				FUN_0264fc44();
			}
			if (this.rockets != null) {
				System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_68, this.rockets,null);
				pvStack_48 = pvStack_60;
				pSStack_40 = CONCAT71(uStack_57,cStack_58);
				pvStack_60 = (void *)0x0;
				pSStack_50 = auStack_68;
				cStack_58 = '\0';
				auStack_68 = (undefined1  [8])&stack0xffffffffffffffb0;
				while (bVar3 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext( &stack0xffffffffffffffb0,null), bVar3) {
					bVar2 = *(char *)((long)pSStack_40.m_Items + 0x2a) != '\0' || bVar2;
				}
				System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_68, 0x0);
				if (cStack_58 != '\0') goto LAB_029fe73c;
				if (!bVar2) {
					return;
				}
				if (*(int *)&SunsetCourt_FoamDarts_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				pSVar4 = SunsetCourt_FoamDarts_TypeInfo;
				pIVar6 = SunsetCourt_FoamDarts_TypeInfo.interfaceOffsets[1].interfaceType;
				if (pIVar6 != null) {
					length = *(int *)&pIVar6.namespaze;
					iVar1 = *(int *)((long)&pIVar6.namespaze + 4);
					*(undefined4 *)&pIVar6.namespaze = 0;
					*(int *)((long)&pIVar6.namespaze + 4) = iVar1 + 1;
					if (0 < length) {
						System_Array.Clear(pIVar6.name,0,length);
						pSVar4 = SunsetCourt_FoamDarts_TypeInfo;
					}
					pIVar6 = pSVar4.interfaceOffsets[1].interfaceType;
					if (*(int *)&SunsetCourt_GunWounds_TypeInfo.field_0xdc == 0) {
						func_0x02615088(SunsetCourt_GunWounds_TypeInfo);
					}
					SunsetCourt_GunWounds.Candidates(0x0, pIVar6);
					x = *(UnityEngine_Object_o **)&SunsetCourt_FoamDarts_TypeInfo.interfaceOffsets[1].offset;
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					method_00 = 0x0;
					bVar2 = UnityEngine_Object.op_Equality(x,null);
					if (bVar2) {
						pSVar5 = UnityEngine_Object.FindAnyObjectByType<__Canon>( Method_UnityEngine_Object_FindAnyObjectByType<VRPlayerRig>__);
						pSVar4 = SunsetCourt_FoamDarts_TypeInfo;
						*(System___Canon_o **)&SunsetCourt_FoamDarts_TypeInfo.interfaceOffsets[1].offset = pSVar5;
						func_0x02614f88(&pSVar4.interfaceOffsets[1].offset,pSVar5);
					}
					if (this.darts != null) {
						System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_68, this.darts,null);
						pvStack_48 = pvStack_60;
						pSStack_40 = CONCAT71(uStack_57,cStack_58);
						pvStack_60 = (void *)0x0;
						pSStack_50 = auStack_68;
						cStack_58 = '\0';
						auStack_68 = (undefined1  [8])&stack0xffffffffffffffb0;
						while (bVar2 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext( &stack0xffffffffffffffb0,null), bVar2) {
							if (*(char *)((long)pSStack_40.m_Items + 0x2a) != '\0') {
								SunsetCourt_FoamDarts.Step(this,pSStack_40,now,fVar7,method_00);
							}
						}
						System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_68, 0x0);
						if (cStack_58 == '\0') {
							if (this.rockets == null) goto LAB_029fe738;
							System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_68, this.rockets, 0x0);
							pvStack_48 = pvStack_60;
							pSStack_40 = CONCAT71(uStack_57,cStack_58);
							pvStack_60 = (void *)0x0;
							pSStack_50 = auStack_68;
							cStack_58 = '\0';
							auStack_68 = (undefined1  [8])&stack0xffffffffffffffb0;
							while (bVar2 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext( &stack0xffffffffffffffb0,null), bVar2) {
								if (*(char *)((long)pSStack_40.m_Items + 0x2a) != '\0') {
									SunsetCourt_FoamDarts.Step(this,pSStack_40,now,fVar7,method_00);
								}
							}
							System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_68, 0x0);
							if (cStack_58 == '\0') {
								return;
							}
						}
						goto LAB_029fe73c;
					}
				}
			}
		}
		LAB_029fe738:
		ThrowNullReferenceException();
	}

	private void Step(FoamDarts.Shot d, float now, float dt)
	{
		SunsetCourt_GunFx_c *pSVar1;
		char cVar2;
		undefined8 uVar3;
		bool bVar4;
		bool bVar5;
		UnityEngine_GameObject_o *pUVar6;
		UnityEngine_AudioClip_o *pUVar7;
		UnityEngine_Object_o *x;
		SunsetCourt_VRHand_o *pSVar8;
		MethodInfo *method_00;
		MethodInfo *in_x4;
		Il2CppRuntimeInterfaceOffsetPair *pIVar9;
		ulong uVar10;
		long lVar11;
		UnityEngine_Transform_o *pUVar12;
		UnityEngine_Vector3_o *pUVar13;
		float fVar14;
		float fVar15;
		undefined4 uVar16;
		float fVar17;
		undefined4 uVar18;
		undefined4 uVar19;
		undefined4 uVar20;
		undefined4 uVar21;
		float fVar22;
		float fVar23;
		float fVar24;
		undefined4 uVar26;
		undefined8 uVar25;
		undefined8 uVar27;
		float fVar28;
		undefined4 uVar29;
		undefined4 uVar30;
		float fVar31;
		float fVar32;
		float fVar33;
		float fVar34;
		float fVar35;
		UnityEngine_Vector3_o UVar36;
		UnityEngine_Vector3_o dir;
		UnityEngine_Vector3_o pos;
		UnityEngine_Vector3_o pos_00;
		UnityEngine_Vector3_o dir_00;
		UnityEngine_Quaternion_o UVar37;
		undefined8 uStack_f8;
		float fStack_f0;
		undefined8 uStack_e8;
		float fStack_e0;
		UnityEngine_Vector3_o UStack_d8;
		UnityEngine_Vector3_o UStack_c8;
		UnityEngine_Vector3_o UStack_b8;
		UnityEngine_Vector3_o UStack_a8;
		UnityEngine_Vector3_o UStack_98;
		UnityEngine_Vector3_o UStack_8c;
		SunsetCourt_CourtworkAvatar_o *pSStack_38;

		UStack_a8.z = 0.0;
		UStack_a8.x = 0.0;
		UStack_a8.y = 0.0;
		UStack_b8.z = 0.0;
		UStack_b8.x = 0.0;
		UStack_b8.y = 0.0;
		UStack_c8.z = 0.0;
		UStack_c8.x = 0.0;
		UStack_c8.y = 0.0;
		UStack_d8.z = 0.0;
		UStack_d8.x = 0.0;
		UStack_d8.y = 0.0;
		pSStack_38 = 0x0;
		fStack_e0 = 0.0;
		uStack_e8 = 0;
		fStack_f0 = 0.0;
		uStack_f8 = 0;
		if (d == null) goto LAB_029ff44c;
		pUVar12 = d.t;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		method_00 = 0x0;
		bVar4 = UnityEngine_Object.op_Equality(pUVar12,null);
		if (bVar4) {
			d.live = false;
		}
		else {
			fVar14 = now - d.born;
			if ((7.0 <= fVar14) || ((d.pos).y < -80.0)) {
				if (*(int *)&SunsetCourt_FoamDarts_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				if (d != null) {
					d.shooter = 0x0;
					d.live = false;
					func_0x02614f88(&d.shooter,0);
					pUVar12 = d.t;
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar4 = UnityEngine_Object.op_Inequality(pUVar12,null);
					if (!bVar4) {
						return;
					}
					if ((d.t != null) && (pUVar6 = UnityEngine_Component.get_gameObject(d.t), pUVar6 != null)) {
						if (pUVar6 == null) {
							ThrowNullReferenceException(0,0,0);
						}
						lVar11 = pUVar6.m_CachedPtr;
						if (lVar11 != 0) {
							if (pcRam00000000063b9c08 == (code *)0x0) {
								pcRam00000000063b9c08 = (code *)func_0x02614fa0(&UNK_0119c57f /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
							}
							(*pcRam00000000063b9c08)(lVar11,0);
							return;
						}
						FUN_05931ee8(pUVar6,0);
					}
				}
				ThrowNullReferenceException();
			}
			if (6.6 < fVar14) {
				fVar22 = (7.0 - fVar14) / 0.4;
				fVar14 = 0.0;
				if ((0.0 <= fVar22) && (fVar14 = fVar22, 1.0 < fVar22)) {
					fVar14 = 1.0;
				}
				if (d.t == null) goto LAB_029ff44c;
				pIVar9 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
				UVar36.z = *(float *)((long)&pIVar9[1].interfaceType + 4) * fVar14;
				UVar36.y = *(float *)&pIVar9[1].interfaceType * fVar14;
				UVar36.x = *(float *)&pIVar9.field_0xc * fVar14;
				UnityEngine_Transform.set_localScale(d.t,UVar36);
			}
			if (d.resting != false) {
				return;
			}
			pUVar13 = &d.vel;
			uVar29 = pUVar13.x;
			uVar30 = pUVar13.y;
			fVar14 = (d.vel).z;
			bVar4 = d.rocket;
			if (*(int *)&UnityEngine_Physics_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			UVar36 = UnityEngine_Physics.get_gravity();
			uVar10 = (ulong)(d.rocket == false);
			fVar22 = *(float *)(&UNK_01109c48 /* constant table: float[] {0.3, 0.55, 0.2, 0.06} or int[] {1050253722, 1057803469, 1045220557, 1031127695} */ + uVar10 * 4) * dt;
			fVar15 = (float)func_0x05c33a20(-(*(float *)(&UNK_01107ad0 /* constant table: float[] {0.12, 0.35} or int[] {1039516303, 1051931443, 99, 5} */ + uVar10 * 4) * dt));
			cVar2 = cRam000000000639d598;
			fVar31 = (fVar14 + UVar36.z * fVar22) * fVar15;
			(d.vel).z = fVar31;
			fVar14 = ((float)uVar29 + UVar36.x * fVar22) * fVar15;
			fVar15 = ((float)uVar30 + UVar36.y * fVar22) * fVar15;
			(d.vel).x = fVar14;
			(d.vel).y = fVar15;
			if (cVar2 == '\0') {
				func_0x02614fd4(&System_Math_TypeInfo);
				cRam000000000639d598 = '\x01';
			}
			fVar14 = fVar14 * dt;
			fVar15 = fVar15 * dt;
			fVar31 = fVar31 * dt;
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fVar22 = SQRT(fVar31 * fVar31 + fVar14 * fVar14 + fVar15 * fVar15);
			if (fVar22 < 1e-06) {
				return;
			}
			UVar36 = d.pos;
			dir_00.x = fVar14 / fVar22;
			dir_00.y = fVar15 / fVar22;
			fVar23 = *(float *)(&UNK_011072c8 /* constant table: float[] {0.055, 0.009, 62, 54} or int[] {1029785518, 1007908028, 1115160576, 1113063424} */ + (ulong)(bVar4 == false) * 4);
			fVar32 = fVar23 + fVar22;
			if (*(int *)&SunsetCourt_FoamDarts_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			dir_00.z = fVar31 / fVar22;
			bVar4 = SunsetCourt_FoamDarts.WorldHit(UVar36,dir_00,fVar32,&UStack_a8,&UStack_b8,method_00);
			if (bVar4) {
				fVar32 = (float)func_0x02871838((d.pos).x,(d.pos).y,(d.pos).z,UStack_a8._0_8_ & 0xffffffff, UStack_a8.y,UStack_a8.z,0);
			}
			if ((now < d.bodyAfter) || (dir.y = fVar15 / fVar22, dir.x = dir_00.x, dir.z = fVar31 / fVar22, bVar5 = SunsetCourt_FoamDarts.BodyHit(d,dir,fVar32,fVar23,&UStack_c8,&UStack_d8,&pSStack_38,in_x4), fVar17 = UStack_c8.z, fVar32 = UStack_c8.y, fVar22 = UStack_c8.x, !bVar5)) {
				if (bVar4) {
					fVar32 = (float)func_0x02822268(pUVar13,0);
					fVar22 = UStack_a8.z;
					uVar25 = UStack_a8._0_8_;
					fVar14 = UStack_b8.z;
					uVar3 = UStack_b8._0_8_;
					fVar17 = (d.vel).x;
					fVar24 = (d.vel).y;
					fVar28 = (d.vel).z;
					fVar34 = UStack_b8.x;
					fVar35 = UStack_b8.y;
					fVar15 = (UStack_b8.z * fVar28 + fVar17 * fVar34 + fVar24 * fVar35) * -2.0;
					fVar17 = fVar17 + fVar15 * fVar34;
					fVar24 = fVar24 + fVar15 * fVar35;
					fVar28 = fVar28 + UStack_b8.z * fVar15;
					(d.pos).x = UStack_a8.x + fVar34 * fVar23;
					(d.pos).y = UStack_a8.y + fVar35 * fVar23;
					(d.pos).z = UStack_a8.z + fVar23 * UStack_b8.z;
					fVar15 = fVar24;
					fVar31 = fVar28;
					fVar23 = (float)func_0x02a1333c(fVar17,fVar24,fVar28,UStack_b8._0_8_,fVar35,UStack_b8.z,0);
					fVar33 = 0.55;
					fVar17 = *(float *)(&UNK_01106d30 /* constant table: float[] {0.45, 0.3, 1920, 1080} or int[] {1055286886, 1050253722, 1156579328, 1149698048} */ + (ulong)(d.rocket == false) * 4) * (fVar14 * fVar28 + fVar17 * fVar34 + fVar24 * fVar35);
					(d.vel).x = fVar23 * 0.55 + fVar34 * fVar17;
					(d.vel).y = fVar15 * 0.55 + fVar35 * fVar17;
					(d.vel).z = fVar31 * 0.55 + fVar14 * fVar17;
					pSVar1 = SunsetCourt_GunFx_TypeInfo;
					if ((2.5 < fVar32) && (this.soundAfter <= now)) {
						this.soundAfter = now + 0.03;
						if (*(int *)&pSVar1.field_0xdc == 0) {
							func_0x02615088();
						}
						pUVar7 = SunsetCourt_GunFx.get_Tok();
						fVar31 = fVar32 / 18.0;
						fVar15 = 0.0;
						if ((0.0 <= fVar31) && (fVar15 = fVar31, 1.0 < fVar31)) {
							fVar15 = 1.0;
						}
						if (d.rocket != false) {
							fVar33 = 1.0;
						}
						fVar23 = UnityEngine_Random.Range(0.9,1.15);
						uVar27 = UStack_a8._0_8_;
						fVar31 = 1.0;
						if (d.rocket != false) {
							fVar31 = 0.6;
						}
						pos_00.z = fVar22;
						UStack_a8.x = (float)uVar25;
						UStack_a8.y = SUB84(uVar25,4);
						pos_00.x = UStack_a8.x;
						pos_00.y = UStack_a8.y;
						UStack_a8._0_8_ = uVar27;
						SunsetCourt_GunFx.PlayAt(pUVar7,pos_00,fVar15 * fVar33,fVar23 * fVar31,30.0);
					}
					uVar18 = 0;
					fVar22 = 900.0;
					if (fVar32 * 60.0 <= 900.0) {
						fVar22 = fVar32 * 60.0;
					}
					d.spin = fVar22;
					if (0.6 < fVar35) {
						fVar22 = (float)func_0x02822268(pUVar13,0);
						uVar26 = 0;
						if (fVar22 < 1.1) {
							if (d.t == null) goto LAB_029ff44c;
							UVar36 = UnityEngine_Transform.get_forward(d.t);
							uVar27 = CONCAT44(uVar18,UVar36.z);
							uVar25 = CONCAT44(uVar26,UVar36.y);
							fVar22 = (float)func_0x02a1333c(UVar36.x,uVar25,uVar27,uVar3,fVar35,fVar14,0);
							fVar15 = (float)uVar25;
							uStack_e8 = CONCAT44(fVar15,fVar22);
							fStack_e0 = (float)uVar27;
							if (fStack_e0 * fStack_e0 + fVar22 * fVar22 + fVar15 * fVar15 < 0.0001) {
								pIVar9 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
								fVar15 = *(float *)&pIVar9[4].field_0xc;
								fVar22 = *(float *)&pIVar9[5].interfaceType;
								uVar18 = func_0x02a1333c(pIVar9[4].offset,fVar15,*(float *)&pIVar9[5].interfaceType, uVar3,fVar35,fVar14,0);
								fStack_e0 = fVar22;
								uStack_e8 = CONCAT44(fVar15,uVar18);
							}
							fVar22 = fStack_e0;
							UStack_8c.x = (float)func_0x02793018(&uStack_e8,0);
							uVar25 = UStack_b8._0_8_;
							UStack_b8.x = (float)uVar3;
							UStack_b8.y = SUB84(uVar3,4);
							UStack_98.x = UStack_b8.x;
							UStack_98.y = UStack_b8.y;
							UStack_98.z = fVar14;
							UStack_b8._0_8_ = uVar25;
							UStack_8c.y = fVar15;
							UStack_8c.z = fVar22;
							UVar37 = UnityEngine_Quaternion.Internal_LookRotation(&UStack_8c,&UStack_98);
							d.resting = true;
							(d.rot).x = UVar37.x;
							(d.rot).y = UVar37.y;
							(d.rot).z = UVar37.z;
							(d.rot).w = UVar37.w;
							fVar14 = (float)UnityEngine_Vector3_TypeInfo.interfaceOffsets.offset;
							*(Il2CppClass **)&d.vel = UnityEngine_Vector3_TypeInfo.interfaceOffsets.interfaceType;
							(d.vel).z = fVar14;
						}
					}
				}
				else {
					uVar19 = (d.pos).x;
					uVar21 = (d.pos).y;
					(d.pos).x = fVar14 + (float)uVar19;
					(d.pos).y = fVar15 + (float)uVar21;
					(d.pos).z = fVar31 + (d.pos).z;
				}
			}
			else {
				uVar16 = (d.vel).x;
				uVar20 = (d.vel).y;
				fVar31 = (d.vel).z;
				fVar14 = (fVar31 * UStack_d8.z + UStack_d8.x * (float)uVar16 + UStack_d8.y * (float)uVar20) * -2.0;
				fVar15 = *(float *)(&UNK_01109878 /* constant table: float[] {0.3, 0.22} or int[] {1050253722, 1046562734, 297, 5} */ + (ulong)(d.rocket == false) * 4);
				(d.pos).x = UStack_c8.x + fVar23 * UStack_d8.x;
				(d.vel).z = fVar15 * (fVar31 + fVar14 * UStack_d8.z);
				d.bodyAfter = now + 0.35;
				(d.vel).x = ((float)uVar16 + UStack_d8.x * fVar14) * fVar15;
				(d.vel).y = ((float)uVar20 + UStack_d8.y * fVar14) * fVar15;
				(d.pos).y = UStack_c8.y + UStack_d8.y * fVar23;
				(d.pos).z = UStack_c8.z + UStack_d8.z * fVar23;
				fVar14 = UnityEngine_Random.Range(420.0,900.0);
				d.spin = fVar14;
				if (*(int *)&SunsetCourt_GunFx_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				pUVar7 = SunsetCourt_GunFx.get_Boop();
				fVar14 = 0.7;
				if (d.rocket != false) {
					fVar14 = 1.0;
				}
				fVar31 = UnityEngine_Random.Range(0.92,1.1);
				fVar15 = 1.0;
				if (d.rocket != false) {
					fVar15 = 0.7;
				}
				pos.y = fVar32;
				pos.x = fVar22;
				pos.z = fVar17;
				SunsetCourt_GunFx.PlayAt(pUVar7,pos,fVar14,fVar31 * fVar15,40.0);
				bVar4 = UnityEngine_Object.op_Inequality(*(UnityEngine_Object_o **) &SunsetCourt_FoamDarts_TypeInfo.interfaceOffsets[1].offset, 0x0);
				if ((bVar4) && (bVar4 = UnityEngine_Object.op_Inequality(pSStack_38,null), bVar4)) {
					if (pSStack_38 == null) goto LAB_029ff44c;
					x =  UnityEngine_Component.GetComponent<__Canon>(pSStack_38,  Method_UnityEngine_Component_GetComponent<VRPlayerRig>__);
					bVar4 = UnityEngine_Object.op_Equality(x,*(UnityEngine_Object_o **) &SunsetCourt_FoamDarts_TypeInfo.interfaceOffsets[1].offset);
					if (bVar4) {
						fVar14 = 0.45;
						if (d.rocket != false) {
							fVar14 = 1.0;
						}
						lVar11 = *(long *)&SunsetCourt_FoamDarts_TypeInfo.interfaceOffsets[1].offset;
						if (lVar11 == 0) goto LAB_029ff44c;
						bVar4 = UnityEngine_Object.op_Inequality(*(UnityEngine_Object_o **)(lVar11 + 0x108),null);
						if (bVar4) {
							lVar11 = *(long *)&SunsetCourt_FoamDarts_TypeInfo.interfaceOffsets[1].offset;
							if ((lVar11 == 0) || (pSVar8 = *(SunsetCourt_VRHand_o **)(lVar11 + 0x108), pSVar8 == null)) goto LAB_029ff44c;
							SunsetCourt_VRHand.Haptic(pSVar8,fVar14,*(float *)(&UNK_01109c50 /* constant table: float[] {0.2, 0.06, 0.24, -0.72} or int[] {1045220557, 1031127695, 1047904911, -1086828052} */ + (ulong)(d.rocket == false) * 4));
						}
						lVar11 = *(long *)&SunsetCourt_FoamDarts_TypeInfo.interfaceOffsets[1].offset;
						if (lVar11 == 0) goto LAB_029ff44c;
						bVar4 = UnityEngine_Object.op_Inequality(*(UnityEngine_Object_o **)(lVar11 + 0x110),null);
						if (bVar4) {
							lVar11 = *(long *)&SunsetCourt_FoamDarts_TypeInfo.interfaceOffsets[1].offset;
							if ((lVar11 == 0) || (pSVar8 = *(SunsetCourt_VRHand_o **)(lVar11 + 0x110), pSVar8 == null)) goto LAB_029ff44c;
							SunsetCourt_VRHand.Haptic(pSVar8,fVar14,*(float *)(&UNK_01109c50 /* constant table: float[] {0.2, 0.06, 0.24, -0.72} or int[] {1045220557, 1031127695, 1047904911, -1086828052} */ + (ulong)(d.rocket == false) * 4));
						}
					}
				}
			}
			if (d.resting == false) {
				fVar14 = d.spin;
				if (fVar14 <= 0.0) {
					fVar14 = (d.vel).x;
					fVar22 = (d.vel).y;
					fVar15 = (d.vel).z;
					if (0.01 < fVar14 * fVar14 + fVar22 * fVar22 + fVar15 * fVar15) {
						pIVar9 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
						UStack_98.x = (float)pIVar9[1].offset;
						UStack_98.y = *(float *)&pIVar9[1].field_0xc;
						UStack_98.z = *(float *)&pIVar9[2].interfaceType;
						UStack_8c.x = fVar14;
						UStack_8c.y = fVar22;
						UStack_8c.z = fVar15;
						UVar37 = UnityEngine_Quaternion.Internal_LookRotation(&UStack_8c,&UStack_98);
						(d.rot).x = UVar37.x;
						(d.rot).y = UVar37.y;
						(d.rot).z = UVar37.z;
						(d.rot).w = UVar37.w;
					}
				}
				else {
					fVar22 = (d.vel).x;
					fVar15 = (d.vel).y;
					fVar31 = (d.vel).z;
					pIVar9 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
					if (fVar22 * fVar22 + fVar15 * fVar15 + fVar31 * fVar31 <= 0.01) {
						fVar22 = (float)pIVar9[4].offset;
						fVar15 = *(float *)&pIVar9[4].field_0xc;
						fVar31 = *(float *)&pIVar9[5].interfaceType;
					}
					fStack_f0 = (float)pIVar9[1].offset * fVar15 - *(float *)&pIVar9[1].field_0xc * fVar22;
					uStack_f8 = CONCAT44(*(float *)&pIVar9[2].interfaceType * fVar22 - (float)pIVar9[1].offset * fVar31, *(float *)&pIVar9[1].field_0xc * fVar31 - *(float *)&pIVar9[2].interfaceType * fVar15);
					fVar22 = fStack_f0;
					fVar15 = dt;
					UStack_8c.x = (float)func_0x02793018(&uStack_f8,0);
					UStack_8c.z = fVar15;
					UStack_8c.y = fVar22;
					UVar37 = UnityEngine_Quaternion.Internal_AngleAxis(fVar14 * dt,&UStack_8c);
					fVar31 = UVar37.w;
					fVar15 = UVar37.z;
					fVar22 = UVar37.y;
					fVar14 = (float)func_0x027930d4(UVar37.x,0);
					fVar32 = d.spin;
					(d.rot).x = fVar14;
					(d.rot).y = fVar22;
					(d.rot).z = fVar15;
					(d.rot).w = fVar31;
					fVar14 = -(dt * 500.0);
					if (0.0 <= 0.0 - fVar32) {
						fVar14 = dt * 500.0;
					}
					fVar14 = fVar32 + fVar14;
					if (ABS(0.0 - fVar32) <= dt * 500.0) {
						fVar14 = 0.0;
					}
					d.spin = fVar14;
				}
			}
			if (d.t == null) {
		LAB_029ff44c:
				ThrowNullReferenceException();
			}
			UnityEngine_Transform.SetPositionAndRotation(d.t,d.pos,d.rot);
		}
		return;
	}

	private static bool WorldHit(Vector3 from, Vector3 dir, float max, out Vector3 point, out Vector3 normal)
	{
		undefined8 *puVar1;
		undefined4 uVar2;
		char cVar3;
		bool bVar4;
		bool bVar5;
		uint uVar6;
		UnityEngine_Object_o *pUVar7;
		System_String_o *a;
		UnityEngine_Object_o *x;
		Il2CppRuntimeInterfaceOffsetPair *pIVar8;
		long lVar9;
		UnityEngine_RaycastHit_array *results;
		ulong uVar10;
		long lVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		UnityEngine_Ray_o UStack_e8;
		UnityEngine_RaycastHit_o UStack_d0;

		fVar15 = dir.z;
		fVar14 = dir.y;
		fVar13 = dir.x;
		point.x = 0.0;
		point.y = 0.0;
		point.z = 0.0;
		cVar3 = cRam000000000639d598;
		UStack_d0.m_FaceID = 0;
		UStack_d0.m_Distance = 0.0;
		UStack_d0.m_Normal.y = 0.0;
		UStack_d0.m_Normal.z = 0.0;
		UStack_d0.m_Collider.m_rawData = 0;
		UStack_d0.m_UV.x = 0.0;
		UStack_d0.m_UV.y = 0.0;
		pIVar8 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
		UStack_d0.m_Point.z = 0.0;
		UStack_d0.m_Normal.x = 0.0;
		UStack_d0.m_Point.x = 0.0;
		UStack_d0.m_Point.y = 0.0;
		uVar2 = *(undefined4 *)&pIVar8[1].field_0xc;
		fVar12 = *(float *)&pIVar8[2].interfaceType;
		normal.x = (float)pIVar8[1].offset;
		normal.y = (float)uVar2;
		normal.z = fVar12;
		if (cVar3 == '\0') {
			func_0x02614fd4(&System_Math_TypeInfo);
			cRam000000000639d598 = '\x01';
		}
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		fVar18 = 0.0;
		fVar16 = 0.0;
		fVar17 = 0.0;
		fVar12 = SQRT(fVar15 * fVar15 + fVar13 * fVar13 + fVar14 * fVar14);
		if (1e-05 < fVar12) {
			fVar18 = fVar13 / fVar12;
			fVar16 = fVar14 / fVar12;
			fVar17 = fVar15 / fVar12;
		}
		if (*(int *)&SunsetCourt_FoamDarts_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		results = *(UnityEngine_RaycastHit_array **) &SunsetCourt_FoamDarts_TypeInfo.interfaceOffsets.offset;
		if (*(int *)&UnityEngine_Physics_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Physics_TypeInfo);
		}
		UStack_e8.m_Origin.x = from.x;
		UStack_e8.m_Origin.y = from.y;
		UStack_e8.m_Origin.z = from.z;
		UStack_e8.m_Direction.x = fVar18;
		UStack_e8.m_Direction.y = fVar16;
		UStack_e8.m_Direction.z = fVar17;
		uVar6 = UnityEngine_Physics.RaycastNonAlloc(&UStack_e8,results,max,-5,1);
		if ((int)uVar6 < 1) {
			bVar5 = false;
		}
		else {
			fVar13 = 3.4028235e+38;
			uVar10 = 0;
			bVar5 = false;
			lVar11 = 0x20;
			do {
				lVar9 = *(long *)&SunsetCourt_FoamDarts_TypeInfo.interfaceOffsets.offset;
				if (lVar9 == 0) {
		LAB_029ff790:
					ThrowNullReferenceException();
				}
				puVar1 = (undefined8 *)(lVar9 + lVar11);
				UStack_d0.m_Point._0_8_ = *puVar1;
				UStack_d0._24_8_ = puVar1[3];
				UStack_d0.m_Collider.m_rawData = puVar1[5];
				UStack_d0.m_UV = *(puVar1 + 4);
				UStack_d0.m_Normal.y = (float)puVar1[2];
				UStack_d0.m_Normal.z = (float)((ulong)puVar1[2] >> 0x20);
				UStack_d0.m_Point.z = (float)puVar1[1];
				UStack_d0.m_Normal.x = (float)((ulong)puVar1[1] >> 0x20);
				if ((UStack_d0.m_Distance < fVar13) && (0.0 < UStack_d0.m_Distance)) {
					pUVar7 =  UnityEngine_RaycastHit.get_collider(&UStack_d0);
					if (pUVar7 == null) goto LAB_029ff790;
					a = UnityEngine_Object.get_name(pUVar7);
					bVar4 = System_String.op_Equality(a,"OwnerGun");
					if (!bVar4) {
						x =  UnityEngine_Component.GetComponentInParent<__Canon>(pUVar7,  Method_UnityEngine_Component_GetComponentInParent<VRPlayerRig>__);
						if (!bVar5) {
							if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							bVar5 = true;
						}
						bVar4 = UnityEngine_Object.op_Inequality(x,null);
						if (!bVar4) {
							pUVar7 =  UnityEngine_Component.GetComponentInParent<__Canon>(pUVar7,  Method_UnityEngine_Component_GetComponentInParent<NetPlayer>__);
							bVar4 = UnityEngine_Object.op_Inequality(pUVar7,null);
							if (!bVar4) {
								point.x = UStack_d0.m_Point.x;
								point.y = UStack_d0.m_Point.y;
								point.z = UStack_d0.m_Point.z;
								normal.x = UStack_d0.m_Normal.x;
								normal.y = UStack_d0.m_Normal.y;
								normal.z = UStack_d0.m_Normal.z;
								fVar13 = UStack_d0.m_Distance;
							}
						}
					}
				}
				uVar10 = uVar10 + 1;
				lVar11 = lVar11 + 0x30;
			} while (uVar6 != uVar10);
			bVar5 = fVar13 < 3.4028235e+38;
		}
		return bVar5;
	}

	private static bool BodyHit(FoamDarts.Shot d, Vector3 dir, float max, float radius, out Vector3 point, out Vector3 normal, out CourtworkAvatar who)
	{
		UnityEngine_Vector3_o a;
		UnityEngine_Vector3_o b;
		UnityEngine_Vector3_o b_00;
		undefined4 uVar1;
		System_Object_array *avatar;
		bool bVar2;
		bool bVar3;
		Il2CppClass *this;
		MethodInfo *in_x5;
		Il2CppRuntimeInterfaceOffsetPair *pIVar4;
		SunsetCourt_CourtworkAvatar_o *x;
		float fVar5;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		float fVar10;
		float fVar11;
		float fVar12;
		UnityEngine_Vector3_o UVar13;
		undefined1 auStack_c8 [8];
		undefined8 uStack_c0;
		char cStack_b8;
		undefined7 uStack_b7;
		undefined1 auStack_b0 [8];
		void *pvStack_a8;
		System_Object_array *pSStack_a0;
		float fStack_94;

		point.x = 0.0;
		point.y = 0.0;
		point.z = 0.0;
		auStack_b0 = (undefined1  [8])0x0;
		pvStack_a8 = (void *)0x0;
		pSStack_a0 = 0x0;
		pIVar4 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
		uVar1 = *(undefined4 *)&pIVar4[1].field_0xc;
		fVar5 = *(float *)&pIVar4[2].interfaceType;
		normal.x = (float)pIVar4[1].offset;
		normal.y = (float)uVar1;
		normal.z = fVar5;
		*who = 0x0;
		func_0x02614f88(who,0);
		fStack_94 = max;
		if (*(int *)&SunsetCourt_FoamDarts_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		this = SunsetCourt_FoamDarts_TypeInfo.interfaceOffsets[1].interfaceType;
		System_Collections_Generic_List<__Canon>.GetEnumerator(auStack_c8, this,null);
		pSStack_a0 = CONCAT71(uStack_b7,cStack_b8);
		bVar3 = false;
		pvStack_a8 = uStack_c0;
		auStack_b0 = auStack_c8;
		uStack_c0._0_4_ = 0;
		uStack_c0._4_4_ = 0;
		cStack_b8 = '\0';
		auStack_c8 = (undefined1  [8])auStack_b0;
		while( true ) {
			do {
				bVar2 = System_Collections_Generic_List_Enumerator<__Canon>.MoveNext(auStack_b0, 0x0);
				avatar = pSStack_a0;
				if (!bVar2) {
					System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_c8, 0x0);
					if (cStack_b8 == '\0') {
						x = *who;
						if ((!bVar3) && (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0)) {
							func_0x02615088();
						}
						bVar3 = UnityEngine_Object.op_Inequality(x,null);
						return bVar3;
					}
					FUN_0264fc44();
				}
				if (!bVar3) {
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar3 = true;
				}
				bVar2 = UnityEngine_Object.op_Equality(avatar,null);
			} while (bVar2);
			if (d == null) break;
			bVar2 = UnityEngine_Object.op_Equality(avatar,d.shooter);
			if (!bVar2) {
				bVar2 = UnityEngine_Object.op_Equality(avatar[0x4a],null);
				if (!bVar2) {
					fVar5 = 0.5;
					if (0.5 <= *(float *)(avatar.m_Items + 99)) {
						fVar5 = *(float *)(avatar.m_Items + 99);
					}
					UVar13 = UnityEngine_Transform.get_position(avatar[0x4a]);
					fVar9 = UVar13.z;
					fVar7 = UVar13.y;
					fVar12 = UVar13.x;
					fVar6 = fVar12 - (d.pos).x;
					fVar8 = fVar7 - (d.pos).y;
					fVar10 = fVar9 - (d.pos).z;
					fVar11 = fVar5 * 2.5 + max;
					if (fVar6 * fVar6 + fVar8 * fVar8 + fVar10 * fVar10 <= fVar11 * fVar11) {
						pIVar4 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
						fVar8 = fVar5 * 1.38;
						fVar6 = fVar5 * 0.25;
						UVar13.y = fVar7 + fVar6 * *(float *)&pIVar4[1].field_0xc;
						UVar13.x = fVar12 + fVar6 * (float)pIVar4[1].offset;
						UVar13.z = fVar9 + fVar6 * *(float *)&pIVar4[2].interfaceType;
						b.y = fVar7 + fVar8 * *(float *)&pIVar4[1].field_0xc;
						b.x = fVar12 + fVar8 * (float)pIVar4[1].offset;
						b.z = fVar9 + fVar8 * *(float *)&pIVar4[2].interfaceType;
						SunsetCourt_FoamDarts.Test(d.pos,dir,radius,UVar13,b,fVar5 * 0.2,avatar, &fStack_94,point,normal,who,in_x5);
						pIVar4 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
						fVar6 = fVar5 * 1.66;
						fVar12 = fVar12 + fVar6 * (float)pIVar4[1].offset;
						fVar7 = fVar7 + fVar6 * *(float *)&pIVar4[1].field_0xc;
						fVar9 = fVar9 + fVar6 * *(float *)&pIVar4[2].interfaceType;
						a.y = fVar7;
						a.x = fVar12;
						a.z = fVar9;
						b_00.y = fVar7;
						b_00.x = fVar12;
						b_00.z = fVar9;
						SunsetCourt_FoamDarts.Test(d.pos,dir,radius,a,b_00,fVar5 * 0.14,avatar, &fStack_94,point,normal,who,in_x5);
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private static void Test(Vector3 o, Vector3 dir, float radius, Vector3 a, Vector3 b, float body, CourtworkAvatar avatar, ref float best, ref Vector3 point, ref Vector3 normal, ref CourtworkAvatar who)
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
		float fVar15;

		fVar9 = radius + body;
		fVar2 = 0.04;
		if (0.04 <= fVar9 * 0.5) {
			fVar2 = fVar9 * 0.5;
		}
		if (0.0 <= *best) {
			fVar6 = b.x - a.x;
			fVar7 = b.y - a.y;
			fVar8 = b.z - a.z;
			fVar11 = fVar8 * fVar8 + fVar6 * fVar6 + fVar7 * fVar7;
			fVar10 = 0.0;
			do {
				fVar12 = o.x + dir.x * fVar10;
				fVar13 = o.y + dir.y * fVar10;
				fVar14 = o.z + dir.z * fVar10;
				fVar5 = 0.0;
				if (1e-06 < fVar11) {
					fVar15 = (fVar8 * (fVar14 - a.z) + fVar6 * (fVar12 - a.x) + fVar7 * (fVar13 - a.y)) / fVar11;
					fVar5 = 0.0;
					if ((0.0 <= fVar15) && (fVar5 = fVar15, 1.0 < fVar15)) {
						fVar5 = 1.0;
					}
				}
				fVar3 = a.x + fVar6 * fVar5;
				fVar4 = a.y + fVar7 * fVar5;
				fVar15 = a.z + fVar8 * fVar5;
				fVar12 = fVar12 - fVar3;
				fVar13 = fVar13 - fVar4;
				fVar14 = fVar14 - fVar15;
				fVar5 = fVar14 * fVar14 + fVar12 * fVar12 + fVar13 * fVar13;
				if (fVar5 <= fVar9 * fVar9) {
					*best = fVar10;
					if (fVar5 <= 1e-06) {
						fVar12 = -dir.x;
						fVar13 = -dir.y;
						fVar14 = -dir.z;
					}
					else {
						if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						fVar5 = SQRT(fVar5);
						if (fVar5 <= 1e-05) {
							pIVar1 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
							fVar12 = *(float *)&pIVar1.interfaceType;
							fVar13 = *(float *)((long)&pIVar1.interfaceType + 4);
							fVar14 = (float)pIVar1.offset;
						}
						else {
							fVar12 = fVar12 / fVar5;
							fVar13 = fVar13 / fVar5;
							fVar14 = fVar14 / fVar5;
						}
					}
					normal.x = fVar12;
					normal.y = fVar13;
					normal.z = fVar14;
					point.x = fVar3 + fVar12 * body;
					point.y = fVar4 + fVar13 * body;
					point.z = fVar15 + fVar14 * body;
					*who = avatar;
					if (iRam00000000065d2fc8 != 0) {
						func_0x027089a0(1L << ((ulong)who >> 0xc & 0x3f), ((ulong)who >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
					}
					return;
				}
				fVar10 = fVar2 + fVar10;
			} while (fVar10 <= *best);
		}
		return;
	}

	public void .ctor()
	{
		System_Collections_Generic_List_FoamDarts_Shot__o *pSVar1;
		MethodInfo *extraout_x1;

		pSVar1 =  func_0x02615454(System_Collections_Generic_List<FoamDarts_Shot>_TypeInfo,method);
		System_Collections_Generic_List<__Canon>.ctor(pSVar1, Method_System_Collections_Generic_List<FoamDarts_Shot>__ctor__);
		this.darts = pSVar1;
		func_0x02614f88(&this.darts,pSVar1);
		pSVar1 =  func_0x02615454(System_Collections_Generic_List<FoamDarts_Shot>_TypeInfo);
		System_Collections_Generic_List<__Canon>.ctor(pSVar1, Method_System_Collections_Generic_List<FoamDarts_Shot>__ctor__);
		this.rockets = pSVar1;
		func_0x02614f88(&this.rockets,pSVar1);
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}

	private static void .cctor()
	{
		int *piVar1;
		SunsetCourt_FoamDarts_c *pSVar2;
		undefined8 uVar3;

		uVar3 = func_0x02614ff8(UnityEngine_RaycastHit___TypeInfo,0x10);
		pSVar2 = SunsetCourt_FoamDarts_TypeInfo;
		*(undefined8 *)&SunsetCourt_FoamDarts_TypeInfo.interfaceOffsets.offset = uVar3;
		piVar1 = &pSVar2.interfaceOffsets.offset;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)piVar1 >> 0xc & 0x3f), ((ulong)piVar1 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}
}

