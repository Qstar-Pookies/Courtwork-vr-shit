// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
private sealed class StaffRoom.RackSlot // TypeDefIndex: 2629
{
	// Fields
	public BlasterSpec spec; // 0x10
	public Transform anchor; // 0x18
	public OwnerGunView displayView; // 0x20
	public GameObject glow; // 0x28
	public Bounds grab; // 0x30
	public float respawnAt; // 0x48
	public float hoverAmt; // 0x4C

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
[CompilerGenerated]
private struct StaffRoom.<>c__DisplayClass76_0 // TypeDefIndex: 2630
{
	// Fields
	public Transform unit; // 0x0
	public Transform wallRoot; // 0x8
}

// Namespace: SunsetCourt
public sealed class StaffRoom : MonoBehaviour // TypeDefIndex: 2631
{
	// Fields
	[CompilerGenerated]
	private static StaffRoom <I>k__BackingField; // 0x0
	[CompilerGenerated]
	private static bool <LocalTagHidden>k__BackingField; // 0x8
	public static readonly Vector3 RoomOrigin; // 0xC
	private const float RoomW = 5.6;
	private const float RoomD = 14.7;
	private const float RoomH = 2.72;
	private static readonly Vector3 EnterLocal; // 0x18
	private const float EnterYaw = 16;
	private Transform extRoot; // 0x20
	private Transform extDoorSlab; // 0x28
	private BoxCollider extDoorCol; // 0x30
	private Renderer extLedRend; // 0x38
	private Material extLedMat; // 0x40
	private TextMeshPro extStatusText; // 0x48
	private Vector3 extDoorClosedLocal; // 0x50
	private Vector3 extDoorOpenLocal; // 0x5C
	private Vector3 extReturnFloor; // 0x68
	private Vector3 extReturnFace; // 0x74
	private float extOpenT; // 0x80
	private float denyFlashUntil; // 0x84
	private float doorCooldownUntil; // 0x88
	private bool lastHadAccess; // 0x8C
	private Transform intRoot; // 0x90
	private Transform exitDoorSlab; // 0x98
	private StaffLounge lounge; // 0xA0
	private Camera view; // 0xA8
	private float viewFar; // 0xB0
	private Vector3 exitClosedLocal; // 0xB4
	private Vector3 exitOpenLocal; // 0xC0
	private float exitOpenT; // 0xCC
	private readonly List<StaffRoom.RackSlot> rack; // 0xD0
	private Transform gunWall; // 0xD8
	private Material showcase; // 0xE0
	private bool promptWhileHolding; // 0xE8
	private TextMeshPro wallPromptText; // 0xF0
	private StaffRoom.RackSlot highlightedSlot; // 0xF8
	private float wallGrabCooldown; // 0x100
	private const string GrabHint = "SQUEEZE GRIP OR PULL TRIGGER NEAR A BLASTER TO TAKE IT";
	private static string lastAssignedTagId; // 0x28
	private Transform tagBtnTransform; // 0x108
	private Transform cycleBtnTransform; // 0x110
	private Renderer tagBtnRend; // 0x118
	private Renderer tagLedRend; // 0x120
	private Material tagBtnMat; // 0x128
	private Material tagLedMat; // 0x130
	private TextMeshPro tagTitleText; // 0x138
	private TextMeshPro tagStatusText; // 0x140
	private TextMeshPro tagBtnLabel; // 0x148
	private TextMeshPro cycleBtnLabel; // 0x150
	private float tagPressCooldown; // 0x158
	private int lastModVer; // 0x15C
	private VRPlayerRig rig; // 0x160
	private float nextRigFind; // 0x168
	private bool prevLeftTrig; // 0x16C
	private bool prevRightTrig; // 0x16D
	private readonly List<Object> ownedAssets; // 0x170
	private TMP_FontAsset heavyFont; // 0x178
	private TMP_FontAsset bodyFont; // 0x180

	// Properties
	public static StaffRoom I { get; set; }
	public static bool LocalTagHidden { get; set; }

	// Methods

	[CompilerGenerated]
	public static StaffRoom get_I()
	{
		if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets.interfaceType;
	}

