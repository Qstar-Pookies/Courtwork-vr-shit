// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public enum Staff.Rank // TypeDefIndex: 2625
{
	// Fields
	public int value__; // 0x0
	public const Staff.Rank Player = 0;
	public const Staff.Rank Moderator = 1;
	public const Staff.Rank Owner = 3;
}

// Namespace: SunsetCourt
public static class Staff // TypeDefIndex: 2626
{
	// Fields
	public const string TitleOwner = "Owner";
	public const string TitleModerator = "Official Moderator";
	public const string TitleLeader = "Community Leader";
	public const string TitleSocial = "Social Team";

	// Properties
	public static bool HasStaffTag { get; }
	public static Staff.Rank Local { get; }
	public static bool ServerSaysStaff { get; }
	public static bool ServerSaysOwner { get; }
	public static bool CanModerate { get; }
	public static bool CanStaffMenu { get; }
	public static string LocalTitle { get; }
	public static bool CanGrantBeta { get; }
	public static bool CanDashboard { get; }
	public static bool HasServerStaffTag { get; }
	public static bool CanEnterStaffRoom { get; }
	public static bool TrustedAlias { get; }

	// Methods

	public static bool get_HasStaffTag()
	{
		uint uVar1;
		System_String_o *b;
		bool bVar2;
		bool bVar3;
		int iVar4;
		MethodInfo *method_00;
		ulong uVar5;
		void *pvVar6;
		Il2CppClass *pIVar7;
		ulong uVar8;

		iVar4 = SunsetCourt_Staff.get_Local(method);
		if ((0 < iVar4) || (bVar2 = SunsetCourt_Staff.TagSays("Community Leader",method_00), b = "Social Team", bVar2)) {
			return true;
		}
		if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar7 = SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[0x13].interfaceType;
		if (pIVar7 != null) {
			iVar4 = (int)pIVar7.namespaze;
			bVar2 = 0 < iVar4;
			if (0 < iVar4) {
				uVar8 = 0;
				uVar5 = (ulong)pIVar7.namespaze & 0xffffffff;
				do {
					pvVar6 = (&(pIVar7.byval_arg).data)[uVar8];
					if ((pvVar6 != (void *)0x0) && (bVar3 = System_String.Equals(*(System_String_o **)((long)pvVar6 + 0x18),b,5), bVar3)) {
						return bVar2;
					}
					uVar1 = *(uint *)&pIVar7.namespaze;
					uVar5 = (ulong)uVar1;
					uVar8 = uVar8 + 1;
					bVar2 = (long)uVar8 < (long)(int)uVar1;
				} while ((long)uVar8 < (long)(int)uVar1);
			}
			return bVar2;
		}
		ThrowNullReferenceException();
	}

