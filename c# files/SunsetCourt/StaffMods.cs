// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: SunsetCourt
public static class StaffMods // TypeDefIndex: 2628
{
	// Fields
	public const ulong FlagDisguise = 256;
	public const ulong FlagInvisible = 512;
	public const ulong FlagMoving = 1024;
	public const ulong FlagMask = 1792;
	private const string K = "Courtwork.Staff.";
	private static bool invisible; // 0x0
	private static bool fly; // 0x1
	private static bool noClip; // 0x2
	private static bool disguise; // 0x3
	private static bool useLook; // 0x4
	private static bool loaded; // 0x5
	private static AvatarStyle look; // 0x8
	private static string name; // 0xC8
	[CompilerGenerated]
	private static Action Changed; // 0xD0
	private static int viewerFrame; // 0xD8
	private static bool viewer; // 0xDC
	private static readonly string[] NameA; // 0xE0
	private static readonly string[] NameB; // 0xE8

	// Properties
	private static bool Allowed { get; }
	public static bool ViewerIsStaff { get; }
	public static bool Invisible { get; set; }
	public static bool Fly { get; set; }
	public static bool NoClip { get; set; }
	public static bool Disguise { get; set; }
	public static bool UseLook { get; set; }
	public static bool Flying { get; }
	public static bool MovementOn { get; }
	public static bool AnyOn { get; }
	public static ulong NetFlags { get; }
	public static AvatarStyle Look { get; set; }
	public static string Name { get; }

	// Methods