	[CompilerGenerated]
	private static void set_I(StaffRoom value)
	{
		MethodInfo *extraout_x1;

		if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_StaffRoom_TypeInfo,method);
		}
		SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets.interfaceType = value;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets >> 0xc & 0x3f), ((ulong)SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	[CompilerGenerated]
	public static bool get_LocalTagHidden()
	{
		if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return (bool)(char)SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets.offset;
	}

	[CompilerGenerated]
	private static void set_LocalTagHidden(bool value)
	{
		MethodInfo *extraout_x1;

		if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_StaffRoom_TypeInfo,method);
		}
		*(bool *)&SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets.offset = value;
		return;
	}

	[RuntimeInitializeOnLoadMethod(4)]
	private static void ResetStatics()
	{
		if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets.interfaceType = 0x0;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets >> 0xc & 0x3f), ((ulong)SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	[RuntimeInitializeOnLoadMethod(1)]
	private static void HookScenes()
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
		UnityEngine_Events_UnityAction<Scene,___Il2CppInt32Enum>.ctor(value,0x0, (longlong)Method_SunsetCourt_StaffRoom_OnSceneLoaded__,null);
		if (*(int *)&UnityEngine_SceneManagement_SceneManager_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		UnityEngine_SceneManagement_SceneManager.remove_sceneLoaded(value);
		b =  func_0x02615454(UnityEngine_Events_UnityAction<Scene,_LoadSceneMode>_TypeInfo);
		UnityEngine_Events_UnityAction<Scene,___Il2CppInt32Enum>.ctor(b,0x0, (longlong)Method_SunsetCourt_StaffRoom_OnSceneLoaded__,null);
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
	private static void BootCurrent()
	{
		bool bVar1;
		int iVar2;
		UnityEngine_Object_o *x;
		UnityEngine_GameObject_o *this;
		Il2CppClass *pIVar3;

		if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = SunsetCourt_GameServer.get_Active();
		if (!bVar1) {
			if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar1 = UnityEngine_Application.get_isBatchMode();
			if ((!bVar1) && (bVar1 = SunsetCourt_WaitingRoom.get_InHall(), !bVar1)) {
				if (*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar1 = SunsetCourt_FxPreviewRoom.get_InRoom();
				if (!bVar1) {
					if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					iVar2 = SunsetCourt_GameMaps.get_Current();
					if (-1 < iVar2) {
						if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						x = func_0x02964760(0);
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088(UnityEngine_Object_TypeInfo);
						}
						bVar1 = UnityEngine_Object.op_Inequality(x,null);
						if (!bVar1) {
							this = func_0x02615454(UnityEngine_GameObject_TypeInfo);
							UnityEngine_GameObject.ctor(this,"StaffRoom");
							if (this != null) {
								pIVar3 =  UnityEngine_GameObject.AddComponent<__Canon>(this, Method_UnityEngine_GameObject_AddComponent<StaffRoom>__);
								if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
									func_0x02615088();
								}
								SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets.interfaceType = pIVar3;
								if (iRam00000000065d2fc8 != 0) {
									func_0x027089a0(1L << ((ulong)SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets >> 0xc & 0x3f), ((ulong)SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
								}
								return;
							}
							ThrowNullReferenceException();
						}
					}
				}
			}
		}
		return;
	}

	private static void OnSceneLoaded(Scene s, LoadSceneMode mode)
	{
		bool bVar1;
		int iVar2;
		UnityEngine_Object_o *x;
		UnityEngine_GameObject_o *this;
		Il2CppClass *pIVar3;
		ulong uVar4;
		ulong extraout_x1;
		ulong extraout_x1_00;

		uVar4 = (ulong)(uint)mode;
		if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			uVar4 = extraout_x1_00;
		}
		bVar1 = SunsetCourt_GameServer.get_Active();
		if (!bVar1) {
			if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar1 = UnityEngine_Application.get_isBatchMode();
			if ((!bVar1) && (bVar1 = SunsetCourt_WaitingRoom.get_InHall(), !bVar1)) {
				if (*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar1 = SunsetCourt_FxPreviewRoom.get_InRoom();
				if (!bVar1) {
					if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					iVar2 = SunsetCourt_GameMaps.get_Current();
					if (-1 < iVar2) {
						if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						x = func_0x02964760(0);
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088(UnityEngine_Object_TypeInfo);
						}
						bVar1 = UnityEngine_Object.op_Inequality(x,null);
						if (!bVar1) {
							this = func_0x02615454(UnityEngine_GameObject_TypeInfo);
							UnityEngine_GameObject.ctor(this,"StaffRoom");
							if (this != null) {
								pIVar3 =  UnityEngine_GameObject.AddComponent<__Canon>(this, Method_UnityEngine_GameObject_AddComponent<StaffRoom>__);
								if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
									func_0x02615088();
								}
								SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets.interfaceType = pIVar3;
								if (iRam00000000065d2fc8 != 0) {
									func_0x027089a0(1L << ((ulong)SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets >> 0xc & 0x3f), ((ulong)SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
								}
								return;
							}
							ThrowNullReferenceException();
						}
					}
				}
			}
		}
		return;
	}

	public static void TrySpawnForCurrentScene()
	{
		bool bVar1;
		int iVar2;
		UnityEngine_Object_o *x;
		UnityEngine_GameObject_o *this;
		Il2CppClass *pIVar3;

		bVar1 = SunsetCourt_GameServer.get_Active();
		if (!bVar1) {
			if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar1 = UnityEngine_Application.get_isBatchMode();
			if ((!bVar1) && (bVar1 = SunsetCourt_WaitingRoom.get_InHall(), !bVar1)) {
				if (*(int *)&SunsetCourt_FxPreviewRoom_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar1 = SunsetCourt_FxPreviewRoom.get_InRoom();
				if (!bVar1) {
					if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					iVar2 = SunsetCourt_GameMaps.get_Current();
					if (-1 < iVar2) {
						if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						x = func_0x02964760(0);
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088(UnityEngine_Object_TypeInfo);
						}
						bVar1 = UnityEngine_Object.op_Inequality(x,null);
						if (!bVar1) {
							this = func_0x02615454(UnityEngine_GameObject_TypeInfo);
							UnityEngine_GameObject.ctor(this,"StaffRoom");
							if (this != null) {
								pIVar3 =  UnityEngine_GameObject.AddComponent<__Canon>(this, Method_UnityEngine_GameObject_AddComponent<StaffRoom>__);
								if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
									func_0x02615088();
								}
								SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets.interfaceType = pIVar3;
								if (iRam00000000065d2fc8 != 0) {
									func_0x027089a0(1L << ((ulong)SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets >> 0xc & 0x3f), ((ulong)SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
								}
								return;
							}
							ThrowNullReferenceException();
						}
					}
				}
			}
		}
		return;
	}

	private void Start()
	{
		System_String_o **ppSVar1;
		float fVar2;
		float fVar3;
		undefined4 uVar4;
		UnityEngine_Object_c *pUVar5;
		bool bVar6;
		bool bVar7;
		TMPro_TMP_FontAsset_o *pTVar8;
		TMPro_TextMeshPro_o *pTVar9;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		UnityEngine_Object_o *x;
		undefined4 uVar10;
		undefined4 uVar11;
		float fVar12;
		UnityEngine_Color_o value;
		UnityEngine_Color_o value_00;
		UnityEngine_Color_o value_01;

		if (*(int *)&SunsetCourt_UIKit_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_UIKit_TypeInfo,method);
		}
		pTVar8 = SunsetCourt_UIKit.get_Heavy();
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar6 = UnityEngine_Object.op_Inequality(pTVar8,null);
		if (bVar6) {
			pTVar8 = SunsetCourt_UIKit.get_Heavy();
		}
		else {
			pTVar8 =  UnityEngine_Resources.Load<__Canon>("CourtworkFonts/Anton SDF", Method_UnityEngine_Resources_Load<TMP_FontAsset>__);
		}
		this.heavyFont = pTVar8;
		func_0x02614f88(&this.heavyFont);
		pTVar8 = SunsetCourt_UIKit.get_BodyFont();
		method_02 = 0x0;
		bVar6 = UnityEngine_Object.op_Inequality(pTVar8,null);
		if (bVar6) {
			pTVar8 = SunsetCourt_UIKit.get_BodyFont();
		}
		else {
			pTVar8 = this.heavyFont;
		}
		this.bodyFont = pTVar8;
		func_0x02614f88(&this.bodyFont);
		SunsetCourt_StaffRoom.BuildExteriorDoor(this,method_00);
		bVar6 = SunsetCourt_Staff.get_CanEnterStaffRoom();
		if (bVar6) {
			SunsetCourt_StaffRoom.BuildInteriorRoom(this,method_01);
		}
		SunsetCourt_StaffRoom.RefreshTagConsole(this,false,method_02);
		pUVar5 = UnityEngine_Object_TypeInfo;
		this.lastHadAccess = bVar6;
		x = this.extDoorCol;
		if (*(int *)&pUVar5.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar7 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar7) {
			if (this.extDoorCol == null) goto LAB_02951f60;
			UnityEngine_Collider.set_enabled(this.extDoorCol,(bool)((bVar6 ^ 0xffU) & 1));
		}
		bVar7 = UnityEngine_Object.op_Inequality(this.extLedMat,null);
		if (bVar7) {
			fVar12 = 0.12;
			fVar2 = 0.95;
			fVar3 = 0.45;
			if (!bVar6) {
				fVar12 = 0.95;
				fVar2 = 0.18;
				fVar3 = 0.16;
			}
			if (this.extLedMat == null) goto LAB_02951f60;
			value.g = fVar2;
			value.r = fVar12;
			value.a = 1.0;
			value.b = fVar3;
			UnityEngine_Material.set_color(this.extLedMat,value);
			if (this.extLedMat == null) goto LAB_02951f60;
			bVar7 = UnityEngine_Material.HasProperty(this.extLedMat,"_BaseColor");
			if (bVar7) {
				if (this.extLedMat == null) goto LAB_02951f60;
				value_00.g = fVar2;
				value_00.r = fVar12;
				value_00.a = 1.0;
				value_00.b = fVar3;
				UnityEngine_Material.SetColor(this.extLedMat,"_BaseColor",value_00);
			}
			if (this.extLedMat == null) goto LAB_02951f60;
			bVar7 = UnityEngine_Material.HasProperty(this.extLedMat,"_EmissionColor");
			if (bVar7) {
				if (this.extLedMat == null) goto LAB_02951f60;
				value_01.b = fVar3 + fVar3;
				value_01.g = fVar2 + fVar2;
				value_01.r = fVar12 + fVar12;
				value_01.a = 2.0;
				UnityEngine_Material.SetColor(this.extLedMat,"_EmissionColor",value_01);
			}
		}
		bVar7 = UnityEngine_Object.op_Inequality(this.extStatusText,null);
		if (!bVar7) {
			return;
		}
		pTVar9 = this.extStatusText;
		if (pTVar9 != null) {
			ppSVar1 = &"UNLOCKED\nSTAFF";
			if (!bVar6) {
				ppSVar1 = &"LOCKED\nSTAFF ONLY";
			}
			(*(code *)(pTVar9.klass.vtable)._63_get_text.method) (pTVar9,*ppSVar1,(pTVar9.klass.vtable)._64_set_text.methodPtr);
			pTVar9 = this.extStatusText;
			if (pTVar9 != null) {
				uVar10 = 0x3e8f5c29;
				uVar11 = 0x3f0f5c29;
				uVar4 = 0x3f7ae148;
				if (!bVar6) {
					uVar10 = 0x3f800000;
					uVar11 = 0x3ea3d70a;
					uVar4 = 0x3eb851ec;
				}
				(*(code *)(pTVar9.klass.vtable)._22_get_color.method) (uVar10,uVar4,uVar11,0x3f800000,pTVar9, (pTVar9.klass.vtable)._23_set_color.methodPtr);
				return;
			}
		}
		LAB_02951f60:
		ThrowNullReferenceException();
	}

	private void SetInterior(bool on)
	{
		int iVar1;
		uint uVar2;
		UnityEngine_Object_c *pUVar3;
		bool bVar4;
		bool bVar5;
		bool bVar6;
		int iVar7;
		int iVar8;
		System_String_o *pSVar9;
		UnityEngine_GameObject_o *pUVar10;
		UnityEngine_Object_o *obj;
		SunsetCourt_StaffRoom_RackSlot_array *pSVar11;
		System_IndexOutOfRangeException_o *__this_00;
		System_String_o **ppSVar12;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *pMVar13;
		MethodInfo *method_00;
		MethodInfo *method_01;
		undefined8 uVar14;
		ulong uVar15;
		System_Collections_Generic_List_StaffRoom_RackSlot__o *pSVar16;
		TMPro_TextMeshPro_o *pTVar17;
		SunsetCourt_ModGuard_TagDef_array *tags;
		UnityEngine_Transform_o **ppUVar18;
		UnityEngine_Transform_o *x;
		ulong uVar19;
		SunsetCourt_ModGuard_TagDef_o *pSVar20;
		undefined4 uVar21;
		undefined4 uVar22;
		undefined4 uVar23;
		undefined4 uVar24;
		undefined4 uVar25;
		undefined4 uVar26;
		UnityEngine_Color_o c;
		UnityEngine_Color_o c_00;
		undefined8 uStack_c0;
		UnityEngine_Color_o UStack_b0;
		SunsetCourt_RoleTag_o SStack_a0;
		undefined4 uStack_74;
		UnityEngine_Color_o UStack_70;

		ppUVar18 = &this.intRoot;
		x = *ppUVar18;
		if (!on) {
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar6 = UnityEngine_Object.op_Inequality(x,null);
			if (!bVar6) {
				return;
			}
			bVar6 = SunsetCourt_OwnerGun.get_Exists();
			if ((bVar6) && (bVar6 = SunsetCourt_OwnerGun.get_Allowed(), !bVar6)) {
				SunsetCourt_OwnerGun.Remove();
			}
			if (*ppUVar18 != null) {
				obj =  UnityEngine_Component.get_gameObject(*ppUVar18);
				UnityEngine_Object.Destroy(obj);
				this.intRoot = 0x0;
				func_0x02614f88(ppUVar18,0);
				this.lounge = 0x0;
				func_0x02614f88(&this.lounge,0);
				this.gunWall = 0x0;
				func_0x02614f88(&this.gunWall,0);
				this.exitDoorSlab = 0x0;
				func_0x02614f88(&this.exitDoorSlab,0);
				this.wallPromptText = 0x0;
				func_0x02614f88(&this.wallPromptText,0);
				this.highlightedSlot = 0x0;
				func_0x02614f88(&this.highlightedSlot,0);
				this.cycleBtnTransform = 0x0;
				func_0x02614f88(&this.cycleBtnTransform,0);
				this.tagBtnTransform = 0x0;
				func_0x02614f88(&this.tagBtnTransform,0);
				this.cycleBtnLabel = 0x0;
				func_0x02614f88(&this.cycleBtnLabel,0);
				this.tagBtnLabel = 0x0;
				func_0x02614f88(&this.tagBtnLabel,0);
				this.tagStatusText = 0x0;
				func_0x02614f88(&this.tagStatusText,0);
				this.tagTitleText = 0x0;
				func_0x02614f88(&this.tagTitleText,0);
				pSVar16 = this.rack;
				if (pSVar16 != null) {
					iVar1 = pSVar16._size;
					pSVar16._size = 0;
					pSVar16._version = pSVar16._version + 1;
					if (iVar1 < 1) {
						return;
					}
					pSVar11 = pSVar16._items;
					if (pSVar11 == null) {
						func_0x02614fe8(&System_ArgumentNullException_TypeInfo,0,iVar1,0);
						__this_00 = func_0x02615454();
						uVar14 = func_0x02614fe8(&"array");
						FUN_048761ac(__this_00,uVar14,0);
					}
					else {
						if (iVar1 < 0) {
							func_0x02614fe8(&System_IndexOutOfRangeException_TypeInfo,0,iVar1,0);
							__this_00 = func_0x02615454();
							ppSVar12 = &"length < 0";
						}
						else {
							iVar8 = func_0x02624654(pSVar11,0);
							if (iVar8 < 1) {
								if (-iVar8 <= (int)pSVar11.Length - iVar1) {
									iVar7 = func_0x05c33e10((pSVar11.obj).klass);
									memset((SunsetCourt_StaffRoom_RackSlot_o **) ((long)pSVar11.m_Items + (long)iVar7 * (long)-iVar8),0,(long)(iVar7 * iVar1));
									return;
								}
								func_0x02614fe8(&System_IndexOutOfRangeException_TypeInfo);
								__this_00 = func_0x02615454();
								ppSVar12 = &"index + length > size";
							}
							else {
								func_0x02614fe8(&System_IndexOutOfRangeException_TypeInfo);
								__this_00 = func_0x02615454();
								ppSVar12 = &"index < lower bound";
							}
						}
						pSVar9 = func_0x02614fe8(ppSVar12);
						System_IndexOutOfRangeException.ctor(__this_00,pSVar9);
					}
					uVar14 = func_0x02614fe8(&Method_System_Array_Clear__);
					FUN_02615078(__this_00,uVar14);
				}
			}
			ThrowNullReferenceException();
		}
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar6 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar6) {
			return;
		}
		SunsetCourt_StaffRoom.BuildInteriorRoom(this,method_01);
		uVar14 = 0;
		UStack_70.r = 0.0;
		UStack_70.g = 0.0;
		UStack_70.b = 0.0;
		UStack_70.a = 0.0;
		uStack_74 = 0;
		if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			uVar14 = extraout_x1_00;
		}
		if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pUVar3 = UnityEngine_Object_TypeInfo;
		pTVar17 = this.tagTitleText;
		this.lastModVer = SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[10].offset;
		if (*(int *)&pUVar3.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar6 = UnityEngine_Object.op_Equality(pTVar17,null);
		if (bVar6) {
			return;
		}
		if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		tags =  SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[0x13].interfaceType;
		if (tags == null) {
			bVar6 = false;
		}
		else {
			bVar6 = tags.Length != 0;
		}
		if (*(int *)&SunsetCourt_NameTag_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			if (!bVar6) goto LAB_0295178c;
		LAB_02951704:
			UStack_b0._0_8_ = *(undefined8 *)((long)&SunsetCourt_NameTag_TypeInfo.interfaceOffsets.interfaceType + 4);
			uStack_c0 = *(undefined8 *)&SunsetCourt_NameTag_TypeInfo.interfaceOffsets.field_0xc;
			if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar4 = System_String.IsNullOrEmpty(*(System_String_o **) &SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[0x13].offset);
			pMVar13 = extraout_x1_01;
			if (bVar4) {
				if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
					pMVar13 = extraout_x1_02;
				}
		LAB_029518a8:
				pSVar9 = SunsetCourt_StaffRoom.FindAssignedTagId(tags,pMVar13);
				bVar4 = false;
			}
			else {
				if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
					pMVar13 = extraout_x1_03;
				}
				if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
					pMVar13 = extraout_x1_05;
				}
				if ((char)SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets.offset != '\0') goto LAB_029518a8;
				if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar4 = true;
				pSVar9 = *(System_String_o **)&SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[0x13].offset;
			}
			if (tags == null) goto LAB_02951cb8;
			if (0 < (int)tags.Length) {
				uVar19 = 0;
				uVar15 = tags.Length & 0xffffffff;
				do {
					if (uVar15 <= uVar19) {
		LAB_02951cb4:
						ThrowIndexOutOfRangeException();
					}
					if ((tags[uVar19] != null) && (bVar5 = System_String.op_Equality(tags[uVar19].id,pSVar9), bVar5)) {
						if ((uint)tags.Length <= (uint)uVar19) goto LAB_02951cb4;
						pSVar20 = tags[uVar19];
						if (pSVar20 != null) {
							bVar5 = System_String.IsNullOrEmpty(pSVar20.text);
							if (bVar5) {
								pSVar9 = SunsetCourt_Staff.get_LocalTitle();
							}
							else {
								if (pSVar20.text == null) goto LAB_02951cb8;
								pSVar9 = System_String.ToUpperInvariant(pSVar20.text);
							}
							bVar5 = System_String.IsNullOrEmpty(pSVar20.color);
							if ((!bVar5) && (bVar5 = UnityEngine_ColorUtility.TryParseHtmlString(pSVar20.color,&UStack_70), bVar5)) {
								UStack_b0.r = UStack_70.r;
								UStack_b0.g = UStack_70.g;
								uStack_c0 = UStack_70._8_8_;
							}
							goto LAB_02951948;
						}
						break;
					}
					uVar2 = (uint)tags.Length;
					uVar15 = (ulong)uVar2;
					uVar19 = uVar19 + 1;
				} while ((long)uVar19 < (long)(int)uVar2);
			}
			pSVar9 = SunsetCourt_Staff.get_LocalTitle();
		}
		else {
			if (bVar6) goto LAB_02951704;
		LAB_0295178c:
			if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar4 = (char)SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets.offset == '\0';
			if (*(int *)&SunsetCourt_OwnNameService_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (*(int *)&SunsetCourt_OwnNameService_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pSVar9 = SunsetCourt_Staff.TitleForAlias( SunsetCourt_OwnNameService_TypeInfo.interfaceOffsets[2].interfaceType);
			bVar5 = System_String.IsNullOrEmpty(pSVar9);
			if (bVar5) {
				pSVar9 = SunsetCourt_Staff.get_LocalTitle();
			}
			else {
				if (pSVar9 == null) goto LAB_02951cb8;
				pSVar9 = System_String.ToUpperInvariant(pSVar9);
			}
			SunsetCourt_RoleTag.Builtin(&SStack_a0,pSVar9);
			UStack_b0.r = SStack_a0.from.r;
			UStack_b0.g = SStack_a0.from.g;
			uStack_c0 = SStack_a0.from._8_8_;
		}
		LAB_02951948:
		pTVar17 = this.tagTitleText;
		if (pTVar17 != null) {
			(*(code *)(pTVar17.klass.vtable)._63_get_text.method) (pTVar17,pSVar9,(pTVar17.klass.vtable)._64_set_text.methodPtr);
			pTVar17 = this.tagTitleText;
			if (pTVar17 != null) {
				(*(code *)(pTVar17.klass.vtable)._22_get_color.method) (UStack_b0._0_8_,UStack_b0.g,uStack_c0,SUB84(uStack_c0,4),pTVar17, (pTVar17.klass.vtable)._23_set_color.methodPtr);
				pTVar17 = this.tagStatusText;
				if (pTVar17 != null) {
					ppSVar12 = &"TAG STATUS: ON (VISIBLE TO LOBBY)";
					if (!bVar4) {
						ppSVar12 = &"TAG STATUS: OFF (HIDDEN)";
					}
					(*(code *)(pTVar17.klass.vtable)._63_get_text.method) (pTVar17,*ppSVar12,(pTVar17.klass.vtable)._64_set_text.methodPtr);
					pTVar17 = this.tagStatusText;
					if (pTVar17 != null) {
						uVar23 = 0x3f75c28f;
						uVar24 = 0x3f47ae14;
						uVar21 = 0x3e99999a;
						if (!bVar4) {
							uVar21 = 0x3f2e147b;
						}
						uVar22 = 0x3f0f5c29;
						uVar25 = uVar23;
						if (!bVar4) {
							uVar22 = uVar24;
							uVar25 = 0x3f3851ec;
						}
						(*(code *)(pTVar17.klass.vtable)._22_get_color.method) (uVar21,uVar25,uVar22,0x3f800000,pTVar17, (pTVar17.klass.vtable)._23_set_color.methodPtr);
						bVar5 = UnityEngine_Object.op_Inequality(this.tagBtnLabel,null);
						pMVar13 = extraout_x1_06;
						if (bVar5) {
							pTVar17 = this.tagBtnLabel;
							if (pTVar17 == null) goto LAB_02951cb8;
							ppSVar12 = &"TURN TAG OFF";
							if (!bVar4) {
								ppSVar12 = &"TURN TAG ON";
							}
							(*(code *)(pTVar17.klass.vtable)._63_get_text.method) (pTVar17,*ppSVar12,(pTVar17.klass.vtable)._64_set_text.methodPtr);
							pMVar13 = extraout_x1_07;
						}
						if (bVar4) {
							uVar25 = 0x3f000000;
							uVar26 = 0x3e3851ec;
							uVar22 = 0x3e6147ae;
							uVar24 = 0x3e75c28f;
							uVar21 = 0x3f570a3d;
						}
						else {
							uVar26 = 0x3ee66666;
							uVar23 = 0x3ef5c28f;
							uVar25 = 0x3f0a3d71;
							uVar22 = 0x3ed70a3d;
							uVar21 = 0x3e0f5c29;
						}
						c.g = (float)uVar24;
						c.r = (float)uVar21;
						c.a = 1.0;
						c.b = (float)uVar22;
						SunsetCourt_StaffRoom.SetMatColor(this.tagBtnMat,c,0.65,pMVar13);
						c_00.g = (float)uVar23;
						c_00.r = (float)uVar26;
						c_00.a = 1.0;
						c_00.b = (float)uVar25;
						SunsetCourt_StaffRoom.SetMatColor(this.tagLedMat,c_00,1.4,method_00);
						bVar4 = UnityEngine_Object.op_Inequality(this.cycleBtnTransform, 0x0);
						if (!bVar4) {
							return;
						}
						if (bVar6) {
							if (tags == null) goto LAB_02951cb8;
							bVar6 = 1 < (int)tags.Length;
						}
						else {
							bVar6 = false;
						}
						if ((this.cycleBtnTransform != null) && (pUVar10 = UnityEngine_Component.get_gameObject(this.cycleBtnTransform), pUVar10 != null))
						{
							UnityEngine_GameObject.SetActive(pUVar10,bVar6);
							bVar4 = UnityEngine_Object.op_Inequality(this.cycleBtnLabel, 0x0);
							if (!bVar4) {
								return;
							}
							if ((this.cycleBtnLabel != null) && (pUVar10 = UnityEngine_Component.get_gameObject(this.cycleBtnLabel), pUVar10 != null)) {
								UnityEngine_GameObject.SetActive(pUVar10,bVar6);
								if (!bVar6) {
									return;
								}
								if (tags != null) {
									pTVar17 = this.cycleBtnLabel;
									uStack_74 = (undefined4)tags.Length;
									pSVar9 = System_Int32.ToString((int)&uStack_74);
									pSVar9 = System_String.Concat("SWITCH TAG (",pSVar9," ASSIGNED)");
									if (pTVar17 != null) {
										(*(code *)(pTVar17.klass.vtable)._63_get_text.method) (pTVar17,pSVar9,(pTVar17.klass.vtable)._64_set_text.methodPtr);
										return;
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_02951cb8:
		ThrowNullReferenceException();
	}

	private void OnDestroy()
	{
		int iVar1;
		bool bVar2;
		int iVar3;
		int iVar4;
		System_Collections_Generic_List_Object__o *__this_00;
		UnityEngine_Object_o *pUVar5;
		UnityEngine_Object_array *pUVar6;
		System_IndexOutOfRangeException_o *__this_01;
		System_String_o **ppSVar7;
		System_String_o *message;
		undefined8 uVar8;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		Il2CppClass *x;

		if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_StaffRoom_TypeInfo,method);
			method = extraout_x1_00;
		}
		if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_StaffRoom_TypeInfo,method);
			method = extraout_x1_02;
		}
		x = SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(x,this);
		if (bVar2) {
			if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets.interfaceType = 0x0;
			func_0x02614f88(SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets,0);
		}
		bVar2 = UnityEngine_Object.op_Inequality(this.view,null);
		if ((bVar2) && (0.0 < this.viewFar)) {
			if (this.view == null) goto LAB_029522e4;
			UnityEngine_Camera.set_farClipPlane(this.view,this.viewFar);
		}
		__this_00 = this.ownedAssets;
		if (__this_00 != null) {
			iVar4 = 0;
			do {
				iVar1 = __this_00._size;
				if (iVar1 <= iVar4) {
					__this_00._size = 0;
					__this_00._version = __this_00._version + 1;
					if (iVar1 < 1) {
						return;
					}
					pUVar6 = __this_00._items;
					if (pUVar6 == null) {
						func_0x02614fe8(&System_ArgumentNullException_TypeInfo,0,iVar1,0);
						__this_01 = func_0x02615454();
						uVar8 = func_0x02614fe8(&"array");
						FUN_048761ac(__this_01,uVar8,0);
					}
					else {
						if (iVar1 < 0) {
							func_0x02614fe8(&System_IndexOutOfRangeException_TypeInfo,0,iVar1,0);
							__this_01 = func_0x02615454();
							ppSVar7 = &"length < 0";
						}
						else {
							iVar4 = func_0x02624654(pUVar6,0);
							if (iVar4 < 1) {
								if (-iVar4 <= (int)pUVar6.Length - iVar1) {
									iVar3 = func_0x05c33e10((pUVar6.obj).klass);
									memset((UnityEngine_Object_o **)((long)pUVar6.m_Items + (long)iVar3 * (long)-iVar4),0,(long)(iVar3 * iVar1));
									return;
								}
								func_0x02614fe8(&System_IndexOutOfRangeException_TypeInfo);
								__this_01 = func_0x02615454();
								ppSVar7 = &"index + length > size";
							}
							else {
								func_0x02614fe8(&System_IndexOutOfRangeException_TypeInfo);
								__this_01 = func_0x02615454();
								ppSVar7 = &"index < lower bound";
							}
						}
						message = func_0x02614fe8(ppSVar7);
						System_IndexOutOfRangeException.ctor(__this_01,message);
					}
					uVar8 = func_0x02614fe8(&Method_System_Array_Clear__);
					FUN_02615078(__this_01,uVar8);
				}
				pUVar5 =  System_Collections_Generic_List<__Canon>.get_Item(__this_00,iVar4, 0x0);
				bVar2 = UnityEngine_Object.op_Inequality(pUVar5,null);
				if (bVar2) {
					if (this.ownedAssets == null) break;
					pUVar5 =  System_Collections_Generic_List<__Canon>.get_Item(this.ownedAssets,iVar4, 0x0);
					UnityEngine_Object.Destroy(pUVar5);
				}
				__this_00 = this.ownedAssets;
				iVar4 = iVar4 + 1;
			} while (__this_00 != null);
		}
		LAB_029522e4:
		ThrowNullReferenceException();
	}

	private void BuildExteriorDoor()
	{
		UnityEngine_Color_o col;
		UnityEngine_Color_o col_00;
		UnityEngine_Color_o col_01;
		int iVar1;
		undefined4 uVar2;
		UnityEngine_Vector3_c *pUVar3;
		bool bVar4;
		UnityEngine_Object_o *x;
		SunsetCourt_StaffRoom_c *method_00;
		UnityEngine_GameObject_o *pUVar5;
		UnityEngine_Transform_o *pUVar6;
		UnityEngine_Material_o *mat;
		UnityEngine_Material_o *mat_00;
		UnityEngine_Material_o *mat_01;
		UnityEngine_Material_o *mat_02;
		UnityEngine_Material_o *mat_03;
		UnityEngine_Material_o *mat_04;
		UnityEngine_Material_o *pUVar7;
		SunsetCourt_StaffRoom_o *pSVar8;
		UnityEngine_BoxCollider_o *pUVar9;
		TMPro_TextMeshPro_o *pTVar10;
		UnityEngine_Renderer_o *pUVar11;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *in_x5;
		Il2CppRuntimeInterfaceOffsetPair *pIVar12;
		ulong uVar13;
		void *pvVar14;
		ulong *puVar15;
		TMPro_TextMeshPro_o **ppTVar16;
		UnityEngine_Transform_o **ppUVar17;
		UnityEngine_Transform_o *__this_00;
		ulong uVar18;
		float fVar19;
		ulong uVar20;
		float fVar21;
		float x_00;
		UnityEngine_Vector3_o UVar22;
		UnityEngine_Vector3_o localPos;
		UnityEngine_Vector3_o localPos_00;
		UnityEngine_Vector3_o localPos_01;
		UnityEngine_Vector3_o localPos_02;
		UnityEngine_Vector3_o localPos_03;
		UnityEngine_Vector3_o localPos_04;
		UnityEngine_Vector3_o localPos_05;
		UnityEngine_Vector3_o localPos_06;
		UnityEngine_Vector3_o localPos_07;
		UnityEngine_Vector3_o size;
		UnityEngine_Vector3_o size_00;
		UnityEngine_Vector3_o size_01;
		UnityEngine_Vector3_o size_02;
		UnityEngine_Vector3_o size_03;
		UnityEngine_Vector3_o size_04;
		UnityEngine_Vector3_o size_05;
		UnityEngine_Vector3_o size_06;
		UnityEngine_Vector3_o size_07;
		UnityEngine_Vector3_o size_08;
		UnityEngine_Vector3_o size_09;
		UnityEngine_Vector3_o size_10;
		UnityEngine_Vector3_o size_11;
		UnityEngine_Vector3_o size_12;
		UnityEngine_Vector3_o size_13;
		UnityEngine_Vector3_o size_14;
		UnityEngine_Vector3_o size_15;
		UnityEngine_Vector3_o size_16;
		UnityEngine_Color_o c;
		UnityEngine_Color_o c_00;
		UnityEngine_Color_o c_01;
		UnityEngine_Color_o c_02;
		UnityEngine_Color_o c_03;
		UnityEngine_Color_o c_04;
		UnityEngine_Color_o c_05;
		UnityEngine_Quaternion_o UVar23;
		UnityEngine_Vector3_o UStack_b0;

		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		x =  UnityEngine_Object.FindAnyObjectByType<__Canon>( Method_UnityEngine_Object_FindAnyObjectByType<PlayAreaBoundary>__);
		bVar4 = UnityEngine_Object.op_Inequality(x,null);
		x_00 = 8.2;
		fVar21 = -18.32;
		if (bVar4) {
			if (x == null) goto LAB_0295111c;
			pvVar14 = x[1].monitor;
			if ((pvVar14 != (void *)0x0) && (2 < (int)*(ulong *)((long)pvVar14 + 0x18))) {
				uVar13 = *(ulong *)((long)pvVar14 + 0x18) & 0xffffffff;
				uVar18 = 0x7f7fffffff7fffff;
				puVar15 = (ulong *)((long)pvVar14 + 0x20);
				do {
					uVar20 = *puVar15;
					uVar13 = uVar13 - 1;
					uVar18 = uVar18 ^ (uVar18 ^ uVar20) & CONCAT44(-(uint)((float)(uVar20 >> 0x20) < (float)(uVar18 >> 0x20)), -(uint)((float)uVar18 < (float)uVar20));
					puVar15 = puVar15 + 1;
				} while (uVar13 != 0);
				fVar19 = (float)uVar18 + -2.35;
				fVar21 = (float)(uVar18 >> 0x20) + 0.18;
				x_00 = 5.2;
				if ((5.2 <= fVar19) && (x_00 = 8.2, fVar19 <= 8.2)) {
					x_00 = fVar19;
				}
			}
		}
		method_00 = SunsetCourt_StaffRoom_TypeInfo;
		if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		fVar19 = SunsetCourt_StaffRoom.FindFloorY(x_00,fVar21 + 0.6,method_00);
		pUVar5 = func_0x02615454(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(pUVar5,"StaffOnlyDoor");
		if (pUVar5 != null) {
			pUVar6 = UnityEngine_GameObject.get_transform(pUVar5);
			ppUVar17 = &this.extRoot;
			*ppUVar17 = pUVar6;
			func_0x02614f88(ppUVar17,pUVar6);
			__this_00 = *ppUVar17;
			pUVar6 = UnityEngine_Component.get_transform(this);
			if (__this_00 != null) {
				method_02 = 0x0;
				UnityEngine_Transform.SetParent(__this_00,pUVar6,false);
				if (*ppUVar17 != null) {
					UVar22.y = fVar19;
					UVar22.x = x_00;
					UVar22.z = fVar21;
					UnityEngine_Transform.set_position(*ppUVar17,UVar22);
					if (*ppUVar17 != null) {
						UnityEngine_Transform.set_rotation(*ppUVar17, *UnityEngine_Quaternion_TypeInfo.interfaceOffsets);
						if (*ppUVar17 != null) {
							UVar22 = UnityEngine_Transform.get_position(*ppUVar17);
							pUVar3 = UnityEngine_Vector3_TypeInfo;
							(this.extReturnFloor).x = UVar22.x + 0.0;
							(this.extReturnFloor).y = UVar22.y + 0.02;
							(this.extReturnFloor).z = UVar22.z + 1.55;
							pIVar12 = pUVar3.interfaceOffsets;
							iVar1 = pIVar12[4].offset;
							uVar2 = *(undefined4 *)&pIVar12[4].field_0xc;
							(this.extReturnFace).z = *(float *)&pIVar12[5].interfaceType;
							(this.extReturnFace).x = (float)iVar1;
							(this.extReturnFace).y = (float)uVar2;
							c.b = 0.15;
							c.a = 1.0;
							c.r = 0.11;
							c.g = 0.12;
							mat = SunsetCourt_StaffRoom.MakeMat(this,c,0.55,0.45,0x0,method_02);
							c_00.b = 0.23;
							c_00.a = 1.0;
							c_00.r = 0.17;
							c_00.g = 0.19;
							mat_00 = SunsetCourt_StaffRoom.MakeMat(this,c_00,0.65,0.4,0x0,method_02);
							c_01.b = 0.18;
							c_01.a = 1.0;
							c_01.r = 0.86;
							c_01.g = 0.64;
							mat_01 = SunsetCourt_StaffRoom.MakeMat(this,c_01,0.6,0.55,0x0,method_02);
							c_02.b = 0.82;
							c_02.a = 1.0;
							c_02.r = 0.76;
							c_02.g = 0.78;
							mat_02 = SunsetCourt_StaffRoom.MakeMat(this,c_02,0.85,0.72,0x0,method_02);
							c_03.b = 0.05;
							c_03.a = 1.0;
							c_03.r = 0.03;
							c_03.g = 0.04;
							mat_03 = SunsetCourt_StaffRoom.MakeMat(this,c_03,0.0,0.1,0x0,method_02);
							c_04.b = 0.09;
							c_04.a = 1.0;
							c_04.r = 0.06;
							c_04.g = 0.07;
							mat_04 = SunsetCourt_StaffRoom.MakeMat(this,c_04,0.25,0.35,0x0,method_02);
							c_05.b = 0.16;
							c_05.a = 1.0;
							c_05.r = 0.95;
							c_05.g = 0.18;
							pUVar7 = SunsetCourt_StaffRoom.MakeEmissiveMat(this,c_05,method_01);
							this.extLedMat = pUVar7;
							pSVar8 = func_0x02614f88(&this.extLedMat,pUVar7);
							localPos.z = -0.06;
							localPos.x = 0.0;
							localPos.y = 1.25;
							size.z = 0.08;
							size.x = 1.88;
							size.y = 2.52;
							pSVar8 =  SunsetCourt_StaffRoom.Box(pSVar8,"BackPlate",this.extRoot,localPos,size,mat_03, true,in_x5);
							localPos_00.z = 0.08;
							localPos_00.x = -0.84;
							localPos_00.y = 1.25;
							size_00.z = 0.3;
							size_00.x = 0.22;
							size_00.y = 2.52;
							pSVar8 =  SunsetCourt_StaffRoom.Box(pSVar8,"LeftJamb",this.extRoot,localPos_00,size_00,mat,true,in_x5);
							localPos_01.z = 0.08;
							localPos_01.x = 0.84;
							localPos_01.y = 1.25;
							size_01.z = 0.3;
							size_01.x = 0.22;
							size_01.y = 2.52;
							pSVar8 =  SunsetCourt_StaffRoom.Box(pSVar8,"RightJamb",this.extRoot,localPos_01,size_01,mat,true,in_x5);
							size_02.z = 0.32;
							size_02.x = 1.9;
							size_02.y = 0.22;
							pSVar8 =  SunsetCourt_StaffRoom.Box(pSVar8,"TopLintel",this.extRoot, (UnityEngine_Vector3_o)(ZEXT812(0x3da3d70a401c28f6) << 0x20),size_02,mat,true,in_x5);
							size_03.z = 0.06;
							size_03.x = 1.92;
							size_03.y = 0.04;
							SunsetCourt_StaffRoom.Box(pSVar8,"TopTrim",this.extRoot, (UnityEngine_Vector3_o)(ZEXT812(0x3e6147ae4023d70a) << 0x20),size_03,mat_01, false,in_x5);
							pUVar5 = func_0x02615454(UnityEngine_GameObject_TypeInfo);
							UnityEngine_GameObject.ctor(pUVar5,"DoorSlab");
							if ((pUVar5 != null) && (pUVar6 = UnityEngine_GameObject.get_transform(pUVar5), pUVar6 != null)) {
								UnityEngine_Transform.SetParent(pUVar6,this.extRoot,false);
								*(undefined8 *)&(this.extDoorClosedLocal).z = 0xbfb0a3d73d75c28f;
								(this.extDoorClosedLocal).x = 0.0;
								(this.extDoorClosedLocal).y = 1.17;
								(this.extDoorOpenLocal).y = 1.17;
								(this.extDoorOpenLocal).z = 0.06;
								pUVar6 = UnityEngine_GameObject.get_transform(pUVar5);
								if (pUVar6 != null) {
									UnityEngine_Transform.set_localPosition(pUVar6,this.extDoorClosedLocal);
									pUVar6 = UnityEngine_GameObject.get_transform(pUVar5);
									ppUVar17 = &this.extDoorSlab;
									*ppUVar17 = pUVar6;
									pSVar8 = func_0x02614f88(ppUVar17,pUVar6);
									size_04.z = 0.1;
									size_04.x = 1.48;
									size_04.y = 2.3;
									pUVar5 = SunsetCourt_StaffRoom.Box(pSVar8,"Panel",*ppUVar17, * UnityEngine_Vector3_TypeInfo.interfaceOffsets,size_04,mat_00, true,in_x5);
									if (pUVar5 != null) {
										pUVar9 =  UnityEngine_GameObject.GetComponent<__Canon>(pUVar5, Method_UnityEngine_GameObject_GetComponent<BoxCollider>__);
										this.extDoorCol = pUVar9;
										pSVar8 = func_0x02614f88();
										size_05.z = 0.03;
										size_05.x = 1.36;
										size_05.y = 0.05;
										pSVar8 =  SunsetCourt_StaffRoom.Box(pSVar8,"RibTop",this.extDoorSlab, (UnityEngine_Vector3_o)(ZEXT812(0x3d75c28f3f266666) << 0x20), size_05,mat,false,in_x5);
										size_06.z = 0.03;
										size_06.x = 1.36;
										size_06.y = 0.05;
										pSVar8 =  SunsetCourt_StaffRoom.Box(pSVar8,"RibMid",this.extDoorSlab, (UnityEngine_Vector3_o)(ZEXT812(0x3d75c28fbe19999a) << 0x20), size_06,mat,false,in_x5);
										size_07.z = 0.03;
										size_07.x = 1.36;
										size_07.y = 0.08;
										pSVar8 =  SunsetCourt_StaffRoom.Box(pSVar8,"RibBot",this.extDoorSlab, (UnityEngine_Vector3_o)(ZEXT812(0x3d75c28fbf51eb85) << 0x20), size_07,mat,false,in_x5);
										localPos_02.z = 0.1;
										localPos_02.x = 0.1;
										localPos_02.y = -0.05;
										size_08.z = 0.06;
										size_08.x = 0.74;
										size_08.y = 0.07;
										pSVar8 =  SunsetCourt_StaffRoom.Box(pSVar8,"PushBar",this.extDoorSlab,localPos_02, size_08,mat_02,false,in_x5);
										localPos_03.z = 0.07;
										localPos_03.x = -0.24;
										localPos_03.y = -0.05;
										size_09.z = 0.05;
										size_09.x = 0.06;
										size_09.y = 0.1;
										pSVar8 =  SunsetCourt_StaffRoom.Box(pSVar8,"PushMountL",this.extDoorSlab,localPos_03, size_09,mat,false,in_x5);
										localPos_04.z = 0.07;
										localPos_04.x = 0.44;
										localPos_04.y = -0.05;
										size_10.z = 0.05;
										size_10.x = 0.06;
										size_10.y = 0.1;
										pSVar8 =  SunsetCourt_StaffRoom.Box(pSVar8,"PushMountR",this.extDoorSlab,localPos_04, size_10,mat,false,in_x5);
										size_11.z = 0.02;
										size_11.x = 0.92;
										size_11.y = 0.22;
										SunsetCourt_StaffRoom.Box(pSVar8,"Visor",this.extDoorSlab, (UnityEngine_Vector3_o)(ZEXT812(0x3d6560423ed70a3d) << 0x20),size_11, mat_04,false,in_x5);
										pUVar6 = this.extDoorSlab;
										UStack_b0.z = 0.0;
										UStack_b0.x = 0.0;
										UStack_b0.y = 3.1415927;
										UVar23 = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_b0);
										col.b = 0.98;
										col.a = 1.0;
										col.r = 0.92;
										col.g = 0.94;
										pTVar10 = SunsetCourt_StaffRoom.MakeText(this,"DoorBadge",pUVar6,"AUTHORIZED PERSONNEL", (UnityEngine_Vector3_o)(ZEXT812(0x3d9374bc3ed70a3d) << 0x20), UVar23,0.88,0.18,1.3,col,true,in_x5);
										size_12.z = 0.16;
										size_12.x = 1.96;
										size_12.y = 0.5;
										pSVar8 =  SunsetCourt_StaffRoom.Box(pTVar10,"SignBox", this.extRoot, (UnityEngine_Vector3_o)(ZEXT812(0x3e23d70a40370a3d) << 0x20), size_12,mat_04,false,in_x5);
										size_13.z = 0.03;
										size_13.x = 1.98;
										size_13.y = 0.035;
										pSVar8 =  SunsetCourt_StaffRoom.Box(pSVar8,"SignBorderTop",this.extRoot, (UnityEngine_Vector3_o)(ZEXT812(0x3e75c28f40466666) << 0x20), size_13,mat_01,false,in_x5);
										size_14.z = 0.03;
										size_14.x = 1.98;
										size_14.y = 0.035;
										SunsetCourt_StaffRoom.Box(pSVar8,"SignBorderBot",this.extRoot, (UnityEngine_Vector3_o)(ZEXT812(0x3e75c28f4027ae14) << 0x20),size_14, mat_01,false,in_x5);
										pUVar6 = this.extRoot;
										UStack_b0.x = 0.0;
										UStack_b0.y = 3.1415927;
										UStack_b0.z = 0.0;
										UVar23 = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_b0);
										col_00.b = 0.22;
										col_00.a = 1.0;
										col_00.r = 1.0;
										col_00.g = 0.8;
										pTVar10 = SunsetCourt_StaffRoom.MakeText(this,"StaffOnlySign",pUVar6,"STAFF ONLY", (UnityEngine_Vector3_o)(ZEXT812(0x3e828f5c40370a3d) << 0x20), UVar23,1.88,0.42,3.4,col_00,true,in_x5);
										localPos_05.z = 0.25;
										localPos_05.x = 0.84;
										localPos_05.y = 1.24;
										size_15.z = 0.08;
										size_15.x = 0.24;
										size_15.y = 0.36;
										pSVar8 =  SunsetCourt_StaffRoom.Box(pTVar10,"ScannerBody", this.extRoot,localPos_05,size_15,mat_04,false,in_x5);
										localPos_06.z = 0.295;
										localPos_06.x = 0.84;
										localPos_06.y = 1.36;
										size_16.z = 0.02;
										size_16.x = 0.18;
										size_16.y = 0.055;
										pUVar5 = SunsetCourt_StaffRoom.Box(pSVar8,"ScannerLed",this.extRoot,localPos_06, size_16,this.extLedMat,false,in_x5);
										if (pUVar5 != null) {
											pUVar11 =  UnityEngine_GameObject.GetComponent<__Canon>(pUVar5, Method_UnityEngine_GameObject_GetComponent<Renderer>__);
											this.extLedRend = pUVar11;
											func_0x02614f88();
											pUVar6 = this.extRoot;
											UStack_b0.x = 0.0;
											UStack_b0.y = 3.1415927;
											UStack_b0.z = 0.0;
											UVar23 = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_b0);
											col_01.b = 0.34;
											col_01.a = 1.0;
											col_01.r = 1.0;
											col_01.g = 0.38;
											localPos_07.z = 0.298;
											localPos_07.x = 0.84;
											localPos_07.y = 1.19;
											pTVar10 = SunsetCourt_StaffRoom.MakeText(this,"ScannerStatus",pUVar6,"LOCKED\nSTAFF ONLY", localPos_07,UVar23,0.22,0.22,0.42,col_01,true,in_x5);
											ppTVar16 = &this.extStatusText;
											*ppTVar16 = pTVar10;
											func_0x02614f88(ppTVar16,pTVar10);
											if (*ppTVar16 != null) {
												TMPro_TMP_Text.set_textWrappingMode(*ppTVar16,1);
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
		LAB_0295111c:
		ThrowNullReferenceException();
	}

	private static float FindFloorY(float x, float z)
	{
		UnityEngine_Vector3_o direction;
		bool bVar1;
		UnityEngine_Vector3_o origin;
		UnityEngine_RaycastHit_o UStack_70;

		UStack_70.m_FaceID = 0;
		UStack_70.m_Distance = 0.0;
		UStack_70.m_Normal.y = 0.0;
		UStack_70.m_Normal.z = 0.0;
		UStack_70.m_Collider.m_rawData = 0;
		UStack_70.m_UV.x = 0.0;
		UStack_70.m_UV.y = 0.0;
		UStack_70.m_Point.z = 0.0;
		UStack_70.m_Normal.x = 0.0;
		UStack_70.m_Point.x = 0.0;
		UStack_70.m_Point.y = 0.0;
		direction = * ((long)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[2].interfaceType + 4);
		if (*(int *)&UnityEngine_Physics_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		origin.y = 4.0;
		origin.x = x;
		origin.z = z;
		bVar1 = UnityEngine_Physics.Raycast(origin,direction,&UStack_70,10.0,-5,1);
		if (!bVar1) {
			UStack_70.m_Point.y = 0.0;
		}
		return UStack_70.m_Point.y;
	}

	private void BuildInteriorRoom()
	{
		UnityEngine_Color_o col;
		bool bVar1;
		UnityEngine_GameObject_o *pUVar2;
		UnityEngine_Transform_o *pUVar3;
		UnityEngine_Object_o *x;
		SunsetCourt_StaffLounge_o *pSVar4;
		SunsetCourt_StaffRoom_o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *pMVar5;
		MethodInfo *in_x5;
		UnityEngine_Transform_o **ppUVar6;
		SunsetCourt_StaffLounge_o **ppSVar7;
		long lVar8;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Color_o c;
		UnityEngine_Quaternion_o localRot;
		UnityEngine_Vector3_o localPos;
		UnityEngine_Vector3_o localPos_00;
		UnityEngine_Vector3_o localPos_01;
		UnityEngine_Vector3_o UVar9;
		UnityEngine_Vector3_o size;
		UnityEngine_Color_o c_00;
		UnityEngine_Color_o c_01;
		UnityEngine_Color_o c_02;
		UnityEngine_Color_o c_03;

		pUVar2 = func_0x02615454(UnityEngine_GameObject_TypeInfo,method);
		UnityEngine_GameObject.ctor(pUVar2,"StaffRoomInterior");
		if (pUVar2 != null) {
			pUVar3 = UnityEngine_GameObject.get_transform(pUVar2);
			ppUVar6 = &this.intRoot;
			*ppUVar6 = pUVar3;
			func_0x02614f88(ppUVar6,pUVar3);
			__this_01 = *ppUVar6;
			pUVar3 = UnityEngine_Component.get_transform(this);
			if (__this_01 != null) {
				UnityEngine_Transform.SetParent(__this_01,pUVar3,false);
				pUVar3 = *ppUVar6;
				if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				if (pUVar3 != null) {
					UnityEngine_Transform.set_position(pUVar3,* &SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets.field_0xc);
					x =  UnityEngine_Resources.Load<__Canon>("StaffLounge/StaffLounge", Method_UnityEngine_Resources_Load<GameObject>__);
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088(UnityEngine_Object_TypeInfo);
					}
					bVar1 = UnityEngine_Object.op_Equality(x,null);
					if (bVar1) {
						if (*(int *)&UnityEngine_Debug_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						UnityEngine_Debug.LogError("[StaffRoom] Resources/StaffLounge/StaffLounge is missing: run Courtwork > Staff Lounge > Rebuild Prefab.");
						if ((*ppUVar6 != null) && (pUVar2 = UnityEngine_Component.get_gameObject(*ppUVar6), pUVar2 != null)) {
							if (pUVar2 == null) {
								ThrowNullReferenceException(0,0,0);
							}
							lVar8 = pUVar2.m_CachedPtr;
							if (lVar8 == 0) {
								FUN_05931ee8(pUVar2,0);
							}
							if (pcRam00000000063b9c08 == (code *)0x0) {
								pcRam00000000063b9c08 = (code *)func_0x02614fa0(&UNK_0119c57f /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667143} */);
							}
							(*pcRam00000000063b9c08)(lVar8,0);
							return;
						}
					}
					else {
						pMVar5 = 0x0;
						pUVar2 =  UnityEngine_Object.Instantiate<__Canon>(x,*ppUVar6,false,  Method_UnityEngine_Object_Instantiate<GameObject>__);
						if (pUVar2 != null) {
							pSVar4 =  UnityEngine_GameObject.GetComponent<__Canon>(pUVar2, Method_UnityEngine_GameObject_GetComponent<StaffLounge>__);
							ppSVar7 = &this.lounge;
							*ppSVar7 = pSVar4;
							func_0x02614f88(ppSVar7,pSVar4);
							if (*ppSVar7 != null) {
								SunsetCourt_StaffLounge.Apply(*ppSVar7);
								UVar9.z = -5.4;
								UVar9.x = -1.2;
								UVar9.y = 2.2;
								c_00.b = 0.84;
								c_00.a = 1.0;
								c_00.r = 1.0;
								c_00.g = 0.93;
								SunsetCourt_StaffRoom.AddPointLight("LightArmory",this.intRoot,UVar9,c_00,2.4,5.0,pMVar5);
								localPos.z = -5.5;
								localPos.x = 1.4;
								localPos.y = 2.2;
								c_01.b = 0.66;
								c_01.a = 1.0;
								c_01.r = 1.0;
								c_01.g = 0.85;
								SunsetCourt_StaffRoom.AddPointLight("LightConsole",this.intRoot,localPos,c_01,1.8,4.5,pMVar5);
								localPos_00.z = 0.4;
								localPos_00.x = -0.4;
								localPos_00.y = 2.2;
								c_02.b = 0.62;
								c_02.a = 1.0;
								c_02.r = 1.0;
								c_02.g = 0.82;
								SunsetCourt_StaffRoom.AddPointLight("LightLounge",this.intRoot,localPos_00,c_02,2.0,8.0,pMVar5);
								localPos_01.z = 5.2;
								localPos_01.x = -1.1;
								localPos_01.y = 2.15;
								c_03.b = 0.58;
								c_03.a = 1.0;
								c_03.r = 1.0;
								c_03.g = 0.8;
								SunsetCourt_StaffRoom.AddPointLight("LightBar",this.intRoot,localPos_01,c_03,1.6,6.0,pMVar5);
								SunsetCourt_StaffRoom.BuildGunWall(this,-2.8,method_00);
								SunsetCourt_StaffRoom.BuildTagConsole(this,2.8,method_01);
								SunsetCourt_StaffRoom.BuildTargetBoard(this,-7.35,method_02);
								if (this.lounge != null) {
									ppUVar6 = &this.exitDoorSlab;
									*ppUVar6 = this.lounge.exitSlab;
									func_0x02614f88(ppUVar6);
									pUVar3 = *ppUVar6;
									if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
										func_0x02615088();
									}
									bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
									if (bVar1) {
										if (*ppUVar6 == null) goto LAB_02954714;
										UVar9 = UnityEngine_Transform.get_localPosition(*ppUVar6);
										(this.exitClosedLocal).x = UVar9.x;
										(this.exitClosedLocal).y = UVar9.y;
										(this.exitClosedLocal).z = UVar9.z;
										(this.exitOpenLocal).x = UVar9.x + 1.36;
										(this.exitOpenLocal).y = UVar9.y + 0.0;
										(this.exitOpenLocal).z = UVar9.z + 0.0;
									}
									pUVar2 =  func_0x02615454(UnityEngine_GameObject_TypeInfo);
									UnityEngine_GameObject.ctor(pUVar2,"ExitSign");
									if ((pUVar2 != null) && (pUVar3 = UnityEngine_GameObject.get_transform(pUVar2), pUVar3 != null)) {
										pMVar5 = 0x0;
										UnityEngine_Transform.SetParent(pUVar3,this.intRoot,false);
										UnityEngine_Transform.set_localPosition(pUVar3,(UnityEngine_Vector3_o)(ZEXT412(0xc0eb3333) << 0x40));
										c.b = 0.04;
										c.a = 1.0;
										c.r = 0.07;
										c.g = 0.05;
										__this_00 =  SunsetCourt_StaffRoom.MakeMat(this,c,0.2,0.45,0x0,pMVar5);
										size.z = 0.04;
										size.x = 1.1;
										size.y = 0.19;
										SunsetCourt_StaffRoom.Box(__this_00,"ExitSignBar",pUVar3, (UnityEngine_Vector3_o)(ZEXT812(0x3cf5c28f40251eb8) << 0x20),size, __this_00,false,in_x5);
										localRot = UnityEngine_Quaternion.Internal_FromEulerRad(&stack0xffffffffffffffb0);
										col.b = 0.45;
										col.a = 1.0;
										col.r = 1.0;
										col.g = 0.8;
										SunsetCourt_StaffRoom.MakeText(this,"ExitSignText",pUVar3,"EXIT TO COURT", (UnityEngine_Vector3_o)(ZEXT812(0x3d65604240251eb8) << 0x20),localRot, 1.02,0.15,1.2,col,true,in_x5);
										return;
									}
								}
		LAB_02954714:
								ThrowNullReferenceException();
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void BuildGunWall(float wallX)
	{
		uint uVar1;
		UnityEngine_Color_o col;
		UnityEngine_Color_o col_00;
		UnityEngine_Color_o col_01;
		UnityEngine_Transform_o *__this_00;
		bool bVar2;
		bool bVar3;
		int iVar4;
		UnityEngine_GameObject_o *pUVar5;
		UnityEngine_Object_o *pUVar6;
		UnityEngine_Transform_o *pUVar7;
		TMPro_TextMeshPro_o *pTVar8;
		SunsetCourt_BlasterSpec_o *pSVar9;
		System_String_o *pSVar10;
		UnityEngine_Transform_o *__this_01;
		SunsetCourt_StaffRoom_o *__this_02;
		SunsetCourt_StaffRoom_RackSlot_o *slot;
		System_Collections_Generic_List_StaffRoom_RackSlot__o *__this_03;
		MethodInfo *extraout_x1;
		UnityEngine_Material_o *pUVar11;
		MethodInfo *method_00;
		MethodInfo *pMVar12;
		MethodInfo *in_x5;
		SunsetCourt_StaffRoom_RackSlot_array *pSVar13;
		int i;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		UnityEngine_Vector3_o localPos;
		UnityEngine_Vector3_o localPos_00;
		UnityEngine_Vector3_o UVar18;
		UnityEngine_Vector3_o localPos_01;
		UnityEngine_Vector3_o localPos_02;
		UnityEngine_Quaternion_o value;
		UnityEngine_Color_o c;
		UnityEngine_Vector3_o size;
		UnityEngine_Transform_o *pUStack_c0;
		UnityEngine_Transform_o *pUStack_b8;
		UnityEngine_Vector3_o UStack_b0;

		pUStack_c0 = 0x0;
		pUVar5 = func_0x02615454(UnityEngine_GameObject_TypeInfo,method);
		UnityEngine_GameObject.ctor(pUVar5,"GunWall");
		if (pUVar5 != null) {
			pUStack_b8 = UnityEngine_GameObject.get_transform(pUVar5);
			func_0x02614f88(&pUStack_b8,pUStack_b8);
			this.gunWall = pUStack_b8;
			func_0x02614f88();
			if ((pUStack_b8 != null) && (UnityEngine_Transform.SetParent(pUStack_b8,this.intRoot,false), pUStack_b8 != null)) {
				UVar18.x = wallX + 0.02;
				UVar18.y = 0.0;
				UVar18.z = -5.35;
				UnityEngine_Transform.set_localPosition(pUStack_b8,UVar18);
				pUVar7 = pUStack_b8;
				UStack_b0.z = 0.0;
				UStack_b0.x = 0.0;
				UStack_b0.y = -1.5707964;
				value = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_b0);
				if (pUVar7 != null) {
					UnityEngine_Transform.set_localRotation(pUVar7,value);
					pUVar6 =  UnityEngine_Resources.Load<__Canon>("Blasters/ArmoryWall", Method_UnityEngine_Resources_Load<GameObject>__);
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Equality(pUVar6,null);
					if (bVar2) {
						if (*(int *)&UnityEngine_Debug_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						UnityEngine_Debug.LogError("[StaffRoom] Resources/Blasters/ArmoryWall is missing: run Courtwork > Build Blaster Prefabs.");
					}
					else {
						pMVar12 = 0x0;
						pUVar5 =  UnityEngine_Object.Instantiate<__Canon>(pUVar6,pUStack_b8,false,  Method_UnityEngine_Object_Instantiate<GameObject>__);
						if (pUVar5 == null) goto LAB_029537e4;
						pUStack_c0 = UnityEngine_GameObject.get_transform(pUVar5);
						func_0x02614f88(&pUStack_c0,pUStack_c0);
						pUVar7 = pUStack_c0;
						if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						pUVar7 = SunsetCourt_StaffRoom.Deep(pUVar7,"Body",pMVar12);
						bVar2 = UnityEngine_Object.op_Inequality(pUVar7,null);
						if (bVar2) {
							if (pUVar7 == null) goto LAB_029537e4;
							pUVar6 =  UnityEngine_Component.GetComponent<__Canon>(pUVar7,  Method_UnityEngine_Component_GetComponent<Renderer>__);
							bVar2 = UnityEngine_Object.op_Inequality(pUVar6,null);
							pUVar11 = 0x0;
							if (bVar2) {
								if (pUVar6 == null) goto LAB_029537e4;
								pUVar11 = UnityEngine_Renderer.get_sharedMaterial(pUVar6);
							}
						}
						else {
							bVar2 = UnityEngine_Object.op_Inequality(0x0,null);
							pUVar11 = 0x0;
							if (bVar2) goto LAB_029537e4;
						}
						this.showcase = pUVar11;
						func_0x02614f88();
						pUVar7 = pUStack_b8;
						fVar17 = -0.1;
						fVar16 = 2.2;
						fVar15 = fVar17;
						fVar14 = (float)SunsetCourt_StaffRoom.<BuildGunWall>g__At_76_0(0,"Title",&pUStack_c0);
						localPos.x = fVar14 + 0.0;
						localPos.y = fVar16 + 0.0;
						localPos.z = fVar15 + -0.004;
						col.b = 1.0;
						col.a = 1.0;
						col.r = 1.0;
						col.g = 1.0;
						SunsetCourt_StaffRoom.MakeText(this,"ArmoryTitle",pUVar7,"STAFF ARMORY",localPos, *UnityEngine_Quaternion_TypeInfo.interfaceOffsets, 1.5,0.13,1.2,col,true,in_x5);
						pUVar7 = pUStack_b8;
						fVar14 = 0.6;
						fVar15 = (float)SunsetCourt_StaffRoom.<BuildGunWall>g__At_76_0(0,"Prompt",&pUStack_c0);
						localPos_00.x = fVar15 + 0.0;
						localPos_00.y = fVar14 + 0.0;
						localPos_00.z = fVar17 + -0.004;
						col_00.b = 0.66;
						col_00.a = 1.0;
						col_00.r = 1.0;
						col_00.g = 0.93;
						pTVar8 = SunsetCourt_StaffRoom.MakeText(this,"GrabPrompt",pUVar7,"SQUEEZE GRIP OR PULL TRIGGER NEAR A BLASTER TO TAKE IT",localPos_00, * UnityEngine_Quaternion_TypeInfo.interfaceOffsets,2.2,0.078,0.72, col_00,true,in_x5);
						this.wallPromptText = pTVar8;
						func_0x02614f88();
						bVar2 = false;
						i = 0;
						if (*(int *)&SunsetCourt_BlasterSpec_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						for (; iVar4 = SunsetCourt_BlasterSpec.get_Count(), i < iVar4; i = i + 1) {
							pSVar9 = SunsetCourt_BlasterSpec.At(i);
							pUVar7 = pUStack_c0;
							if (pSVar9 == null) goto LAB_029537e4;
							pMVar12 = 0x0;
							pSVar10 = System_String.Concat("Slot_",pSVar9.key);
							pUVar7 = SunsetCourt_StaffRoom.Deep(pUVar7,pSVar10,pMVar12);
							bVar3 = UnityEngine_Object.op_Equality(pUVar7,null);
							if (bVar3) {
								pSVar10 = System_String.Concat("[StaffRoom] the armory wall has no Slot_",pSVar9.key);
								if (!bVar2) {
									if (*(int *)&UnityEngine_Debug_TypeInfo.field_0xdc == 0) {
										func_0x02615088();
									}
									bVar2 = true;
								}
								UnityEngine_Debug.LogWarning(pSVar10);
							}
							else {
								pSVar10 = System_String.Concat("GunSlot_",pSVar9.key);
								pUVar5 = func_0x02615454(UnityEngine_GameObject_TypeInfo);
								UnityEngine_GameObject.ctor(pUVar5,pSVar10);
								if ((((pUVar5 == null) || (__this_01 = UnityEngine_GameObject.get_transform(pUVar5), __this_01 == null)) || (UnityEngine_Transform.SetParent(__this_01,pUStack_b8,false), __this_00 = pUStack_b8, pUVar7 == null)) || (UVar18 = UnityEngine_Transform.get_position(pUVar7), __this_00 == null)) goto LAB_029537e4;
								UVar18 = UnityEngine_Transform.InverseTransformPoint(__this_00,UVar18);
								UnityEngine_Transform.set_localPosition(__this_01,UVar18);
								pSVar10 = System_String.Concat("Label_",pSVar9.key);
								UVar18 = UnityEngine_Transform.get_localPosition(__this_01);
								fVar16 = UVar18.z + 0.0;
								fVar14 = UVar18.y + -0.2;
								fVar15 = (float)SunsetCourt_StaffRoom.<BuildGunWall>g__At_76_0(UVar18.x + 0.0,pSVar10,&pUStack_c0);
								pSVar10 = System_String.Concat("Label_",pSVar9.key);
								localPos_01.y = fVar14 + 0.0;
								localPos_01.z = fVar16 + -0.004;
								col_01.b = 1.0;
								col_01.a = 1.0;
								col_01.r = 1.0;
								col_01.g = 1.0;
								localPos_01.x = fVar15 + 0.0;
								SunsetCourt_StaffRoom.MakeText(this,pSVar10,pUStack_b8,pSVar9.title,localPos_01, * UnityEngine_Quaternion_TypeInfo.interfaceOffsets,0.35,0.064,0.62,col_01, true,in_x5);
								pSVar10 = System_String.Concat("HoverGlow_",pSVar9.key);
								pUVar7 = pUStack_b8;
								c.b = 0.84;
								c.a = 1.0;
								c.r = 0.2;
								c.g = 0.96;
								__this_02 =  SunsetCourt_StaffRoom.MakeEmissiveMat(this,c,method_00);
								localPos_02.y = fVar14 + -0.045;
								localPos_02.x = fVar15 + 0.0;
								localPos_02.z = fVar16 + -0.003;
								size.z = 0.008;
								size.x = 0.34;
								size.y = 0.012;
								pUVar5 = SunsetCourt_StaffRoom.Box(__this_02,pSVar10,pUVar7,localPos_02,size, __this_02,false,in_x5);
								if (pUVar5 == null) goto LAB_029537e4;
								pMVar12 = 0x0;
								UnityEngine_GameObject.SetActive(pUVar5,false);
								slot =  func_0x02615454(SunsetCourt_StaffRoom_RackSlot_TypeInfo);
								System_Object.ctor(slot);
								if (slot == null) goto LAB_029537e4;
								slot.spec = pSVar9;
								func_0x02614f88(&slot.spec,pSVar9);
								slot.anchor = __this_01;
								func_0x02614f88(&slot.anchor,__this_01);
								slot.glow = pUVar5;
								func_0x02614f88(&slot.glow,pUVar5);
								SunsetCourt_StaffRoom.SpawnDisplayGun(this,slot,pMVar12);
								pMVar12 = Method_System_Collections_Generic_List<StaffRoom_RackSlot>_Add__;
								__this_03 = this.rack;
								if (__this_03 == null) goto LAB_029537e4;
								pSVar13 = __this_03._items;
								__this_03._version = __this_03._version + 1;
								if (pSVar13 == null) goto LAB_029537e4;
								uVar1 = __this_03._size;
								if (uVar1 < (uint)pSVar13.Length) {
									__this_03._size = uVar1 + 1;
									pSVar13[(int)uVar1] = slot;
									func_0x02614f88(pSVar13.m_Items + (int)uVar1,slot);
								}
								else {
									System_Collections_Generic_List<__Canon>.AddWithResize(__this_03, slot, *(MethodInfo_35D41F4 **)(*(long *)(pMVar12 + 0x38) + 0x58));
								}
							}
						}
					}
					return;
				}
			}
		}
		LAB_029537e4:
		ThrowNullReferenceException();
	}

	private static Transform Deep(Transform t, string n)
	{
		bool bVar1;
		bool bVar2;
		bool bVar3;
		int iVar4;
		int iVar5;
		System_String_o *a;
		UnityEngine_Transform_o *pUVar6;
		MethodInfo *method_00;

		a = UnityEngine_Object.get_name(t);
		bVar2 = System_String.op_Equality(a,n);
		if (!bVar2) {
			iVar4 = UnityEngine_Transform.get_childCount(t);
			if (0 < iVar4) {
				iVar4 = 0;
				bVar1 = false;
				bVar2 = false;
				do {
					method_00 = 0x0;
					pUVar6 = UnityEngine_Transform.GetChild(t,iVar4);
					if (!bVar2) {
						if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar2 = true;
					}
					pUVar6 = SunsetCourt_StaffRoom.Deep(pUVar6,n,method_00);
					if (!bVar1) {
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar1 = true;
					}
					bVar3 = UnityEngine_Object.op_Inequality(pUVar6,null);
					if (bVar3) {
						return pUVar6;
					}
					iVar4 = iVar4 + 1;
					iVar5 = UnityEngine_Transform.get_childCount(t);
				} while (iVar4 < iVar5);
			}
			t = 0x0;
		}
		return t;
	}

	private void SpawnDisplayGun(StaffRoom.RackSlot slot)
	{
		uint uVar1;
		MethodInfo *method_00;
		bool bVar2;
		UnityEngine_Object_o *obj;
		UnityEngine_Transform_o *pUVar3;
		System___Canon_array *pSVar4;
		Il2CppRuntimeInterfaceOffsetPair *pIVar5;
		ulonglong uVar6;
		SunsetCourt_OwnerGunView_o **ppSVar7;
		SunsetCourt_OwnerGunView_o *pSVar8;
		long lVar9;
		float fVar10;
		undefined8 uVar11;
		float fVar12;
		float fVar13;
		float fVar14;
		float fVar15;
		float fVar16;
		float fVar17;
		float fVar19;
		ulong uVar18;
		undefined8 uVar20;
		float fVar21;
		float fVar23;
		ulong uVar22;
		float fVar24;
		float fVar26;
		ulong uVar25;
		undefined8 uVar27;
		float fVar28;
		float fVar29;
		UnityEngine_Vector3_o UVar30;
		UnityEngine_Quaternion_o value;
		UnityEngine_Bounds_o UStack_78;

		if (slot != null) {
			ppSVar7 = &slot.displayView;
			pSVar8 = *ppSVar7;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pSVar8,null);
			if (bVar2) {
				if (*ppSVar7 == null) goto LAB_02954d58;
				obj =  UnityEngine_Component.get_gameObject(*ppSVar7);
				UnityEngine_Object.Destroy(obj);
			}
			if (((slot.spec != null) && (pSVar8 = SunsetCourt_OwnerGunView.Create(slot.spec.id), pSVar8 != null)) && (pUVar3 = UnityEngine_Component.get_transform(pSVar8), pUVar3 != null)) {
				UnityEngine_Transform.SetParent(pUVar3,slot.anchor,false);
				pUVar3 = UnityEngine_Component.get_transform(pSVar8);
				if (pUVar3 != null) {
					UnityEngine_Transform.set_localPosition(pUVar3,*UnityEngine_Vector3_TypeInfo.interfaceOffsets);
					pUVar3 = UnityEngine_Component.get_transform(pSVar8);
					UStack_78.m_Center.z = 0.0;
					UStack_78.m_Center.x = 0.0;
					UStack_78.m_Center.y = -1.5707964;
					value = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_78.m_Center);
					if (pUVar3 != null) {
						UnityEngine_Transform.set_localRotation(pUVar3,value);
						pUVar3 = UnityEngine_Component.get_transform(pSVar8);
						if ((slot.spec != null) && (pUVar3 != null)) {
							fVar12 = 1.3;
							pIVar5 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
							if (slot.spec.id != 0) {
								fVar12 = 1.0;
							}
							UVar30.z = *(float *)((long)&pIVar5[1].interfaceType + 4) * fVar12;
							UVar30.y = *(float *)&pIVar5[1].interfaceType * fVar12;
							UVar30.x = *(float *)&pIVar5.field_0xc * fVar12;
							UnityEngine_Transform.set_localScale(pUVar3,UVar30);
							slot.displayView = pSVar8;
							func_0x02614f88(ppSVar7,pSVar8);
							method_00 = Method_UnityEngine_Component_GetComponentsInChildren<Renderer>__;
							slot.respawnAt = 0.0;
							slot.hoverAmt = 0.0;
							pSVar4 = UnityEngine_Component.GetComponentsInChildren<__Canon>(pSVar8,method_00);
							bVar2 = UnityEngine_Object.op_Inequality(this.showcase,null);
							if (bVar2) {
								if (pSVar4 == null) goto LAB_02954d58;
								uVar6 = pSVar4.Length;
								if (0 < (int)uVar6) {
									lVar9 = 0;
									do {
										if ((uint)uVar6 <= (uint)lVar9) goto LAB_02954d5c;
										if (pSVar4[lVar9] == null) goto LAB_02954d58;
										UnityEngine_Renderer.set_sharedMaterial(pSVar4[lVar9],this.showcase);
										uVar6 = pSVar4.Length;
										lVar9 = lVar9 + 1;
									} while ((int)lVar9 < (int)uVar6);
								}
							}
							else {
								if (pSVar4 == null) goto LAB_02954d58;
								uVar6 = pSVar4.Length;
							}
							if (uVar6 == 0) {
								if (slot.anchor != null) {
									UVar30 = UnityEngine_Transform.get_position(slot.anchor);
									fVar12 = UVar30.z;
									uVar11 = UVar30._0_8_;
									uVar20 = *(undefined8 *)&UnityEngine_Vector3_TypeInfo.interfaceOffsets.field_0xc;
									uVar27._0_4_ = (float)uVar20 * 0.3 * 0.5;
									uVar27._4_4_ = (float)((ulong)uVar20 >> 0x20) * 0.3 * 0.5;
									fVar16 = *(float *)((long)&UnityEngine_Vector3_TypeInfo.interfaceOffsets[1]. interfaceType + 4) * 0.3 * 0.5;
									goto LAB_02954c20;
								}
							}
							else {
								if ((int)uVar6 == 0) {
		LAB_02954d5c:
									ThrowIndexOutOfRangeException();
								}
								if (pSVar4[0] != null) {
									UnityEngine_Renderer.get_bounds(&UStack_78,pSVar4[0]);
									uVar11 = UStack_78.m_Center._0_8_;
									uVar27 = UStack_78.m_Extents._0_8_;
									fVar12 = UStack_78.m_Center.z;
									fVar16 = UStack_78.m_Extents.z;
		LAB_02954c20:
									uVar1 = (uint)pSVar4.Length;
									if (1 < (int)uVar1) {
										lVar9 = 5;
										do {
											if (uVar1 <= (int)lVar9 - 4U) goto LAB_02954d5c;
											if (pSVar4[lVar9 + -4] == null) goto LAB_02954d58;
											UnityEngine_Renderer.get_bounds(&UStack_78,pSVar4[lVar9 + -4]);
											fVar14 = UStack_78.m_Center.z - UStack_78.m_Extents.z;
											fVar10 = UStack_78.m_Center.z + UStack_78.m_Extents.z;
											fVar28 = UStack_78.m_Center.x - UStack_78.m_Extents.x;
											fVar29 = UStack_78.m_Center.y - UStack_78.m_Extents.y;
											fVar17 = UStack_78.m_Center.x + UStack_78.m_Extents.x;
											fVar19 = UStack_78.m_Center.y + UStack_78.m_Extents.y;
											uVar18 = CONCAT44(fVar19,fVar17);
											uVar1 = (uint)pSVar4.Length;
											fVar21 = (float)uVar11 - (float)uVar27;
											fVar23 = SUB84(uVar11,4) - SUB84(uVar27,4);
											uVar22 = CONCAT44(fVar23,fVar21);
											fVar24 = (float)uVar27 + (float)uVar11;
											fVar26 = SUB84(uVar27,4) + SUB84(uVar11,4);
											uVar25 = CONCAT44(fVar26,fVar24);
											lVar9 = lVar9 + 1;
											fVar13 = fVar12 - fVar16;
											if (fVar14 <= fVar12 - fVar16) {
												fVar13 = fVar14;
											}
											fVar15 = fVar16 + fVar12;
											if (fVar16 + fVar12 <= fVar14) {
												fVar15 = fVar14;
											}
											uVar22 = uVar22 ^ (uVar22 ^ CONCAT44(fVar29,fVar28)) & ~CONCAT44(-(uint)(fVar23 < fVar29),-(uint)(fVar21 < fVar28));
											uVar25 = uVar25 ^ (uVar25 ^ CONCAT44(fVar29,fVar28)) & ~CONCAT44(-(uint)(fVar29 < fVar26),-(uint)(fVar28 < fVar24));
											fVar23 = (float)uVar22;
											fVar26 = (float)(uVar22 >> 0x20);
											fVar16 = (fVar15 - fVar13) * 0.5;
											fVar24 = ((float)uVar25 - fVar23) * 0.5;
											fVar28 = ((float)(uVar25 >> 0x20) - fVar26) * 0.5;
											fVar23 = fVar23 + fVar24;
											fVar26 = fVar26 + fVar28;
											fVar12 = (fVar13 + fVar16) - fVar16;
											fVar14 = fVar23 - fVar24;
											fVar21 = fVar26 - fVar28;
											fVar24 = fVar24 + fVar23;
											fVar28 = fVar28 + fVar26;
											fVar16 = fVar16 + fVar13 + fVar16;
											if (fVar10 <= fVar12) {
												fVar12 = fVar10;
											}
											uVar22 = uVar18 ^ (uVar18 ^ CONCAT44(fVar21,fVar14)) & CONCAT44(-(uint)(fVar21 < fVar19),-(uint)(fVar14 < fVar17));
											uVar18 = uVar18 ^ (uVar18 ^ CONCAT44(fVar28,fVar24)) & CONCAT44(-(uint)(fVar19 < fVar28),-(uint)(fVar17 < fVar24));
											if (fVar16 <= fVar10) {
												fVar16 = fVar10;
											}
											fVar13 = (float)uVar22;
											fVar10 = (float)(uVar22 >> 0x20);
											uVar27._0_4_ = ((float)uVar18 - fVar13) * 0.5;
											uVar27._4_4_ = ((float)(uVar18 >> 0x20) - fVar10) * 0.5;
											fVar16 = (fVar16 - fVar12) * 0.5;
											uVar11._0_4_ = fVar13 + (float)uVar27;
											uVar11._4_4_ = fVar10 + uVar27._4_4_;
											fVar12 = fVar12 + fVar16;
										} while ((int)lVar9 + -4 < (int)uVar1);
									}
									(slot.grab).m_Center.x = (float)uVar11;
									(slot.grab).m_Center.y = SUB84(uVar11,4);
									(slot.grab).m_Center.z = fVar12;
									(slot.grab).m_Extents.x = (float)uVar27;
									(slot.grab).m_Extents.y = SUB84(uVar27,4);
									(slot.grab).m_Extents.z = fVar16;
									return;
								}
							}
						}
					}
				}
			}
		}
		LAB_02954d58:
		ThrowNullReferenceException();
	}

	private void BuildTagConsole(float wallX)
	{
		UnityEngine_Color_o col;
		UnityEngine_Color_o col_00;
		UnityEngine_Color_o col_01;
		UnityEngine_Color_o col_02;
		UnityEngine_Color_o col_03;
		UnityEngine_GameObject_o *pUVar1;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Material_o *mat;
		UnityEngine_Material_o *mat_00;
		UnityEngine_Material_o *mat_01;
		UnityEngine_Material_o *pUVar2;
		SunsetCourt_StaffRoom_o *pSVar3;
		TMPro_TextMeshPro_o *pTVar4;
		UnityEngine_Renderer_o *pUVar5;
		UnityEngine_Transform_o *pUVar6;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *in_x5;
		Il2CppRuntimeInterfaceOffsetPair *pIVar7;
		undefined8 uVar8;
		undefined8 uVar9;
		UnityEngine_Quaternion_o value;
		UnityEngine_Color_o c;
		UnityEngine_Color_o c_00;
		UnityEngine_Color_o c_01;
		UnityEngine_Color_o c_02;
		UnityEngine_Color_o c_03;
		UnityEngine_Vector3_o value_00;
		UnityEngine_Vector3_o localPos;
		UnityEngine_Vector3_o size;
		UnityEngine_Vector3_o size_00;
		UnityEngine_Vector3_o size_01;
		UnityEngine_Vector3_o size_02;
		UnityEngine_Vector3_o size_03;
		UnityEngine_Vector3_o size_04;
		UnityEngine_Vector3_o UStack_b0;

		pUVar1 = func_0x02615454(UnityEngine_GameObject_TypeInfo,method);
		UnityEngine_GameObject.ctor(pUVar1,"TagConsole");
		if ((pUVar1 != null) && (__this_00 = UnityEngine_GameObject.get_transform(pUVar1), __this_00 != null)) {
			method_03 = 0x0;
			UnityEngine_Transform.SetParent(__this_00,this.intRoot,false);
			value_00.x = wallX + -0.07;
			value_00.y = 1.66;
			value_00.z = -5.5;
			UnityEngine_Transform.set_localPosition(__this_00,value_00);
			UStack_b0.z = 0.0;
			UStack_b0.x = 0.0;
			UStack_b0.y = 1.5707964;
			value = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_b0);
			UnityEngine_Transform.set_localRotation(__this_00,value);
			c.b = 0.12;
			c.a = 1.0;
			c.r = 0.07;
			c.g = 0.09;
			mat = SunsetCourt_StaffRoom.MakeMat(this,c,0.35,0.45,0x0,method_03);
			method_00 = extraout_x1_00;
			if (*(int *)&SunsetCourt_NameTag_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_NameTag_TypeInfo);
				method_00 = extraout_x1_01;
			}
			uVar9 = *(undefined8 *)&SunsetCourt_NameTag_TypeInfo.interfaceOffsets.field_0xc;
			uVar8 = *(undefined8 *) ((long)&SunsetCourt_NameTag_TypeInfo.interfaceOffsets.interfaceType + 4);
			c_00.r = (float)uVar8 * 1.1;
			c_00.g = (float)((ulong)uVar8 >> 0x20) * 1.1;
			c_00.a = (float)((ulong)uVar9 >> 0x20) * 1.1;
			c_00.b = (float)uVar9 * 1.1;
			mat_00 = SunsetCourt_StaffRoom.MakeEmissiveMat(this,c_00,method_00);
			c_01.b = 0.3;
			c_01.a = 1.0;
			c_01.r = 0.16;
			c_01.g = 0.22;
			mat_01 = SunsetCourt_StaffRoom.MakeMat(this,c_01,0.25,0.4,0x0,method_03);
			c_02.b = 0.42;
			c_02.a = 1.0;
			c_02.r = 0.14;
			c_02.g = 0.78;
			pUVar2 = SunsetCourt_StaffRoom.MakeEmissiveMat(this,c_02,method_01);
			this.tagBtnMat = pUVar2;
			func_0x02614f88(&this.tagBtnMat,pUVar2);
			c_03.b = 0.48;
			c_03.a = 1.0;
			c_03.r = 0.14;
			c_03.g = 0.9;
			pUVar2 = SunsetCourt_StaffRoom.MakeEmissiveMat(this,c_03,method_02);
			this.tagLedMat = pUVar2;
			pSVar3 = func_0x02614f88(&this.tagLedMat,pUVar2);
			size.z = 0.08;
			size.x = 1.56;
			size.y = 1.24;
			pSVar3 =  SunsetCourt_StaffRoom.Box(pSVar3,"Chassis",__this_00, (UnityEngine_Vector3_o)(ZEXT412(0x3ca3d70a) << 0x40),size,mat,true,in_x5);
			size_00.z = 0.02;
			size_00.x = 1.56;
			size_00.y = 0.03;
			pSVar3 =  SunsetCourt_StaffRoom.Box(pSVar3,"TopGlow",__this_00, (UnityEngine_Vector3_o)(ZEXT812(0xbccccccd3f1c28f6) << 0x20),size_00,mat_00, false,in_x5);
			size_01.z = 0.02;
			size_01.x = 1.56;
			size_01.y = 0.03;
			SunsetCourt_StaffRoom.Box(pSVar3,"BotGlow",__this_00, (UnityEngine_Vector3_o)(ZEXT812(0xbccccccdbf1c28f6) << 0x20),size_01,mat_00,false, in_x5);
			pIVar7 = SunsetCourt_NameTag_TypeInfo.interfaceOffsets;
			col.b = (float)(int)((ulong)*(undefined8 *)&pIVar7.offset >> 0x20);
			col._0_8_ = *(undefined8 *)((long)&pIVar7.interfaceType + 4);
			col.a = *(float *)&pIVar7[1].interfaceType;
			SunsetCourt_StaffRoom.MakeText(this,"Header",__this_00,"STAFF TAG CONTROL", (UnityEngine_Vector3_o)(ZEXT812(0xbcf5c28f3eeb851f) << 0x20), *UnityEngine_Quaternion_TypeInfo.interfaceOffsets,1.46, 0.18,1.25,col,true,in_x5);
			col_00.b = 1.0;
			col_00.r = 1.0;
			col_00.g = 1.0;
			col_00.a = 1.0;
			pTVar4 = SunsetCourt_StaffRoom.MakeText(this,"TagName",__this_00,"OFFICIAL MODERATOR", (UnityEngine_Vector3_o)(ZEXT812(0xbcf5c28f3e6b851f) << 0x20), * UnityEngine_Quaternion_TypeInfo.interfaceOffsets,1.44,0.22,1.45,col_00, true,in_x5);
			this.tagTitleText = pTVar4;
			func_0x02614f88(&this.tagTitleText,pTVar4);
			col_01.b = 0.56;
			col_01.r = 0.35;
			col_01.g = 0.96;
			col_01.a = 1.0;
			pTVar4 = SunsetCourt_StaffRoom.MakeText(this,"TagStatus",__this_00,"TAG IS CURRENTLY: ON", (UnityEngine_Vector3_o)(ZEXT812(0xbcf5c28f3cf5c28f) << 0x20), * UnityEngine_Quaternion_TypeInfo.interfaceOffsets,1.44,0.14,0.85,col_01, true,in_x5);
			this.tagStatusText = pTVar4;
			pSVar3 = func_0x02614f88(&this.tagStatusText,pTVar4);
			localPos.z = -0.03;
			localPos.x = -0.62;
			localPos.y = 0.46;
			size_02.z = 0.03;
			size_02.x = 0.06;
			size_02.y = 0.06;
			pUVar1 = SunsetCourt_StaffRoom.Box(pSVar3,"StatusLed",__this_00,localPos,size_02,this.tagLedMat, false,in_x5);
			if (pUVar1 != null) {
				pUVar5 =  UnityEngine_GameObject.GetComponent<__Canon>(pUVar1, Method_UnityEngine_GameObject_GetComponent<Renderer>__);
				this.tagLedRend = pUVar5;
				pSVar3 = func_0x02614f88(&this.tagLedRend,pUVar5);
				size_03.z = 0.08;
				size_03.x = 1.16;
				size_03.y = 0.26;
				pUVar1 = SunsetCourt_StaffRoom.Box(pSVar3,"ToggleTagBtn",__this_00, (UnityEngine_Vector3_o)(ZEXT812(0xbd6147aebe6147ae) << 0x20),size_03, this.tagBtnMat,false,in_x5);
				if (pUVar1 != null) {
					pUVar6 = UnityEngine_GameObject.get_transform(pUVar1);
					this.tagBtnTransform = pUVar6;
					func_0x02614f88(&this.tagBtnTransform,pUVar6);
					pUVar5 =  UnityEngine_GameObject.GetComponent<__Canon>(pUVar1, Method_UnityEngine_GameObject_GetComponent<Renderer>__);
					this.tagBtnRend = pUVar5;
					func_0x02614f88(&this.tagBtnRend,pUVar5);
					col_02.b = 1.0;
					col_02.r = 1.0;
					col_02.g = 1.0;
					col_02.a = 1.0;
					pTVar4 = SunsetCourt_StaffRoom.MakeText(this,"BtnLabel",__this_00,"TURN TAG OFF", (UnityEngine_Vector3_o)(ZEXT812(0xbdd0e560be6147ae) << 0x20), * UnityEngine_Quaternion_TypeInfo.interfaceOffsets,1.08,0.2,1.35,col_02, true,in_x5);
					this.tagBtnLabel = pTVar4;
					pSVar3 = func_0x02614f88(&this.tagBtnLabel,pTVar4);
					size_04.z = 0.06;
					size_04.x = 0.96;
					size_04.y = 0.16;
					pUVar1 = SunsetCourt_StaffRoom.Box(pSVar3,"CycleTagBtn",__this_00, (UnityEngine_Vector3_o)(ZEXT812(0xbd3851ecbef0a3d7) << 0x20),size_04, mat_01,false,in_x5);
					if (pUVar1 != null) {
						pUVar6 = UnityEngine_GameObject.get_transform(pUVar1);
						this.cycleBtnTransform = pUVar6;
						func_0x02614f88(&this.cycleBtnTransform,pUVar6);
						col_03.b = 0.96;
						col_03.r = 0.84;
						col_03.g = 0.9;
						col_03.a = 1.0;
						pTVar4 = SunsetCourt_StaffRoom.MakeText(this,"CycleLabel",__this_00,"SWITCH ASSIGNED TAG", (UnityEngine_Vector3_o)(ZEXT812(0xbda7ef9ebef0a3d7) << 0x20), * UnityEngine_Quaternion_TypeInfo.interfaceOffsets,0.9,0.13,0.78, col_03,true,in_x5);
						this.cycleBtnLabel = pTVar4;
						func_0x02614f88(&this.cycleBtnLabel,pTVar4);
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void BuildTargetBoard(float wallZ)
	{
		UnityEngine_Color_o col;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *__this_01;
		UnityEngine_Material_o *mat;
		UnityEngine_Material_o *mat_00;
		UnityEngine_Material_o *mat_01;
		SunsetCourt_StaffRoom_o *pSVar1;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *in_x5;
		UnityEngine_Vector3_o value;
		UnityEngine_Quaternion_o value_00;
		UnityEngine_Color_o c;
		UnityEngine_Color_o c_00;
		UnityEngine_Color_o c_01;
		UnityEngine_Color_o c_02;
		UnityEngine_Vector3_o size;
		UnityEngine_Vector3_o size_00;
		UnityEngine_Vector3_o size_01;
		UnityEngine_Vector3_o size_02;
		UnityEngine_Vector3_o size_03;
		UnityEngine_Vector3_o size_04;
		UnityEngine_Vector3_o UStack_a0;

		__this_00 = func_0x02615454(UnityEngine_GameObject_TypeInfo,method);
		UnityEngine_GameObject.ctor(__this_00,"StaffTarget");
		if ((__this_00 != null) && (__this_01 = UnityEngine_GameObject.get_transform(__this_00), __this_01 != null)) {
			method_00 = 0x0;
			UnityEngine_Transform.SetParent(__this_01,this.intRoot,false);
			value.z = wallZ + 0.18;
			value.x = -1.75;
			value.y = 1.48;
			UnityEngine_Transform.set_localPosition(__this_01,value);
			UStack_a0.z = 0.0;
			UStack_a0.x = 0.0;
			UStack_a0.y = 3.1415927;
			value_00 = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_a0);
			UnityEngine_Transform.set_localRotation(__this_01,value_00);
			c.b = 0.85;
			c.a = 1.0;
			c.r = 0.92;
			c.g = 0.9;
			mat = SunsetCourt_StaffRoom.MakeMat(this,c,0.02,0.25,0x0,method_00);
			c_00.b = 0.16;
			c_00.a = 1.0;
			c_00.r = 0.86;
			c_00.g = 0.16;
			mat_00 = SunsetCourt_StaffRoom.MakeMat(this,c_00,0.05,0.3,0x0,method_00);
			c_01.b = 0.12;
			c_01.a = 1.0;
			c_01.r = 0.1;
			c_01.g = 0.1;
			mat_01 = SunsetCourt_StaffRoom.MakeMat(this,c_01,0.05,0.3,0x0,method_00);
			c_02.b = 0.16;
			c_02.a = 1.0;
			c_02.r = 0.12;
			c_02.g = 0.13;
			pSVar1 =  SunsetCourt_StaffRoom.MakeMat(this,c_02,0.4,0.35,0x0,method_00);
			size.z = 0.06;
			size.x = 1.25;
			size.y = 1.25;
			pSVar1 =  SunsetCourt_StaffRoom.Box(pSVar1,"TargetBack",__this_01, (UnityEngine_Vector3_o)(ZEXT412(0x3ca3d70a) << 0x40),size, pSVar1,true,in_x5);
			size_00.z = 0.02;
			size_00.x = 1.12;
			size_00.y = 1.12;
			pSVar1 =  SunsetCourt_StaffRoom.Box(pSVar1,"TargetPaper",__this_01, (UnityEngine_Vector3_o)(ZEXT412(0xbc75c28f) << 0x40),size_00,mat,true,in_x5);
			size_01.z = 0.008;
			size_01.x = 0.84;
			size_01.y = 0.84;
			pSVar1 =  SunsetCourt_StaffRoom.Box(pSVar1,"OuterRing",__this_01, (UnityEngine_Vector3_o)(ZEXT412(0xbce56042) << 0x40),size_01,mat_01,false, in_x5);
			size_02.z = 0.008;
			size_02.x = 0.6;
			size_02.y = 0.6;
			pSVar1 =  SunsetCourt_StaffRoom.Box(pSVar1,"MidWhite",__this_01, (UnityEngine_Vector3_o)(ZEXT412(0xbd072b02) << 0x40),size_02,mat,false,in_x5);
			size_03.z = 0.008;
			size_03.x = 0.36;
			size_03.y = 0.36;
			pSVar1 =  SunsetCourt_StaffRoom.Box(pSVar1,"InnerRed",__this_01, (UnityEngine_Vector3_o)(ZEXT412(0xbd1ba5e3) << 0x40),size_03,mat_00,false, in_x5);
			size_04.z = 0.008;
			size_04.x = 0.14;
			size_04.y = 0.14;
			SunsetCourt_StaffRoom.Box(pSVar1,"Bullseye",__this_01, (UnityEngine_Vector3_o)(ZEXT412(0xbd3020c5) << 0x40),size_04,mat_01,false,in_x5);
			col.b = 0.95;
			col.a = 1.0;
			col.r = 0.88;
			col.g = 0.9;
			SunsetCourt_StaffRoom.MakeText(this,"TargetTitle",__this_01,"TEST RANGE", (UnityEngine_Vector3_o)(ZEXT812(0xbcf5c28f3f47ae14) << 0x20), *UnityEngine_Quaternion_TypeInfo.interfaceOffsets,1.25, 0.2,1.3,col,true,in_x5);
			return;
		}
		ThrowNullReferenceException();
	}

	private void BuildExitDoor(float wallZ)
	{
		undefined1 auVar1 [12];
		UnityEngine_Color_o col;
		bool bVar2;
		UnityEngine_GameObject_o *__this_00;
		SunsetCourt_StaffRoom_o *__this_01;
		MethodInfo *method_00;
		MethodInfo *in_x5;
		UnityEngine_Transform_o **ppUVar3;
		UnityEngine_Transform_o *pUVar4;
		UnityEngine_Color_o c;
		UnityEngine_Quaternion_o localRot;
		UnityEngine_Vector3_o UVar5;
		UnityEngine_Vector3_o UStack_50;

		if (this.lounge != null) {
			ppUVar3 = &this.exitDoorSlab;
			*ppUVar3 = this.lounge.exitSlab;
			func_0x02614f88(ppUVar3);
			pUVar4 = *ppUVar3;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar2 = UnityEngine_Object.op_Inequality(pUVar4,null);
			if (bVar2) {
				if (*ppUVar3 == null) goto LAB_02954714;
				UVar5 = UnityEngine_Transform.get_localPosition(*ppUVar3);
				(this.exitClosedLocal).x = UVar5.x;
				(this.exitClosedLocal).y = UVar5.y;
				(this.exitClosedLocal).z = UVar5.z;
				(this.exitOpenLocal).x = UVar5.x + 1.36;
				(this.exitOpenLocal).y = UVar5.y + 0.0;
				(this.exitOpenLocal).z = UVar5.z + 0.0;
			}
			__this_00 = func_0x02615454(UnityEngine_GameObject_TypeInfo);
			UnityEngine_GameObject.ctor(__this_00,"ExitSign");
			if ((__this_00 != null) && (pUVar4 = UnityEngine_GameObject.get_transform(__this_00), pUVar4 != null)) {
				method_00 = 0x0;
				UnityEngine_Transform.SetParent(pUVar4,this.intRoot,false);
				auVar1._4_8_ = 0;
				auVar1._0_4_ = wallZ;
				UnityEngine_Transform.set_localPosition(pUVar4,(UnityEngine_Vector3_o)(auVar1 << 0x40));
				c.b = 0.04;
				c.a = 1.0;
				c.r = 0.07;
				c.g = 0.05;
				__this_01 =  SunsetCourt_StaffRoom.MakeMat(this,c,0.2,0.45,0x0,method_00);
				UVar5.z = 0.04;
				UVar5.x = 1.1;
				UVar5.y = 0.19;
				SunsetCourt_StaffRoom.Box(__this_01,"ExitSignBar",pUVar4, (UnityEngine_Vector3_o)(ZEXT812(0x3cf5c28f40251eb8) << 0x20),UVar5, __this_01,false,in_x5);
				UStack_50.z = 0.0;
				UStack_50.x = 0.0;
				UStack_50.y = 3.1415927;
				localRot = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_50);
				col.b = 0.45;
				col.a = 1.0;
				col.r = 1.0;
				col.g = 0.8;
				SunsetCourt_StaffRoom.MakeText(this,"ExitSignText",pUVar4,"EXIT TO COURT", (UnityEngine_Vector3_o)(ZEXT812(0x3d65604240251eb8) << 0x20),localRot,1.02,0.15,1.2,col,true,in_x5);
				return;
			}
		}
		LAB_02954714:
		ThrowNullReferenceException();
	}

	public static bool ClaimHand(VRHand hand, bool squeezed)
	{
		bool bVar1;
		SunsetCourt_StaffRoom_RackSlot_o *pSVar2;
		System_String_o *pSVar3;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *pMVar4;
		char *pcVar5;
		long *plVar6;
		Il2CppClass *this;
		SunsetCourt_OwnerGunView_o **ppSVar7;
		UnityEngine_Object_o *pUVar8;
		float fVar9;
		UnityEngine_Vector3_o worldPos;

		if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		this = SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Equality(this,null);
		if (bVar1) {
			return false;
		}
		bVar1 = UnityEngine_Object.op_Equality(hand,null);
		if (bVar1) {
			return false;
		}
		bVar1 = SunsetCourt_Staff.get_CanEnterStaffRoom();
		if (!bVar1) {
			return false;
		}
		if (this != null) {
			bVar1 = SunsetCourt_StaffRoom.IsRigInsideRoom(this,method_00);
			if (!bVar1) {
				return false;
			}
			fVar9 = UnityEngine_Time.get_unscaledTime();
			if (fVar9 < *(float *)&this.field_0x100) {
				return false;
			}
			if (hand != null) {
				bVar1 = UnityEngine_Object.op_Inequality(hand._Ball_k__BackingField, 0x0);
				if (bVar1) {
					return false;
				}
				if (hand._Tracked_k__BackingField == false) {
					return false;
				}
				bVar1 = UnityEngine_Object.op_Inequality(this.vtable[2].method, 0x0);
				if (bVar1) {
					pMVar4 = this.vtable[2].method;
					if (pMVar4 == null) goto LAB_02954f6c;
					if (pMVar4[0x260] != (MethodInfo)0x0) {
						return false;
					}
				}
				if (!squeezed) {
					bVar1 = UnityEngine_Object.op_Inequality(this.vtable[2].method, 0x0);
					if (!bVar1) {
						return false;
					}
					pMVar4 = this.vtable[2].method;
					if (hand.isLeft == false) {
						if (pMVar4 == null) goto LAB_02954f6c;
						pMVar4 = pMVar4 + 0x244;
						pcVar5 = (char *)((long)&this.vtable[3].methodPtr + 5);
					}
					else {
						if (pMVar4 == null) goto LAB_02954f6c;
						pMVar4 = pMVar4 + 0x200;
						pcVar5 = (char *)((long)&this.vtable[3].methodPtr + 4);
					}
					if (*(float *)pMVar4 <= 0.72) {
						return false;
					}
					if (*pcVar5 != '\0') {
						return false;
					}
					bVar1 = SunsetCourt_OwnerGun.InHand(hand.isLeft != false);
					if (bVar1) {
						return false;
					}
				}
				worldPos = SunsetCourt_VRHand.get_PalmPoint(hand);
				pSVar2 = SunsetCourt_StaffRoom.FindNearestSlot(this,worldPos,0.18,method_01);
				if (pSVar2 == null) {
					return false;
				}
				if (pSVar2 != null) {
					pUVar8 = this.vtable[2].method;
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar1 = UnityEngine_Object.op_Equality(pUVar8,null);
					if ((!bVar1) && (bVar1 = SunsetCourt_Staff.get_CanEnterStaffRoom(), bVar1)) {
						if (pSVar2.spec != null) {
							bVar1 = SunsetCourt_OwnerGun.GrabFromStaffWall(this.vtable[2].method,hand, pSVar2.spec.id);
							if (!bVar1) {
								return false;
							}
							ppSVar7 = &pSVar2.displayView;
							bVar1 = UnityEngine_Object.op_Inequality(*ppSVar7,null);
							if (bVar1) {
								if (*ppSVar7 == null) goto LAB_029553e8;
								pUVar8 =  UnityEngine_Component.get_gameObject(*ppSVar7);
								UnityEngine_Object.Destroy(pUVar8);
								*ppSVar7 = 0x0;
								func_0x02614f88(ppSVar7,0);
							}
							fVar9 = UnityEngine_Time.get_unscaledTime();
							pSVar2.respawnAt = fVar9 + 2.5;
							bVar1 = UnityEngine_Object.op_Inequality(pSVar2.glow,null);
							if (bVar1) {
								if (pSVar2.glow == null) goto LAB_029553e8;
								UnityEngine_GameObject.SetActive(pSVar2.glow,false);
							}
							fVar9 = UnityEngine_Time.get_unscaledTime();
							*(undefined8 *)&this.field_0xf8 = 0;
							*(float *)&this.field_0x100 = fVar9 + 0.35;
							func_0x02614f88(&this.field_0xf8,0);
							bVar1 = UnityEngine_Object.op_Inequality(*(UnityEngine_Object_o **)&this.field_0xf0, 0x0);
							if (!bVar1) {
								return true;
							}
							if (pSVar2.spec != null) {
								plVar6 = *(long **)&this.field_0xf0;
								pSVar3 = System_String.Concat("EQUIPPED ",pSVar2.spec.title," · PULL TRIGGER TO FIRE");
								if (plVar6 != (long *)0x0) {
									(**(code **)(*plVar6 + 0x530))(plVar6,pSVar3,*(undefined8 *)(*plVar6 + 0x538));
									return true;
								}
							}
						}
		LAB_029553e8:
						ThrowNullReferenceException();
					}
				}
				return false;
			}
		}
		LAB_02954f6c:
		ThrowNullReferenceException();
	}

	private StaffRoom.RackSlot FindNearestSlot(Vector3 worldPos, float maxDist)
	{
		bool bVar1;
		bool bVar2;
		System_Collections_Generic_List_StaffRoom_RackSlot__o *__this_00;
		SunsetCourt_StaffRoom_RackSlot_o *pSVar3;
		float fVar4;
		SunsetCourt_StaffRoom_RackSlot_o *pSVar5;
		int index;
		SunsetCourt_OwnerGunView_o *x;
		float fVar6;
		float fVar7;
		float fVar8;
		float fVar9;
		UnityEngine_Vector3_o UStack_7c;

		__this_00 = this.rack;
		if (__this_00 != null) {
			pSVar5 = 0x0;
			index = 0;
			bVar1 = false;
			fVar4 = 3.4028235e+38;
			do {
				if (__this_00._size <= index) {
					return pSVar5;
				}
				pSVar3 =  System_Collections_Generic_List<__Canon>.get_Item(__this_00,index, 0x0);
				if (pSVar3 == null) break;
				x = pSVar3.displayView;
				if (!bVar1) {
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar1 = true;
				}
				bVar2 = UnityEngine_Object.op_Equality(x,null);
				if ((((!bVar2) && (pSVar3.respawnAt <= 0.0)) && (UStack_7c.x = worldPos.x, UStack_7c.y = worldPos.y, UStack_7c.z = worldPos.z, fVar6 = UnityEngine_Bounds.Internal_SqrDistance(&pSVar3.grab,&UStack_7c), fVar6 <= maxDist * maxDist)) && (fVar9 = (pSVar3.grab).m_Center.z - worldPos.z, fVar7 = (pSVar3.grab).m_Center.x - worldPos.x, fVar8 = (pSVar3.grab).m_Center.y - worldPos.y, fVar6 = fVar6 + (fVar7 * fVar7 + fVar8 * fVar8 + fVar9 * fVar9) * 0.02, fVar6 < fVar4)) {
					pSVar5 = pSVar3;
					fVar4 = fVar6;
				}
				__this_00 = this.rack;
				index = index + 1;
			} while (__this_00 != null);
		}
		ThrowNullReferenceException();
	}

	private bool TakeFromSlot(StaffRoom.RackSlot slot, VRHand hand)
	{
		bool bVar1;
		UnityEngine_Object_o *obj;
		System_String_o *pSVar2;
		TMPro_TextMeshPro_o *pTVar3;
		SunsetCourt_OwnerGunView_o **ppSVar4;
		SunsetCourt_VRPlayerRig_o *x;
		float fVar5;

		if (slot != null) {
			x = this.rig;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar1 = UnityEngine_Object.op_Equality(x,null);
			if ((!bVar1) && (bVar1 = SunsetCourt_Staff.get_CanEnterStaffRoom(), bVar1)) {
				if (slot.spec != null) {
					bVar1 = SunsetCourt_OwnerGun.GrabFromStaffWall(this.rig,hand,slot.spec.id);
					if (!bVar1) {
						return false;
					}
					ppSVar4 = &slot.displayView;
					bVar1 = UnityEngine_Object.op_Inequality(*ppSVar4,null);
					if (bVar1) {
						if (*ppSVar4 == null) goto LAB_029553e8;
						obj =  UnityEngine_Component.get_gameObject(*ppSVar4);
						UnityEngine_Object.Destroy(obj);
						*ppSVar4 = 0x0;
						func_0x02614f88(ppSVar4,0);
					}
					fVar5 = UnityEngine_Time.get_unscaledTime();
					slot.respawnAt = fVar5 + 2.5;
					bVar1 = UnityEngine_Object.op_Inequality(slot.glow,null);
					if (bVar1) {
						if (slot.glow == null) goto LAB_029553e8;
						UnityEngine_GameObject.SetActive(slot.glow,false);
					}
					fVar5 = UnityEngine_Time.get_unscaledTime();
					this.highlightedSlot = 0x0;
					this.wallGrabCooldown = fVar5 + 0.35;
					func_0x02614f88(&this.highlightedSlot,0);
					bVar1 = UnityEngine_Object.op_Inequality(this.wallPromptText, 0x0);
					if (!bVar1) {
						return true;
					}
					if (slot.spec != null) {
						pTVar3 = this.wallPromptText;
						pSVar2 = System_String.Concat("EQUIPPED ",slot.spec.title," · PULL TRIGGER TO FIRE");
						if (pTVar3 != null) {
							(*(code *)(pTVar3.klass.vtable)._63_get_text.method) (pTVar3,pSVar2,(pTVar3.klass.vtable)._64_set_text.methodPtr);
							return true;
						}
					}
				}
		LAB_029553e8:
				ThrowNullReferenceException();
			}
		}
		return false;
	}

	private void Update()
	{
		System_String_o *pSVar1;
		SunsetCourt_MutePopup_c *pSVar2;
		System_String_o *value;
		bool bVar3;
		bool bVar4;
		bool bVar5;
		uint uVar6;
		int iVar7;
		UnityEngine_Object_o *pUVar8;
		Il2CppRuntimeInterfaceOffsetPair *pIVar9;
		Il2CppClass *pIVar10;
		long *plVar11;
		UnityEngine_GameObject_o *pUVar12;
		System_String_o *pSVar13;
		UnityEngine_Component_o *__this_00;
		UnityEngine_CanvasGroup_o *__this_01;
		UnityEngine_Transform_o *__this_02;
		UnityEngine_InputSystem_Controls_KeyControl_o *pUVar14;
		UnityEngine_InputSystem_Controls_ButtonControl_o *__this_03;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		bool desktopUse;
		MethodInfo *pMVar15;
		MethodInfo *pMVar16;
		MethodInfo *in_x3;
		SunsetCourt_VRPlayerRig_o *pSVar17;
		uint uVar18;
		Il2CppClass *pIVar19;
		bool bVar20;
		bool bVar21;
		byte bVar22;
		byte bVar23;
		undefined8 unaff_x30;
		float fVar24;
		float dt;
		undefined8 extraout_d0;
		undefined8 uVar25;
		undefined8 extraout_d0_00;
		undefined8 extraout_d0_01;
		undefined8 extraout_d0_02;
		undefined8 extraout_d0_03;
		float fVar26;
		float fVar28;
		float fVar29;
		float fVar30;
		UnityEngine_Vector3_o UVar31;
		UnityEngine_Vector3_o headPos;
		UnityEngine_Vector3_o headPos_00;
		UnityEngine_Vector3_o headPos_01;
		float fVar27;

		fVar24 = UnityEngine_Time.get_unscaledTime();
		dt = UnityEngine_Time.get_deltaTime();
		pSVar17 = this.rig;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pMVar15 = 0x0;
		bVar3 = UnityEngine_Object.op_Equality(pSVar17,null);
		pMVar16 = Method_UnityEngine_Object_FindAnyObjectByType<VRPlayerRig>__;
		if (bVar3) {
			if (fVar24 < this.nextRigFind) {
				return;
			}
			this.nextRigFind = fVar24 + 0.5;
			pSVar17 =  UnityEngine_Object.FindAnyObjectByType<__Canon>(pMVar16);
			pIVar9 = (Il2CppRuntimeInterfaceOffsetPair *)&this.rig;
			this.rig = pSVar17;
		code_r0x02614f88:
			if (iRam00000000065d2fc8 != 0) {
				*(undefined8 *)((long)register0x00000008 + -0x10) = unaff_x30;
				func_0x027089a0(1L << ((ulong)pIVar9 >> 0xc & 0x3f), ((ulong)pIVar9 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
			}
			return;
		}
		bVar3 = SunsetCourt_Staff.get_CanEnterStaffRoom();
		if (this.lastHadAccess != bVar3) {
			SunsetCourt_StaffRoom.SetInterior(this,bVar3,pMVar15);
			pMVar15 = 0x0;
			SunsetCourt_StaffRoom.UpdateAccessVisuals(this,bVar3,false,in_x3);
		}
		if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[10].offset != this.lastModVer) {
			SunsetCourt_StaffRoom.RefreshTagConsole(this,false,pMVar15);
		}
		if (this.rig == null) goto LAB_02955930;
		pMVar16 = 0x0;
		bVar4 = UnityEngine_Object.op_Inequality(this.rig.head,null);
		pSVar17 = this.rig;
		if (bVar4) {
			if ((pSVar17 == null) || (pSVar17.head == null)) goto LAB_02955930;
			UVar31 = UnityEngine_Transform.get_position(pSVar17.head);
			fVar27 = UVar31.z;
			fVar26 = UVar31.y;
			fVar28 = UVar31.x;
			pMVar15 = extraout_x1;
			fVar29 = fVar26;
			fVar30 = fVar27;
		}
		else {
			if ((pSVar17 == null) || (__this_02 = UnityEngine_Component.get_transform(pSVar17), __this_02 == null)) goto LAB_02955930;
			UVar31 = UnityEngine_Transform.get_position(__this_02);
			fVar27 = UVar31.z;
			fVar26 = UVar31.y;
			pIVar9 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
			fVar28 = UVar31.x + (float)pIVar9[1].offset * 1.6;
			fVar29 = fVar26 + *(float *)&pIVar9[1].field_0xc * 1.6;
			fVar30 = fVar27 + *(float *)&pIVar9[2].interfaceType * 1.6;
			pMVar15 = extraout_x1_00;
		}
		bVar4 = SunsetCourt_StaffRoom.IsRigInsideRoom(this,pMVar15);
		SunsetCourt_StaffRoom.SetInsideLook(this,bVar4,pMVar16);
		pSVar17 = this.rig;
		if (!bVar3 && ((bVar4 ^ 0xffU) & 1) == 0) {
			if (pSVar17 == null) goto LAB_02955930;
			SunsetCourt_VRPlayerRig.TeleportToSpawn(pSVar17);
			SunsetCourt_ModGuard.ReportSign("staff-room-breach");
			pSVar13 = "STAFF ONLY — Access Denied";
			value = "ONLY STAFF MAY ENTER THE STAFF ROOM";
			register0x00000008 = (BADSPACEBASE *)&stack0xffffffffffffffc0;
			pIVar19 = SunsetCourt_MutePopup_TypeInfo.interfaceOffsets.interfaceType;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar3 = UnityEngine_Object.op_Equality(pIVar19,null);
			pSVar2 = SunsetCourt_MutePopup_TypeInfo;
			if (bVar3) {
				pUVar8 = func_0x02615454(UnityEngine_GameObject_TypeInfo);
				UnityEngine_GameObject.ctor(pUVar8,"MutePopup");
				if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar3 = UnityEngine_Application.get_isPlaying();
				if (bVar3) {
					UnityEngine_Object.DontDestroyOnLoad(pUVar8);
				}
				if (pUVar8 != null) {
					pIVar19 =  UnityEngine_GameObject.AddComponent<__Canon>(pUVar8,  Method_UnityEngine_GameObject_AddComponent<MutePopup>__);
					SunsetCourt_MutePopup_TypeInfo.interfaceOffsets.interfaceType = pIVar19;
					pIVar9 = SunsetCourt_MutePopup_TypeInfo.interfaceOffsets;
					unaff_x30 = 0x283f7d8;
					goto code_r0x02614f88;
				}
		LAB_0283f81c:
				ThrowNullReferenceException();
			}
			pIVar19 = SunsetCourt_MutePopup_TypeInfo.interfaceOffsets.interfaceType;
			if (pIVar19 == null) goto LAB_0283f81c;
			pIVar19.field_0x94 = 0;
			pIVar19 = pSVar2.interfaceOffsets.interfaceType;
			if (pIVar19 == null) goto LAB_0283f81c;
			pUVar8 = (pIVar19.byval_arg).data;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar3 = UnityEngine_Object.op_Equality(pUVar8,null);
			if (bVar3) {
				SunsetCourt_MutePopup.Build(pIVar19,method_00);
			}
			pSVar1 = "MODERATION NOTICE";
			bVar3 = UnityEngine_Object.op_Inequality(pIVar19.castClass,null);
			if (bVar3) {
				pIVar10 = pIVar19.castClass;
				if (pIVar10 == null) goto LAB_0283fdd8;
				(**(code **)(pIVar10.image + 0x2a0)) (0x3e34b4b5,0x3f54d4d5,0x3f3fbfc0,0x3f800000,pIVar10, *(undefined8 *)(pIVar10.image + 0x2a8));
			}
			bVar3 = UnityEngine_Object.op_Inequality(pIVar19.element_class,null);
			if (bVar3) {
				pIVar10 = pIVar19.element_class;
				if (pIVar10 == null) goto LAB_0283fdd8;
				(**(code **)(pIVar10.image + 0x2a0)) (0x3e34b4b5,0x3f54d4d5,0x3f3fbfc0,0x3ee66666,pIVar10, *(undefined8 *)(pIVar10.image + 0x2a8));
			}
			bVar3 = UnityEngine_Object.op_Inequality(*(UnityEngine_Object_o **)&pIVar19.field_0x50,null);
			if (bVar3) {
				plVar11 = *(long **)&pIVar19.field_0x50;
				if (plVar11 == (long *)0x0) goto LAB_0283fdd8;
				(**(code **)(*plVar11 + 0x2a0)) (0x3e34b4b5,0x3f54d4d5,0x3f3fbfc0,0x3e4ccccd,plVar11, *(undefined8 *)(*plVar11 + 0x2a8));
			}
			bVar3 = UnityEngine_Object.op_Inequality(*(UnityEngine_Object_o **)&pIVar19.field_0x68,null);
			if (bVar3) {
				plVar11 = *(long **)&pIVar19.field_0x68;
				if (plVar11 == (long *)0x0) goto LAB_0283fdd8;
				(**(code **)(*plVar11 + 0x530))(plVar11,pSVar1,*(undefined8 *)(*plVar11 + 0x538));
				plVar11 = *(long **)&pIVar19.field_0x68;
				if (plVar11 == (long *)0x0) goto LAB_0283fdd8;
				(**(code **)(*plVar11 + 0x2a0)) (0x3e34b4b5,0x3f54d4d5,0x3f3fbfc0,0x3f800000,plVar11, *(undefined8 *)(*plVar11 + 0x2a8));
			}
			bVar3 = UnityEngine_Object.op_Inequality(*(UnityEngine_Object_o **)&pIVar19.field_0x60,null);
			if (bVar3) {
				plVar11 = *(long **)&pIVar19.field_0x60;
				if (plVar11 == (long *)0x0) goto LAB_0283fdd8;
				(**(code **)(*plVar11 + 0x2a0)) (0x3e34b4b5,0x3f54d4d5,0x3f3fbfc0,0x3f800000,plVar11, *(undefined8 *)(*plVar11 + 0x2a8));
			}
			bVar3 = UnityEngine_Object.op_Inequality(*(UnityEngine_Object_o **)&pIVar19.field_0x58,null);
			if (bVar3) {
				if ((*(UnityEngine_Component_o **)&pIVar19.field_0x58 == null) || (pUVar12 = UnityEngine_Component.get_gameObject(*(UnityEngine_Component_o **)&pIVar19.field_0x58), pUVar12 == null)) goto LAB_0283fdd8;
				UnityEngine_GameObject.SetActive(pUVar12,pIVar19.field_0x94 == '\0');
			}
			plVar11 = *(long **)&pIVar19.field_0x70;
			if (plVar11 == (long *)0x0) goto LAB_0283fdd8;
			pSVar1 = "";
			if (pSVar13 != null) {
				pSVar1 = pSVar13;
			}
			(**(code **)(*plVar11 + 0x530))(plVar11,pSVar1,*(undefined8 *)(*plVar11 + 0x538));
			bVar3 = UnityEngine_Object.op_Inequality(*(UnityEngine_Object_o **)&pIVar19.field_0x78,null);
			if (bVar3) {
				bVar3 = System_String.IsNullOrEmpty(value);
				if ((*(UnityEngine_Component_o **)&pIVar19.field_0x78 == null) || (pUVar12 = UnityEngine_Component.get_gameObject(*(UnityEngine_Component_o **)&pIVar19.field_0x78), pUVar12 == null)) goto LAB_0283fdd8;
				UnityEngine_GameObject.SetActive(pUVar12,!bVar3);
				plVar11 = *(long **)&pIVar19.field_0x78;
				pSVar13 = "";
				if (!bVar3) {
					if (value == null) goto LAB_0283fdd8;
					pSVar13 = System_String.ToUpperInvariant(value);
				}
				if (plVar11 == (long *)0x0) goto LAB_0283fdd8;
				(**(code **)(*plVar11 + 0x530))(plVar11,pSVar13,*(undefined8 *)(*plVar11 + 0x538));
			}
			__this_00 = (pIVar19.byval_arg).data;
			if ((__this_00 != null) && (pUVar12 = UnityEngine_Component.get_gameObject(__this_00), pUVar12 != null)) {
				UnityEngine_GameObject.SetActive(pUVar12,true);
				if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar3 = UnityEngine_Application.get_isPlaying();
				if (bVar3) {
					if (*(int *)&SunsetCourt_Sfx_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					SunsetCourt_Sfx.Play2D(10,0.45,1.0);
				}
				if (*(int *)&pIVar19.field_0x90 == 0) {
					fVar24 = 0.0;
				}
				else {
					__this_01 = *(UnityEngine_CanvasGroup_o **)&(pIVar19.byval_arg).bits;
					if (__this_01 == null) goto LAB_0283fdd8;
					fVar24 = UnityEngine_CanvasGroup.get_alpha(__this_01);
					fVar24 = fVar24 * 0.3;
				}
				*(float *)&pIVar19.field_0x88 = fVar24;
				*(undefined4 *)&pIVar19.field_0x90 = 1;
				return;
			}
		LAB_0283fdd8:
			ThrowNullReferenceException();
		}
		if (pSVar17 == null) goto LAB_02955930;
		if (pSVar17._XRActive_k__BackingField == false) {
			bVar22 = 0;
			bVar20 = false;
			uVar25 = extraout_d0;
		LAB_02955720:
			bVar21 = false;
			bVar23 = 0;
		}
		else {
			uVar25 = 0x3f3851ec;
			fVar26 = (pSVar17._RightInput_k__BackingField).trigger;
			if ((pSVar17._LeftInput_k__BackingField).trigger <= 0.72) {
				bVar22 = 0;
				bVar20 = false;
				bVar21 = false;
				bVar23 = 0;
				bVar5 = false;
				if (fVar26 <= 0.72) goto LAB_02955750;
			}
			else {
				bVar20 = true;
				bVar22 = this.prevLeftTrig ^ 1;
				bVar5 = bVar20;
				if (fVar26 <= 0.72) goto LAB_02955720;
			}
			bVar20 = bVar5;
			bVar21 = true;
			bVar23 = this.prevRightTrig ^ 1;
		}
		LAB_02955750:
		pIVar19 = UnityEngine_InputSystem_Keyboard_TypeInfo.interfaceOffsets.interfaceType;
		if (pIVar19 == null) {
		LAB_0295579c:
			uVar18 = 0;
			uVar6 = 0;
		}
		else {
			if (this.rig == null) goto LAB_02955930;
			if (this.rig.uiOpen != false) goto LAB_0295579c;
			pUVar14 = UnityEngine_InputSystem_Keyboard.get_eKey(pIVar19);
			if (pUVar14 == null) goto LAB_02955930;
			bVar5 = UnityEngine_InputSystem_Controls_ButtonControl.get_wasPressedThisFrame(pUVar14);
			uVar6 = (uint)bVar5;
			pUVar14 = UnityEngine_InputSystem_Keyboard.get_tKey(pIVar19);
			if (pUVar14 == null) goto LAB_02955930;
			bVar5 = UnityEngine_InputSystem_Controls_ButtonControl.get_wasPressedThisFrame(pUVar14);
			uVar18 = (uint)bVar5;
			uVar25 = extraout_d0_00;
		}
		pSVar17 = this.rig;
		if (pSVar17 != null) {
			pIVar19 = UnityEngine_InputSystem_Mouse_TypeInfo.interfaceOffsets.interfaceType;
			if ((((pIVar19 != null) && (pSVar17._XRActive_k__BackingField == false)) && (pSVar17.uiOpen == false)) && (iVar7 = UnityEngine_Cursor.get_lockState(), uVar25 = extraout_d0_01, iVar7 == 1)) {
				__this_03 = pIVar19.vtable[8].method;
				if (__this_03 == null) goto LAB_02955930;
				bVar5 = UnityEngine_InputSystem_Controls_ButtonControl.get_wasPressedThisFrame(__this_03);
				uVar25 = extraout_d0_02;
				if (bVar5) {
					bVar5 = SunsetCourt_OwnerGun.get_Exists();
					uVar6 = bVar5 ^ 1 | uVar6;
					uVar25 = extraout_d0_03;
				}
			}
			bVar5 = bVar23 != 0 || bVar22 != 0;
			desktopUse = SUB41(uVar6,0);
			if (bVar4) {
				headPos.x = (undefined4)uVar25;
				headPos.y = fVar26;
				headPos.z = fVar27;
				SunsetCourt_StaffRoom.TickGunWall(this,headPos,false,desktopUse,fVar24,dt,in_x3);
				pMVar16 = (ulong)(uVar18 | uVar6);
				headPos_00.y = fVar29;
				headPos_00.x = fVar28;
				headPos_00.z = fVar30;
				SunsetCourt_StaffRoom.TickTagConsole(this,headPos_00,bVar5,SUB41(uVar18 | uVar6,0),fVar24,in_x3);
				headPos_01.y = fVar29;
				headPos_01.x = fVar28;
				headPos_01.z = fVar30;
				SunsetCourt_StaffRoom.TickExitDoor(this,headPos_01,(bool)(bVar5 | desktopUse),fVar24,dt,pMVar16);
			}
			else {
				UVar31.y = fVar29;
				UVar31.x = fVar28;
				UVar31.z = fVar30;
				SunsetCourt_StaffRoom.TickExteriorDoor(this,UVar31,bVar3,(bool)(bVar5 | desktopUse),fVar24,dt,in_x3);
			}
			this.prevLeftTrig = bVar20;
			this.prevRightTrig = bVar21;
			return;
		}
		LAB_02955930:
		ThrowNullReferenceException();
	}

	private void SetInsideLook(bool inside)
	{
		bool bVar1;
		UnityEngine_GameObject_o *pUVar2;
		UnityEngine_Transform_o *__this_00;
		UnityEngine_Camera_o *pUVar3;
		long lVar4;
		SunsetCourt_StaffLounge_o *x;
		UnityEngine_Camera_o **ppUVar5;
		float fVar6;

		x = this.lounge;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar1) {
			if (this.lounge == null) goto LAB_02955b18;
			SunsetCourt_StaffLounge.SetInside(this.lounge,inside);
		}
		bVar1 = UnityEngine_Object.op_Inequality(this.gunWall,null);
		if (bVar1) {
			if ((this.gunWall == null) || (pUVar2 = UnityEngine_Component.get_gameObject(this.gunWall), pUVar2 == null)) goto LAB_02955b18;
			bVar1 = UnityEngine_GameObject.get_activeSelf(pUVar2);
			if (bVar1 != inside) {
				if ((this.gunWall == null) || (pUVar2 = UnityEngine_Component.get_gameObject(this.gunWall), pUVar2 == null)) goto LAB_02955b18;
				UnityEngine_GameObject.SetActive(pUVar2,inside);
			}
		}
		ppUVar5 = &this.view;
		bVar1 = UnityEngine_Object.op_Equality(*ppUVar5,null);
		if ((bVar1) && (bVar1 = UnityEngine_Object.op_Inequality(this.rig,null), bVar1)) {
			if (this.rig == null) goto LAB_02955b18;
			bVar1 = UnityEngine_Object.op_Inequality(this.rig.head,null);
			if (bVar1) {
				if ((this.rig == null) || (__this_00 = this.rig.head, __this_00 == null)) goto LAB_02955b18;
				pUVar3 =  UnityEngine_Component.GetComponent<__Canon>(__this_00, Method_UnityEngine_Component_GetComponent<Camera>__);
				*ppUVar5 = pUVar3;
				func_0x02614f88(ppUVar5,pUVar3);
			}
		}
		bVar1 = UnityEngine_Object.op_Equality(*ppUVar5,null);
		if (!bVar1) {
			fVar6 = this.viewFar;
			if (inside) {
				if (fVar6 <= 0.0) {
					if (*ppUVar5 != null) {
						fVar6 = UnityEngine_Camera.get_farClipPlane(*ppUVar5);
						pUVar3 = this.view;
						this.viewFar = fVar6;
						if (pUVar3 != null) {
							if (pUVar3 == null) {
								ThrowNullReferenceException(0,0);
							}
							lVar4 = pUVar3.m_CachedPtr;
							if (lVar4 == 0) {
								FUN_05931ee8(pUVar3,0);
							}
							if (pcRam00000000063b83f0 == (code *)0x0) {
								pcRam00000000063b83f0 = (code *)func_0x02614fa0(&UNK_0116fcd1 /* constant table: int[] {1953066581, 1735279993, 778399337, 1701667139} */);
							}
							(*pcRam00000000063b83f0)(0x41c00000,lVar4);
							return;
						}
					}
		LAB_02955b18:
					ThrowNullReferenceException();
				}
			}
			else if (0.0 < fVar6) {
				if (*ppUVar5 == null) goto LAB_02955b18;
				UnityEngine_Camera.set_farClipPlane(*ppUVar5,fVar6);
				this.viewFar = 0.0;
			}
		}
		return;
	}

	private bool IsRigInsideRoom()
	{
		bool bVar1;
		bool bVar2;
		bool bVar3;
		UnityEngine_Transform_o *__this_00;
		MethodInfo *extraout_x1;
		Il2CppRuntimeInterfaceOffsetPair *pIVar4;
		SunsetCourt_VRPlayerRig_o *x;
		float fVar5;
		UnityEngine_Vector3_o UVar6;

		x = this.rig;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar3 = UnityEngine_Object.op_Equality(x,null);
		if (!bVar3) {
			UVar6 = UnityEngine_Transform.get_position(__this_00);
			if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pIVar4 = SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets;
			if ((ABS(UVar6.x - *(float *)&pIVar4.field_0xc) < 5.6) && (ABS(UVar6.z - *(float *)((long)&pIVar4[1].interfaceType + 4)) < 14.7)) {
				fVar5 = UVar6.y - *(float *)&pIVar4[1].interfaceType;
				bVar3 = false;
				bVar1 = true;
				bVar2 = false;
				if (fVar5 < 5.7200003) {
					bVar3 = false;
					bVar1 = false;
					bVar2 = true;
					if (!NAN(fVar5)) {
						bVar3 = fVar5 < -2.0;
						bVar1 = fVar5 == -2.0;
						bVar2 = false;
					}
				}
				return !bVar1 && bVar3 == bVar2;
			}
		}
		return false;
	}

	private void UpdateAccessVisuals(bool hasAccess, bool force)
	{
		System_String_o **ppSVar1;
		float fVar2;
		undefined4 uVar3;
		UnityEngine_Object_c *pUVar4;
		bool bVar5;
		TMPro_TextMeshPro_o *pTVar6;
		UnityEngine_Object_o *x;
		float fVar7;
		undefined4 uVar8;
		undefined4 uVar9;
		float fVar10;
		UnityEngine_Color_o value;
		UnityEngine_Color_o value_00;
		UnityEngine_Color_o value_01;

		pUVar4 = UnityEngine_Object_TypeInfo;
		this.lastHadAccess = hasAccess;
		x = this.extDoorCol;
		if (*(int *)&pUVar4.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar5 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar5) {
			if (this.extDoorCol == null) goto LAB_02951f60;
			UnityEngine_Collider.set_enabled(this.extDoorCol,(bool)((hasAccess ^ 0xffU) & 1));
		}
		bVar5 = UnityEngine_Object.op_Inequality(this.extLedMat,null);
		if (bVar5) {
			fVar10 = 0.12;
			fVar7 = 0.95;
			fVar2 = 0.45;
			if (!hasAccess) {
				fVar10 = 0.95;
				fVar7 = 0.18;
				fVar2 = 0.16;
			}
			if (this.extLedMat == null) goto LAB_02951f60;
			value.g = fVar7;
			value.r = fVar10;
			value.a = 1.0;
			value.b = fVar2;
			UnityEngine_Material.set_color(this.extLedMat,value);
			if (this.extLedMat == null) goto LAB_02951f60;
			bVar5 = UnityEngine_Material.HasProperty(this.extLedMat,"_BaseColor");
			if (bVar5) {
				if (this.extLedMat == null) goto LAB_02951f60;
				value_00.g = fVar7;
				value_00.r = fVar10;
				value_00.a = 1.0;
				value_00.b = fVar2;
				UnityEngine_Material.SetColor(this.extLedMat,"_BaseColor",value_00);
			}
			if (this.extLedMat == null) goto LAB_02951f60;
			bVar5 = UnityEngine_Material.HasProperty(this.extLedMat,"_EmissionColor");
			if (bVar5) {
				if (this.extLedMat == null) goto LAB_02951f60;
				value_01.b = fVar2 + fVar2;
				value_01.g = fVar7 + fVar7;
				value_01.r = fVar10 + fVar10;
				value_01.a = 2.0;
				UnityEngine_Material.SetColor(this.extLedMat,"_EmissionColor",value_01);
			}
		}
		bVar5 = UnityEngine_Object.op_Inequality(this.extStatusText,null);
		if ((!bVar5) || ((!force && (fVar7 = UnityEngine_Time.get_unscaledTime(), fVar7 < this.denyFlashUntil)))) {
			return;
		}
		pTVar6 = this.extStatusText;
		if (pTVar6 != null) {
			ppSVar1 = &"UNLOCKED\nSTAFF";
			if (!hasAccess) {
				ppSVar1 = &"LOCKED\nSTAFF ONLY";
			}
			(*(code *)(pTVar6.klass.vtable)._63_get_text.method) (pTVar6,*ppSVar1,(pTVar6.klass.vtable)._64_set_text.methodPtr);
			pTVar6 = this.extStatusText;
			if (pTVar6 != null) {
				uVar8 = 0x3e8f5c29;
				uVar9 = 0x3f0f5c29;
				uVar3 = 0x3f7ae148;
				if (!hasAccess) {
					uVar8 = 0x3f800000;
					uVar9 = 0x3ea3d70a;
					uVar3 = 0x3eb851ec;
				}
				(*(code *)(pTVar6.klass.vtable)._22_get_color.method) (uVar8,uVar3,uVar9,0x3f800000,pTVar6,(pTVar6.klass.vtable)._23_set_color.methodPtr);
				return;
			}
		}
		LAB_02951f60:
		ThrowNullReferenceException();
	}

	private void TickExteriorDoor(Vector3 headPos, bool hasAccess, bool pressedUse, float now, float dt)
	{
		UnityEngine_Object_c *pUVar1;
		SunsetCourt_Sfx_c *pSVar2;
		bool bVar3;
		bool bVar4;
		SunsetCourt_StaffRoom_c *pSVar5;
		TMPro_TextMeshPro_o *pTVar6;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *pMVar7;
		Il2CppRuntimeInterfaceOffsetPair *pIVar8;
		SunsetCourt_VRPlayerRig_o *__this_00;
		UnityEngine_Object_o *x;
		UnityEngine_Transform_o *pUVar9;
		float fVar10;
		undefined4 uVar11;
		undefined4 uVar12;
		float fVar13;
		float fVar14;
		undefined4 uVar15;
		undefined4 uVar16;
		float fVar17;
		undefined8 uVar18;
		float fVar19;
		undefined4 uVar20;
		undefined4 uVar22;
		undefined8 uVar21;
		float fVar23;
		undefined4 uVar24;
		undefined4 uVar25;
		float fVar26;
		UnityEngine_Vector3_o UVar27;
		UnityEngine_Vector3_o floorPoint;
		UnityEngine_Vector3_o value;
		UnityEngine_Vector3_o target;
		UnityEngine_Color_o value_00;
		UnityEngine_Color_o value_01;
		UnityEngine_Color_o value_02;
		UnityEngine_Quaternion_o rotation;
		UnityEngine_Vector3_o UStack_80;

		pUVar9 = this.extRoot;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar3 = UnityEngine_Object.op_Equality(pUVar9,null);
		if (bVar3) {
			return;
		}
		if (this.extRoot == null) {
		LAB_029561bc:
			ThrowNullReferenceException();
		}
		UVar27 = UnityEngine_Transform.get_position(this.extRoot);
		fVar19 = UVar27.x + 0.0;
		fVar23 = UVar27.y + 1.2;
		fVar26 = UVar27.z + 0.25;
		if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		fVar10 = headPos.x - fVar19;
		fVar13 = headPos.y - fVar23;
		fVar17 = headPos.z - fVar26;
		fVar10 = SQRT(fVar17 * fVar17 + fVar10 * fVar10 + fVar13 * fVar13);
		if (hasAccess) {
			fVar19 = 1.0;
			if (2.4 <= fVar10) {
				fVar19 = 0.0;
			}
			fVar26 = this.extOpenT;
			fVar23 = -(dt * 2.8);
			if (0.0 <= fVar19 - fVar26) {
				fVar23 = dt * 2.8;
			}
			fVar23 = fVar26 + fVar23;
			if (ABS(fVar19 - fVar26) <= dt * 2.8) {
				fVar23 = fVar19;
			}
			this.extOpenT = fVar23;
			if (fVar23 >= 0.05 && fVar26 < 0.05) {
				if (*(int *)&SunsetCourt_Sfx_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				SunsetCourt_Sfx.Play2D(10,0.35,1.0);
			}
			bVar3 = UnityEngine_Object.op_Inequality(this.extDoorSlab,null);
			if (bVar3) {
				pUVar9 = this.extDoorSlab;
				fVar13 = (this.extDoorClosedLocal).z;
				uVar20 = (this.extDoorClosedLocal).x;
				uVar22 = (this.extDoorClosedLocal).y;
				uVar24 = (this.extDoorOpenLocal).x;
				uVar25 = (this.extDoorOpenLocal).y;
				fVar17 = (this.extDoorOpenLocal).z;
				fVar19 = this.extOpenT;
				if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				fVar14 = 0.0;
				if ((0.0 <= fVar19) && (fVar14 = fVar19, 1.0 < fVar19)) {
					fVar14 = 1.0;
				}
				fVar14 = fVar14 * fVar14 * (3.0 - (fVar14 + fVar14));
				fVar19 = 0.0;
				if ((0.0 <= fVar14) && (fVar19 = fVar14, 1.0 < fVar14)) {
					fVar19 = 1.0;
				}
				if (pUVar9 == null) goto LAB_029561bc;
				UVar27.x = (float)uVar20 + ((float)uVar24 - (float)uVar20) * fVar19;
				UVar27.z = fVar13 + (fVar17 - fVar13) * fVar19;
				UVar27.y = (float)uVar22 + ((float)uVar25 - (float)uVar22) * fVar19;
				UnityEngine_Transform.set_localPosition(pUVar9,UVar27);
			}
			bVar4 = UnityEngine_Object.op_Inequality(this.extDoorCol,null);
			if (bVar4) {
				if (this.extDoorCol == null) goto LAB_029561bc;
				UnityEngine_Collider.set_enabled(this.extDoorCol,this.extOpenT < 0.4);
			}
			pMVar7 = 0x0;
			bVar4 = UnityEngine_Object.op_Inequality(this.lounge,null);
			if (!bVar4) {
				return;
			}
			if (now < this.doorCooldownUntil) {
				return;
			}
			if (this.extOpenT <= 0.45) {
				return;
			}
			if (1.05 <= fVar10 && (2.1 <= fVar10 || !pressedUse)) {
				return;
			}
			__this_00 = this.rig;
			this.extOpenT = 0.0;
			pSVar5 = SunsetCourt_StaffRoom_TypeInfo;
			this.doorCooldownUntil = now + 1.2;
			if ((!bVar3) && (*(int *)&pSVar5.field_0xdc == 0)) {
				func_0x02615088();
				pSVar5 = SunsetCourt_StaffRoom_TypeInfo;
			}
			pIVar8 = pSVar5.interfaceOffsets;
			UStack_80.z = 0.0;
			fVar19 = *(float *)((long)&pIVar8[1].interfaceType + 4);
			uVar18 = *(undefined8 *)&pIVar8.field_0xc;
			uVar21 = *(undefined8 *)&pIVar8[1].offset;
			fVar10 = *(float *)&pIVar8[2].interfaceType;
			UStack_80.x = 0.0;
			UStack_80.y = 0.27925268;
			rotation = UnityEngine_Quaternion.Internal_FromEulerRad(&UStack_80);
			UVar27 = UnityEngine_Quaternion.op_Multiply(rotation,* &UnityEngine_Vector3_TypeInfo.interfaceOffsets[4].offset);
			if (__this_00 != null) {
				floorPoint.x = (float)uVar18 + (float)uVar21;
				floorPoint.z = fVar19 + fVar10;
				floorPoint.y = (float)((ulong)uVar18 >> 0x20) + (float)((ulong)uVar21 >> 0x20);
				SunsetCourt_VRPlayerRig.Teleport(__this_00,floorPoint,UVar27);
				if ((fVar23 < 0.05 || fVar26 >= 0.05) && (*(int *)&SunsetCourt_Sfx_TypeInfo.field_0xdc == 0))
				{
					func_0x02615088();
				}
				SunsetCourt_Sfx.Play2D(10,0.4,1.0);
				SunsetCourt_StaffRoom.RefreshTagConsole(this,false,pMVar7);
				return;
			}
			goto LAB_029561bc;
		}
		fVar17 = this.extOpenT;
		fVar13 = -(dt * 3.0);
		if (0.0 <= 0.0 - fVar17) {
			fVar13 = dt * 3.0;
		}
		fVar13 = fVar17 + fVar13;
		if (ABS(0.0 - fVar17) <= dt * 3.0) {
			fVar13 = 0.0;
		}
		this.extOpenT = fVar13;
		bVar3 = UnityEngine_Object.op_Inequality(this.extDoorSlab,null);
		if (bVar3) {
			fVar17 = this.extOpenT;
			fVar13 = 0.0;
			if ((0.0 <= fVar17) && (fVar13 = fVar17, 1.0 < fVar17)) {
				fVar13 = 1.0;
			}
			if (this.extDoorSlab == null) goto LAB_029561bc;
			uVar11 = (this.extDoorClosedLocal).x;
			uVar12 = (this.extDoorClosedLocal).y;
			uVar15 = (this.extDoorOpenLocal).x;
			uVar16 = (this.extDoorOpenLocal).y;
			fVar17 = (this.extDoorClosedLocal).z;
			value.x = (float)uVar11 + ((float)uVar15 - (float)uVar11) * fVar13;
			value.z = fVar17 + ((this.extDoorOpenLocal).z - fVar17) * fVar13;
			value.y = (float)uVar12 + ((float)uVar16 - (float)uVar12) * fVar13;
			UnityEngine_Transform.set_localPosition(this.extDoorSlab,value);
		}
		bVar3 = UnityEngine_Object.op_Inequality(this.extDoorCol,null);
		pMVar7 = extraout_x1;
		if (bVar3) {
			if (this.extDoorCol == null) goto LAB_029561bc;
			bVar3 = UnityEngine_Collider.get_enabled(this.extDoorCol);
			pMVar7 = extraout_x1_00;
			if (!bVar3) {
				if (this.extDoorCol == null) goto LAB_029561bc;
				UnityEngine_Collider.set_enabled(this.extDoorCol,true);
				pMVar7 = extraout_x1_01;
			}
		}
		target.y = fVar23;
		target.x = fVar19;
		target.z = fVar26;
		bVar3 = SunsetCourt_StaffRoom.HandNear(this,target,0.95,pMVar7);
		pSVar2 = SunsetCourt_Sfx_TypeInfo;
		fVar19 = this.denyFlashUntil;
		if (((fVar10 < 1.65) && (bVar3 || pressedUse)) && (fVar19 <= now)) {
			this.denyFlashUntil = now + 2.2;
			if (*(int *)&pSVar2.field_0xdc == 0) {
				func_0x02615088();
			}
			SunsetCourt_Sfx.Play2D(0xc,0.45,1.0);
			bVar3 = UnityEngine_Object.op_Inequality(this.extStatusText,null);
			if (!bVar3) {
				return;
			}
			pTVar6 = this.extStatusText;
			if (pTVar6 != null) {
				(*(code *)(pTVar6.klass.vtable)._63_get_text.method) (pTVar6,"LOCKED!\nSTAFF TAG ONLY",(pTVar6.klass.vtable)._64_set_text.methodPtr);
				pTVar6 = this.extStatusText;
				if (pTVar6 != null) {
					(*(code *)(pTVar6.klass.vtable)._22_get_color.method) (0x3f800000,0x3e6147ae,0x3e4ccccd,0x3f800000,pTVar6, (pTVar6.klass.vtable)._23_set_color.methodPtr);
					return;
				}
			}
			goto LAB_029561bc;
		}
		if (fVar19 <= 0.0) {
			return;
		}
		if (now < fVar19) {
			return;
		}
		this.denyFlashUntil = 0.0;
		pUVar1 = UnityEngine_Object_TypeInfo;
		this.lastHadAccess = false;
		x = this.extDoorCol;
		if (*(int *)&pUVar1.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar3 = UnityEngine_Object.op_Inequality(x,null);
		if (bVar3) {
			if (this.extDoorCol == null) goto LAB_02951f60;
			UnityEngine_Collider.set_enabled(this.extDoorCol,true);
		}
		bVar3 = UnityEngine_Object.op_Inequality(this.extLedMat,null);
		if (bVar3) {
			if (this.extLedMat == null) goto LAB_02951f60;
			value_00.b = 0.16;
			value_00.a = 1.0;
			value_00.r = 0.95;
			value_00.g = 0.18;
			UnityEngine_Material.set_color(this.extLedMat,value_00);
			if (this.extLedMat == null) goto LAB_02951f60;
			bVar3 = UnityEngine_Material.HasProperty(this.extLedMat,"_BaseColor");
			if (bVar3) {
				if (this.extLedMat == null) goto LAB_02951f60;
				value_01.b = 0.16;
				value_01.a = 1.0;
				value_01.r = 0.95;
				value_01.g = 0.18;
				UnityEngine_Material.SetColor(this.extLedMat,"_BaseColor",value_01);
			}
			if (this.extLedMat == null) goto LAB_02951f60;
			bVar3 = UnityEngine_Material.HasProperty(this.extLedMat,"_EmissionColor");
			if (bVar3) {
				if (this.extLedMat == null) goto LAB_02951f60;
				value_02.b = 0.32;
				value_02.a = 2.0;
				value_02.r = 1.9;
				value_02.g = 0.36;
				UnityEngine_Material.SetColor(this.extLedMat,"_EmissionColor",value_02);
			}
		}
		bVar3 = UnityEngine_Object.op_Inequality(this.extStatusText,null);
		if (!bVar3) {
			return;
		}
		pTVar6 = this.extStatusText;
		if (pTVar6 != null) {
			(*(code *)(pTVar6.klass.vtable)._63_get_text.method) (pTVar6,"LOCKED\nSTAFF ONLY",(pTVar6.klass.vtable)._64_set_text.methodPtr);
			pTVar6 = this.extStatusText;
			if (pTVar6 != null) {
				(*(code *)(pTVar6.klass.vtable)._22_get_color.method) (0x3f800000,0x3eb851ec,0x3ea3d70a,0x3f800000,pTVar6, (pTVar6.klass.vtable)._23_set_color.methodPtr);
				return;
			}
		}
		LAB_02951f60:
		ThrowNullReferenceException();
	}

	private void TickExitDoor(Vector3 headPos, bool pressedUse, float now, float dt)
	{
		bool bVar1;
		uint uVar2;
		UnityEngine_AudioClip_array *pUVar3;
		SunsetCourt_Sfx_c *method_00;
		UnityEngine_Object_o *x;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		long lVar4;
		UnityEngine_Transform_o *x_00;
		float fVar5;
		float fVar6;
		float fVar7;
		undefined4 uVar8;
		undefined4 uVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		undefined8 uVar12;
		float fVar13;
		UnityEngine_Vector3_o value;

		x_00 = this.intRoot;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Equality(x_00,null);
		if (!bVar1) {
			if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			uVar12 = *(undefined8 *)&SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets.field_0xc;
			fVar13 = *(float *)((long)&SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets[1].interfaceType + 4);
			if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			fVar6 = headPos.z - (fVar13 + -7.15);
			fVar13 = headPos.x - ((float)uVar12 + 0.0);
			fVar5 = headPos.y - ((float)((ulong)uVar12 >> 0x20) + 1.2);
			fVar7 = this.exitOpenT;
			fVar5 = SQRT(fVar6 * fVar6 + fVar13 * fVar13 + fVar5 * fVar5);
			fVar13 = 1.0;
			if (2.0 <= fVar5) {
				fVar13 = 0.0;
			}
			fVar6 = -(dt * 3.0);
			if (0.0 <= fVar13 - fVar7) {
				fVar6 = dt * 3.0;
			}
			fVar6 = fVar7 + fVar6;
			if (ABS(fVar13 - fVar7) <= dt * 3.0) {
				fVar6 = fVar13;
			}
			this.exitOpenT = fVar6;
			bVar1 = UnityEngine_Object.op_Inequality(this.exitDoorSlab,null);
			if (bVar1) {
				fVar6 = this.exitOpenT;
				fVar13 = 0.0;
				if ((0.0 <= fVar6) && (fVar13 = fVar6, 1.0 < fVar6)) {
					fVar13 = 1.0;
				}
				fVar6 = fVar13 * fVar13 * (3.0 - (fVar13 + fVar13));
				fVar13 = 0.0;
				if ((0.0 <= fVar6) && (fVar13 = fVar6, 1.0 < fVar6)) {
					fVar13 = 1.0;
				}
				if (this.exitDoorSlab == null) goto LAB_02956f28;
				uVar8 = (this.exitClosedLocal).x;
				uVar9 = (this.exitClosedLocal).y;
				uVar10 = (this.exitOpenLocal).x;
				uVar11 = (this.exitOpenLocal).y;
				fVar6 = (this.exitClosedLocal).z;
				value.x = (float)uVar8 + ((float)uVar10 - (float)uVar8) * fVar13;
				value.z = fVar6 + ((this.exitOpenLocal).z - fVar6) * fVar13;
				value.y = (float)uVar9 + ((float)uVar11 - (float)uVar9) * fVar13;
				UnityEngine_Transform.set_localPosition(this.exitDoorSlab,value);
			}
			if ((this.doorCooldownUntil <= now) && (fVar5 < 0.95 || fVar5 < 2.0 && pressedUse)) {
				this.exitOpenT = 0.0;
				this.doorCooldownUntil = now + 1.2;
				if (this.rig != null) {
					SunsetCourt_VRPlayerRig.Teleport(this.rig,this.extReturnFloor,this.extReturnFace);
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
					bVar1 = UnityEngine_Object.op_Equality(x,null);
					if (bVar1) {
						return;
					}
					UnityEngine_AudioSource.set_spatialBlend(x,0.0);
					UnityEngine_AudioSource.set_reverbZoneMix(x,0.0);
					method_01 = 0xa;
					if (*(int *)&SunsetCourt_Sfx_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
						method_01 = extraout_x1_00;
					}
					pUVar3 = SunsetCourt_Sfx.Set(10,method_01);
					if (pUVar3 != null) {
						uVar2 = UnityEngine_Random.Range(0,(int)pUVar3.Length);
						if (x != null) {
							UnityEngine_AudioSource.set_clip(x,pUVar3[(int)uVar2]);
							UnityEngine_AudioSource.set_volume(x, *(float *)&SunsetCourt_Sfx_TypeInfo.interfaceOffsets[2].field_0xc * 0.35);
							fVar13 = UnityEngine_Random.Range(0.97,1.03);
							UnityEngine_AudioSource.set_pitch(x,fVar13 * 1.0);
							if (x == null) {
								FUN_059c2a60(0,"source",0);
								ThrowNullReferenceException();
							}
							lVar4 = x.m_CachedPtr;
							if (lVar4 != 0) {
								if (pcRam00000000063b7a40 == (code *)0x0) {
									pcRam00000000063b7a40 = (code *)func_0x02614fa0(&UNK_011966dd /* constant table: int[] {1953066581, 1735279993, 778399337, 1768191297} */);
								}
								(*pcRam00000000063b7a40)(lVar4,0);
								return;
							}
							FUN_05931e58(x,"source",0);
						}
					}
					ThrowNullReferenceException();
				}
		LAB_02956f28:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private void TickGunWall(Vector3 headPos, bool vrTrigEdge, bool desktopUse, float now, float dt)
	{
		System_String_o **ppSVar1;
		undefined1 auVar2 [12];
		bool bVar3;
		bool bVar4;
		System_Collections_Generic_List_StaffRoom_RackSlot__o *pSVar5;
		SunsetCourt_StaffRoom_RackSlot_o *pSVar6;
		SunsetCourt_StaffRoom_RackSlot_o *pSVar7;
		System_String_o *pSVar8;
		UnityEngine_Transform_o *pUVar9;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		SunsetCourt_VRPlayerRig_o *pSVar10;
		int iVar11;
		SunsetCourt_VRHand_o *pSVar12;
		SunsetCourt_StaffRoom_RackSlot_o **ppSVar13;
		SunsetCourt_StaffRoom_RackSlot_o *pSVar14;
		TMPro_TextMeshPro_o *pTVar15;
		float fVar16;
		float fVar17;
		float fVar18;
		float fVar19;
		float fVar20;
		float fVar21;
		float fVar22;
		UnityEngine_Vector3_o UVar23;
		UnityEngine_Vector3_o UVar24;
		UnityEngine_Ray_o UStack_b8;
		UnityEngine_Bounds_o UStack_a0;
		float fStack_34;

		pSVar5 = this.rack;
		UStack_a0.m_Center.x = 0.0;
		UStack_a0.m_Center.y = 0.0;
		UStack_a0.m_Center.z = 0.0;
		UStack_a0.m_Extents.x = 0.0;
		UStack_a0.m_Extents.y = 0.0;
		UStack_a0.m_Extents.z = 0.0;
		fStack_34 = 0.0;
		if (pSVar5 != null) {
			iVar11 = 0;
			do {
				if (pSVar5._size <= iVar11) {
					pSVar10 = this.rig;
					if (pSVar10 == null) break;
					if (pSVar10._XRActive_k__BackingField == false) {
						pUVar9 = pSVar10.head;
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						bVar3 = UnityEngine_Object.op_Inequality(pUVar9,null);
						pSVar6 = 0x0;
						if (!bVar3) goto LAB_02956550;
						if ((this.rig != null) && (pUVar9 = this.rig.head, pUVar9 != null)) {
							UVar23 = UnityEngine_Transform.get_position(pUVar9);
							if ((this.rig != null) && (pUVar9 = this.rig.head, pUVar9 != null)) {
								UVar24 = UnityEngine_Transform.get_forward(pUVar9);
								fVar18 = UVar24.z;
								fVar17 = UVar24.y;
								fVar20 = UVar24.x;
								if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
									func_0x02615088();
								}
								fVar19 = 0.0;
								fVar21 = 0.0;
								fVar22 = 0.0;
								fVar16 = SQRT(fVar18 * fVar18 + fVar20 * fVar20 + fVar17 * fVar17);
								if (1e-05 < fVar16) {
									fVar19 = fVar20 / fVar16;
									fVar21 = fVar17 / fVar16;
									fVar22 = fVar18 / fVar16;
								}
								pSVar5 = this.rack;
								if (pSVar5 != null) {
									fVar20 = 3.4;
									iVar11 = 0;
									pSVar6 = 0x0;
									goto LAB_02956498;
								}
							}
						}
						break;
					}
					pSVar12 = pSVar10.rightHand;
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar3 = UnityEngine_Object.op_Inequality(pSVar12,null);
					pSVar10 = this.rig;
					if (bVar3) {
						if ((pSVar10 == null) || (pSVar12 = pSVar10.rightHand, pSVar12 == null)) break;
						if (pSVar12._Tracked_k__BackingField != false) {
							UVar23 = SunsetCourt_VRHand.get_PalmPoint(pSVar12);
							pSVar6 = SunsetCourt_StaffRoom.FindNearestSlot(this,UVar23,0.24,method_00);
							if (pSVar6 == null) {
								pSVar10 = this.rig;
								goto LAB_02956330;
							}
							goto LAB_02956550;
						}
					}
					else {
		LAB_02956330:
						if (pSVar10 == null) break;
					}
					bVar3 = UnityEngine_Object.op_Inequality(pSVar10.leftHand,null);
					pSVar6 = 0x0;
					if (!bVar3) goto LAB_02956550;
					if ((this.rig != null) && (pSVar12 = this.rig.leftHand, pSVar12 != null)) {
						if (pSVar12._Tracked_k__BackingField == false) {
							pSVar6 = 0x0;
						}
						else {
							UVar23 = SunsetCourt_VRHand.get_PalmPoint(pSVar12);
							pSVar6 = SunsetCourt_StaffRoom.FindNearestSlot(this,UVar23,0.24,method_01);
						}
						goto LAB_02956550;
					}
					break;
				}
				method_02 = 0x0;
				pSVar6 =  System_Collections_Generic_List<__Canon>.get_Item(pSVar5,iVar11, 0x0);
				if (pSVar6 == null) break;
				if ((0.0 < pSVar6.respawnAt) && (pSVar6.respawnAt <= now)) {
					SunsetCourt_StaffRoom.SpawnDisplayGun(this,pSVar6,method_02);
				}
				pSVar5 = this.rack;
				iVar11 = iVar11 + 1;
			} while (pSVar5 != null);
		}
		goto LAB_02956768;
		LAB_02956550:
		bVar3 = SunsetCourt_OwnerGun.get_Exists();
		ppSVar13 = &this.highlightedSlot;
		if ((pSVar6 != *ppSVar13) || (this.promptWhileHolding != bVar3)) {
			this.highlightedSlot = pSVar6;
			func_0x02614f88(ppSVar13,pSVar6);
			this.promptWhileHolding = bVar3;
			bVar4 = UnityEngine_Object.op_Inequality(this.wallPromptText,null);
			if (bVar4) {
				pTVar15 = this.wallPromptText;
				pSVar8 = "SQUEEZE GRIP OR PULL TRIGGER NEAR A BLASTER TO TAKE IT";
				if (pSVar6 != null) {
					if ((pSVar6.spec == null) || (this.rig == null)) goto LAB_02956768;
					ppSVar1 = &" · PRESS E";
					if (!bVar3) {
						ppSVar1 = &" · PRESS E OR CLICK";
					}
					method = 0x0;
					if (this.rig._XRActive_k__BackingField != false) {
						ppSVar1 = &" · SQUEEZE GRIP OR TRIGGER";
					}
					pSVar8 = System_String.Concat("TAKE ",pSVar6.spec.title,*ppSVar1);
				}
				if (pTVar15 == null) goto LAB_02956768;
				(*(code *)(pTVar15.klass.vtable)._63_get_text.method) (pTVar15,pSVar8,(pTVar15.klass.vtable)._64_set_text.methodPtr);
			}
		}
		pSVar5 = this.rack;
		if (pSVar5 != null) {
			iVar11 = 0;
			while (iVar11 < pSVar5._size) {
				pSVar6 =  System_Collections_Generic_List<__Canon>.get_Item(pSVar5,iVar11, 0x0);
				if (pSVar6 == *ppSVar13) {
					if (pSVar6 == null) goto LAB_02956768;
					bVar3 = UnityEngine_Object.op_Inequality(pSVar6.displayView,null);
					fVar20 = 1.0;
					if (!bVar3) {
						fVar20 = 0.0;
					}
				}
				else {
					if (pSVar6 == null) goto LAB_02956768;
					bVar3 = false;
					fVar20 = 0.0;
				}
				fVar18 = pSVar6.hoverAmt;
				fVar17 = -(dt * 8.0);
				if (0.0 <= fVar20 - fVar18) {
					fVar17 = dt * 8.0;
				}
				fVar17 = fVar18 + fVar17;
				if (ABS(fVar20 - fVar18) <= dt * 8.0) {
					fVar17 = fVar20;
				}
				pSVar6.hoverAmt = fVar17;
				bVar4 = UnityEngine_Object.op_Inequality(pSVar6.glow,null);
				if (bVar4) {
					if (pSVar6.glow == null) goto LAB_02956768;
					bVar4 = UnityEngine_GameObject.get_activeSelf(pSVar6.glow);
					if (bVar3 != bVar4) {
						if (pSVar6.glow == null) goto LAB_02956768;
						UnityEngine_GameObject.SetActive(pSVar6.glow,bVar3);
					}
				}
				bVar3 = UnityEngine_Object.op_Inequality(pSVar6.displayView,null);
				if (bVar3) {
					if ((pSVar6.displayView == null) || (pUVar9 = UnityEngine_Component.get_transform(pSVar6.displayView), pUVar9 == null)) goto LAB_02956768;
					auVar2._4_8_ = 0;
					auVar2._0_4_ = pSVar6.hoverAmt * -0.045;
					UnityEngine_Transform.set_localPosition(pUVar9,(UnityEngine_Vector3_o)(auVar2 << 0x40));
				}
				pSVar5 = this.rack;
				iVar11 = iVar11 + 1;
				if (pSVar5 == null) goto LAB_02956768;
			}
			if (((desktopUse) && (*ppSVar13 != null)) && (this.wallGrabCooldown <= now)) {
				if (this.rig == null) goto LAB_02956768;
				SunsetCourt_StaffRoom.TakeFromSlot(this,*ppSVar13,this.rig.rightHand,method);
			}
			return;
		}
		goto LAB_02956768;
		while( true ) {
			bVar3 = UnityEngine_Object.op_Equality(pSVar7.displayView,null);
			pSVar14 = pSVar6;
			fVar17 = fVar20;
			if ((!bVar3) && (pSVar7.respawnAt <= 0.0)) {
				UStack_a0._8_8_ = *(undefined8 *)&(pSVar7.grab).m_Center.z;
				UStack_a0.m_Center.x = (pSVar7.grab).m_Center.x;
				UStack_a0.m_Center.y = (pSVar7.grab).m_Center.y;
				UStack_a0.m_Extents.y = (pSVar7.grab).m_Extents.y;
				UStack_a0.m_Extents.z = (pSVar7.grab).m_Extents.z;
				UnityEngine_Bounds.Expand(&UStack_a0,0.05);
				method = 0x0;
				UStack_b8.m_Origin.x = UVar23.x;
				UStack_b8.m_Origin.y = UVar23.y;
				UStack_b8.m_Origin.z = UVar23.z;
				UStack_b8.m_Direction.x = fVar19;
				UStack_b8.m_Direction.y = fVar21;
				UStack_b8.m_Direction.z = fVar22;
				bVar3 = UnityEngine_Bounds.IntersectRayAABB(&UStack_b8,&UStack_a0,&fStack_34);
				pSVar14 = pSVar7;
				fVar17 = fStack_34;
				if (!bVar3 || fVar20 <= fStack_34) {
					pSVar14 = pSVar6;
					fVar17 = fVar20;
				}
			}
			fVar20 = fVar17;
			pSVar5 = this.rack;
			iVar11 = iVar11 + 1;
			pSVar6 = pSVar14;
			if (pSVar5 == null) break;
		LAB_02956498:
			if (pSVar5._size <= iVar11) goto LAB_02956550;
			pSVar7 =  System_Collections_Generic_List<__Canon>.get_Item(pSVar5,iVar11, 0x0);
			if (pSVar7 == null) break;
		}
		LAB_02956768:
		ThrowNullReferenceException();
	}

	private void TickTagConsole(Vector3 headPos, bool vrTrigEdge, bool desktopKey, float now)
	{
		bool bVar1;
		bool bVar2;
		UnityEngine_GameObject_o *pUVar3;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *method_02;
		Il2CppRuntimeInterfaceOffsetPair *pIVar4;
		UnityEngine_Transform_o *pUVar5;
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
		undefined8 uStack_80;
		float fStack_78;

		pUVar5 = this.tagBtnTransform;
		fStack_78 = 0.0;
		uStack_80 = 0;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Equality(pUVar5,null);
		if (bVar1) {
			return;
		}
		if (now < this.tagPressCooldown) {
			return;
		}
		if (this.tagBtnTransform == null) goto LAB_02956c2c;
		UVar15 = UnityEngine_Transform.get_position(this.tagBtnTransform);
		bVar1 = SunsetCourt_StaffRoom.HandNear(this,UVar15,0.24,method_00);
		bVar2 = UnityEngine_Object.op_Inequality(this.cycleBtnTransform,null);
		method_02 = extraout_x1;
		if (bVar2) {
			if ((this.cycleBtnTransform == null) || (pUVar3 = UnityEngine_Component.get_gameObject(this.cycleBtnTransform), pUVar3 == null)) goto LAB_02956c2c;
			bVar2 = UnityEngine_GameObject.get_activeSelf(pUVar3);
			method_02 = extraout_x1_00;
			if (!bVar2) goto LAB_029568e0;
			if (this.cycleBtnTransform == null) goto LAB_02956c2c;
			UVar15 = UnityEngine_Transform.get_position(this.cycleBtnTransform);
			bVar2 = SunsetCourt_StaffRoom.HandNear(this,UVar15,0.2,method_01);
			method_02 = extraout_x1_01;
		}
		else {
		LAB_029568e0:
			bVar2 = false;
		}
		if (!bVar1 && bVar2 == false) {
			if (this.rig == null) goto LAB_02956c2c;
			bVar2 = UnityEngine_Object.op_Inequality(this.rig.head,null);
			if (bVar2) {
				if (this.tagBtnTransform == null) goto LAB_02956c2c;
				UVar15 = UnityEngine_Transform.get_position(this.tagBtnTransform);
				method_02 = extraout_x1_03;
				if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
					method_02 = extraout_x1_05;
				}
				bVar2 = false;
				if ((vrTrigEdge || desktopKey) && (fVar6 = headPos.x - UVar15.x, fVar8 = headPos.y - UVar15.y, fVar10 = headPos.z - UVar15.z, SQRT(fVar10 * fVar10 + fVar6 * fVar6 + fVar8 * fVar8) < 2.6)) {
					if ((this.rig == null) || (pUVar5 = this.rig.head, pUVar5 == null)) {
		LAB_02956c2c:
						ThrowNullReferenceException();
					}
					UVar15 = UnityEngine_Transform.get_forward(pUVar5);
					fVar10 = UVar15.z;
					fVar8 = UVar15.y;
					fVar6 = UVar15.x;
					if (this.tagBtnTransform == null) goto LAB_02956c2c;
					UVar15 = UnityEngine_Transform.get_position(this.tagBtnTransform);
					if ((this.rig == null) || (pUVar5 = this.rig.head, pUVar5 == null)) goto LAB_02956c2c;
					UVar16 = UnityEngine_Transform.get_position(pUVar5);
					fVar12 = UVar15.x - UVar16.x;
					fVar13 = UVar15.y - UVar16.y;
					fVar14 = UVar15.z - UVar16.z;
					uStack_80 = CONCAT44(fVar13,fVar12);
					fStack_78 = fVar14;
					if (*(int *)&System_Math_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					fVar7 = SQRT(fVar12 * fVar12 + fVar13 * fVar13 + fVar14 * fVar14);
					if (fVar7 <= 1e-05) {
						pIVar4 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
						fVar12 = *(float *)&pIVar4.interfaceType;
						fVar13 = *(float *)((long)&pIVar4.interfaceType + 4);
						fVar14 = (float)pIVar4.offset;
					}
					else {
						fVar12 = fVar12 / fVar7;
						fVar13 = fVar13 / fVar7;
						fVar14 = fVar14 / fVar7;
					}
					bVar2 = UnityEngine_Object.op_Inequality(this.cycleBtnTransform, 0x0);
					if (bVar2) {
						if (this.cycleBtnTransform == null) goto LAB_02956c2c;
						UVar15 = UnityEngine_Transform.get_position(this.cycleBtnTransform);
						if ((this.rig == null) || (pUVar5 = this.rig.head, pUVar5 == null)) goto LAB_02956c2c;
						UVar16 = UnityEngine_Transform.get_position(pUVar5);
						fVar9 = UVar15.y - UVar16.y;
						fVar11 = UVar15.z - UVar16.z;
						uStack_80 = CONCAT44(fVar9,UVar15.x - UVar16.x);
						fStack_78 = fVar11;
						fVar7 = (float)func_0x02793018(&uStack_80,0);
					}
					else {
						pIVar4 = UnityEngine_Vector3_TypeInfo.interfaceOffsets;
						fVar7 = *(float *)&pIVar4.interfaceType;
						fVar9 = *(float *)((long)&pIVar4.interfaceType + 4);
						fVar11 = (float)pIVar4.offset;
					}
					bVar2 = UnityEngine_Object.op_Inequality(this.cycleBtnTransform, 0x0);
					method_02 = extraout_x1_06;
					if (bVar2) {
						if ((this.cycleBtnTransform == null) || (pUVar3 = UnityEngine_Component.get_gameObject(this.cycleBtnTransform), pUVar3 == null)) goto LAB_02956c2c;
						bVar2 = UnityEngine_GameObject.get_activeSelf(pUVar3);
						method_02 = extraout_x1_07;
						if (((bVar2) && (fVar7 = fVar10 * fVar11 + fVar6 * fVar7 + fVar8 * fVar9, 0.94 < fVar7)) && (fVar10 * fVar14 + fVar6 * fVar12 + fVar8 * fVar13 < fVar7)) {
							bVar2 = true;
							goto joined_r0x02956a70;
						}
					}
					if ((fVar10 * fVar14 + fVar6 * fVar12 + fVar8 * fVar13 <= 0.8) && (!desktopKey)) {
						return;
					}
					goto LAB_02956a74;
				}
			}
			else {
				bVar2 = false;
				method_02 = extraout_x1_02;
			}
		}
		joined_r0x02956a70:
		if (!bVar1) {
			if (bVar2 == false) {
				return;
			}
			this.tagPressCooldown = now + 0.45;
			SunsetCourt_StaffRoom.CycleAssignedTag(this,method_02);
			return;
		}
		LAB_02956a74:
		this.tagPressCooldown = now + 0.45;
		SunsetCourt_StaffRoom.ToggleAssignedTag(this,method_02);
		return;
	}

	private void ToggleAssignedTag()
	{
		System_String_o **ppSVar1;
		uint uVar2;
		int iVar3;
		UnityEngine_Object_c *pUVar4;
		char cVar5;
		bool bVar6;
		bool bVar7;
		bool bVar8;
		UnityEngine_GameObject_o *pUVar9;
		System_String_o *pSVar10;
		SunsetCourt_StaffRoom_c *pSVar11;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *pMVar12;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		MethodInfo *extraout_x1_11;
		MethodInfo *extraout_x1_12;
		MethodInfo *extraout_x1_13;
		MethodInfo *method_01;
		undefined8 uVar13;
		int s;
		ulong uVar14;
		TMPro_TextMeshPro_o *pTVar15;
		SunsetCourt_ModGuard_TagDef_array *pSVar16;
		ulong uVar17;
		SunsetCourt_ModGuard_TagDef_o *pSVar18;
		undefined4 uVar19;
		undefined4 uVar20;
		undefined4 uVar21;
		undefined4 uVar22;
		undefined4 uVar23;
		undefined4 uVar24;
		UnityEngine_Color_o c;
		UnityEngine_Color_o c_00;
		undefined8 uStack_c0;
		UnityEngine_Color_o UStack_b0;
		SunsetCourt_RoleTag_o SStack_a0;
		undefined4 uStack_74;
		UnityEngine_Color_o UStack_70;

		if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_ModGuard_TypeInfo,method);
			method = extraout_x1_09;
		}
		if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_ModGuard_TypeInfo,method);
			method = extraout_x1_11;
		}
		pSVar16 =  SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[0x13].interfaceType;
		if ((pSVar16 == null) || (pSVar16.Length == 0)) {
			if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_StaffRoom_TypeInfo,method);
			}
			if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			iVar3 = SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets.offset;
			if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			cVar5 = cRam000000000639d910;
			pSVar11 = SunsetCourt_StaffRoom_TypeInfo;
			*(byte *)&SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets.offset = (byte)iVar3 ^ 1;
			if (cVar5 == '\0') {
				func_0x02614fd4(&SunsetCourt_StaffRoom_TypeInfo);
				cRam000000000639d910 = '\x01';
				pSVar11 = SunsetCourt_StaffRoom_TypeInfo;
			}
			if (*(int *)&pSVar11.field_0xdc == 0) {
				func_0x02615088();
				pSVar11 = SunsetCourt_StaffRoom_TypeInfo;
			}
			iVar3 = pSVar11.interfaceOffsets.offset;
			if (*(int *)&SunsetCourt_PlayerProfile_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_PlayerProfile_TypeInfo);
			}
			SunsetCourt_PlayerProfile.set_BadgeOn((char)iVar3 == '\0');
			if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			iVar3 = *(int *)&SunsetCourt_Sfx_TypeInfo.field_0xdc;
			s = 10;
			if ((char)SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets.offset != '\0') {
				s = 0x1e;
			}
		}
		else {
			if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar8 = System_String.IsNullOrEmpty(*(System_String_o **) &SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[0x13].offset);
			if (bVar8) {
				pMVar12 = extraout_x1_12;
				if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
					pMVar12 = extraout_x1_13;
				}
				pSVar10 = SunsetCourt_StaffRoom.FindAssignedTagId(pSVar16,pMVar12);
				if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				*(undefined1 *)&SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets.offset = 0;
				bVar8 = System_String.IsNullOrEmpty(pSVar10);
				if (!bVar8) {
					if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					if (*(char *)&SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[0x14].interfaceType == '\0') {
						SunsetCourt_ModGuard.WearTag(pSVar10);
					}
				}
				s = 10;
			}
			else {
				if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
					func_0x02615088(SunsetCourt_ModGuard_TypeInfo);
				}
				uVar13 = *(undefined8 *)&SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[0x13].offset;
				if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				pSVar11 = SunsetCourt_StaffRoom_TypeInfo;
				*(undefined8 *)&SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets[2].offset = uVar13;
				func_0x02614f88(&pSVar11.interfaceOffsets[2].offset,uVar13);
				if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				cVar5 = cRam000000000639d9ed;
				*(undefined1 *)&SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets.offset = 1;
				if (cVar5 == '\0') {
					func_0x02614fd4(&SunsetCourt_ModGuard_TypeInfo);
					cRam000000000639d9ed = '\x01';
				}
				if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				if (*(char *)&SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[0x14].interfaceType == '\0') {
					SunsetCourt_ModGuard.WearTag("");
				}
				s = 0x1e;
			}
			iVar3 = *(int *)&SunsetCourt_Sfx_TypeInfo.field_0xdc;
		}
		if (iVar3 == 0) {
			func_0x02615088();
		}
		SunsetCourt_Sfx.Play2D(s,0.55,1.0);
		SunsetCourt_StaffRoom.PulseHands(this,method_01);
		uVar13 = 0;
		UStack_70.r = 0.0;
		UStack_70.g = 0.0;
		UStack_70.b = 0.0;
		UStack_70.a = 0.0;
		uStack_74 = 0;
		if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			uVar13 = extraout_x1_00;
		}
		if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pUVar4 = UnityEngine_Object_TypeInfo;
		pTVar15 = this.tagTitleText;
		this.lastModVer = SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[10].offset;
		if (*(int *)&pUVar4.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar8 = UnityEngine_Object.op_Equality(pTVar15,null);
		if (bVar8) {
			return;
		}
		if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pSVar16 =  SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[0x13].interfaceType;
		if (pSVar16 == null) {
			bVar8 = false;
		}
		else {
			bVar8 = pSVar16.Length != 0;
		}
		if (*(int *)&SunsetCourt_NameTag_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			if (bVar8) goto LAB_02951704;
		LAB_0295178c:
			if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar6 = (char)SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets.offset == '\0';
			if (*(int *)&SunsetCourt_OwnNameService_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (*(int *)&SunsetCourt_OwnNameService_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pSVar10 = SunsetCourt_Staff.TitleForAlias( SunsetCourt_OwnNameService_TypeInfo.interfaceOffsets[2].interfaceType);
			bVar7 = System_String.IsNullOrEmpty(pSVar10);
			if (bVar7) {
				pSVar10 = SunsetCourt_Staff.get_LocalTitle();
			}
			else {
				if (pSVar10 == null) goto LAB_02951cb8;
				pSVar10 = System_String.ToUpperInvariant(pSVar10);
			}
			SunsetCourt_RoleTag.Builtin(&SStack_a0,pSVar10);
			UStack_b0.r = SStack_a0.from.r;
			UStack_b0.g = SStack_a0.from.g;
			uStack_c0 = SStack_a0.from._8_8_;
		}
		else {
			if (!bVar8) goto LAB_0295178c;
		LAB_02951704:
			UStack_b0._0_8_ = *(undefined8 *)((long)&SunsetCourt_NameTag_TypeInfo.interfaceOffsets.interfaceType + 4);
			uStack_c0 = *(undefined8 *)&SunsetCourt_NameTag_TypeInfo.interfaceOffsets.field_0xc;
			if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar6 = System_String.IsNullOrEmpty(*(System_String_o **) &SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[0x13].offset);
			pMVar12 = extraout_x1_01;
			if (bVar6) {
				if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
					pMVar12 = extraout_x1_02;
				}
		LAB_029518a8:
				pSVar10 = SunsetCourt_StaffRoom.FindAssignedTagId(pSVar16,pMVar12);
				bVar6 = false;
			}
			else {
				if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
					pMVar12 = extraout_x1_03;
				}
				if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
					pMVar12 = extraout_x1_05;
				}
				if ((char)SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets.offset != '\0') goto LAB_029518a8;
				if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar6 = true;
				pSVar10 = *(System_String_o **)&SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[0x13].offset;
			}
			if (pSVar16 == null) goto LAB_02951cb8;
			if (0 < (int)pSVar16.Length) {
				uVar17 = 0;
				uVar14 = pSVar16.Length & 0xffffffff;
				do {
					if (uVar14 <= uVar17) {
		LAB_02951cb4:
						ThrowIndexOutOfRangeException();
					}
					if ((pSVar16[uVar17] != null) && (bVar7 = System_String.op_Equality(pSVar16[uVar17].id,pSVar10), bVar7)) {
						if ((uint)pSVar16.Length <= (uint)uVar17) goto LAB_02951cb4;
						pSVar18 = pSVar16[uVar17];
						if (pSVar18 != null) {
							bVar7 = System_String.IsNullOrEmpty(pSVar18.text);
							if (bVar7) {
								pSVar10 = SunsetCourt_Staff.get_LocalTitle();
							}
							else {
								if (pSVar18.text == null) goto LAB_02951cb8;
								pSVar10 = System_String.ToUpperInvariant(pSVar18.text);
							}
							bVar7 = System_String.IsNullOrEmpty(pSVar18.color);
							if ((!bVar7) && (bVar7 = UnityEngine_ColorUtility.TryParseHtmlString(pSVar18.color,&UStack_70), bVar7)) {
								UStack_b0.r = UStack_70.r;
								UStack_b0.g = UStack_70.g;
								uStack_c0 = UStack_70._8_8_;
							}
							goto LAB_02951948;
						}
						break;
					}
					uVar2 = (uint)pSVar16.Length;
					uVar14 = (ulong)uVar2;
					uVar17 = uVar17 + 1;
				} while ((long)uVar17 < (long)(int)uVar2);
			}
			pSVar10 = SunsetCourt_Staff.get_LocalTitle();
		}
		LAB_02951948:
		pTVar15 = this.tagTitleText;
		if (pTVar15 != null) {
			(*(code *)(pTVar15.klass.vtable)._63_get_text.method) (pTVar15,pSVar10,(pTVar15.klass.vtable)._64_set_text.methodPtr);
			pTVar15 = this.tagTitleText;
			if (pTVar15 != null) {
				(*(code *)(pTVar15.klass.vtable)._22_get_color.method) (UStack_b0._0_8_,UStack_b0.g,uStack_c0,SUB84(uStack_c0,4),pTVar15, (pTVar15.klass.vtable)._23_set_color.methodPtr);
				pTVar15 = this.tagStatusText;
				if (pTVar15 != null) {
					ppSVar1 = &"TAG STATUS: ON (VISIBLE TO LOBBY)";
					if (!bVar6) {
						ppSVar1 = &"TAG STATUS: OFF (HIDDEN)";
					}
					(*(code *)(pTVar15.klass.vtable)._63_get_text.method) (pTVar15,*ppSVar1,(pTVar15.klass.vtable)._64_set_text.methodPtr);
					pTVar15 = this.tagStatusText;
					if (pTVar15 != null) {
						uVar21 = 0x3f75c28f;
						uVar22 = 0x3f47ae14;
						uVar19 = 0x3e99999a;
						if (!bVar6) {
							uVar19 = 0x3f2e147b;
						}
						uVar20 = 0x3f0f5c29;
						uVar23 = uVar21;
						if (!bVar6) {
							uVar20 = uVar22;
							uVar23 = 0x3f3851ec;
						}
						(*(code *)(pTVar15.klass.vtable)._22_get_color.method) (uVar19,uVar23,uVar20,0x3f800000,pTVar15, (pTVar15.klass.vtable)._23_set_color.methodPtr);
						bVar7 = UnityEngine_Object.op_Inequality(this.tagBtnLabel,null);
						pMVar12 = extraout_x1_06;
						if (bVar7) {
							pTVar15 = this.tagBtnLabel;
							if (pTVar15 == null) goto LAB_02951cb8;
							ppSVar1 = &"TURN TAG OFF";
							if (!bVar6) {
								ppSVar1 = &"TURN TAG ON";
							}
							(*(code *)(pTVar15.klass.vtable)._63_get_text.method) (pTVar15,*ppSVar1,(pTVar15.klass.vtable)._64_set_text.methodPtr);
							pMVar12 = extraout_x1_07;
						}
						if (bVar6) {
							uVar23 = 0x3f000000;
							uVar24 = 0x3e3851ec;
							uVar20 = 0x3e6147ae;
							uVar22 = 0x3e75c28f;
							uVar19 = 0x3f570a3d;
						}
						else {
							uVar24 = 0x3ee66666;
							uVar21 = 0x3ef5c28f;
							uVar23 = 0x3f0a3d71;
							uVar20 = 0x3ed70a3d;
							uVar19 = 0x3e0f5c29;
						}
						c.g = (float)uVar22;
						c.r = (float)uVar19;
						c.a = 1.0;
						c.b = (float)uVar20;
						SunsetCourt_StaffRoom.SetMatColor(this.tagBtnMat,c,0.65,pMVar12);
						c_00.g = (float)uVar21;
						c_00.r = (float)uVar24;
						c_00.a = 1.0;
						c_00.b = (float)uVar23;
						SunsetCourt_StaffRoom.SetMatColor(this.tagLedMat,c_00,1.4,method_00);
						bVar6 = UnityEngine_Object.op_Inequality(this.cycleBtnTransform, 0x0);
						if (!bVar6) {
							return;
						}
						if (bVar8) {
							if (pSVar16 == null) goto LAB_02951cb8;
							bVar8 = 1 < (int)pSVar16.Length;
						}
						else {
							bVar8 = false;
						}
						if ((this.cycleBtnTransform != null) && (pUVar9 = UnityEngine_Component.get_gameObject(this.cycleBtnTransform), pUVar9 != null)) {
							UnityEngine_GameObject.SetActive(pUVar9,bVar8);
							bVar6 = UnityEngine_Object.op_Inequality(this.cycleBtnLabel, 0x0);
							if (!bVar6) {
								return;
							}
							if ((this.cycleBtnLabel != null) && (pUVar9 = UnityEngine_Component.get_gameObject(this.cycleBtnLabel), pUVar9 != null))
							{
								UnityEngine_GameObject.SetActive(pUVar9,bVar8);
								if (!bVar8) {
									return;
								}
								if (pSVar16 != null) {
									pTVar15 = this.cycleBtnLabel;
									uStack_74 = (undefined4)pSVar16.Length;
									pSVar10 = System_Int32.ToString((int)&uStack_74);
									pSVar10 = System_String.Concat("SWITCH TAG (",pSVar10," ASSIGNED)");
									if (pTVar15 != null) {
										(*(code *)(pTVar15.klass.vtable)._63_get_text.method) (pTVar15,pSVar10,(pTVar15.klass.vtable)._64_set_text.methodPtr);
										return;
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_02951cb8:
		ThrowNullReferenceException();
	}

	private void CycleAssignedTag()
	{
		System_String_o **ppSVar1;
		uint uVar2;
		int iVar3;
		Il2CppRuntimeInterfaceOffsetPair *pIVar4;
		UnityEngine_Object_c *pUVar5;
		SunsetCourt_StaffRoom_c *pSVar6;
		bool bVar7;
		bool bVar8;
		bool bVar9;
		UnityEngine_GameObject_o *pUVar10;
		undefined8 extraout_x1;
		undefined8 extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *pMVar11;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_08;
		MethodInfo *extraout_x1_09;
		MethodInfo *extraout_x1_10;
		MethodInfo *method_01;
		uint uVar12;
		ulong uVar13;
		char *pcVar14;
		int iVar15;
		void *pvVar16;
		TMPro_TextMeshPro_o *pTVar17;
		SunsetCourt_ModGuard_TagDef_array *tags;
		System_String_o *pSVar18;
		undefined8 uVar19;
		Il2CppClass *pIVar20;
		char *pcVar21;
		ulong uVar22;
		SunsetCourt_ModGuard_TagDef_o *pSVar23;
		void **ppvVar24;
		undefined4 uVar25;
		undefined4 uVar26;
		undefined4 uVar27;
		undefined4 uVar28;
		undefined4 uVar29;
		undefined4 uVar30;
		UnityEngine_Color_o c;
		UnityEngine_Color_o c_00;
		undefined8 uStack_c0;
		UnityEngine_Color_o UStack_b0;
		SunsetCourt_RoleTag_o SStack_a0;
		undefined4 uStack_74;
		UnityEngine_Color_o UStack_70;

		if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_ModGuard_TypeInfo,method);
			method = extraout_x1_09;
		}
		if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_ModGuard_TypeInfo,method);
		}
		pIVar20 = SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[0x13].interfaceType;
		if ((pIVar20 == null) || (*(int *)&pIVar20.namespaze < 2)) {
			return;
		}
		if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(char *)&SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[0x14].interfaceType != '\0') {
			return;
		}
		if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar8 = System_String.IsNullOrEmpty(*(System_String_o **) &SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[0x13].offset);
		if (bVar8) {
			if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pIVar4 = SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets + 2;
		}
		else {
			if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pIVar4 = SunsetCourt_ModGuard_TypeInfo.interfaceOffsets + 0x13;
		}
		pcVar14 = pIVar20.namespaze;
		if ((int)pcVar14 < 1) {
			iVar15 = 0;
		}
		else {
			pSVar18 = *(System_String_o **)&pIVar4.offset;
			pcVar21 = (char *)0x0;
			pcVar14 = (char *)((ulong)pcVar14 & 0xffffffff);
			do {
				if (pcVar14 <= pcVar21) goto LAB_02957838;
				pvVar16 = (&(pIVar20.byval_arg).data)[(long)pcVar21];
				if (pvVar16 != (void *)0x0) {
					bVar9 = System_String.op_Equality(*(System_String_o **)((long)pvVar16 + 0x10),pSVar18);
					pcVar14 = (char *)(ulong)*(uint *)&pIVar20.namespaze;
					if (bVar9) {
						iVar15 = (int)pcVar21 + 1;
						goto LAB_02957734;
					}
				}
				pcVar21 = pcVar21 + 1;
			} while ((long)pcVar21 < (long)(int)pcVar14);
			iVar15 = 0;
		}
		LAB_02957734:
		iVar3 = 0;
		uVar12 = (uint)pcVar14;
		if (uVar12 != 0) {
			iVar3 = iVar15 / (int)uVar12;
		}
		uVar2 = iVar15 - iVar3 * uVar12;
		if (uVar12 <= uVar2) {
		LAB_02957838:
			ThrowIndexOutOfRangeException();
		}
		ppvVar24 = &(pIVar20.byval_arg).data + (int)uVar2;
		pvVar16 = *ppvVar24;
		if (pvVar16 == (void *)0x0) {
			return;
		}
		uVar19 = *(undefined8 *)((long)pvVar16 + 0x10);
		if ((!bVar8) && (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0)) {
			func_0x02615088();
		}
		pSVar6 = SunsetCourt_StaffRoom_TypeInfo;
		*(undefined8 *)&SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets[2].offset = uVar19;
		func_0x02614f88(&pSVar6.interfaceOffsets[2].offset,uVar19);
		if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		*(undefined1 *)&SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets.offset = 0;
		if (*(uint *)&pIVar20.namespaze <= uVar2) goto LAB_02957838;
		pvVar16 = *ppvVar24;
		SunsetCourt_ModGuard.WearTag(*(System_String_o **)((long)pvVar16 + 0x10));
		if (*(int *)&SunsetCourt_Sfx_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		SunsetCourt_Sfx.Play2D(10,0.5,1.0);
		SunsetCourt_StaffRoom.PulseHands(this,method_01);
		uVar19 = 0;
		UStack_70.r = 0.0;
		UStack_70.g = 0.0;
		UStack_70.b = 0.0;
		UStack_70.a = 0.0;
		uStack_74 = 0;
		if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			uVar19 = extraout_x1_00;
		}
		if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pUVar5 = UnityEngine_Object_TypeInfo;
		pTVar17 = this.tagTitleText;
		this.lastModVer = SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[10].offset;
		if (*(int *)&pUVar5.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar8 = UnityEngine_Object.op_Equality(pTVar17,null);
		if (bVar8) {
			return;
		}
		if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		tags =  SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[0x13].interfaceType;
		if (tags == null) {
			bVar8 = false;
		}
		else {
			bVar8 = tags.Length != 0;
		}
		if (*(int *)&SunsetCourt_NameTag_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			if (!bVar8) goto LAB_0295178c;
		LAB_02951704:
			UStack_b0._0_8_ = *(undefined8 *)((long)&SunsetCourt_NameTag_TypeInfo.interfaceOffsets.interfaceType + 4);
			uStack_c0 = *(undefined8 *)&SunsetCourt_NameTag_TypeInfo.interfaceOffsets.field_0xc;
			if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar9 = System_String.IsNullOrEmpty(*(System_String_o **) &SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[0x13].offset);
			pMVar11 = extraout_x1_01;
			if (bVar9) {
				if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
					pMVar11 = extraout_x1_02;
				}
		LAB_029518a8:
				pSVar18 = SunsetCourt_StaffRoom.FindAssignedTagId(tags,pMVar11);
				bVar9 = false;
			}
			else {
				if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
					pMVar11 = extraout_x1_03;
				}
				if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
					pMVar11 = extraout_x1_05;
				}
				if ((char)SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets.offset != '\0') goto LAB_029518a8;
				if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar9 = true;
				pSVar18 = *(System_String_o **)&SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[0x13].offset;
			}
			if (tags == null) goto LAB_02951cb8;
			if (0 < (int)tags.Length) {
				uVar22 = 0;
				uVar13 = tags.Length & 0xffffffff;
				do {
					if (uVar13 <= uVar22) {
		LAB_02951cb4:
						ThrowIndexOutOfRangeException();
					}
					if ((tags[uVar22] != null) && (bVar7 = System_String.op_Equality(tags[uVar22].id,pSVar18), bVar7)) {
						if ((uint)tags.Length <= (uint)uVar22) goto LAB_02951cb4;
						pSVar23 = tags[uVar22];
						if (pSVar23 != null) {
							bVar7 = System_String.IsNullOrEmpty(pSVar23.text);
							if (bVar7) {
								pSVar18 = SunsetCourt_Staff.get_LocalTitle();
							}
							else {
								if (pSVar23.text == null) goto LAB_02951cb8;
								pSVar18 = System_String.ToUpperInvariant(pSVar23.text);
							}
							bVar7 = System_String.IsNullOrEmpty(pSVar23.color);
							if ((!bVar7) && (bVar7 = UnityEngine_ColorUtility.TryParseHtmlString(pSVar23.color,&UStack_70), bVar7)) {
								UStack_b0.r = UStack_70.r;
								UStack_b0.g = UStack_70.g;
								uStack_c0 = UStack_70._8_8_;
							}
							goto LAB_02951948;
						}
						break;
					}
					uVar12 = (uint)tags.Length;
					uVar13 = (ulong)uVar12;
					uVar22 = uVar22 + 1;
				} while ((long)uVar22 < (long)(int)uVar12);
			}
			pSVar18 = SunsetCourt_Staff.get_LocalTitle();
		}
		else {
			if (bVar8) goto LAB_02951704;
		LAB_0295178c:
			if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar9 = (char)SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets.offset == '\0';
			if (*(int *)&SunsetCourt_OwnNameService_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (*(int *)&SunsetCourt_OwnNameService_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pSVar18 = SunsetCourt_Staff.TitleForAlias( SunsetCourt_OwnNameService_TypeInfo.interfaceOffsets[2].interfaceType);
			bVar7 = System_String.IsNullOrEmpty(pSVar18);
			if (bVar7) {
				pSVar18 = SunsetCourt_Staff.get_LocalTitle();
			}
			else {
				if (pSVar18 == null) goto LAB_02951cb8;
				pSVar18 = System_String.ToUpperInvariant(pSVar18);
			}
			SunsetCourt_RoleTag.Builtin(&SStack_a0,pSVar18);
			UStack_b0.r = SStack_a0.from.r;
			UStack_b0.g = SStack_a0.from.g;
			uStack_c0 = SStack_a0.from._8_8_;
		}
		LAB_02951948:
		pTVar17 = this.tagTitleText;
		if (pTVar17 != null) {
			(*(code *)(pTVar17.klass.vtable)._63_get_text.method) (pTVar17,pSVar18,(pTVar17.klass.vtable)._64_set_text.methodPtr);
			pTVar17 = this.tagTitleText;
			if (pTVar17 != null) {
				(*(code *)(pTVar17.klass.vtable)._22_get_color.method) (UStack_b0._0_8_,UStack_b0.g,uStack_c0,SUB84(uStack_c0,4),pTVar17, (pTVar17.klass.vtable)._23_set_color.methodPtr);
				pTVar17 = this.tagStatusText;
				if (pTVar17 != null) {
					ppSVar1 = &"TAG STATUS: ON (VISIBLE TO LOBBY)";
					if (!bVar9) {
						ppSVar1 = &"TAG STATUS: OFF (HIDDEN)";
					}
					(*(code *)(pTVar17.klass.vtable)._63_get_text.method) (pTVar17,*ppSVar1,(pTVar17.klass.vtable)._64_set_text.methodPtr);
					pTVar17 = this.tagStatusText;
					if (pTVar17 != null) {
						uVar27 = 0x3f75c28f;
						uVar28 = 0x3f47ae14;
						uVar25 = 0x3e99999a;
						if (!bVar9) {
							uVar25 = 0x3f2e147b;
						}
						uVar26 = 0x3f0f5c29;
						uVar29 = uVar27;
						if (!bVar9) {
							uVar26 = uVar28;
							uVar29 = 0x3f3851ec;
						}
						(*(code *)(pTVar17.klass.vtable)._22_get_color.method) (uVar25,uVar29,uVar26,0x3f800000,pTVar17, (pTVar17.klass.vtable)._23_set_color.methodPtr);
						bVar7 = UnityEngine_Object.op_Inequality(this.tagBtnLabel,null);
						pMVar11 = extraout_x1_06;
						if (bVar7) {
							pTVar17 = this.tagBtnLabel;
							if (pTVar17 == null) goto LAB_02951cb8;
							ppSVar1 = &"TURN TAG OFF";
							if (!bVar9) {
								ppSVar1 = &"TURN TAG ON";
							}
							(*(code *)(pTVar17.klass.vtable)._63_get_text.method) (pTVar17,*ppSVar1,(pTVar17.klass.vtable)._64_set_text.methodPtr);
							pMVar11 = extraout_x1_07;
						}
						if (bVar9) {
							uVar29 = 0x3f000000;
							uVar30 = 0x3e3851ec;
							uVar26 = 0x3e6147ae;
							uVar28 = 0x3e75c28f;
							uVar25 = 0x3f570a3d;
						}
						else {
							uVar30 = 0x3ee66666;
							uVar27 = 0x3ef5c28f;
							uVar29 = 0x3f0a3d71;
							uVar26 = 0x3ed70a3d;
							uVar25 = 0x3e0f5c29;
						}
						c.g = (float)uVar28;
						c.r = (float)uVar25;
						c.a = 1.0;
						c.b = (float)uVar26;
						SunsetCourt_StaffRoom.SetMatColor(this.tagBtnMat,c,0.65,pMVar11);
						c_00.g = (float)uVar27;
						c_00.r = (float)uVar30;
						c_00.a = 1.0;
						c_00.b = (float)uVar29;
						SunsetCourt_StaffRoom.SetMatColor(this.tagLedMat,c_00,1.4,method_00);
						bVar9 = UnityEngine_Object.op_Inequality(this.cycleBtnTransform, 0x0);
						if (!bVar9) {
							return;
						}
						if (bVar8) {
							if (tags == null) goto LAB_02951cb8;
							bVar8 = 1 < (int)tags.Length;
						}
						else {
							bVar8 = false;
						}
						if ((this.cycleBtnTransform != null) && (pUVar10 = UnityEngine_Component.get_gameObject(this.cycleBtnTransform), pUVar10 != null))
						{
							UnityEngine_GameObject.SetActive(pUVar10,bVar8);
							bVar9 = UnityEngine_Object.op_Inequality(this.cycleBtnLabel, 0x0);
							if (!bVar9) {
								return;
							}
							if ((this.cycleBtnLabel != null) && (pUVar10 = UnityEngine_Component.get_gameObject(this.cycleBtnLabel), pUVar10 != null)) {
								UnityEngine_GameObject.SetActive(pUVar10,bVar8);
								if (!bVar8) {
									return;
								}
								if (tags != null) {
									pTVar17 = this.cycleBtnLabel;
									uStack_74 = (undefined4)tags.Length;
									pSVar18 = System_Int32.ToString((int)&uStack_74);
									pSVar18 = System_String.Concat("SWITCH TAG (",pSVar18," ASSIGNED)");
									if (pTVar17 != null) {
										(*(code *)(pTVar17.klass.vtable)._63_get_text.method) (pTVar17,pSVar18,(pTVar17.klass.vtable)._64_set_text.methodPtr);
										return;
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_02951cb8:
		ThrowNullReferenceException();
	}

	private static string FindAssignedTagId(ModGuard.TagDef[] tags)
	{
		uint uVar1;
		bool bVar2;
		MethodInfo *extraout_x1;
		ulong uVar3;
		ulong uVar4;
		System_String_o **ppSVar5;
		ulong uVar6;

		if (tags == null) {
			ppSVar5 = &"";
			goto LAB_02957990;
		}
		ppSVar5 = &"";
		if (tags.Length == 0) goto LAB_02957990;
		if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_StaffRoom_TypeInfo,method);
		}
		bVar2 = System_String.IsNullOrEmpty(*(System_String_o **) &SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets[2].offset);
		uVar1 = (uint)tags.Length;
		uVar3 = (ulong)uVar1;
		if (bVar2) {
		LAB_02957928:
			if (0 < (int)uVar3) {
				uVar6 = 0;
				uVar4 = uVar3;
				do {
					if (uVar3 <= uVar6) goto LAB_029579d0;
					if (tags[uVar6] != null) {
						bVar2 = SunsetCourt_Staff.IsAnyStaffTag(tags[uVar6].text);
						uVar4 = tags.Length;
						if (bVar2) {
							if ((uint)uVar4 <= (uint)uVar6) goto LAB_029579d0;
							ppSVar5 = &tags[uVar6].id;
							goto LAB_02957990;
						}
					}
					uVar6 = uVar6 + 1;
					uVar3 = uVar4 & 0xffffffff;
				} while ((long)uVar6 < (long)(int)uVar4);
			}
		}
		else if (0 < (int)uVar1) {
			uVar6 = 0;
			do {
				if (uVar3 <= uVar6) goto LAB_029579d0;
				if (tags[uVar6] != null) {
					bVar2 = System_String.op_Equality(tags[uVar6].id, *(System_String_o **) &SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets[2].offset);
					if (bVar2) {
						ppSVar5 = (System_String_o **)&SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets[2].offset;
						goto LAB_02957990;
					}
					uVar3 = (ulong)(uint)tags.Length;
				}
				uVar6 = uVar6 + 1;
			} while ((long)uVar6 < (long)(int)uVar3);
			goto LAB_02957928;
		}
		if (uVar3 == 0) {
		LAB_029579d0:
			ThrowIndexOutOfRangeException();
		}
		if (tags[0] != null) {
			ppSVar5 = &tags[0].id;
		}
		LAB_02957990:
		return *ppSVar5;
	}

	private void RefreshTagConsole(bool force)
	{
		System_String_o **ppSVar1;
		uint uVar2;
		UnityEngine_Object_c *pUVar3;
		bool bVar4;
		bool bVar5;
		bool bVar6;
		System_String_o *pSVar7;
		UnityEngine_GameObject_o *pUVar8;
		ulong extraout_x1;
		ulong extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *pMVar9;
		MethodInfo *method_00;
		ulong uVar10;
		TMPro_TextMeshPro_o *pTVar11;
		SunsetCourt_ModGuard_TagDef_array *tags;
		ulong uVar12;
		SunsetCourt_ModGuard_TagDef_o *pSVar13;
		undefined4 uVar14;
		undefined4 uVar15;
		undefined4 uVar16;
		undefined4 uVar17;
		undefined4 uVar18;
		undefined4 uVar19;
		UnityEngine_Color_o c;
		UnityEngine_Color_o c_00;
		undefined8 uStack_c0;
		UnityEngine_Color_o UStack_b0;
		SunsetCourt_RoleTag_o SStack_a0;
		undefined4 uStack_74;
		UnityEngine_Color_o UStack_70;

		uVar12 = (ulong)force;
		UStack_70.r = 0.0;
		UStack_70.g = 0.0;
		UStack_70.b = 0.0;
		UStack_70.a = 0.0;
		uStack_74 = 0;
		if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			uVar12 = extraout_x1_00;
		}
		if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pUVar3 = UnityEngine_Object_TypeInfo;
		pTVar11 = this.tagTitleText;
		this.lastModVer = SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[10].offset;
		if (*(int *)&pUVar3.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar4 = UnityEngine_Object.op_Equality(pTVar11,null);
		if (bVar4) {
			return;
		}
		if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		tags =  SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[0x13].interfaceType;
		if (tags == null) {
			bVar4 = false;
		}
		else {
			bVar4 = tags.Length != 0;
		}
		if (*(int *)&SunsetCourt_NameTag_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			if (!bVar4) goto LAB_0295178c;
		LAB_02951704:
			UStack_b0._0_8_ = *(undefined8 *)((long)&SunsetCourt_NameTag_TypeInfo.interfaceOffsets.interfaceType + 4);
			uStack_c0 = *(undefined8 *)&SunsetCourt_NameTag_TypeInfo.interfaceOffsets.field_0xc;
			if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar5 = System_String.IsNullOrEmpty(*(System_String_o **) &SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[0x13].offset);
			pMVar9 = extraout_x1_01;
			if (bVar5) {
				if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
					pMVar9 = extraout_x1_02;
				}
		LAB_029518a8:
				pSVar7 = SunsetCourt_StaffRoom.FindAssignedTagId(tags,pMVar9);
				bVar5 = false;
			}
			else {
				if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
					pMVar9 = extraout_x1_03;
				}
				if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
					pMVar9 = extraout_x1_05;
				}
				if ((char)SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets.offset != '\0') goto LAB_029518a8;
				if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar5 = true;
				pSVar7 = *(System_String_o **)&SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[0x13].offset;
			}
			if (tags == null) goto LAB_02951cb8;
			if (0 < (int)tags.Length) {
				uVar12 = 0;
				uVar10 = tags.Length & 0xffffffff;
				do {
					if (uVar10 <= uVar12) {
		LAB_02951cb4:
						ThrowIndexOutOfRangeException();
					}
					if ((tags[uVar12] != null) && (bVar6 = System_String.op_Equality(tags[uVar12].id,pSVar7), bVar6)) {
						if ((uint)tags.Length <= (uint)uVar12) goto LAB_02951cb4;
						pSVar13 = tags[uVar12];
						if (pSVar13 != null) {
							bVar6 = System_String.IsNullOrEmpty(pSVar13.text);
							if (bVar6) {
								pSVar7 = SunsetCourt_Staff.get_LocalTitle();
							}
							else {
								if (pSVar13.text == null) goto LAB_02951cb8;
								pSVar7 = System_String.ToUpperInvariant(pSVar13.text);
							}
							bVar6 = System_String.IsNullOrEmpty(pSVar13.color);
							if ((!bVar6) && (bVar6 = UnityEngine_ColorUtility.TryParseHtmlString(pSVar13.color,&UStack_70), bVar6)) {
								UStack_b0.r = UStack_70.r;
								UStack_b0.g = UStack_70.g;
								uStack_c0 = UStack_70._8_8_;
							}
							goto LAB_02951948;
						}
						break;
					}
					uVar2 = (uint)tags.Length;
					uVar10 = (ulong)uVar2;
					uVar12 = uVar12 + 1;
				} while ((long)uVar12 < (long)(int)uVar2);
			}
			pSVar7 = SunsetCourt_Staff.get_LocalTitle();
		}
		else {
			if (bVar4) goto LAB_02951704;
		LAB_0295178c:
			if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar5 = (char)SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets.offset == '\0';
			if (*(int *)&SunsetCourt_OwnNameService_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (*(int *)&SunsetCourt_OwnNameService_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pSVar7 = SunsetCourt_Staff.TitleForAlias( SunsetCourt_OwnNameService_TypeInfo.interfaceOffsets[2].interfaceType);
			bVar6 = System_String.IsNullOrEmpty(pSVar7);
			if (bVar6) {
				pSVar7 = SunsetCourt_Staff.get_LocalTitle();
			}
			else {
				if (pSVar7 == null) goto LAB_02951cb8;
				pSVar7 = System_String.ToUpperInvariant(pSVar7);
			}
			SunsetCourt_RoleTag.Builtin(&SStack_a0,pSVar7);
			UStack_b0.r = SStack_a0.from.r;
			UStack_b0.g = SStack_a0.from.g;
			uStack_c0 = SStack_a0.from._8_8_;
		}
		LAB_02951948:
		pTVar11 = this.tagTitleText;
		if (pTVar11 != null) {
			(*(code *)(pTVar11.klass.vtable)._63_get_text.method) (pTVar11,pSVar7,(pTVar11.klass.vtable)._64_set_text.methodPtr);
			pTVar11 = this.tagTitleText;
			if (pTVar11 != null) {
				(*(code *)(pTVar11.klass.vtable)._22_get_color.method) (UStack_b0._0_8_,UStack_b0.g,uStack_c0,SUB84(uStack_c0,4),pTVar11, (pTVar11.klass.vtable)._23_set_color.methodPtr);
				pTVar11 = this.tagStatusText;
				if (pTVar11 != null) {
					ppSVar1 = &"TAG STATUS: ON (VISIBLE TO LOBBY)";
					if (!bVar5) {
						ppSVar1 = &"TAG STATUS: OFF (HIDDEN)";
					}
					(*(code *)(pTVar11.klass.vtable)._63_get_text.method) (pTVar11,*ppSVar1,(pTVar11.klass.vtable)._64_set_text.methodPtr);
					pTVar11 = this.tagStatusText;
					if (pTVar11 != null) {
						uVar16 = 0x3f75c28f;
						uVar17 = 0x3f47ae14;
						uVar14 = 0x3e99999a;
						if (!bVar5) {
							uVar14 = 0x3f2e147b;
						}
						uVar15 = 0x3f0f5c29;
						uVar18 = uVar16;
						if (!bVar5) {
							uVar15 = uVar17;
							uVar18 = 0x3f3851ec;
						}
						(*(code *)(pTVar11.klass.vtable)._22_get_color.method) (uVar14,uVar18,uVar15,0x3f800000,pTVar11, (pTVar11.klass.vtable)._23_set_color.methodPtr);
						bVar6 = UnityEngine_Object.op_Inequality(this.tagBtnLabel,null);
						pMVar9 = extraout_x1_06;
						if (bVar6) {
							pTVar11 = this.tagBtnLabel;
							if (pTVar11 == null) goto LAB_02951cb8;
							ppSVar1 = &"TURN TAG OFF";
							if (!bVar5) {
								ppSVar1 = &"TURN TAG ON";
							}
							(*(code *)(pTVar11.klass.vtable)._63_get_text.method) (pTVar11,*ppSVar1,(pTVar11.klass.vtable)._64_set_text.methodPtr);
							pMVar9 = extraout_x1_07;
						}
						if (bVar5) {
							uVar18 = 0x3f000000;
							uVar19 = 0x3e3851ec;
							uVar15 = 0x3e6147ae;
							uVar17 = 0x3e75c28f;
							uVar14 = 0x3f570a3d;
						}
						else {
							uVar19 = 0x3ee66666;
							uVar16 = 0x3ef5c28f;
							uVar18 = 0x3f0a3d71;
							uVar15 = 0x3ed70a3d;
							uVar14 = 0x3e0f5c29;
						}
						c.g = (float)uVar17;
						c.r = (float)uVar14;
						c.a = 1.0;
						c.b = (float)uVar15;
						SunsetCourt_StaffRoom.SetMatColor(this.tagBtnMat,c,0.65,pMVar9);
						c_00.g = (float)uVar16;
						c_00.r = (float)uVar19;
						c_00.a = 1.0;
						c_00.b = (float)uVar18;
						SunsetCourt_StaffRoom.SetMatColor(this.tagLedMat,c_00,1.4,method_00);
						bVar5 = UnityEngine_Object.op_Inequality(this.cycleBtnTransform, 0x0);
						if (!bVar5) {
							return;
						}
						if (bVar4) {
							if (tags == null) goto LAB_02951cb8;
							bVar4 = 1 < (int)tags.Length;
						}
						else {
							bVar4 = false;
						}
						if ((this.cycleBtnTransform != null) && (pUVar8 = UnityEngine_Component.get_gameObject(this.cycleBtnTransform), pUVar8 != null)) {
							UnityEngine_GameObject.SetActive(pUVar8,bVar4);
							bVar5 = UnityEngine_Object.op_Inequality(this.cycleBtnLabel, 0x0);
							if (!bVar5) {
								return;
							}
							if ((this.cycleBtnLabel != null) && (pUVar8 = UnityEngine_Component.get_gameObject(this.cycleBtnLabel), pUVar8 != null))
							{
								UnityEngine_GameObject.SetActive(pUVar8,bVar4);
								if (!bVar4) {
									return;
								}
								if (tags != null) {
									pTVar11 = this.cycleBtnLabel;
									uStack_74 = (undefined4)tags.Length;
									pSVar7 = System_Int32.ToString((int)&uStack_74);
									pSVar7 = System_String.Concat("SWITCH TAG (",pSVar7," ASSIGNED)");
									if (pTVar11 != null) {
										(*(code *)(pTVar11.klass.vtable)._63_get_text.method) (pTVar11,pSVar7,(pTVar11.klass.vtable)._64_set_text.methodPtr);
										return;
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_02951cb8:
		ThrowNullReferenceException();
	}

	private void PulseHands()
	{
		bool bVar1;
		SunsetCourt_VRHand_o *pSVar2;
		MethodInfo *extraout_x1;
		SunsetCourt_VRPlayerRig_o *pSVar3;

		pSVar3 = this.rig;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pSVar3,null);
		if (bVar1) {
			return;
		}
		if (this.rig != null) {
			bVar1 = UnityEngine_Object.op_Inequality(this.rig.leftHand,null);
			if (bVar1) {
				if ((this.rig == null) || (pSVar2 = this.rig.leftHand, pSVar2 == null)) goto LAB_02957ad0;
				SunsetCourt_VRHand.Haptic(pSVar2,0.45,0.05);
			}
			if (this.rig != null) {
				bVar1 = UnityEngine_Object.op_Inequality(this.rig.rightHand,null);
				if (!bVar1) {
					return;
				}
				if ((this.rig != null) && (pSVar2 = this.rig.rightHand, pSVar2 != null)) {
					pSVar3 = pSVar2.rig;
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar1 = UnityEngine_Object.op_Inequality(pSVar3,null);
					if (!bVar1) {
						return;
					}
					if ((pSVar2.rig._XRActive_k__BackingField != false) && (bVar1 = UnityEngine_XR_InputDevice.get_isValid(&stack0xffffffffffffffd0), bVar1)) {
						UnityEngine_XR_InputDevice.SendHapticImpulse(&stack0xffffffffffffffd0,0,0.45,0.05);
					}
					return;
				}
			}
		}
		LAB_02957ad0:
		ThrowNullReferenceException();
	}

	private bool HandNear(Vector3 target, float radius)
	{
		bool bVar1;
		SunsetCourt_VRHand_o *pSVar2;
		MethodInfo *extraout_x1;
		SunsetCourt_VRPlayerRig_o *pSVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Vector3_o UVar7;

		pSVar3 = this.rig;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(pSVar3,null);
		if (bVar1) {
			return false;
		}
		if (this.rig == null) goto LAB_0295708c;
		bVar1 = UnityEngine_Object.op_Inequality(this.rig.leftHand,null);
		pSVar3 = this.rig;
		if (bVar1) {
			if ((pSVar3 == null) || (pSVar2 = pSVar3.leftHand, pSVar2 == null)) goto LAB_0295708c;
			if (pSVar2._Tracked_k__BackingField != false) {
				UVar7 = SunsetCourt_VRHand.get_PalmPoint(pSVar2);
				fVar4 = UVar7.x - target.x;
				fVar5 = UVar7.y - target.y;
				fVar6 = UVar7.z - target.z;
				if (fVar6 * fVar6 + fVar4 * fVar4 + fVar5 * fVar5 < radius * radius) {
					return true;
				}
				pSVar3 = this.rig;
				goto LAB_0295700c;
			}
		}
		else {
		LAB_0295700c:
			if (pSVar3 == null) goto LAB_0295708c;
		}
		bVar1 = UnityEngine_Object.op_Inequality(pSVar3.rightHand,null);
		if (bVar1) {
			if ((this.rig == null) || (pSVar2 = this.rig.rightHand, pSVar2 == null)) {
		LAB_0295708c:
				ThrowNullReferenceException();
			}
			if ((pSVar2._Tracked_k__BackingField != false) && (UVar7 = SunsetCourt_VRHand.get_PalmPoint(pSVar2), fVar4 = UVar7.x - target.x, fVar5 = UVar7.y - target.y, fVar6 = UVar7.z - target.z, fVar6 * fVar6 + fVar4 * fVar4 + fVar5 * fVar5 < radius * radius)) {
				return true;
			}
		}
		return false;
	}

	private GameObject Box(string name, Transform parent, Vector3 localPos, Vector3 size, Material mat, bool solid)
	{
		bool bVar1;
		UnityEngine_Object_o *__this_00;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Object_o *pUVar3;

		__this_00 = UnityEngine_GameObject.CreatePrimitive(3);
		if (__this_00 != null) {
			UnityEngine_Object.set_name(__this_00,name);
			pUVar2 = UnityEngine_GameObject.get_transform(__this_00);
			if (pUVar2 != null) {
				UnityEngine_Transform.SetParent(pUVar2,parent,false);
				pUVar2 = UnityEngine_GameObject.get_transform(__this_00);
				if (pUVar2 != null) {
					UnityEngine_Transform.set_localPosition(pUVar2,localPos);
					pUVar2 = UnityEngine_GameObject.get_transform(__this_00);
					if (pUVar2 != null) {
						UnityEngine_Transform.set_localScale(pUVar2,size);
						pUVar3 =  UnityEngine_GameObject.GetComponent<__Canon>(__this_00,  Method_UnityEngine_GameObject_GetComponent<Renderer>__);
						if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
							func_0x02615088(UnityEngine_Object_TypeInfo);
						}
						bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
						if (bVar1) {
							if (pUVar3 == null) goto LAB_02952a54;
							UnityEngine_Renderer.set_sharedMaterial(pUVar3,mat);
						}
						if (!solid) {
							pUVar3 =  UnityEngine_GameObject.GetComponent<__Canon>(__this_00,  Method_UnityEngine_GameObject_GetComponent<Collider>__);
							bVar1 = UnityEngine_Object.op_Inequality(pUVar3,null);
							if (bVar1) {
								UnityEngine_Object.Destroy(pUVar3);
							}
						}
						return __this_00;
					}
				}
			}
		}
		LAB_02952a54:
		ThrowNullReferenceException();
	}

	private TextMeshPro MakeText(string name, Transform parent, string text, Vector3 localPos, Quaternion localRot, float w, float h, float size, Color col, bool heavy)
	{
		long lVar1;
		bool bVar2;
		UnityEngine_GameObject_o *__this_00;
		UnityEngine_Transform_o *pUVar3;
		TMPro_TextMeshPro_o *__this_01;
		UnityEngine_RectTransform_o *__this_02;
		UnityEngine_Object_o *x;
		TMPro_TMP_FontAsset_o *value;
		UnityEngine_Vector2_o value_00;

		__this_00 = func_0x02615454(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(__this_00,name);
		if ((__this_00 != null) && (pUVar3 = UnityEngine_GameObject.get_transform(__this_00), pUVar3 != null)) {
			UnityEngine_Transform.SetParent(pUVar3,parent,false);
			pUVar3 = UnityEngine_GameObject.get_transform(__this_00);
			if (pUVar3 != null) {
				UnityEngine_Transform.set_localPosition(pUVar3,localPos);
				pUVar3 = UnityEngine_GameObject.get_transform(__this_00);
				if (pUVar3 != null) {
					UnityEngine_Transform.set_localRotation(pUVar3,localRot);
					__this_01 =  UnityEngine_GameObject.AddComponent<__Canon>(__this_00,  Method_UnityEngine_GameObject_AddComponent<TextMeshPro>__);
					lVar1 = 0x178;
					if (!heavy) {
						lVar1 = 0x180;
					}
					value = *(TMPro_TMP_FontAsset_o **)((long)&this.klass + lVar1);
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088(UnityEngine_Object_TypeInfo);
					}
					bVar2 = UnityEngine_Object.op_Inequality(value,null);
					if (bVar2) {
						if (__this_01 == null) goto LAB_02952d3c;
						TMPro_TMP_Text.set_font(__this_01,value);
					}
					else if (__this_01 == null) goto LAB_02952d3c;
					(*(code *)(__this_01.klass.vtable)._63_get_text.method) (__this_01,text,(__this_01.klass.vtable)._64_set_text.methodPtr);
					TMPro_TMP_Text.set_fontSize(__this_01,size);
					(*(code *)(__this_01.klass.vtable)._22_get_color.method) (col.r,col.g,col.b,col.a,__this_01, (__this_01.klass.vtable)._23_set_color.methodPtr);
					TMPro_TMP_Text.set_alignment(__this_01,0x202);
					TMPro_TMP_Text.set_textWrappingMode(__this_01,0);
					TMPro_TMP_Text.set_enableAutoSizing(__this_01,true);
					TMPro_TMP_Text.set_fontSizeMin(__this_01,size * 0.35);
					TMPro_TMP_Text.set_fontSizeMax(__this_01,size);
					__this_02 = TMPro_TMP_Text.get_rectTransform(__this_01);
					if (__this_02 != null) {
						value_00.y = h;
						value_00.x = w;
						UnityEngine_RectTransform.set_sizeDelta(__this_02,value_00);
						x =  UnityEngine_GameObject.GetComponent<__Canon>(__this_00,  Method_UnityEngine_GameObject_GetComponent<MeshRenderer>__);
						bVar2 = UnityEngine_Object.op_Inequality(x,null);
						if (bVar2) {
							if (x == null) goto LAB_02952d3c;
							UnityEngine_Renderer.set_shadowCastingMode(x,0);
							UnityEngine_Renderer.set_receiveShadows(x,false);
						}
						return __this_01;
					}
				}
			}
		}
		LAB_02952d3c:
		ThrowNullReferenceException();
	}

	private Material MakeMat(Color c, float metallic, float smoothness, Texture2D mainTex)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		UnityEngine_Object_o *x;
		UnityEngine_Material_o *__this_00;
		System_Collections_Generic_List_Object__o *__this_01;
		UnityEngine_Object_array *pUVar4;

		x = UnityEngine_Shader.Find("Universal Render Pipeline/Lit");
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar3 = UnityEngine_Object.op_Equality(x,null);
		if (bVar3) {
			x = UnityEngine_Shader.Find("Universal Render Pipeline/Unlit");
		}
		__this_00 = func_0x02615454(UnityEngine_Material_TypeInfo);
		UnityEngine_Material.ctor(__this_00,x);
		if (__this_00 != null) {
			bVar3 = UnityEngine_Material.HasProperty(__this_00,"_BaseColor");
			if (bVar3) {
				UnityEngine_Material.SetColor(__this_00,"_BaseColor",c);
			}
			bVar3 = UnityEngine_Material.HasProperty(__this_00,"_Color");
			if (bVar3) {
				UnityEngine_Material.SetColor(__this_00,"_Color",c);
			}
			bVar3 = UnityEngine_Material.HasProperty(__this_00,"_Metallic");
			if (bVar3) {
				UnityEngine_Material.SetFloat(__this_00,"_Metallic",metallic);
			}
			bVar3 = UnityEngine_Material.HasProperty(__this_00,"_Smoothness");
			if (bVar3) {
				UnityEngine_Material.SetFloat(__this_00,"_Smoothness",smoothness);
			}
			bVar3 = UnityEngine_Object.op_Inequality(mainTex,null);
			if (bVar3) {
				bVar3 = UnityEngine_Material.HasProperty(__this_00,"_BaseMap");
				if (bVar3) {
					UnityEngine_Material.SetTexture(__this_00,"_BaseMap",mainTex);
				}
				bVar3 = UnityEngine_Material.HasProperty(__this_00,"_MainTex");
				if (bVar3) {
					UnityEngine_Material.SetTexture(__this_00,"_MainTex",mainTex);
				}
			}
			pMVar2 = Method_System_Collections_Generic_List<Object>_Add__;
			__this_01 = this.ownedAssets;
			if (__this_01 != null) {
				pUVar4 = __this_01._items;
				__this_01._version = __this_01._version + 1;
				if (pUVar4 != null) {
					uVar1 = __this_01._size;
					if (uVar1 < (uint)pUVar4.Length) {
						__this_01._size = uVar1 + 1;
						pUVar4[(int)uVar1] = __this_00;
						func_0x02614f88(pUVar4.m_Items + (int)uVar1,__this_00);
					}
					else {
						System_Collections_Generic_List<__Canon>.AddWithResize(__this_01,__this_00,*(MethodInfo_35D41F4 **)(*(long *)(pMVar2 + 0x38) + 0x58));
					}
					return __this_00;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private Material MakeEmissiveMat(Color c)
	{
		uint uVar1;
		UnityEngine_Shader_o *shader;
		UnityEngine_Material_o *__this_00;
		System_Collections_Generic_List_Object__o *__this_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar2;
		UnityEngine_Object_array *pUVar3;

		shader = UnityEngine_Shader.Find("Universal Render Pipeline/Unlit");
		__this_00 = func_0x02615454(UnityEngine_Material_TypeInfo);
		UnityEngine_Material.ctor(__this_00,shader);
		pMVar2 = extraout_x1;
		if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			pMVar2 = extraout_x1_00;
		}
		SunsetCourt_StaffRoom.SetMatColor(__this_00,c,1.0,pMVar2);
		pMVar2 = Method_System_Collections_Generic_List<Object>_Add__;
		__this_01 = this.ownedAssets;
		if (__this_01 != null) {
			pUVar3 = __this_01._items;
			__this_01._version = __this_01._version + 1;
			if (pUVar3 != null) {
				uVar1 = __this_01._size;
				if (uVar1 < (uint)pUVar3.Length) {
					__this_01._size = uVar1 + 1;
					pUVar3[(int)uVar1] = __this_00;
					func_0x02614f88(pUVar3.m_Items + (int)uVar1,__this_00);
				}
				else {
					System_Collections_Generic_List<__Canon>.AddWithResize(__this_01,__this_00, *(MethodInfo_35D41F4 **)(*(long *)(pMVar2 + 0x38) + 0x58));
				}
				return __this_00;
			}
		}
		ThrowNullReferenceException();
	}

	private static void SetMatColor(Material m, Color c, float boost)
	{
		bool bVar1;
		int iVar2;
		MethodInfo *extraout_x1;
		long lVar3;
		float fVar4;
		float fVar5;
		float fVar6;
		UnityEngine_Color_o value;
		UnityEngine_Color_o value_00;

		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(m,null);
		if (!bVar1) {
			fVar6 = c.r * boost;
			fVar4 = c.g * boost;
			fVar5 = c.b * boost;
			bVar1 = UnityEngine_Material.HasProperty(m,"_BaseColor");
			if (bVar1) {
				value.g = fVar4;
				value.r = fVar6;
				value.a = 1.0;
				value.b = fVar5;
				UnityEngine_Material.SetColor(m,"_BaseColor",value);
			}
			bVar1 = UnityEngine_Material.HasProperty(m,"_Color");
			if (bVar1) {
				value_00.g = fVar4;
				value_00.r = fVar6;
				value_00.a = 1.0;
				value_00.b = fVar5;
				UnityEngine_Material.SetColor(m,"_Color",value_00);
			}
			bVar1 = UnityEngine_Material.HasProperty(m,"_EmissionColor");
			if (bVar1) {
				UnityEngine_Material.EnableKeyword(m,"_EMISSION");
				iVar2 = UnityEngine_Shader.PropertyToID("_EmissionColor","_EmissionColor");
				if (m != null) {
					lVar3 = m.m_CachedPtr;
					if (lVar3 == 0) {
						FUN_05931ee8(m,0);
					}
					if (*(int *)&UnityEngine_Material_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					if (pcRam00000000063b8f98 == (code *)0x0) {
						pcRam00000000063b8f98 = (code *)func_0x02614fa0(&UNK_0116ad9c /* constant table: int[] {1953066581, 1735279993, 778399337, 1702125901} */);
					}
					(*pcRam00000000063b8f98)(lVar3,iVar2,&stack0xffffffffffffffc0);
					return;
				}
				ThrowNullReferenceException();
			}
		}
		return;
	}

	private static void AddPointLight(string name, Transform parent, Vector3 localPos, Color c, float intensity, float range)
	{
		UnityEngine_GameObject_o *this;
		UnityEngine_Transform_o *pUVar1;
		UnityEngine_Light_o *__this_00;
		long lVar2;

		this = func_0x02615454(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(this,name);
		if ((this != null) && (pUVar1 = UnityEngine_GameObject.get_transform(this), pUVar1 != null)) {
			UnityEngine_Transform.SetParent(pUVar1,parent,false);
			pUVar1 = UnityEngine_GameObject.get_transform(this);
			if (pUVar1 != null) {
				UnityEngine_Transform.set_localPosition(pUVar1,localPos);
				__this_00 =  UnityEngine_GameObject.AddComponent<__Canon>(this, Method_UnityEngine_GameObject_AddComponent<Light>__);
				if (__this_00 != null) {
					UnityEngine_Light.set_type(__this_00,2);
					UnityEngine_Light.set_color(__this_00,c);
					UnityEngine_Light.set_intensity(__this_00,intensity);
					UnityEngine_Light.set_range(__this_00,range);
					if (__this_00 == null) {
						ThrowNullReferenceException(0,0,0);
					}
					lVar2 = __this_00.m_CachedPtr;
					if (lVar2 == 0) {
						FUN_05931ee8(__this_00,0);
					}
					if (pcRam00000000063b9110 == (code *)0x0) {
						pcRam00000000063b9110 = (code *)func_0x02614fa0(&UNK_0114c236 /* constant table: int[] {1953066581, 1735279993, 778399337, 1751607628} */);
					}
					(*pcRam00000000063b9110)(lVar2,0);
					return;
				}
			}
		}
		ThrowNullReferenceException();
	}

	private static float Smooth(float u)
	{
		float fVar1;

		fVar1 = 0.0;
		if ((0.0 <= u) && (fVar1 = u, 1.0 < u)) {
			fVar1 = 1.0;
		}
		return fVar1 * fVar1 * (3.0 - (fVar1 + fVar1));
	}

	public void .ctor()
	{
		System_Collections_Generic_List_Object__c *pSVar1;
		System_Collections_Generic_List_StaffRoom_RackSlot__o *__this_00;
		System_Collections_Generic_List_Object__o *__this_01;
		MethodInfo *extraout_x1;

		__this_00 =  func_0x02615454(System_Collections_Generic_List<StaffRoom_RackSlot>_TypeInfo,method);
		System_Collections_Generic_List<__Canon>.ctor(__this_00,  Method_System_Collections_Generic_List<StaffRoom_RackSlot>__ctor__);
		this.rack = __this_00;
		func_0x02614f88(&this.rack,__this_00);
		pSVar1 = System_Collections_Generic_List<Object>_TypeInfo;
		this.lastModVer = -1;
		__this_01 = func_0x02615454(pSVar1);
		System_Collections_Generic_List<__Canon>.ctor(__this_01, Method_System_Collections_Generic_List<Object>__ctor__);
		this.ownedAssets = __this_01;
		func_0x02614f88(&this.ownedAssets,__this_01);
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}

	private static void .cctor()
	{
		int *piVar1;
		SunsetCourt_StaffRoom_c *pSVar2;
		System_String_o *pSVar3;
		Il2CppRuntimeInterfaceOffsetPair *pIVar4;

		pSVar3 = "";
		pSVar2 = SunsetCourt_StaffRoom_TypeInfo;
		pIVar4 = SunsetCourt_StaffRoom_TypeInfo.interfaceOffsets;
		*(undefined8 *)&pIVar4.field_0xc = 0xc218000000000000;
		*(undefined4 *)((long)&pIVar4[1].interfaceType + 4) = 0;
		pIVar4 = pSVar2.interfaceOffsets;
		*(undefined8 *)&pIVar4[1].offset = 0x3ca3d70abfc00000;
		*(undefined4 *)&pIVar4[2].interfaceType = 0xc0a33333;
		*(System_String_o **)&pSVar2.interfaceOffsets[2].offset = pSVar3;
		piVar1 = &pSVar2.interfaceOffsets[2].offset;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)piVar1 >> 0xc & 0x3f), ((ulong)piVar1 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	[CompilerGenerated]
	internal static Vector3 <BuildGunWall>g__At|76_0(string n, Vector3 fallback, ref StaffRoom.<>c__DisplayClass76_0 )
	{
		bool bVar1;
		UnityEngine_Transform_o *this;
		UnityEngine_Transform_o *pUVar2;
		UnityEngine_Vector3_o UVar3;

		pUVar2 = *param_3;
		if (*(int *)&SunsetCourt_StaffRoom_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pUVar2 = SunsetCourt_StaffRoom.Deep(pUVar2,param_2,param_4);
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(pUVar2,null);
		if (!bVar1) {
			return param_1;
		}
		if (pUVar2 != null) {
			this = param_3[1];
			UVar3 = UnityEngine_Transform.get_position(pUVar2);
			if (this != null) {
				UVar3 = UnityEngine_Transform.InverseTransformPoint(this,UVar3);
				return UVar3.x;
			}
		}
		ThrowNullReferenceException();
	}
}