	public static bool IsAnyStaffTag(string tag)
	{
		System_String_o *pSVar1;
		bool bVar2;
		int iVar3;
		MethodInfo *extraout_x1;
		undefined8 in_x7;
		undefined8 unaff_x30;

		bVar2 = SunsetCourt_Staff.IsStaffTitle(tag,method);
		if ((!bVar2) && (bVar2 = System_String.Equals(tag,"Community Leader",5), pSVar1 = "Social Team", !bVar2)) {
			if (tag == pSVar1) {
				bVar2 = true;
			}
			else if (((tag == null) || (pSVar1 == null)) || (iVar3 = tag._stringLength, iVar3 != pSVar1._stringLength)) {
				bVar2 = false;
			}
			else {
				if (*(int *)&System_Globalization_CompareInfo_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				iVar3 = FUN_04803860(tag,0,iVar3,pSVar1,0,iVar3,0,in_x7,unaff_x30);
				bVar2 = iVar3 == 0;
			}
			return bVar2;
		}
		return true;
	}

	public static Staff.Rank get_Local()
	{
		int iVar1;
		uint uVar2;

		if (*(int *)&SunsetCourt_PrivilegeGuard_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		iVar1 = SunsetCourt_PrivilegeGuard.get_VerifiedRank();
		uVar2 = (uint)(0 < iVar1);
		if (2 < iVar1) {
			uVar2 = 3;
		}
		return uVar2;
	}

	public static bool get_ServerSaysStaff()
	{
		int iVar1;
		SunsetCourt_PrivilegeGuard_c *method_00;

		if (*(int *)&SunsetCourt_PrivilegeGuard_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		method_00 = SunsetCourt_PrivilegeGuard_TypeInfo;
		if (*(int *)&SunsetCourt_PrivilegeGuard_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		iVar1 = SunsetCourt_PrivilegeGuard.get_VerifiedRank(method_00);
		return 0 < iVar1;
	}

	public static bool get_ServerSaysOwner()
	{
		int iVar1;
		SunsetCourt_PrivilegeGuard_c *method_00;

		if (*(int *)&SunsetCourt_PrivilegeGuard_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		method_00 = SunsetCourt_PrivilegeGuard_TypeInfo;
		if (*(int *)&SunsetCourt_PrivilegeGuard_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		iVar1 = SunsetCourt_PrivilegeGuard.get_VerifiedRank(method_00);
		return 2 < iVar1;
	}

	public static bool get_CanModerate()
	{
		int iVar1;
		SunsetCourt_PrivilegeGuard_c *method_00;

		iVar1 = SunsetCourt_Staff.get_Local(method);
		if (0 < iVar1) {
			if (*(int *)&SunsetCourt_PrivilegeGuard_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			method_00 = SunsetCourt_PrivilegeGuard_TypeInfo;
			if (*(int *)&SunsetCourt_PrivilegeGuard_TypeInfo.field_0xdc == 0) {
				method_00 = func_0x02615088();
			}
			iVar1 = SunsetCourt_PrivilegeGuard.get_VerifiedRank(method_00);
			return 0 < iVar1;
		}
		return false;
	}

	public static bool get_CanStaffMenu()
	{
		int iVar1;
		SunsetCourt_PrivilegeGuard_c *method_00;

		iVar1 = SunsetCourt_Staff.get_Local(method);
		if (0 < iVar1) {
			if (*(int *)&SunsetCourt_PrivilegeGuard_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			method_00 = SunsetCourt_PrivilegeGuard_TypeInfo;
			if (*(int *)&SunsetCourt_PrivilegeGuard_TypeInfo.field_0xdc == 0) {
				method_00 = func_0x02615088();
			}
			iVar1 = SunsetCourt_PrivilegeGuard.get_VerifiedRank(method_00);
			return 0 < iVar1;
		}
		return false;
	}

	public static bool IsStaffTitle(string tag)
	{
		System_String_o *pSVar1;
		bool bVar2;
		int iVar3;
		undefined8 in_x7;
		undefined8 unaff_x30;

		bVar2 = System_String.IsNullOrEmpty(tag);
		if (bVar2) {
			bVar2 = false;
		}
		else {
			bVar2 = System_String.Equals(tag,"Owner",5);
			if ((!bVar2) && (bVar2 = System_String.Equals(tag,"Official Moderator",5), pSVar1 = "Founder", !bVar2)) {
				if (tag == pSVar1) {
					bVar2 = true;
				}
				else if (((tag == null) || (pSVar1 == null)) || (iVar3 = tag._stringLength, iVar3 != pSVar1._stringLength)) {
					bVar2 = false;
				}
				else {
					if (*(int *)&System_Globalization_CompareInfo_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					iVar3 = FUN_04803860(tag,0,iVar3,pSVar1,0,iVar3,0,in_x7,unaff_x30);
					bVar2 = iVar3 == 0;
				}
				return bVar2;
			}
			bVar2 = true;
		}
		return bVar2;
	}

	public static string get_LocalTitle()
	{
		bool bVar1;
		int iVar2;
		System_String_o **ppSVar3;

		iVar2 = SunsetCourt_Staff.get_Local(method);
		ppSVar3 = &"OWNER";
		if (iVar2 != 3) {
			if (iVar2 == 1) {
				ppSVar3 = &"MODERATOR";
			}
			else {
				if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar1 = SunsetCourt_ModGuard.get_AdminDevice();
				if (!bVar1) {
					ppSVar3 = &"STAFF";
				}
			}
		}
		return *ppSVar3;
	}

	public static bool get_CanGrantBeta()
	{
		int iVar1;
		SunsetCourt_PrivilegeGuard_c *method_00;

		iVar1 = SunsetCourt_Staff.get_Local(method);
		if (iVar1 < 3) {
			return false;
		}
		if (*(int *)&SunsetCourt_PrivilegeGuard_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		method_00 = SunsetCourt_PrivilegeGuard_TypeInfo;
		if (*(int *)&SunsetCourt_PrivilegeGuard_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		iVar1 = SunsetCourt_PrivilegeGuard.get_VerifiedRank(method_00);
		return 2 < iVar1;
	}

	public static bool get_CanDashboard()
	{
		int iVar1;
		SunsetCourt_PrivilegeGuard_c *method_00;

		iVar1 = SunsetCourt_Staff.get_Local(method);
		if (iVar1 < 3) {
			return false;
		}
		if (*(int *)&SunsetCourt_PrivilegeGuard_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		method_00 = SunsetCourt_PrivilegeGuard_TypeInfo;
		if (*(int *)&SunsetCourt_PrivilegeGuard_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		iVar1 = SunsetCourt_PrivilegeGuard.get_VerifiedRank(method_00);
		return 2 < iVar1;
	}

	public static bool get_HasServerStaffTag()
	{
		bool bVar1;
		MethodInfo *in_x3;
		int iStack_24;
		bool abStack_18 [4];
		int iStack_14;

		if (*(int *)&SunsetCourt_PrivilegeGuard_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		iStack_14 = 0;
		abStack_18[0] = false;
		if (*(int *)&SunsetCourt_PrivilegeGuard_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = SunsetCourt_PrivilegeGuard.ReadVault(&iStack_14,abStack_18,&iStack_24,in_x3);
		return bVar1 && (abStack_18[0] != false || 0 < iStack_14);
	}

	public static bool get_CanEnterStaffRoom()
	{
		bool bVar1;
		MethodInfo *in_x3;
		int iStack_24;
		bool abStack_18 [4];
		int iStack_14;

		if (*(int *)&SunsetCourt_PrivilegeGuard_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		iStack_14 = 0;
		abStack_18[0] = false;
		if (*(int *)&SunsetCourt_PrivilegeGuard_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = SunsetCourt_PrivilegeGuard.ReadVault(&iStack_14,abStack_18,&iStack_24,in_x3);
		return bVar1 && (abStack_18[0] != false || 0 < iStack_14);
	}

	public static bool get_TrustedAlias()
	{
		int iVar1;
		SunsetCourt_PrivilegeGuard_c *method_00;

		if (*(int *)&SunsetCourt_PrivilegeGuard_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		method_00 = SunsetCourt_PrivilegeGuard_TypeInfo;
		if (*(int *)&SunsetCourt_PrivilegeGuard_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		iVar1 = SunsetCourt_PrivilegeGuard.get_VerifiedRank(method_00);
		return 0 < iVar1;
	}

	public static string TitleForAlias(string alias)
	{
		System_String_o *pSVar1;
		System_String_o *pSVar2;
		int iVar3;
		MethodInfo *extraout_x1;

		iVar3 = SunsetCourt_Staff.FromAlias(alias,method);
		pSVar1 = "Owner";
		if (iVar3 != 3) {
			pSVar1 = 0x0;
		}
		pSVar2 = "Official Moderator";
		if (iVar3 != 1) {
			pSVar2 = pSVar1;
		}
		return pSVar2;
	}

	public static Staff.Rank FromAlias(string alias)
	{
		int iVar1;
		bool bVar2;
		ushort uVar3;
		System_String_o *pSVar4;
		System_String_o **ppSVar5;

		pSVar4 = "";
		if (alias != null) {
			pSVar4 = alias;
		}
		pSVar4 = System_String.ToLowerInvariant(pSVar4);
		if (pSVar4 == null) {
			return 0;
		}
		iVar1 = pSVar4._stringLength;
		if (iVar1 < 0xc) {
			if (iVar1 == 7) {
				uVar3 = System_String.get_Chars(pSVar4,6);
				if (0x6d < uVar3) {
					if (uVar3 == 0x74) {
						ppSVar5 = &"jahontt";
					}
					else {
						if (uVar3 != 0x79) {
							return 0;
						}
						ppSVar5 = &"zachryy";
					}
					goto LAB_0294cacc;
				}
				if (uVar3 == 0x69) {
					ppSVar5 = &"realkqi";
				}
				else {
					if (uVar3 != 0x6d) {
						return 0;
					}
					ppSVar5 = &"realkqm";
				}
			}
			else {
				if (iVar1 == 10) {
					uVar3 = System_String.get_Chars(pSVar4,0);
					if (uVar3 == 0x62) {
						ppSVar5 = &"blakefr_cw";
					}
					else {
						if (uVar3 != 0x69) {
							return 0;
						}
						ppSVar5 = &"isoking.vr";
					}
					goto LAB_0294cacc;
				}
				if (iVar1 != 0xb) {
					return 0;
				}
				ppSVar5 = &"izzyiswizzy";
			}
			bVar2 = System_String.op_Equality(pSVar4,*ppSVar5);
			if (bVar2) {
				return 3;
			}
		}
		else {
			if (iVar1 == 0xc) {
				ppSVar5 = &"1nsufferable";
			}
			else if (iVar1 == 0xf) {
				ppSVar5 = &"bigdaddyshouseb";
			}
			else {
				if (iVar1 != 0x10) {
					return 0;
				}
				ppSVar5 = &"primejamorant.12";
			}
		LAB_0294cacc:
			bVar2 = System_String.op_Equality(pSVar4,*ppSVar5);
			if (bVar2) {
				return 1;
			}
		}
		return 0;
	}

	private static bool HasRole(Edition.Role role)
	{
		uint uVar1;
		SunsetCourt_Edition_Role_array *pSVar2;
		MethodInfo *extraout_x1;
		uint uVar3;

		if (*(int *)&SunsetCourt_PlayerIds_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_PlayerIds_TypeInfo,method);
		}
		pSVar2 = SunsetCourt_PlayerIds.get_MyTitles();
		if (pSVar2 != null) {
			uVar1 = (uint)pSVar2.Length;
			if ((int)uVar1 < 1) {
				uVar3 = 0;
			}
			else {
				uVar3 = 0;
				do {
				} while ((pSVar2[(int)uVar3] != role) && (uVar3 = uVar3 + 1, (uVar1 & ((int)uVar1 >> 0x1f ^ 0xffffffffU)) != uVar3));
			}
			return (int)uVar3 < (int)uVar1;
		}
		ThrowNullReferenceException();
	}

	private static bool TagSays(string title)
	{
		uint uVar1;
		bool bVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		int iVar3;
		ulong uVar4;
		void *pvVar5;
		Il2CppClass *pIVar6;
		bool bVar7;
		ulong uVar8;

		if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_ModGuard_TypeInfo,method);
			method = extraout_x1_00;
		}
		if (*(int *)&SunsetCourt_ModGuard_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_ModGuard_TypeInfo,method);
		}
		pIVar6 = SunsetCourt_ModGuard_TypeInfo.interfaceOffsets[0x13].interfaceType;
		iVar3 = (int)pIVar6.namespaze;
		bVar7 = 0 < iVar3;
		if (0 < iVar3) {
			uVar8 = 0;
			uVar4 = (ulong)pIVar6.namespaze & 0xffffffff;
			do {
				pvVar5 = (&(pIVar6.byval_arg).data)[uVar8];
				if ((pvVar5 != (void *)0x0) && (bVar2 = System_String.Equals(*(System_String_o **)((long)pvVar5 + 0x18),title,5), bVar2)) {
					return bVar7;
				}
				uVar1 = *(uint *)&pIVar6.namespaze;
				uVar4 = (ulong)uVar1;
				uVar8 = uVar8 + 1;
				bVar7 = (long)uVar8 < (long)(int)uVar1;
			} while ((long)uVar8 < (long)(int)uVar1);
		}
		return bVar7;
	}
}