	[RuntimeInitializeOnLoadMethod(4)]
	private static void ResetStatics()
	{
		int *piVar1;
		SunsetCourt_StaffMods_c *pSVar2;

		if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		*(undefined1 *)((long)&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets.interfaceType + 3) = 0;
		*(undefined1 *)((long)&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets.interfaceType + 2) = 0;
		*(undefined1 *)((long)&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets.interfaceType + 1) = 0;
		*(undefined1 *)&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets.interfaceType = 0;
		*(undefined1 *)((long)&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets.interfaceType + 4) = 1;
		*(undefined1 *)((long)&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets.interfaceType + 5) = 0;
		pSVar2 = SunsetCourt_StaffMods_TypeInfo;
		*(System_String_o **)&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets[0xc].offset = "";
		piVar1 = &pSVar2.interfaceOffsets[0xc].offset;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)piVar1 >> 0xc & 0x3f), ((ulong)piVar1 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	[CompilerGenerated]
	public static void add_Changed(Action value)
	{
		Il2CppClass *pIVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		Il2CppClass *pIVar4;
		MethodInfo *extraout_x1;
		Il2CppClass *a;
		Il2CppRuntimeInterfaceOffsetPair *pIVar5;

		if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_StaffMods_TypeInfo,method);
		}
		a = SunsetCourt_StaffMods_TypeInfo.interfaceOffsets[0xd].interfaceType;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			if ((pSVar3 != null) && (pSVar3.klass != System_Action_TypeInfo)) {
				FUN_026156ac(pSVar3);
			}
			pIVar5 = SunsetCourt_StaffMods_TypeInfo.interfaceOffsets;
			pIVar4 = func_0x02708750(a,pSVar3,pIVar5 + 0xd);
			DataMemoryBarrier(2,3);
			pIVar1 = a;
			if (pIVar4 != a) {
				pIVar1 = pIVar4;
			}
			func_0x026166d0(pIVar5 + 0xd);
			bVar2 = pIVar1 != a;
			a = pIVar1;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public static void remove_Changed(Action value)
	{
		Il2CppClass *pIVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		Il2CppClass *pIVar4;
		MethodInfo *extraout_x1;
		Il2CppClass *source;
		Il2CppRuntimeInterfaceOffsetPair *pIVar5;

		if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_StaffMods_TypeInfo,method);
		}
		source = SunsetCourt_StaffMods_TypeInfo.interfaceOffsets[0xd].interfaceType;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			if ((pSVar3 != null) && (pSVar3.klass != System_Action_TypeInfo)) {
				FUN_026156ac(pSVar3);
			}
			pIVar5 = SunsetCourt_StaffMods_TypeInfo.interfaceOffsets;
			pIVar4 = func_0x02708750(source,pSVar3,pIVar5 + 0xd);
			DataMemoryBarrier(2,3);
			pIVar1 = source;
			if (pIVar4 != source) {
				pIVar1 = pIVar4;
			}
			func_0x026166d0(pIVar5 + 0xd);
			bVar2 = pIVar1 != source;
			source = pIVar1;
		} while (bVar2);
		return;
	}

	private static void Fire()
	{
		Il2CppClass *pIVar1;

		if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar1 = SunsetCourt_StaffMods_TypeInfo.interfaceOffsets[0xd].interfaceType;
		if (pIVar1 != null) {
			(*(code *)pIVar1.namespaze)(pIVar1.element_class,*(undefined8 *)&(pIVar1.byval_arg).bits);
		}
		return;
	}

	private static bool get_Allowed()
	{
		SunsetCourt_StaffMods_c *pSVar1;
		bool bVar2;
		uint uVar3;
		MethodInfo *method_00;
		Il2CppRuntimeInterfaceOffsetPair *pIVar4;

		if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		uVar3 = UnityEngine_Time.get_frameCount();
		method_00 = (ulong)uVar3;
		if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088(SunsetCourt_StaffMods_TypeInfo);
		}
		pIVar4 = SunsetCourt_StaffMods_TypeInfo.interfaceOffsets;
		if (uVar3 != pIVar4[0xd].offset) {
			pIVar4[0xd].offset = uVar3;
			uVar3 = SunsetCourt_Staff.get_Local(method_00);
			if ((int)uVar3 < 1) {
				bVar2 = false;
			}
			else {
				bVar2 = SunsetCourt_Staff.get_ServerSaysStaff((ulong)uVar3);
			}
			pSVar1 = SunsetCourt_StaffMods_TypeInfo;
			SunsetCourt_StaffMods_TypeInfo.interfaceOffsets[0xd].field_0xc = bVar2;
			pIVar4 = pSVar1.interfaceOffsets;
		}
		return (bool)pIVar4[0xd].field_0xc;
	}

	public static bool get_ViewerIsStaff()
	{
		SunsetCourt_StaffMods_c *pSVar1;
		bool bVar2;
		uint uVar3;
		MethodInfo *method_00;
		Il2CppRuntimeInterfaceOffsetPair *pIVar4;

		uVar3 = UnityEngine_Time.get_frameCount();
		method_00 = (ulong)uVar3;
		if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088(SunsetCourt_StaffMods_TypeInfo);
		}
		pIVar4 = SunsetCourt_StaffMods_TypeInfo.interfaceOffsets;
		if (uVar3 != pIVar4[0xd].offset) {
			pIVar4[0xd].offset = uVar3;
			uVar3 = SunsetCourt_Staff.get_Local(method_00);
			if ((int)uVar3 < 1) {
				bVar2 = false;
			}
			else {
				bVar2 = SunsetCourt_Staff.get_ServerSaysStaff((ulong)uVar3);
			}
			pSVar1 = SunsetCourt_StaffMods_TypeInfo;
			SunsetCourt_StaffMods_TypeInfo.interfaceOffsets[0xd].field_0xc = bVar2;
			pIVar4 = pSVar1.interfaceOffsets;
		}
		return (bool)pIVar4[0xd].field_0xc;
	}

	public static bool get_Invisible()
	{
		SunsetCourt_StaffMods_c *pSVar1;
		bool bVar2;
		uint uVar3;
		MethodInfo *method_00;
		Il2CppRuntimeInterfaceOffsetPair *pIVar4;

		if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(char *)&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets.interfaceType != '\0') {
			if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			uVar3 = UnityEngine_Time.get_frameCount();
			method_00 = (ulong)uVar3;
			if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
				method_00 = func_0x02615088(SunsetCourt_StaffMods_TypeInfo);
			}
			pIVar4 = SunsetCourt_StaffMods_TypeInfo.interfaceOffsets;
			if (uVar3 != pIVar4[0xd].offset) {
				pIVar4[0xd].offset = uVar3;
				uVar3 = SunsetCourt_Staff.get_Local(method_00);
				if ((int)uVar3 < 1) {
					bVar2 = false;
				}
				else {
					bVar2 = SunsetCourt_Staff.get_ServerSaysStaff((ulong)uVar3);
				}
				pSVar1 = SunsetCourt_StaffMods_TypeInfo;
				SunsetCourt_StaffMods_TypeInfo.interfaceOffsets[0xd].field_0xc = bVar2;
				pIVar4 = pSVar1.interfaceOffsets;
			}
			return (bool)pIVar4[0xd].field_0xc;
		}
		return false;
	}

	public static void set_Invisible(bool value)
	{
		SunsetCourt_PrivilegeGuard_c *pSVar1;
		System_String_o *pSVar2;
		bool bVar3;
		SunsetCourt_StaffMods_c *method_00;
		MethodInfo *extraout_x1;
		Il2CppClass *pIVar4;

		if (value) {
			method_00 = SunsetCourt_StaffMods_TypeInfo;
			if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
				method_00 = func_0x02615088(SunsetCourt_StaffMods_TypeInfo,method);
			}
			bVar3 = SunsetCourt_StaffMods.get_Allowed(method_00);
			if (!bVar3) {
				*(undefined1 *)&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets.interfaceType = 0;
				if (*(int *)&SunsetCourt_PrivilegeGuard_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				pSVar2 = "staff-spoof";
				bVar3 = SunsetCourt_GameServer.get_Active();
				if (bVar3) {
					return;
				}
				System_String.IsNullOrEmpty(pSVar2);
				if (*(int *)&SunsetCourt_PrivilegeGuard_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				if (*(int *)&SunsetCourt_PrivilegeGuard_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				pSVar2 = "";
				pSVar1 = SunsetCourt_PrivilegeGuard_TypeInfo;
				SunsetCourt_PrivilegeGuard_TypeInfo.interfaceOffsets[3].field_0xd = 0;
				pSVar1.interfaceOffsets[3].field_0xc = 0;
				*(undefined1 *)((long)&pSVar1.interfaceOffsets[3].offset + 3) = 0;
				*(undefined1 *)((long)&pSVar1.interfaceOffsets[3].offset + 2) = 0;
				*(undefined1 *)((long)&pSVar1.interfaceOffsets[3].offset + 1) = 0;
				*(undefined1 *)&pSVar1.interfaceOffsets[3].offset = 0;
				pSVar1.interfaceOffsets[3].interfaceType = pSVar2;
				if (iRam00000000065d2fc8 != 0) {
					func_0x027089a0(1L << ((ulong)(pSVar1.interfaceOffsets + 3) >> 0xc & 0x3f), ((ulong)(pSVar1.interfaceOffsets + 3) >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
				}
				return;
			}
		}
		else if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_StaffMods_TypeInfo,method);
		}
		if ((bool)*(char *)&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets.interfaceType == value) {
			return;
		}
		*(bool *)&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets.interfaceType = value;
		if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar4 = SunsetCourt_StaffMods_TypeInfo.interfaceOffsets[0xd].interfaceType;
		if (pIVar4 != null) {
			(*(code *)pIVar4.namespaze)(pIVar4.element_class,*(undefined8 *)&(pIVar4.byval_arg).bits);
		}
		return;
	}

	public static bool get_Fly()
	{
		bool bVar1;
		int iVar2;
		Il2CppRuntimeInterfaceOffsetPair *pIVar3;

		if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(char *)((long)&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets.interfaceType + 1) != '\0')
		{
			if (*(int *)&SunsetCourt_OwnerPowers_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			iVar2 = UnityEngine_Time.get_frameCount();
			if (*(int *)&SunsetCourt_OwnerPowers_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_OwnerPowers_TypeInfo);
			}
			pIVar3 = SunsetCourt_OwnerPowers_TypeInfo.interfaceOffsets;
			if (iVar2 != *(int *)&pIVar3.interfaceType) {
				*(int *)&pIVar3.interfaceType = iVar2;
				bVar1 = SunsetCourt_Staff.get_CanDashboard();
				*(bool *)((long)&SunsetCourt_OwnerPowers_TypeInfo.interfaceOffsets.interfaceType + 4) = bVar1;
				pIVar3 = SunsetCourt_OwnerPowers_TypeInfo.interfaceOffsets;
			}
			return (bool)*(undefined1 *)((long)&pIVar3.interfaceType + 4);
		}
		return false;
	}

	public static void set_Fly(bool value)
	{
		SunsetCourt_PrivilegeGuard_c *pSVar1;
		System_String_o *pSVar2;
		bool bVar3;
		MethodInfo *extraout_x1;
		Il2CppClass *pIVar4;

		if (value) {
			if (*(int *)&SunsetCourt_OwnerPowers_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_OwnerPowers_TypeInfo,method);
			}
			bVar3 = SunsetCourt_OwnerPowers.get_Allowed();
			if (!bVar3) {
				if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				*(undefined1 *)((long)&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets.interfaceType + 1) = 0;
				if (*(int *)&SunsetCourt_PrivilegeGuard_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				pSVar2 = "owner-spoof";
				bVar3 = SunsetCourt_GameServer.get_Active();
				if (bVar3) {
					return;
				}
				System_String.IsNullOrEmpty(pSVar2);
				if (*(int *)&SunsetCourt_PrivilegeGuard_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				if (*(int *)&SunsetCourt_PrivilegeGuard_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				pSVar2 = "";
				pSVar1 = SunsetCourt_PrivilegeGuard_TypeInfo;
				SunsetCourt_PrivilegeGuard_TypeInfo.interfaceOffsets[3].field_0xd = 0;
				pSVar1.interfaceOffsets[3].field_0xc = 0;
				*(undefined1 *)((long)&pSVar1.interfaceOffsets[3].offset + 3) = 0;
				*(undefined1 *)((long)&pSVar1.interfaceOffsets[3].offset + 2) = 0;
				*(undefined1 *)((long)&pSVar1.interfaceOffsets[3].offset + 1) = 0;
				*(undefined1 *)&pSVar1.interfaceOffsets[3].offset = 0;
				pSVar1.interfaceOffsets[3].interfaceType = pSVar2;
				if (iRam00000000065d2fc8 != 0) {
					func_0x027089a0(1L << ((ulong)(pSVar1.interfaceOffsets + 3) >> 0xc & 0x3f), ((ulong)(pSVar1.interfaceOffsets + 3) >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
				}
				return;
			}
		}
		if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if ((bool)*(char *)((long)&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets.interfaceType + 1) == value) {
			return;
		}
		*(bool *)((long)&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets.interfaceType + 1) = value;
		if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar4 = SunsetCourt_StaffMods_TypeInfo.interfaceOffsets[0xd].interfaceType;
		if (pIVar4 != null) {
			(*(code *)pIVar4.namespaze)(pIVar4.element_class,*(undefined8 *)&(pIVar4.byval_arg).bits);
		}
		return;
	}

	public static bool get_NoClip()
	{
		bool bVar1;
		int iVar2;
		Il2CppRuntimeInterfaceOffsetPair *pIVar3;

		if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(char *)((long)&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets.interfaceType + 2) != '\0')
		{
			if (*(int *)&SunsetCourt_OwnerPowers_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			iVar2 = UnityEngine_Time.get_frameCount();
			if (*(int *)&SunsetCourt_OwnerPowers_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_OwnerPowers_TypeInfo);
			}
			pIVar3 = SunsetCourt_OwnerPowers_TypeInfo.interfaceOffsets;
			if (iVar2 != *(int *)&pIVar3.interfaceType) {
				*(int *)&pIVar3.interfaceType = iVar2;
				bVar1 = SunsetCourt_Staff.get_CanDashboard();
				*(bool *)((long)&SunsetCourt_OwnerPowers_TypeInfo.interfaceOffsets.interfaceType + 4) = bVar1;
				pIVar3 = SunsetCourt_OwnerPowers_TypeInfo.interfaceOffsets;
			}
			return (bool)*(undefined1 *)((long)&pIVar3.interfaceType + 4);
		}
		return false;
	}

	public static void set_NoClip(bool value)
	{
		SunsetCourt_PrivilegeGuard_c *pSVar1;
		System_String_o *pSVar2;
		bool bVar3;
		MethodInfo *extraout_x1;
		Il2CppClass *pIVar4;

		if (value) {
			if (*(int *)&SunsetCourt_OwnerPowers_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_OwnerPowers_TypeInfo,method);
			}
			bVar3 = SunsetCourt_OwnerPowers.get_Allowed();
			if (!bVar3) {
				if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				*(undefined1 *)((long)&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets.interfaceType + 2) = 0;
				if (*(int *)&SunsetCourt_PrivilegeGuard_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				pSVar2 = "owner-spoof";
				bVar3 = SunsetCourt_GameServer.get_Active();
				if (bVar3) {
					return;
				}
				System_String.IsNullOrEmpty(pSVar2);
				if (*(int *)&SunsetCourt_PrivilegeGuard_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				if (*(int *)&SunsetCourt_PrivilegeGuard_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				pSVar2 = "";
				pSVar1 = SunsetCourt_PrivilegeGuard_TypeInfo;
				SunsetCourt_PrivilegeGuard_TypeInfo.interfaceOffsets[3].field_0xd = 0;
				pSVar1.interfaceOffsets[3].field_0xc = 0;
				*(undefined1 *)((long)&pSVar1.interfaceOffsets[3].offset + 3) = 0;
				*(undefined1 *)((long)&pSVar1.interfaceOffsets[3].offset + 2) = 0;
				*(undefined1 *)((long)&pSVar1.interfaceOffsets[3].offset + 1) = 0;
				*(undefined1 *)&pSVar1.interfaceOffsets[3].offset = 0;
				pSVar1.interfaceOffsets[3].interfaceType = pSVar2;
				if (iRam00000000065d2fc8 != 0) {
					func_0x027089a0(1L << ((ulong)(pSVar1.interfaceOffsets + 3) >> 0xc & 0x3f), ((ulong)(pSVar1.interfaceOffsets + 3) >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
				}
				return;
			}
		}
		if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if ((bool)*(char *)((long)&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets.interfaceType + 2) == value) {
			return;
		}
		*(bool *)((long)&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets.interfaceType + 2) = value;
		if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar4 = SunsetCourt_StaffMods_TypeInfo.interfaceOffsets[0xd].interfaceType;
		if (pIVar4 != null) {
			(*(code *)pIVar4.namespaze)(pIVar4.element_class,*(undefined8 *)&(pIVar4.byval_arg).bits);
		}
		return;
	}

	public static bool get_Disguise()
	{
		SunsetCourt_StaffMods_c *pSVar1;
		bool bVar2;
		uint uVar3;
		MethodInfo *method_00;
		Il2CppRuntimeInterfaceOffsetPair *pIVar4;

		if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(char *)((long)&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets.interfaceType + 3) != '\0')
		{
			if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			uVar3 = UnityEngine_Time.get_frameCount();
			method_00 = (ulong)uVar3;
			if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
				method_00 = func_0x02615088(SunsetCourt_StaffMods_TypeInfo);
			}
			pIVar4 = SunsetCourt_StaffMods_TypeInfo.interfaceOffsets;
			if (uVar3 != pIVar4[0xd].offset) {
				pIVar4[0xd].offset = uVar3;
				uVar3 = SunsetCourt_Staff.get_Local(method_00);
				if ((int)uVar3 < 1) {
					bVar2 = false;
				}
				else {
					bVar2 = SunsetCourt_Staff.get_ServerSaysStaff((ulong)uVar3);
				}
				pSVar1 = SunsetCourt_StaffMods_TypeInfo;
				SunsetCourt_StaffMods_TypeInfo.interfaceOffsets[0xd].field_0xc = bVar2;
				pIVar4 = pSVar1.interfaceOffsets;
			}
			return (bool)pIVar4[0xd].field_0xc;
		}
		return false;
	}

	public static void set_Disguise(bool value)
	{
		SunsetCourt_PrivilegeGuard_c *pSVar1;
		System_String_o *pSVar2;
		bool bVar3;
		SunsetCourt_StaffMods_c *pSVar4;
		MethodInfo *extraout_x1;
		Il2CppClass *pIVar5;
		Il2CppRuntimeInterfaceOffsetPair *pIVar6;

		if (value) {
			pSVar4 = SunsetCourt_StaffMods_TypeInfo;
			if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
				pSVar4 = func_0x02615088(SunsetCourt_StaffMods_TypeInfo,method);
			}
			bVar3 = SunsetCourt_StaffMods.get_Allowed(pSVar4);
			pSVar4 = (ulong)bVar3;
			pIVar6 = SunsetCourt_StaffMods_TypeInfo.interfaceOffsets;
			if (!bVar3) {
				*(undefined1 *)((long)&pIVar6.interfaceType + 3) = 0;
				if (*(int *)&SunsetCourt_PrivilegeGuard_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				pSVar2 = "staff-spoof";
				bVar3 = SunsetCourt_GameServer.get_Active();
				if (!bVar3) {
					System_String.IsNullOrEmpty(pSVar2);
					if (*(int *)&SunsetCourt_PrivilegeGuard_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					if (*(int *)&SunsetCourt_PrivilegeGuard_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					pSVar2 = "";
					pSVar1 = SunsetCourt_PrivilegeGuard_TypeInfo;
					SunsetCourt_PrivilegeGuard_TypeInfo.interfaceOffsets[3].field_0xd = 0;
					pSVar1.interfaceOffsets[3].field_0xc = 0;
					*(undefined1 *)((long)&pSVar1.interfaceOffsets[3].offset + 3) = 0;
					*(undefined1 *)((long)&pSVar1.interfaceOffsets[3].offset + 2) = 0;
					*(undefined1 *)((long)&pSVar1.interfaceOffsets[3].offset + 1) = 0;
					*(undefined1 *)&pSVar1.interfaceOffsets[3].offset = 0;
					pSVar1.interfaceOffsets[3].interfaceType = pSVar2;
					if (iRam00000000065d2fc8 != 0) {
						func_0x027089a0(1L << ((ulong)(pSVar1.interfaceOffsets + 3) >> 0xc & 0x3f), ((ulong)(pSVar1.interfaceOffsets + 3) >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
					}
					return;
				}
				return;
			}
			if ((bool)*(char *)((long)&pIVar6.interfaceType + 3) == value) {
				return;
			}
			*(bool *)((long)&pIVar6.interfaceType + 3) = value;
		}
		else {
			if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_StaffMods_TypeInfo,method);
			}
			pSVar4 = SunsetCourt_StaffMods_TypeInfo;
			if ((bool)*(char *)((long)&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets.interfaceType + 3) == value) {
				return;
			}
			*(bool *)((long)&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets.interfaceType + 3) = value;
			if (!value) goto SunsetCourt_StaffMods__Fire;
		}
		SunsetCourt_StaffMods.EnsureName(pSVar4);
		SunsetCourt_StaffMods__Fire:
		if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar5 = SunsetCourt_StaffMods_TypeInfo.interfaceOffsets[0xd].interfaceType;
		if (pIVar5 != null) {
			(*(code *)pIVar5.namespaze)(pIVar5.element_class,*(undefined8 *)&(pIVar5.byval_arg).bits);
		}
		return;
	}

	public static bool get_UseLook()
	{
		SunsetCourt_StaffMods_c *method_00;

		method_00 = SunsetCourt_StaffMods_TypeInfo;
		if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		SunsetCourt_StaffMods.Load(method_00);
		return (bool)*(undefined1 *) ((long)&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets.interfaceType + 4);
	}

	public static void set_UseLook(bool value)
	{
		SunsetCourt_StaffMods_c *method_00;
		MethodInfo *extraout_x1;
		Il2CppClass *pIVar1;

		method_00 = SunsetCourt_StaffMods_TypeInfo;
		if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088(SunsetCourt_StaffMods_TypeInfo,method);
		}
		SunsetCourt_StaffMods.Load(method_00);
		if ((bool)*(char *)((long)&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets.interfaceType + 4) == value) {
			return;
		}
		*(bool *)((long)&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets.interfaceType + 4) = value;
		UnityEngine_PlayerPrefs.SetInt("Courtwork.Staff.UseLook",(uint)value);
		if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar1 = SunsetCourt_StaffMods_TypeInfo.interfaceOffsets[0xd].interfaceType;
		if (pIVar1 != null) {
			(*(code *)pIVar1.namespaze)(pIVar1.element_class,*(undefined8 *)&(pIVar1.byval_arg).bits);
		}
		return;
	}

	public static bool get_Flying()
	{
		bool bVar1;
		int iVar2;
		Il2CppRuntimeInterfaceOffsetPair *pIVar3;

		if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(char *)((long)&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets.interfaceType + 1) != '\0')
		{
			if (*(int *)&SunsetCourt_OwnerPowers_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			iVar2 = UnityEngine_Time.get_frameCount();
			if (*(int *)&SunsetCourt_OwnerPowers_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_OwnerPowers_TypeInfo);
			}
			pIVar3 = SunsetCourt_OwnerPowers_TypeInfo.interfaceOffsets;
			if (iVar2 != *(int *)&pIVar3.interfaceType) {
				*(int *)&pIVar3.interfaceType = iVar2;
				bVar1 = SunsetCourt_Staff.get_CanDashboard();
				*(bool *)((long)&SunsetCourt_OwnerPowers_TypeInfo.interfaceOffsets.interfaceType + 4) = bVar1;
				pIVar3 = SunsetCourt_OwnerPowers_TypeInfo.interfaceOffsets;
			}
			return (bool)*(undefined1 *)((long)&pIVar3.interfaceType + 4);
		}
		return false;
	}

	public static bool get_MovementOn()
	{
		bool bVar1;
		int iVar2;
		SunsetCourt_OwnerPowers_c *method_00;
		SunsetCourt_StaffMods_c *method_01;
		Il2CppRuntimeInterfaceOffsetPair *pIVar3;

		method_01 = SunsetCourt_StaffMods_TypeInfo;
		if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
			method_01 = func_0x02615088();
		}
		bVar1 = SunsetCourt_StaffMods.get_Fly(method_01);
		if ((bVar1) || (bVar1 = SunsetCourt_StaffMods.get_NoClip(), bVar1)) {
			return true;
		}
		if (*(int *)&SunsetCourt_OwnerPowers_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		method_00 = SunsetCourt_OwnerPowers_TypeInfo;
		if (*(int *)&SunsetCourt_OwnerPowers_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		bVar1 = SunsetCourt_OwnerPowers.get_SuperJump(method_00);
		if ((bVar1) || (bVar1 = SunsetCourt_OwnerPowers.get_Speed(), bVar1)) {
			return true;
		}
		if (*(int *)&SunsetCourt_OwnerPowers_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if ((char)SunsetCourt_OwnerPowers_TypeInfo.interfaceOffsets.offset != '\0') {
			iVar2 = UnityEngine_Time.get_frameCount();
			if (*(int *)&SunsetCourt_OwnerPowers_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_OwnerPowers_TypeInfo);
			}
			pIVar3 = SunsetCourt_OwnerPowers_TypeInfo.interfaceOffsets;
			if (iVar2 != *(int *)&pIVar3.interfaceType) {
				*(int *)&pIVar3.interfaceType = iVar2;
				bVar1 = SunsetCourt_Staff.get_CanDashboard();
				*(bool *)((long)&SunsetCourt_OwnerPowers_TypeInfo.interfaceOffsets.interfaceType + 4) = bVar1;
				pIVar3 = SunsetCourt_OwnerPowers_TypeInfo.interfaceOffsets;
			}
			return (bool)*(undefined1 *)((long)&pIVar3.interfaceType + 4);
		}
		return false;
	}

	public static bool get_AnyOn()
	{
		bool bVar1;
		uint uVar2;
		MethodInfo *method_00;
		SunsetCourt_StaffMods_c *pSVar3;
		Il2CppRuntimeInterfaceOffsetPair *pIVar4;

		pSVar3 = SunsetCourt_StaffMods_TypeInfo;
		if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
			pSVar3 = func_0x02615088();
		}
		bVar1 = SunsetCourt_StaffMods.get_Invisible(pSVar3);
		if (bVar1) {
			return true;
		}
		if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(char *)((long)&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets.interfaceType + 3) != '\0')
		{
			if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			uVar2 = UnityEngine_Time.get_frameCount();
			method_00 = (ulong)uVar2;
			if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
				method_00 = func_0x02615088(SunsetCourt_StaffMods_TypeInfo);
			}
			pIVar4 = SunsetCourt_StaffMods_TypeInfo.interfaceOffsets;
			if (uVar2 != pIVar4[0xd].offset) {
				pIVar4[0xd].offset = uVar2;
				uVar2 = SunsetCourt_Staff.get_Local(method_00);
				if ((int)uVar2 < 1) {
					bVar1 = false;
				}
				else {
					bVar1 = SunsetCourt_Staff.get_ServerSaysStaff((ulong)uVar2);
				}
				pSVar3 = SunsetCourt_StaffMods_TypeInfo;
				SunsetCourt_StaffMods_TypeInfo.interfaceOffsets[0xd].field_0xc = bVar1;
				pIVar4 = pSVar3.interfaceOffsets;
			}
			return (bool)pIVar4[0xd].field_0xc;
		}
		return false;
	}

	public static void AllOff()
	{
		bool bVar1;
		Il2CppClass *pIVar2;
		Il2CppRuntimeInterfaceOffsetPair *pIVar3;

		if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar3 = SunsetCourt_StaffMods_TypeInfo.interfaceOffsets;
		if (((*(char *)&pIVar3.interfaceType == '\0') && (*(char *)((long)&pIVar3.interfaceType + 1) == '\0')) && (*(char *)((long)&pIVar3.interfaceType + 2) == '\0')) {
			bVar1 = *(char *)((long)&pIVar3.interfaceType + 3) == '\0';
		}
		else {
			bVar1 = false;
		}
		*(undefined1 *)((long)&pIVar3.interfaceType + 3) = 0;
		*(undefined1 *)((long)&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets.interfaceType + 2) = 0;
		*(undefined1 *)((long)&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets.interfaceType + 1) = 0;
		*(undefined1 *)&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets.interfaceType = 0;
		if (bVar1) {
			return;
		}
		if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar2 = SunsetCourt_StaffMods_TypeInfo.interfaceOffsets[0xd].interfaceType;
		if (pIVar2 != null) {
			(*(code *)pIVar2.namespaze)(pIVar2.element_class,*(undefined8 *)&(pIVar2.byval_arg).bits);
		}
		return;
	}

	public static ulong get_NetFlags()
	{
		ulong uVar1;
		bool bVar2;
		SunsetCourt_StaffMods_c *method_00;
		ulong uVar3;

		method_00 = SunsetCourt_StaffMods_TypeInfo;
		if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		bVar2 = SunsetCourt_StaffMods.get_Disguise(method_00);
		uVar1 = 0x100;
		if (!bVar2) {
			uVar1 = 0;
		}
		bVar2 = SunsetCourt_StaffMods.get_Invisible((ulong)bVar2);
		uVar3 = 0x200;
		if (!bVar2) {
			uVar3 = 0;
		}
		uVar3 = uVar3 | uVar1;
		if (*(int *)&SunsetCourt_ServerLink_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar2 = SunsetCourt_ServerLink.get_SelfStaff();
		if (!bVar2) {
			uVar3 = 0;
		}
		bVar2 = SunsetCourt_StaffMods.get_MovementOn((ulong)bVar2);
		if (bVar2) {
			if (*(int *)&SunsetCourt_ServerLink_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if ((char)SunsetCourt_ServerLink_TypeInfo.interfaceOffsets[4].offset != '\0') {
				uVar3 = uVar3 | 0x400;
			}
		}
		return uVar3;
	}

	private static void Load()
	{
		SunsetCourt_StaffMods_c *pSVar1;
		ulonglong v4;
		ulonglong v3;
		ulonglong v2;
		ulonglong v;
		bool bVar2;
		int iVar3;
		System_String_o *pSVar4;
		MethodInfo *method_00;
		System_String_array *pSVar5;
		long lVar6;
		SunsetCourt_AvatarStyle_o SStack_118;
		ulonglong uStack_58;
		ulonglong uStack_50;
		ulonglong uStack_48;
		ulonglong uStack_38;
		System_String_array *method_01;

		uStack_38 = 0;
		uStack_50 = 0;
		uStack_48 = 0;
		uStack_58 = 0;
		if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(char *)((long)&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets.interfaceType + 5) != '\0')
		{
			return;
		}
		*(undefined1 *)((long)&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets.interfaceType + 5) = 1;
		iVar3 = UnityEngine_PlayerPrefs.GetInt("Courtwork.Staff.UseLook",1);
		*(bool *)((long)&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets.interfaceType + 4) = iVar3 == 1;
		pSVar4 = UnityEngine_PlayerPrefs.GetString("Courtwork.Staff.Name","");
		if (*(int *)&SunsetCourt_PlayerProfile_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_PlayerProfile_TypeInfo);
		}
		pSVar4 = SunsetCourt_PlayerProfile.Sanitize(pSVar4);
		pSVar1 = SunsetCourt_StaffMods_TypeInfo;
		*(System_String_o **)&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets[0xc].offset = pSVar4;
		method_00 = func_0x02614f88(&pSVar1.interfaceOffsets[0xc].offset,pSVar4);
		lVar6 = *(long *)&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets[0xc].offset;
		if (lVar6 == 0) {
		LAB_0294dc08:
			ThrowNullReferenceException();
		}
		if (*(int *)(lVar6 + 0x10) == 0) {
			pSVar4 = SunsetCourt_StaffMods.RandomName(method_00);
			pSVar1 = SunsetCourt_StaffMods_TypeInfo;
			*(System_String_o **)&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets[0xc].offset = pSVar4;
			func_0x02614f88(&pSVar1.interfaceOffsets[0xc].offset,pSVar4);
			UnityEngine_PlayerPrefs.SetString("Courtwork.Staff.Name", *(System_String_o **)&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets[0xc].offset);
		}
		pSVar4 = UnityEngine_PlayerPrefs.GetString("Courtwork.Staff.Look","");
		if ((pSVar4 == null) || (pSVar5 = System_String.Split(pSVar4,0x2c,0), pSVar5 == null)) goto LAB_0294dc08;
		method_01 = pSVar5;
		if ((int)pSVar5.Length == 4) {
			bVar2 = System_UInt64.TryParse(pSVar5[0],&uStack_38);
			method_01 = (ulong)bVar2;
			if (bVar2) {
				if ((pSVar5.Length & 0xfffffffe) == 0) {
		LAB_0294dc0c:
					ThrowIndexOutOfRangeException();
				}
				bVar2 = System_UInt64.TryParse(pSVar5[1],&uStack_48);
				method_01 = (ulong)bVar2;
				if (bVar2) {
					if ((uint)pSVar5.Length < 3) goto LAB_0294dc0c;
					bVar2 = System_UInt64.TryParse(pSVar5[2],&uStack_50);
					method_01 = (ulong)bVar2;
					if (bVar2) {
						if ((pSVar5.Length & 0xfffffffc) == 0) goto LAB_0294dc0c;
						bVar2 = System_UInt64.TryParse(pSVar5[3],&uStack_58);
						v = uStack_38;
						v2 = uStack_48;
						v3 = uStack_50;
						v4 = uStack_58;
						method_01 = (ulong)bVar2;
						if ((bVar2) && (uStack_38 != 0)) {
							if (*(int *)&SunsetCourt_AvatarStyle_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							SunsetCourt_AvatarStyle.Unpack(&SStack_118,v,v2,v3,v4);
							goto LAB_0294dbd8;
						}
					}
				}
			}
		}
		SunsetCourt_StaffMods.RandomLook(&SStack_118,method_01);
		LAB_0294dbd8:
		func_0x05c33a00(&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets.offset,&SStack_118,0xc0);
		return;
	}

	public static AvatarStyle get_Look()
	{
		SunsetCourt_StaffMods_c *method_00;

		method_00 = SunsetCourt_StaffMods_TypeInfo;
		if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		SunsetCourt_StaffMods.Load(method_00);
		memcpy(__return_storage_ptr__,&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets.offset,0xc0);
		return;
	}

	public static void set_Look(AvatarStyle value)
	{
		int iVar1;
		int iVar2;
		Il2CppClass *pIVar3;
		SunsetCourt_StaffMods_c *method_00;
		System_String_array *values;
		System_String_o *pSVar4;
		MethodInfo *method_01;
		MethodInfo *extraout_x1;
		Il2CppRuntimeInterfaceOffsetPair *pIVar5;
		undefined8 uVar6;
		ulong uVar7;
		undefined8 uVar8;
		undefined8 uVar9;
		undefined8 uVar10;
		undefined8 uVar11;
		ulonglong uStack_48;

		uStack_48 = 0;
		method_00 = SunsetCourt_StaffMods_TypeInfo;
		if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088(SunsetCourt_StaffMods_TypeInfo,method);
		}
		SunsetCourt_StaffMods.Load(method_00);
		uVar7._0_4_ = value.shoeAcc;
		uVar7._4_4_ = value.trail;
		uVar6 = *(undefined8 *)&value.shirtAcc;
		uVar9 = *(undefined8 *)&value.shoeLace;
		uVar8 = *(undefined8 *)&value.jerseyCol;
		uVar11 = *(undefined8 *)&value.backCol;
		uVar10 = *(undefined8 *)&value.sockCol;
		pIVar5 = SunsetCourt_StaffMods_TypeInfo.interfaceOffsets;
		iVar1 = value.tatInk;
		iVar2 = value.outfit;
		func_0x05c33a70(&pIVar5.offset,value,0x50);
		pIVar3 = string___TypeInfo;
		pIVar5[5].offset = 0;
		*(int *)&pIVar5[8].field_0xc = iVar1;
		*(undefined4 *)&pIVar5[9].interfaceType = 0;
		*(ulong *)((long)&pIVar5[6].interfaceType + 4) = uVar7 & 0xffffffff;
		*(undefined8 *)&pIVar5[5].field_0xc = uVar6;
		*(undefined8 *)((long)&pIVar5[7].interfaceType + 4) = 0;
		*(undefined8 *)&pIVar5[6].field_0xc = 0;
		*(undefined8 *)&pIVar5[0xb].offset = 0;
		*(undefined4 *)((long)&pIVar5[0xb].interfaceType + 4) = 0;
		*(undefined8 *)((long)&pIVar5[8].interfaceType + 4) = 0;
		*(undefined8 *)&pIVar5[7].field_0xc = 0;
		*(undefined8 *)&pIVar5[9].field_0xc = uVar9;
		*(undefined8 *)((long)&pIVar5[9].interfaceType + 4) = uVar8;
		*(undefined8 *)&pIVar5[10].field_0xc = uVar11;
		*(undefined8 *)((long)&pIVar5[10].interfaceType + 4) = uVar10;
		*(int *)&pIVar5[0xc].interfaceType = iVar2;
		*(undefined4 *)((long)&pIVar5[0xc].interfaceType + 4) = 0;
		values = func_0x02614ff8(pIVar3,7);
		if (*(int *)&SunsetCourt_AvatarStyle_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_AvatarStyle_TypeInfo);
		}
		uStack_48 = SunsetCourt_AvatarStyle.Pack( &SunsetCourt_StaffMods_TypeInfo.interfaceOffsets.offset);
		pSVar4 = System_UInt64.ToString((ulonglong)&uStack_48);
		if (values != null) {
			if ((int)values.Length != 0) {
				values[0] = pSVar4;
				func_0x02614f88(values.m_Items,pSVar4);
				if ((values.Length & 0xfffffffe) != 0) {
					values[1] = ",";
					func_0x02614f88(values.m_Items + 1);
					uStack_48 = SunsetCourt_AvatarStyle.Pack2( &SunsetCourt_StaffMods_TypeInfo.interfaceOffsets.offset);
					pSVar4 = System_UInt64.ToString((ulonglong)&uStack_48);
					if (2 < (uint)values.Length) {
						values[2] = pSVar4;
						func_0x02614f88(values.m_Items + 2,pSVar4);
						if ((values.Length & 0xfffffffc) != 0) {
							values[3] = ",";
							func_0x02614f88(values.m_Items + 3);
							uStack_48 = SunsetCourt_AvatarStyle.Pack3( &SunsetCourt_StaffMods_TypeInfo.interfaceOffsets.offset);
							pSVar4 = System_UInt64.ToString((ulonglong)&uStack_48);
							if (4 < (uint)values.Length) {
								values[4] = pSVar4;
								func_0x02614f88(values.m_Items + 4,pSVar4);
								if (5 < (uint)values.Length) {
									values[5] = ",";
									func_0x02614f88(values.m_Items + 5);
									uStack_48 = SunsetCourt_AvatarStyle.Pack4( &SunsetCourt_StaffMods_TypeInfo.interfaceOffsets.offset);
									pSVar4 = System_UInt64.ToString((ulonglong)&uStack_48);
									if (6 < (uint)values.Length) {
										values[6] = pSVar4;
										func_0x02614f88();
										pSVar4 = System_String.Concat(values);
										UnityEngine_PlayerPrefs.SetString("Courtwork.Staff.Look",pSVar4);
										SunsetCourt_StaffMods.Fire(method_01);
										return;
									}
								}
							}
						}
					}
				}
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	public static string get_Name()
	{
		SunsetCourt_StaffMods_c *method_00;

		method_00 = SunsetCourt_StaffMods_TypeInfo;
		if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		SunsetCourt_StaffMods.Load(method_00);
		return *(System_String_o **)&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets[0xc].offset;
	}

	public static void SetName(string n)
	{
		bool bVar1;
		SunsetCourt_StaffMods_c *pSVar2;
		System_String_o *a;
		MethodInfo *extraout_x1;
		Il2CppClass *pIVar3;

		pSVar2 = SunsetCourt_StaffMods_TypeInfo;
		if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
			pSVar2 = func_0x02615088(SunsetCourt_StaffMods_TypeInfo,method);
		}
		SunsetCourt_StaffMods.Load(pSVar2);
		if (*(int *)&SunsetCourt_PlayerProfile_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		a = SunsetCourt_PlayerProfile.Sanitize(n);
		if (a != null) {
			if ((a._stringLength != 0) && (bVar1 = System_String.op_Equality(a,*(System_String_o **) &SunsetCourt_StaffMods_TypeInfo.interfaceOffsets[0xc].offset), pSVar2 = SunsetCourt_StaffMods_TypeInfo, !bVar1)) {
				*(System_String_o **)&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets[0xc].offset = a;
				func_0x02614f88(&pSVar2.interfaceOffsets[0xc].offset,a);
				UnityEngine_PlayerPrefs.SetString("Courtwork.Staff.Name", *(System_String_o **)&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets[0xc].offset);
				if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				pIVar3 = SunsetCourt_StaffMods_TypeInfo.interfaceOffsets[0xd].interfaceType;
				if (pIVar3 != null) {
					(*(code *)pIVar3.namespaze)(pIVar3.element_class,*(undefined8 *)&(pIVar3.byval_arg).bits);
				}
				return;
			}
			return;
		}
		ThrowNullReferenceException();
	}

	private static void EnsureName()
	{
		SunsetCourt_StaffMods_c *pSVar1;
		MethodInfo *method_00;
		System_String_o *pSVar2;
		ulong uVar3;
		undefined8 uVar4;
		undefined8 uVar5;
		long lVar6;

		pSVar1 = SunsetCourt_StaffMods_TypeInfo;
		if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
			pSVar1 = func_0x02615088();
		}
		SunsetCourt_StaffMods.Load(pSVar1);
		lVar6 = *(long *)&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets[0xc].offset;
		if (*(int *)(lVar6 + 0x10) != 0) {
			return;
		}
		pSVar2 = SunsetCourt_StaffMods.RandomName(method_00);
		pSVar1 = SunsetCourt_StaffMods_TypeInfo;
		*(System_String_o **)&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets[0xc].offset = pSVar2;
		func_0x02614f88(&pSVar1.interfaceOffsets[0xc].offset,pSVar2);
		uVar3 = FUN_059038ec("Courtwork.Staff.Name", *(undefined8 *)&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets[0xc].offset, 0);
		if ((uVar3 & 1) != 0) {
			return;
		}
		func_0x02614fe8(&UnityEngine_PlayerPrefsException_TypeInfo);
		uVar4 = func_0x02615454();
		uVar5 = func_0x02614fe8(&"Could not store preference value");
		FUN_059034fc(uVar4,uVar5);
		uVar5 = func_0x02614fe8(&Method_UnityEngine_PlayerPrefs_SetString__);
		FUN_02615078(uVar4,uVar5);
	}

	public static AvatarStyle NetLook(AvatarStyle real)
	{
		int iVar1;
		int iVar2;
		int iVar3;
		int iVar4;
		int iVar5;
		bool bVar6;
		SunsetCourt_StaffMods_c *method_00;
		System_Func_string__bool__o *owns;
		MethodInfo *extraout_x1;
		undefined4 uVar7;
		SunsetCourt_AvatarStyle_o SStack_1f0;
		undefined8 uStack_130;
		undefined4 uStack_128;
		undefined4 uStack_124;
		undefined4 uStack_120;
		undefined4 uStack_11c;
		undefined4 uStack_118;
		undefined4 uStack_114;
		undefined4 uStack_110;
		undefined4 uStack_10c;
		undefined4 uStack_108;
		undefined4 uStack_104;
		SunsetCourt_AvatarStyle_o SStack_100;

		method_00 = SunsetCourt_StaffMods_TypeInfo;
		if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088(SunsetCourt_StaffMods_TypeInfo,method);
		}
		bVar6 = SunsetCourt_StaffMods.get_UseLook(method_00);
		if (bVar6) {
			SunsetCourt_StaffMods.get_Look(&SStack_1f0,(ulong)bVar6);
			func_0x05c33a00(&SStack_100,&SStack_1f0,0x50);
			SStack_100.ball = 0;
			SStack_100.tatArmL = 0;
			SStack_100.tatArmR = 0;
			SStack_100.makeFx = 0;
			SStack_100.makeSound = 0;
			SStack_100.tatNeck = 0;
			SStack_100.tatFace = 0;
			SStack_100.tatLegL = 0;
			SStack_100.tatLegR = 0;
			SStack_100._92_8_ = ZEXT48((uint)SStack_1f0.shoeAcc);
			SStack_100.tatInk = SStack_1f0.tatInk;
			SStack_100.jerseyNum = 0;
			SStack_100.shirtAcc = SStack_1f0.shirtAcc;
			SStack_100.pantsAcc = SStack_1f0.pantsAcc;
			SStack_100.ballOnline = 0;
			SStack_100.backCol = SStack_1f0.backCol;
			SStack_100.beard = SStack_1f0.beard;
			SStack_100.sockCol = SStack_1f0.sockCol;
			SStack_100.back = SStack_1f0.back;
			SStack_100.shoeLace = SStack_1f0.shoeLace;
			SStack_100.sockLen = SStack_1f0.sockLen;
			SStack_100.jerseyCol = SStack_1f0.jerseyCol;
			SStack_100.shoeSole = SStack_1f0.shoeSole;
			SStack_100.kitRole = 0;
			SStack_100.kitParts = 0;
			SStack_100.outfit = SStack_1f0.outfit;
			SStack_100.ballCol = 0;
			owns = func_0x02615454(System_Func<string,_bool>_TypeInfo);
			System_Func<__Canon,_bool>.ctor(owns,0x0, (longlong)Method_SunsetCourt_ShopService_Owns__,null);
			if (*(int *)&SunsetCourt_AvatarStyle_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			SunsetCourt_AvatarStyle.ShopChecked(&SStack_1f0,&SStack_100,owns);
			func_0x05c33a00(__return_storage_ptr__,&SStack_1f0,0xc0);
		}
		else {
			uVar7 = real.shoeAcc;
			uStack_130._0_4_ = real.shirtAcc;
			uStack_130._4_4_ = real.pantsAcc;
			iVar1 = real.tatInk;
			iVar2 = real.outfit;
			uStack_104 = 0;
			uStack_10c = 0;
			uStack_108 = 0;
			uStack_114 = 0;
			uStack_110 = 0;
			uStack_11c = 0;
			uStack_118 = 0;
			uStack_124 = 0;
			uStack_120 = 0;
			uStack_128 = uVar7;
			func_0x05c33a00(__return_storage_ptr__,real,0x50);
			__return_storage_ptr__.ball = 0;
			__return_storage_ptr__.tatInk = iVar1;
			__return_storage_ptr__.jerseyNum = 0;
			__return_storage_ptr__.kitRole = 0;
			__return_storage_ptr__.kitParts = 0;
			__return_storage_ptr__.shoeAcc = uStack_128;
			__return_storage_ptr__.trail = uStack_124;
			__return_storage_ptr__.shirtAcc = (undefined4)uStack_130;
			__return_storage_ptr__.pantsAcc = uStack_130._4_4_;
			__return_storage_ptr__.tatArmL = uStack_118;
			__return_storage_ptr__.tatArmR = uStack_114;
			__return_storage_ptr__.makeFx = uStack_120;
			__return_storage_ptr__.makeSound = uStack_11c;
			__return_storage_ptr__.tatNeck = uStack_108;
			__return_storage_ptr__.tatFace = uStack_104;
			__return_storage_ptr__.tatLegL = uStack_110;
			__return_storage_ptr__.tatLegR = uStack_10c;
			iVar1 = real.shoeLace;
			iVar3 = real.sockLen;
			iVar4 = real.jerseyCol;
			iVar5 = real.shoeSole;
			__return_storage_ptr__.ballOnline = 0;
			__return_storage_ptr__.shoeLace = iVar1;
			__return_storage_ptr__.sockLen = iVar3;
			__return_storage_ptr__.jerseyCol = iVar4;
			__return_storage_ptr__.shoeSole = iVar5;
			iVar1 = real.backCol;
			iVar3 = real.beard;
			iVar4 = real.sockCol;
			iVar5 = real.back;
			__return_storage_ptr__.outfit = iVar2;
			__return_storage_ptr__.ballCol = 0;
			__return_storage_ptr__.backCol = iVar1;
			__return_storage_ptr__.beard = iVar3;
			__return_storage_ptr__.sockCol = iVar4;
			__return_storage_ptr__.back = iVar5;
		}
		return;
	}

	private static AvatarStyle Plain(AvatarStyle s)
	{
		s.ball = 0;
		s.ballCol = 0;
		s.kitRole = 0;
		s.kitParts = 0;
		s.ballOnline = 0;
		s.jerseyNum = 0;
		s.makeSound = 0;
		s.tatArmL = 0;
		s.trail = 0;
		s.makeFx = 0;
		s.tatLegR = 0;
		s.tatNeck = 0;
		s.tatArmR = 0;
		s.tatLegL = 0;
		s.tatFace = 0;
		memcpy(__return_storage_ptr__,s,0xc0);
		return;
	}

	public static string RandomName()
	{
		bool bVar1;
		int iVar2;
		uint uVar3;
		undefined4 uVar4;
		System_Random_o *this;
		System_String_o *pSVar5;
		System_String_o *str2;
		Il2CppClass *pIVar6;
		System_String_o *pSVar7;
		long lVar8;
		System_String_o *str2_00;
		undefined8 uStack_38;
		System_Guid_o SStack_30;

		uStack_38 = 0;
		SStack_30 = System_Guid.NewGuid();
		iVar2 = System_Guid.GetHashCode(&SStack_30);
		this = func_0x02615454(System_Random_TypeInfo);
		System_Random.ctor(this,iVar2);
		if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar6 = SunsetCourt_StaffMods_TypeInfo.interfaceOffsets[0xe].interfaceType;
		if ((pIVar6 == null) || (this == null)) goto LAB_0294e31c;
		uVar3 = (*(code *)(this.klass.vtable)._6_Next.method) (this,*(undefined4 *)&pIVar6.namespaze, (this.klass.vtable)._7_Next.methodPtr);
		if (*(uint *)&pIVar6.namespaze <= uVar3) {
		LAB_0294e320:
			ThrowIndexOutOfRangeException();
		}
		lVar8 = *(long *)&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets[0xe].offset;
		if (lVar8 == 0) goto LAB_0294e31c;
		pSVar7 = (&(pIVar6.byval_arg).data)[(int)uVar3];
		uVar3 = (*(code *)(this.klass.vtable)._6_Next.method) (this,*(undefined4 *)(lVar8 + 0x18),(this.klass.vtable)._7_Next.methodPtr);
		if (*(uint *)(lVar8 + 0x18) <= uVar3) goto LAB_0294e320;
		str2_00 = *(System_String_o **)(lVar8 + (long)(int)uVar3 * 8 + 0x20);
		iVar2 = (*(code *)(this.klass.vtable)._6_Next.method) (this,5,(this.klass.vtable)._7_Next.methodPtr);
		if (iVar2 < 2) {
			if (iVar2 == 0) {
				uVar4 = (*(code *)(this.klass.vtable)._5_Next.method) (this,2,99,(this.klass.vtable)._6_Next.methodPtr);
				uStack_38 = CONCAT44(uStack_38._4_4_,uVar4);
				str2 = System_Int32.ToString((int)&uStack_38);
				pSVar5 = pSVar7;
				pSVar7 = str2_00;
			}
			else {
				if (iVar2 != 1) {
		LAB_0294e198:
					pSVar7 = System_String.Concat(pSVar7,str2_00);
					goto LAB_0294e234;
				}
				if ((pSVar7 == null) || (pSVar5 = System_String.ToLowerInvariant(pSVar7), str2_00 == null)) goto LAB_0294e31c;
				str2 = System_String.ToLowerInvariant(str2_00);
				pSVar7 = ".";
			}
		LAB_0294e1e0:
			pSVar7 = System_String.Concat(pSVar5,pSVar7,str2);
		}
		else {
			if (iVar2 != 2) {
				if (iVar2 != 3) goto LAB_0294e198;
				uVar4 = (*(code *)(this.klass.vtable)._5_Next.method) (this,10,999,(this.klass.vtable)._6_Next.methodPtr);
				uStack_38 = CONCAT44(uStack_38._4_4_,uVar4);
				str2 = System_Int32.ToString((int)&uStack_38);
				pSVar5 = str2_00;
				goto LAB_0294e1e0;
			}
			uVar4 = (*(code *)(this.klass.vtable)._5_Next.method) (this,1,9,(this.klass.vtable)._6_Next.methodPtr);
			uStack_38 = CONCAT44(uStack_38._4_4_,uVar4);
			pSVar5 = System_Int32.ToString((int)&uStack_38);
			pSVar7 = System_String.Concat(pSVar7,"_",str2_00,pSVar5);
		}
		LAB_0294e234:
		if (*(int *)&SunsetCourt_PlayerProfile_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pSVar7 = SunsetCourt_PlayerProfile.Sanitize(pSVar7);
		if (pSVar7 != null) {
			if (0x10 < pSVar7._stringLength) {
				pSVar7 = System_String.Substring(pSVar7,0,0x10);
			}
			if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar1 = SunsetCourt_ModGuard.GeneratedName(pSVar7);
			if (!bVar1) {
				if (pSVar7 == null) goto LAB_0294e31c;
				if (2 < pSVar7._stringLength) {
					return pSVar7;
				}
			}
			uVar4 = (*(code *)(this.klass.vtable)._5_Next.method) (this,100,999,(this.klass.vtable)._6_Next.methodPtr);
			uStack_38 = CONCAT44(uVar4,(undefined4)uStack_38);
			pSVar7 = System_Int32.ToString((int)&uStack_38 + 4);
			pSVar7 = System_String.Concat("Hooper",pSVar7);
			return pSVar7;
		}
		LAB_0294e31c:
		ThrowNullReferenceException();
	}

	public static AvatarStyle RandomLook()
	{
		int iVar1;
		int iVar2;
		int iVar3;
		int iVar4;
		int iVar5;
		int iVar6;
		int iVar7;
		System_Random_o *this;
		System_Func_string__bool__o *owns;
		long lVar8;
		undefined8 *puVar9;
		int iStack_234;
		SunsetCourt_AvatarStyle_o SStack_230;
		SunsetCourt_AvatarStyle_o SStack_170;
		System_Guid_o SStack_b0;
		undefined8 auStack_a0 [6];
		int iStack_70;
		int iStack_6c;

		func_0x05c33a50(&SStack_170,0,0xc0);
		SStack_b0 = System_Guid.NewGuid();
		iVar1 = System_Guid.GetHashCode(&SStack_b0);
		this = func_0x02615454(System_Random_TypeInfo);
		System_Random.ctor(this,iVar1);
		if (*(int *)&SunsetCourt_PlayerProfile_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		SunsetCourt_PlayerProfile.get_Style(&SStack_230);
		auStack_a0[5]._0_4_ = SStack_230.wristCol;
		auStack_a0[5]._4_4_ = SStack_230.wristColR;
		auStack_a0[4]._0_4_ = SStack_230.headCol;
		auStack_a0[4]._4_4_ = SStack_230.faceCol;
		iStack_70 = SStack_230.neckCol;
		iStack_6c = SStack_230.ball;
		auStack_a0[1]._0_4_ = SStack_230.shoeSole;
		auStack_a0[1]._4_4_ = SStack_230.shoeLace;
		auStack_a0[0]._0_4_ = SStack_230.jerseyNum;
		auStack_a0[0]._4_4_ = SStack_230.jerseyCol;
		auStack_a0[2]._0_4_ = SStack_230.sockLen;
		auStack_a0[2]._4_4_ = SStack_230.sockCol;
		if (this == null) goto LAB_0294e6cc;
		iVar1 = (*(code *)(this.klass.vtable)._6_Next.method) (this,2,(this.klass.vtable)._7_Next.methodPtr);
		lVar8 = *(long *)&SunsetCourt_PlayerProfile_TypeInfo.interfaceOffsets.offset;
		if (lVar8 == 0) goto LAB_0294e6cc;
		iVar2 = (*(code *)(this.klass.vtable)._6_Next.method) (this,*(undefined4 *)(lVar8 + 0x18),(this.klass.vtable)._7_Next.methodPtr);
		lVar8 = *(long *)&SunsetCourt_PlayerProfile_TypeInfo.interfaceOffsets[5].offset;
		if (lVar8 == 0) goto LAB_0294e6cc;
		iVar3 = (*(code *)(this.klass.vtable)._6_Next.method) (this,*(undefined4 *)(lVar8 + 0x18),(this.klass.vtable)._7_Next.methodPtr);
		lVar8 = *(long *)&SunsetCourt_PlayerProfile_TypeInfo.interfaceOffsets[6].offset;
		if (lVar8 == 0) goto LAB_0294e6cc;
		iVar4 = *(int *)(lVar8 + 0x18);
		if (6 < iVar4) {
			iVar4 = 7;
		}
		iVar4 = (*(code *)(this.klass.vtable)._6_Next.method) (this,iVar4,(this.klass.vtable)._7_Next.methodPtr);
		if (iVar1 == 0) {
			iVar5 = (*(code *)(this.klass.vtable)._6_Next.method) (this,3,(this.klass.vtable)._7_Next.methodPtr);
			if (iVar5 != 0) goto LAB_0294e500;
			lVar8 = *(long *)&SunsetCourt_PlayerProfile_TypeInfo.interfaceOffsets[4].offset;
			if (lVar8 == 0) goto LAB_0294e6cc;
			iStack_234 = (*(code *)(this.klass.vtable)._6_Next.method) (this,*(undefined4 *)(lVar8 + 0x18), (this.klass.vtable)._7_Next.methodPtr);
		}
		else {
		LAB_0294e500:
			iStack_234 = 0;
		}
		lVar8 = *(long *)&SunsetCourt_PlayerProfile_TypeInfo.interfaceOffsets[1].offset;
		if (lVar8 != 0) {
			iVar5 = (*(code *)(this.klass.vtable)._6_Next.method) (this,*(undefined4 *)(lVar8 + 0x18), (this.klass.vtable)._7_Next.methodPtr);
			lVar8 = *(long *)&SunsetCourt_PlayerProfile_TypeInfo.interfaceOffsets[1].offset;
			if (lVar8 != 0) {
				iVar6 = (*(code *)(this.klass.vtable)._6_Next.method) (this,*(undefined4 *)(lVar8 + 0x18), (this.klass.vtable)._7_Next.methodPtr);
				iVar7 = SunsetCourt_PlayerProfile.get_ShoeCount();
				SStack_170.shoes = (*(code *)(this.klass.vtable)._6_Next.method) (this,iVar7,(this.klass.vtable)._7_Next.methodPtr);
				puVar9 = (undefined8 *)((ulong)auStack_a0 | 4);
				if (*(int *)&SunsetCourt_StaffMods_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				SStack_170.wristCol = (int)auStack_a0[5];
				SStack_170.wristColR = auStack_a0[5]._4_4_;
				SStack_170.headCol = (int)auStack_a0[4];
				SStack_170.faceCol = auStack_a0[4]._4_4_;
				SStack_170.neckCol = iStack_70;
				SStack_170.sockCol = *(int *)(puVar9 + 2);
				SStack_170.pantsAcc = 0;
				SStack_170.shoeAcc = 0;
				SStack_170.ball = 0;
				SStack_170.shirtAcc = 0;
				SStack_170.makeSound = 0;
				SStack_170.tatArmL = 0;
				SStack_170.trail = 0;
				SStack_170.makeFx = 0;
				SStack_170.tatLegR = 0;
				SStack_170.tatNeck = 0;
				SStack_170.tatArmR = 0;
				SStack_170.tatLegL = 0;
				SStack_170._148_8_ = puVar9[1];
				SStack_170._140_8_ = *puVar9;
				SStack_170.wrist = 0;
				SStack_170.neck = 0;
				SStack_170.shirtType = 0;
				SStack_170.pantsType = 0;
				SStack_170.head = 0;
				SStack_170.face = 0;
				SStack_170.shoeType = 0;
				SStack_170.wristR = 0;
				SStack_170.tatFace = 0;
				SStack_170.tatInk = SStack_230.tatInk;
				SStack_170.jerseyNum = 0;
				SStack_170.back = 0;
				SStack_170.backCol = SStack_230.backCol;
				SStack_170.beard = iStack_234;
				SStack_170.ballOnline = 0;
				SStack_170.kitRole = 0;
				SStack_170.kitParts = 0;
				SStack_170.outfit = SStack_230.outfit;
				SStack_170.ballCol = 0;
				SStack_170.skin = iVar2;
				SStack_170.shirt = iVar5;
				SStack_170.pants = iVar6;
				SStack_170.hair = iVar3;
				SStack_170.hairColor = iVar4;
				SStack_170.gender = iVar1;
				owns = func_0x02615454(System_Func<string,_bool>_TypeInfo);
				System_Func<__Canon,_bool>.ctor(owns,0x0, (longlong)Method_SunsetCourt_ShopService_Owns__,null);
				if (*(int *)&SunsetCourt_AvatarStyle_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				SunsetCourt_AvatarStyle.ShopChecked(&SStack_230,&SStack_170,owns);
				func_0x05c33a00(__return_storage_ptr__,&SStack_230,0xc0);
				return;
			}
		}
		LAB_0294e6cc:
		ThrowNullReferenceException();
	}

	private static void .cctor()
	{
		int *piVar1;
		SunsetCourt_StaffMods_c *pSVar2;

		*(undefined1 *)((long)&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets.interfaceType + 4) = 1;
		pSVar2 = SunsetCourt_StaffMods_TypeInfo;
		*(System_String_o **)&SunsetCourt_StaffMods_TypeInfo.interfaceOffsets[0xc].offset = "";
		piVar1 = &pSVar2.interfaceOffsets[0xc].offset;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)piVar1 >> 0xc & 0x3f), ((ulong)piVar1 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}
}

