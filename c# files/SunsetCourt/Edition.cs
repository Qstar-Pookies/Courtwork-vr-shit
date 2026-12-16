// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public enum Edition.Role // TypeDefIndex: 1995
{
	// Fields
	public byte value__; // 0x0
	public const Edition.Role Player = 0;
	public const Edition.Role Beta = 1;
	public const Edition.Role Production = 2;
	public const Edition.Role Owner = 3;
	public const Edition.Role CommunityModerator = 4;
	public const Edition.Role CommunityAssistant = 5;
	public const Edition.Role AssistanceUnit = 6;
	public const Edition.Role BetaLead = 7;
	public const Edition.Role ECLead = 8;
	public const Edition.Role EliteCircuitChamp = 9;
	public const Edition.Role ECExperiencedOfficial = 10;
	public const Edition.Role ECOfficial = 11;
	public const Edition.Role CCOfTheMonth = 12;
	public const Edition.Role TikTokCC = 13;
	public const Edition.Role YouTubeCC = 14;
	public const Edition.Role Founder = 15;
	public const Edition.Role Developer = 16;
	public const Edition.Role Manager = 17;
	public const Edition.Role SrCommunityModerator = 18;
	public const Edition.Role MemberSupportLead = 19;
	public const Edition.Role CoachLead = 20;
	public const Edition.Role OfficialLead = 21;
	public const Edition.Role MemberSupport = 22;
	public const Edition.Role HighlightEditor = 23;
	public const Edition.Role HighlightClipper = 24;
	public const Edition.Role ExperiencedCoach = 25;
	public const Edition.Role Coach = 26;
	public const Edition.Role BeginnerCoach = 27;
	public const Edition.Role ExperiencedOfficial = 28;
	public const Edition.Role Official = 29;
	public const Edition.Role BeginnerOfficial = 30;
	public const Edition.Role EventWinner = 31;
	public const Edition.Role ServerBaller = 32;
	public const Edition.Role Administrator = 40;
	public const Edition.Role CommunityManager = 41;
	public const Edition.Role SrCommunityDeveloper = 42;
	public const Edition.Role CommunityDeveloper = 43;
}

// Namespace: 
private class Edition.Look // TypeDefIndex: 1996
{
	// Fields
	public string title; // 0x10
	public string badge; // 0x18
	public string abbr; // 0x20
	public int a; // 0x28
	public int b; // 0x2C
	public Sprite online; // 0x30
	public bool wear; // 0x38

	// Methods

	public void .ctor(string t, string bd, int ca, int cb, string ab, bool w = True)
	{
		this.wear = true;
		System_Object.ctor(this);
		this.title = t;
		func_0x02614f88(&this.title,t);
		this.badge = bd;
		func_0x02614f88(&this.badge,bd);
		this.abbr = ab;
		this.a = ca;
		this.b = cb;
		func_0x02614f88(&this.abbr,ab);
		this.wear = w;
		return;
	}
}

// Namespace: 
public struct Edition.OnlineRole // TypeDefIndex: 1997
{
	// Fields
	public int id; // 0x0
	public string abbr; // 0x8
	public string title; // 0x10
	public Color from; // 0x18
	public Color to; // 0x28
	public Sprite icon; // 0x38
}

// Namespace: 
[CompilerGenerated]
private struct Edition.<>c__DisplayClass34_0 // TypeDefIndex: 1998
{
	// Fields
	public Edition.Role[] mine; // 0x0
}

// Namespace: SunsetCourt
public static class Edition // TypeDefIndex: 1999
{
	// Fields
	public const int RoleCount = 256;
	public const int BuiltInCount = 44;
	private static Edition.Look[] builtIn; // 0x0
	private static readonly Edition.Look[] OldLooks; // 0x8
	private static readonly Edition.Role[] BuiltInOrder; // 0x10
	private static Edition.Look[] looks; // 0x18
	private static Edition.Role[] order; // 0x20
	[CompilerGenerated]
	private static int <LooksVersion>k__BackingField; // 0x28
	public const Edition.Role Built = 0;
	private static Edition.Role[] wearable; // 0x30
	private static Edition.Role wearableFor; // 0x38
	private static int wearableVersion; // 0x3C
	private static Sprite[] badges; // 0x40
	private const bool NoIcons = True;

	// Properties
	private static Edition.Look[] BuiltIn { get; }
	private static Edition.Look[] Looks { get; }
	private static Edition.Role[] DiscordOrder { get; }
	public static Edition.Role[] Listed { get; }
	public static int LooksVersion { get; set; }
	public static Edition.Role Current { get; }
	public static Edition.Role OnlineEdition { get; }
	public static Edition.Role Shown { get; }
	public static bool HasStudio { get; }
	public static bool IsOwner { get; }
	public static bool IsProduction { get; }
	public static string TabName { get; }

	// Methods

	private static Edition.Look[] get_BuiltIn()
	{
		SunsetCourt_Edition_Look_array *pSVar1;

		if (*(int *)&SunsetCourt_Edition_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pSVar1 =  SunsetCourt_Edition_TypeInfo.interfaceOffsets.interfaceType;
		if (pSVar1 == null) {
			pSVar1 = SunsetCourt_Edition.MakeBuiltIn(SunsetCourt_Edition_TypeInfo);
			SunsetCourt_Edition_TypeInfo.interfaceOffsets.interfaceType = pSVar1;
			func_0x02614f88(SunsetCourt_Edition_TypeInfo.interfaceOffsets,pSVar1);
		}
		return pSVar1;
	}

	private static Edition.Look[] MakeBuiltIn()
	{
		int ca;
		int cb;
		bool bVar1;
		SunsetCourt_Edition_Look_array *pSVar2;
		SunsetCourt_Edition_Look_o *pSVar3;
		undefined8 uVar4;
		long lVar5;
		ulong uVar6;
		uint uVar7;
		SunsetCourt_Edition_Look_o **ppSVar8;
		System_String_o *t;
		ulong uVar9;
		System_String_o *ab;
		long lVar10;
		uint uVar11;

		pSVar2 =  func_0x02614ff8(SunsetCourt_Edition_Look___TypeInfo,0x2c);
		bVar1 = false;
		uVar11 = 0;
		ppSVar8 = pSVar2.m_Items;
		do {
			if (!bVar1) {
				if (*(int *)&SunsetCourt_Edition_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar1 = true;
			}
			lVar5 = *(long *)&SunsetCourt_Edition_TypeInfo.interfaceOffsets.offset;
			if (lVar5 == 0) {
		LAB_029f6fd8:
				ThrowNullReferenceException();
			}
			uVar7 = (uint)*(ulong *)(lVar5 + 0x18);
			if ((int)uVar7 <= (int)uVar11) {
				if ((*(ulong *)(lVar5 + 0x18) & 0xffffffff) != 0) {
					if (pSVar2 == null) goto LAB_029f6fd8;
					pSVar3 = *(SunsetCourt_Edition_Look_o **)(lVar5 + 0x20);
					if ((pSVar3 != null) && (lVar5 = func_0x0261508c(pSVar3,((pSVar2.obj).klass).element_class), lVar5 == 0)) goto LAB_029f6fdc;
					if ((int)pSVar2.Length != 0) {
						*ppSVar8 = pSVar3;
						func_0x02614f88(ppSVar8,pSVar3);
						pSVar3 = func_0x02615454(SunsetCourt_Edition_Look_TypeInfo);
						SunsetCourt_Edition_Look.ctor(pSVar3,"FOUNDER",0x0,0xaa3b3b,0xff4848, "FND",true);
						if ((pSVar3 != null) && (lVar5 = func_0x0261508c(pSVar3,((pSVar2.obj).klass).element_class), lVar5 == 0)) goto LAB_029f6fdc;
						if ((pSVar2.Length & 0xfffffff0) != 0) {
							pSVar2[0xf] = pSVar3;
							func_0x02614f88(pSVar2.m_Items + 0xf,pSVar3);
							pSVar3 =  func_0x02615454(SunsetCourt_Edition_Look_TypeInfo);
							SunsetCourt_Edition_Look.ctor(pSVar3,"DEVELOPER",0x0,0x4cadd0,0xb2f9ff, "DEV",true);
							if ((pSVar3 != null) && (lVar5 = func_0x0261508c(pSVar3,((pSVar2.obj).klass).element_class), lVar5 == 0)) goto LAB_029f6fdc;
							if (0x10 < (uint)pSVar2.Length) {
								pSVar2[0x10] = pSVar3;
								func_0x02614f88(pSVar2.m_Items + 0x10,pSVar3);
								pSVar3 =  func_0x02615454(SunsetCourt_Edition_Look_TypeInfo);
								SunsetCourt_Edition_Look.ctor(pSVar3,"ADMINISTRATOR",0x0,0x9e6bff,0x9fc1ff, "ADM",true);
								if ((pSVar3 != null) && (lVar5 = func_0x0261508c(pSVar3,((pSVar2.obj).klass).element_class), lVar5 == 0)) goto LAB_029f6fdc;
								if (0x28 < (uint)pSVar2.Length) {
									pSVar2[0x28] = pSVar3;
									func_0x02614f88(pSVar2.m_Items + 0x28,pSVar3);
									pSVar3 =  func_0x02615454(SunsetCourt_Edition_Look_TypeInfo);
									SunsetCourt_Edition_Look.ctor(pSVar3,"COMMUNITY MANAGER",0x0,0x242424,0xb2b2b2, "CMG",true);
									if ((pSVar3 != null) && (lVar5 = func_0x0261508c(pSVar3,((pSVar2.obj).klass).element_class), lVar5 == 0)) goto LAB_029f6fdc;
									if (0x29 < (uint)pSVar2.Length) {
										pSVar2[0x29] = pSVar3;
										func_0x02614f88(pSVar2.m_Items + 0x29,pSVar3);
										pSVar3 =  func_0x02615454(SunsetCourt_Edition_Look_TypeInfo);
										SunsetCourt_Edition_Look.ctor(pSVar3,"SR. COMMUNITY DEVELOPER",0x0,0xce6100,0xc68b00, "SCD",true);
										if ((pSVar3 != null) && (lVar5 = func_0x0261508c(pSVar3,((pSVar2.obj).klass).element_class), lVar5 == 0)) goto LAB_029f6fdc;
										if (0x2a < (uint)pSVar2.Length) {
											pSVar2[0x2a] = pSVar3;
											func_0x02614f88(pSVar2.m_Items + 0x2a,pSVar3);
											pSVar3 =  func_0x02615454(SunsetCourt_Edition_Look_TypeInfo);
											SunsetCourt_Edition_Look.ctor(pSVar3,"COMMUNITY DEVELOPER",0x0,0xff8315,0xffbf29,"CD",true);
											if ((pSVar3 != null) && (lVar5 = func_0x0261508c(pSVar3,((pSVar2.obj).klass).element_class), lVar5 == 0)) goto LAB_029f6fdc;
											if (0x2b < (uint)pSVar2.Length) {
												pSVar2[0x2b] = pSVar3;
												func_0x02614f88(pSVar2.m_Items + 0x2b,pSVar3);
												pSVar3 =  func_0x02615454(SunsetCourt_Edition_Look_TypeInfo);
												SunsetCourt_Edition_Look.ctor(pSVar3,"COMMUNITY MODERATOR",0x0,0xff5dd6, 0xff9cbf,"CM",true);
												if ((pSVar3 != null) && (lVar5 = func_0x0261508c(pSVar3,((pSVar2.obj).klass).element_class), lVar5 == 0)) goto LAB_029f6fdc;
												if (4 < (uint)pSVar2.Length) {
													pSVar2[4] = pSVar3;
													func_0x02614f88(pSVar2.m_Items + 4,pSVar3);
													pSVar3 =  func_0x02615454(SunsetCourt_Edition_Look_TypeInfo);
													SunsetCourt_Edition_Look.ctor(pSVar3,"BETA",0x0,0x749472, 0xb3e1b9,"BTA",true);
													if ((pSVar3 != null) && (lVar5 = func_0x0261508c(pSVar3,((pSVar2.obj).klass).element_class), lVar5 == 0)) goto LAB_029f6fdc;
													if ((pSVar2.Length & 0xfffffffe) != 0) {
														pSVar2[1] = pSVar3;
														func_0x02614f88(pSVar2.m_Items + 1,pSVar3);
														if ((int)pSVar2.Length < 1) {
															return pSVar2;
														}
														uVar9 = 0;
														uVar6 = pSVar2.Length & 0xffffffff;
														break;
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
				goto LAB_029f6fd4;
			}
			if (uVar7 <= uVar11) goto LAB_029f6fd4;
			lVar10 = (long)(int)uVar11;
			lVar5 = *(long *)(lVar5 + lVar10 * 8 + 0x20);
			if (lVar5 == 0) goto LAB_029f6fd8;
			t = *(System_String_o **)(lVar5 + 0x10);
			ab = *(System_String_o **)(lVar5 + 0x20);
			ca = *(int *)(lVar5 + 0x28);
			cb = *(int *)(lVar5 + 0x2c);
			pSVar3 = func_0x02615454(SunsetCourt_Edition_Look_TypeInfo);
			SunsetCourt_Edition_Look.ctor(pSVar3,t,0x0,ca,cb,ab,false);
			if (pSVar2 == null) goto LAB_029f6fd8;
			if ((pSVar3 != null) && (lVar5 = func_0x0261508c(pSVar3,((pSVar2.obj).klass).element_class), lVar5 == 0)) goto LAB_029f6fdc;
			if ((uint)pSVar2.Length <= uVar11) goto LAB_029f6fd4;
			pSVar2[lVar10] = pSVar3;
			func_0x02614f88(ppSVar8 + lVar10,pSVar3);
			uVar11 = uVar11 + 1;
		} while( true );
		LAB_029f6f28:
		if (uVar6 <= uVar9) {
		LAB_029f6fd4:
			ThrowIndexOutOfRangeException();
		}
		if (*ppSVar8 == null) {
			pSVar3 = func_0x02615454(SunsetCourt_Edition_Look_TypeInfo);
			SunsetCourt_Edition_Look.ctor(pSVar3,"",0x0,0xffffff,0xffffff, "",false);
			if ((pSVar3 != null) && (lVar5 = func_0x0261508c(pSVar3,((pSVar2.obj).klass).element_class), lVar5 == 0)) {
		LAB_029f6fdc:
				uVar4 = func_0x0261549c();
				FUN_02615078(uVar4,0);
			}
			if ((uint)pSVar2.Length <= uVar9) goto LAB_029f6fd4;
			*ppSVar8 = pSVar3;
			func_0x02614f88(ppSVar8,pSVar3);
			uVar6 = (ulong)(uint)pSVar2.Length;
		}
		uVar9 = uVar9 + 1;
		ppSVar8 = ppSVar8 + 1;
		if ((long)(int)uVar6 <= (long)uVar9) {
			return pSVar2;
		}
		goto LAB_029f6f28;
	}

	private static Edition.Look[] get_Looks()
	{
		SunsetCourt_Edition_Look_array *pSVar1;

		if (*(int *)&SunsetCourt_Edition_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pSVar1 = *(SunsetCourt_Edition_Look_array **) &SunsetCourt_Edition_TypeInfo.interfaceOffsets[1].offset;
		if (pSVar1 == null) {
			SunsetCourt_Edition.ResetLooks();
			pSVar1 = *(SunsetCourt_Edition_Look_array **) &SunsetCourt_Edition_TypeInfo.interfaceOffsets[1].offset;
		}
		return pSVar1;
	}

	private static Edition.Role[] get_DiscordOrder()
	{
		SunsetCourt_Edition_Role_array *pSVar1;

		if (*(int *)&SunsetCourt_Edition_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pSVar1 =  SunsetCourt_Edition_TypeInfo.interfaceOffsets[2].interfaceType;
		if (pSVar1 == null) {
			SunsetCourt_Edition.ResetLooks();
			pSVar1 =  SunsetCourt_Edition_TypeInfo.interfaceOffsets[2].interfaceType;
		}
		return pSVar1;
	}

	public static Edition.Role[] get_Listed()
	{
		SunsetCourt_Edition_Role_array *pSVar1;

		if (*(int *)&SunsetCourt_Edition_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&SunsetCourt_Edition_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pSVar1 =  SunsetCourt_Edition_TypeInfo.interfaceOffsets[2].interfaceType;
		if (pSVar1 == null) {
			SunsetCourt_Edition.ResetLooks();
			pSVar1 =  SunsetCourt_Edition_TypeInfo.interfaceOffsets[2].interfaceType;
		}
		return pSVar1;
	}

	[CompilerGenerated]
	public static int get_LooksVersion()
	{
		if (*(int *)&SunsetCourt_Edition_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return SunsetCourt_Edition_TypeInfo.interfaceOffsets[2].offset;
	}

	[CompilerGenerated]
	private static void set_LooksVersion(int value)
	{
		MethodInfo *extraout_x1;

		if (*(int *)&SunsetCourt_Edition_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_Edition_TypeInfo,method);
		}
		SunsetCourt_Edition_TypeInfo.interfaceOffsets[2].offset = value;
		return;
	}

	private static void ResetLooks()
	{
		int *piVar1;
		SunsetCourt_Edition_c *pSVar2;
		undefined8 uVar3;

		uVar3 = func_0x02614ff8(SunsetCourt_Edition_Look___TypeInfo,0x100);
		if (*(int *)&SunsetCourt_Edition_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_Edition_TypeInfo);
		}
		pSVar2 = SunsetCourt_Edition_TypeInfo;
		*(undefined8 *)&SunsetCourt_Edition_TypeInfo.interfaceOffsets[1].offset = uVar3;
		piVar1 = &pSVar2.interfaceOffsets[1].offset;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)piVar1 >> 0xc & 0x3f), ((ulong)piVar1 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	private static Edition.Role Norm(Edition.Role r)
	{
		byte bVar1;

		bVar1 = 0xf;
		if (r != 3) {
			bVar1 = r;
		}
		return bVar1;
	}

	private static bool Valid(Edition.Role r)
	{
		uint uVar1;
		bool bVar2;
		SunsetCourt_Edition_c *method_00;
		SunsetCourt_Edition_Look_array *pSVar3;
		MethodInfo *extraout_x1;

		method_00 = SunsetCourt_Edition_TypeInfo;
		if (*(int *)&SunsetCourt_Edition_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088(SunsetCourt_Edition_TypeInfo,method);
		}
		uVar1 = 0xf;
		if (r != 3) {
			uVar1 = (uint)r;
		}
		if (uVar1 == 0) {
			return false;
		}
		pSVar3 = SunsetCourt_Edition.get_Looks(method_00);
		if (pSVar3 != null) {
			if ((uint)pSVar3.Length <= uVar1) {
		LAB_029f7410:
				ThrowIndexOutOfRangeException();
			}
			if (pSVar3[uVar1] == null) {
				return false;
			}
			pSVar3 = SunsetCourt_Edition.get_Looks(pSVar3);
			if (pSVar3 != null) {
				if ((uint)pSVar3.Length <= uVar1) goto LAB_029f7410;
				if (pSVar3[uVar1] != null) {
					if (pSVar3[uVar1].wear == false) {
						return false;
					}
					pSVar3 = SunsetCourt_Edition.get_Looks(pSVar3);
					if (pSVar3 != null) {
						if ((uint)pSVar3.Length <= uVar1) goto LAB_029f7410;
						if (pSVar3[uVar1] != null) {
							bVar2 = System_String.IsNullOrEmpty(pSVar3[uVar1].abbr);
							return !bVar2;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public static void ApplyOnline(IList<Edition.OnlineRole> defs)
	{
		System_String_o *t;
		int iVar1;
		byte bVar2;
		SunsetCourt_PlayerIds_c *pSVar3;
		MethodInfo *pMVar4;
		System_String_o *value;
		undefined4 uVar5;
		undefined4 uVar6;
		undefined4 uVar7;
		undefined4 uVar8;
		undefined4 uVar9;
		undefined4 uVar10;
		undefined4 uVar11;
		undefined4 uVar12;
		bool bVar13;
		uint uVar14;
		uint uVar15;
		SunsetCourt_Edition_c *pSVar16;
		System_Collections_Generic_List_T__o *this;
		MethodInfo **ppMVar17;
		long *plVar18;
		undefined8 *puVar19;
		System_String_o *pSVar20;
		SunsetCourt_Edition_Look_o *__this_00;
		undefined8 uVar21;
		MethodInfo *extraout_x1;
		ulong uVar22;
		System_Object_array *pSVar23;
		System_Collections_Generic_IList_Edition_OnlineRole__c *pSVar24;
		long lVar25;
		int *piVar26;
		Il2CppClass *pIVar27;
		uint uVar28;
		ulong uVar29;
		undefined8 uStack_100;
		System_String_o *pSStack_f8;
		System_String_o *pSStack_f0;
		undefined4 uStack_e8;
		undefined4 uStack_e4;
		undefined4 uStack_e0;
		undefined4 uStack_dc;
		undefined4 uStack_d8;
		undefined4 uStack_d4;
		undefined4 uStack_d0;
		undefined4 uStack_cc;
		long **pplStack_c0;
		long lStack_b8;
		char cStack_b0;
		long *plStack_a8;

		plStack_a8 = (long *)0x0;
		pSVar16 = SunsetCourt_Edition_TypeInfo;
		if (*(int *)&SunsetCourt_Edition_TypeInfo.field_0xdc == 0) {
			pSVar16 = func_0x02615088(SunsetCourt_Edition_TypeInfo,method);
		}
		SunsetCourt_Edition.ResetLooks(pSVar16);
		this =  func_0x02615454(System_Collections_Generic_List<Edition_Role>_TypeInfo);
		System_Collections_Generic_List<__Il2CppByteEnum>.ctor(this, Method_System_Collections_Generic_List<Edition_Role>__ctor__);
		pIVar27 = SunsetCourt_Edition_TypeInfo.interfaceOffsets[1].interfaceType;
		if (pIVar27 != null) {
			if (0 < (int)pIVar27.namespaze) {
				uVar29 = 0;
				uVar22 = (ulong)pIVar27.namespaze & 0xffffffff;
				do {
					pMVar4 = Method_System_Collections_Generic_List<Edition_Role>_Add__;
					if (uVar22 <= uVar29) {
		LAB_029f78dc:
						ThrowIndexOutOfRangeException();
					}
					if (this == null) goto LAB_029f7b30;
					pSVar23 = this._items;
					bVar2 = *(byte *)((long)&(pIVar27.byval_arg).data + uVar29);
					this._version = this._version + 1;
					if (pSVar23 == null) goto LAB_029f7b30;
					uVar28 = this._size;
					if (uVar28 < (uint)pSVar23.Length) {
						this._size = uVar28 + 1;
						if ((uint)pSVar23.Length <= uVar28) goto LAB_029f78dc;
						*(byte *)((long)pSVar23.m_Items + (long)(int)uVar28) = bVar2;
					}
					else {
						System_Collections_Generic_List<__Il2CppByteEnum>.AddWithResize(this,bVar2,*(MethodInfo_35D6440 **)(*(long *)(pMVar4 + 0x38) + 0x58));
					}
					uVar22 = (ulong)*(uint *)&pIVar27.namespaze;
					uVar29 = uVar29 + 1;
				} while ((long)uVar29 < (long)(int)*(uint *)&pIVar27.namespaze);
			}
			if (defs != null) {
				pSVar24 = defs.klass;
				uVar29 = (ulong)*(ushort *)&pSVar24.field_0x126;
				if (uVar29 != 0) {
					piVar26 = (int *)(*(long *)&pSVar24.field_0x90 + 8);
					do {
						if (*(System_Collections_Generic_IEnumerable_Edition_OnlineRole__c **)(piVar26 + -2) == System_Collections_Generic_IEnumerable<Edition_OnlineRole>_TypeInfo) {
							ppMVar17 = &pSVar24.vtable[(long)*piVar26 + -1].method;
							goto LAB_029f762c;
						}
						uVar29 = uVar29 - 1;
						piVar26 = piVar26 + 4;
					} while (uVar29 != 0);
				}
				ppMVar17 = (MethodInfo **) func_0x0265150c(defs, System_Collections_Generic_IEnumerable<Edition_OnlineRole>_TypeInfo,0);
		LAB_029f762c:
				plVar18 = (long *)(*(code *)*ppMVar17)(defs,ppMVar17[1]);
				pplStack_c0 = &plStack_a8;
				lStack_b8 = 0;
				cStack_b0 = '\0';
				do {
					plStack_a8 = plVar18;
					lVar25 = *plVar18;
					uVar29 = (ulong)*(ushort *)(lVar25 + 0x126);
					if (uVar29 != 0) {
						piVar26 = (int *)(*(long *)(lVar25 + 0x90) + 8);
						do {
							if (*(System_Collections_IEnumerator_c **)(piVar26 + -2) == System_Collections_IEnumerator_TypeInfo) {
								puVar19 = (undefined8 *)(lVar25 + (long)*piVar26 * 0x10 + 0x130);
								goto LAB_029f76b4;
							}
							uVar29 = uVar29 - 1;
							piVar26 = piVar26 + 4;
						} while (uVar29 != 0);
					}
					puVar19 = (undefined8 *)func_0x0265150c(plVar18,System_Collections_IEnumerator_TypeInfo,0);
		LAB_029f76b4:
					uVar29 = (*(code *)*puVar19)(plVar18,puVar19[1]);
					plVar18 = plStack_a8;
					if ((uVar29 & 1) == 0) {
						plVar18 = *pplStack_c0;
						if (plVar18 == (long *)0x0) goto LAB_029f7a08;
						lVar25 = *plVar18;
						uVar29 = (ulong)*(ushort *)(lVar25 + 0x126);
						if (uVar29 == 0) goto LAB_029f79e0;
						piVar26 = (int *)(*(long *)(lVar25 + 0x90) + 8);
						goto LAB_029f79c8;
					}
					lVar25 = *plStack_a8;
					uVar29 = (ulong)*(ushort *)(lVar25 + 0x126);
					if (uVar29 != 0) {
						piVar26 = (int *)(*(long *)(lVar25 + 0x90) + 8);
						do {
							if (*(System_Collections_Generic_IEnumerator_Edition_OnlineRole__c **)(piVar26 + -2) == System_Collections_Generic_IEnumerator<Edition_OnlineRole>_TypeInfo) {
								puVar19 = (undefined8 *)(lVar25 + (long)*piVar26 * 0x10 + 0x130);
								goto LAB_029f7718;
							}
							uVar29 = uVar29 - 1;
							piVar26 = piVar26 + 4;
						} while (uVar29 != 0);
					}
					puVar19 = (undefined8 *) func_0x0265150c(plStack_a8, System_Collections_Generic_IEnumerator<Edition_OnlineRole>_TypeInfo,0);
		LAB_029f7718:
					(*(code *)*puVar19)(&uStack_100,plVar18,puVar19[1]);
					uVar12 = uStack_cc;
					uVar11 = uStack_d0;
					uVar10 = uStack_d4;
					uVar9 = uStack_d8;
					uVar8 = uStack_dc;
					uVar7 = uStack_e0;
					uVar6 = uStack_e4;
					uVar5 = uStack_e8;
					value = pSStack_f0;
					pSVar20 = pSStack_f8;
					uVar21 = uStack_100;
					uVar28 = (uint)uStack_100;
					plVar18 = plStack_a8;
					if ((0xffffff2b < uVar28 - 0x100) && (bVar13 = System_String.IsNullOrEmpty(pSStack_f8), plVar18 = plStack_a8, !bVar13)) {
						bVar13 = System_String.IsNullOrEmpty(value);
						t = pSVar20;
						if (!bVar13) {
							t = value;
						}
						uVar14 = func_0x02793148(uVar5,uVar6,uVar7,uVar8,0);
						uVar15 = func_0x02793148(uVar9,uVar10,uVar11,uVar12,0);
						pSVar20 = System_String.Trim(pSVar20);
						pSVar20 = System_String.ToUpperInvariant(pSVar20);
						__this_00 =  func_0x02615454(SunsetCourt_Edition_Look_TypeInfo);
						SunsetCourt_Edition_Look.ctor(__this_00,t,0x0, uVar14 & 0xff00 | (uVar14 & 0xff) << 0x10 | uVar14 >> 0x10 & 0xff, uVar15 & 0xff00 | (uVar15 & 0xff) << 0x10 | uVar15 >> 0x10 & 0xff,pSVar20,true);
						plVar18 = *(long **)&SunsetCourt_Edition_TypeInfo.interfaceOffsets[1].offset;
						if ((__this_00 != null) && (lVar25 = func_0x0261508c(__this_00,*(undefined8 *)(*plVar18 + 0x40)), lVar25 == 0)) {
							uVar21 = func_0x0261549c();
							FUN_02615078(uVar21,0);
						}
						plVar18[(long)(int)uVar28 + 4] = (long)__this_00;
						func_0x02614f88(plVar18 + (long)(int)uVar28 + 4,__this_00);
						bVar2 = (byte)uVar21;
						bVar13 = System_Collections_Generic_List<__Il2CppByteEnum>.Contains(this,bVar2,  Method_System_Collections_Generic_List<Edition_Role>_Contains__);
						pMVar4 = Method_System_Collections_Generic_List<Edition_Role>_Add__;
						plVar18 = plStack_a8;
						if (!bVar13) {
							pSVar23 = this._items;
							this._version = this._version + 1;
							uVar28 = this._size;
							if (uVar28 < (uint)pSVar23.Length) {
								this._size = uVar28 + 1;
								*(byte *)((long)pSVar23.m_Items + (long)(int)uVar28) = bVar2;
							}
							else {
								System_Collections_Generic_List<__Il2CppByteEnum>.AddWithResize(this,bVar2,*(MethodInfo_35D6440 **)(*(long *)(pMVar4 + 0x38) + 0x58));
								plVar18 = plStack_a8;
							}
						}
					}
				} while( true );
			}
		}
		LAB_029f7b30:
		ThrowNullReferenceException();
		while( true ) {
			uVar29 = uVar29 - 1;
			piVar26 = piVar26 + 4;
			if (uVar29 == 0) break;
		LAB_029f79c8:
			if (*(System_IDisposable_c **)(piVar26 + -2) == System_IDisposable_TypeInfo) {
				puVar19 = (undefined8 *)(lVar25 + (long)*piVar26 * 0x10 + 0x130);
				goto LAB_029f79fc;
			}
		}
		LAB_029f79e0:
		puVar19 = (undefined8 *)func_0x0265150c(plVar18,System_IDisposable_TypeInfo,0);
		LAB_029f79fc:
		(*(code *)*puVar19)(plVar18,puVar19[1]);
		LAB_029f7a08:
		if (lStack_b8 == 0) {
			if (cStack_b0 == '\0') {
				if (this != null) {
					pIVar27 =  System_Collections_Generic_List<__Il2CppByteEnum>.ToArray(this, Method_System_Collections_Generic_List<Edition_Role>_ToArray__);
					pSVar16 = SunsetCourt_Edition_TypeInfo;
					SunsetCourt_Edition_TypeInfo.interfaceOffsets[2].interfaceType = pIVar27;
					func_0x02614f88(pSVar16.interfaceOffsets + 2,pIVar27);
					pSVar16 = SunsetCourt_Edition_TypeInfo;
					SunsetCourt_Edition_TypeInfo.interfaceOffsets[4].interfaceType = 0x0;
					func_0x02614f88(pSVar16.interfaceOffsets + 4,0);
					if (*(int *)&SunsetCourt_Edition_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					iVar1 = SunsetCourt_Edition_TypeInfo.interfaceOffsets[2].offset;
					if (*(int *)&SunsetCourt_Edition_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					pSVar3 = SunsetCourt_PlayerIds_TypeInfo;
					SunsetCourt_Edition_TypeInfo.interfaceOffsets[2].offset = iVar1 + 1;
					if (*(int *)&pSVar3.field_0xdc == 0) {
						func_0x02615088();
					}
					SunsetCourt_PlayerIds.Touch();
					return;
				}
				goto LAB_029f7b30;
			}
		}
		else {
			func_0x0261545c();
		}
		FUN_0264fc44();
	}

	private static int Pack(Color c)
	{
		uint uVar1;

		uVar1 = func_0x02793148(c.r,c.g,c.b,c.a,0);
		return uVar1 & 0xff00 | (uVar1 & 0xff) << 0x10 | uVar1 >> 0x10 & 0xff;
	}

	public static Edition.Role FromAbbr(string abbr)
	{
		uint uVar1;
		bool bVar2;
		System_String_o *pSVar3;
		System_String_o *b;
		SunsetCourt_Edition_Look_array *pSVar4;
		ulong uVar5;
		long lVar6;
		long lVar7;

		bVar2 = System_String.IsNullOrEmpty(abbr);
		if (bVar2) {
			return 0;
		}
		if ((abbr != null) && (pSVar3 = System_String.Trim(abbr), pSVar3 != null)) {
			b = System_String.ToUpperInvariant(pSVar3);
			pSVar3 = b;
			if (*(int *)&SunsetCourt_Edition_TypeInfo.field_0xdc == 0) {
				pSVar3 = func_0x02615088(SunsetCourt_Edition_TypeInfo);
			}
			pSVar4 = SunsetCourt_Edition.get_Looks(pSVar3);
			if (pSVar4 != null) {
				if ((int)pSVar4.Length < 2) {
					return 0;
				}
				uVar5 = pSVar4.Length & 0xffffffff;
				lVar7 = 5;
				while( true ) {
					if ((pSVar4[lVar7 + -4] != null) && (bVar2 = System_String.op_Equality(pSVar4[lVar7 + -4].abbr,b), bVar2)) break;
					uVar1 = (uint)pSVar4.Length;
					uVar5 = (ulong)uVar1;
					lVar6 = lVar7 + -3;
					lVar7 = lVar7 + 1;
					if ((int)uVar1 <= lVar6) {
						return 0;
					}
				}
				return (char)lVar7 - 4;
			}
		}
		ThrowNullReferenceException();
	}

	public static string Abbr(Edition.Role r)
	{
		uint uVar1;
		bool bVar2;
		SunsetCourt_Edition_Look_array *pSVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		System_String_o **ppSVar4;

		if (*(int *)&SunsetCourt_Edition_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method = extraout_x1_00;
		}
		bVar2 = SunsetCourt_Edition.Valid(r,method);
		if (!bVar2) {
			ppSVar4 = &"";
		LAB_029f7d0c:
			return *ppSVar4;
		}
		pSVar3 = SunsetCourt_Edition.get_Looks((ulong)bVar2);
		if (pSVar3 != null) {
			uVar1 = 0xf;
			if (r != 3) {
				uVar1 = (uint)r;
			}
			if (pSVar3[(byte)uVar1] != null) {
				ppSVar4 = &pSVar3[(byte)uVar1].abbr;
				goto LAB_029f7d0c;
			}
		}
		ThrowNullReferenceException();
	}

	public static Edition.Role get_Current()
	{
		bool bVar1;
		byte bVar2;
		byte bVar3;
		SunsetCourt_Edition_c *method_00;

		if (*(int *)&SunsetCourt_PrivilegeGuard_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = SunsetCourt_PrivilegeGuard.get_VerifiedOwner();
		if (bVar1) {
			bVar3 = 3;
		}
		else {
			method_00 = SunsetCourt_Edition_TypeInfo;
			if (*(int *)&SunsetCourt_Edition_TypeInfo.field_0xdc == 0) {
				method_00 = func_0x02615088();
			}
			bVar2 = SunsetCourt_Edition.get_OnlineEdition(method_00);
			bVar3 = 0;
			if (bVar2 != 3) {
				bVar3 = bVar2;
			}
		}
		return bVar3;
	}

	public static Edition.Role get_OnlineEdition()
	{
		byte bVar1;
		ulong uVar2;
		SunsetCourt_Edition_Role_array *pSStack_18;

		if (*(int *)&SunsetCourt_PlayerIds_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pSStack_18 = SunsetCourt_PlayerIds.get_MyTitles();
		func_0x02614f88(&pSStack_18,pSStack_18);
		if (*(int *)&SunsetCourt_Edition_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = 3;
		uVar2 = SunsetCourt_Edition.<get_OnlineEdition>g__Has_34_0(3,&pSStack_18);
		if ((uVar2 & 1) == 0) {
			uVar2 = SunsetCourt_Edition.<get_OnlineEdition>g__Has_34_0(0xf,&pSStack_18);
			if ((uVar2 & 1) == 0) {
				bVar1 = 2;
				uVar2 = SunsetCourt_Edition.<get_OnlineEdition>g__Has_34_0(2,&pSStack_18);
				if ((uVar2 & 1) == 0) {
					uVar2 = SunsetCourt_Edition.<get_OnlineEdition>g__Has_34_0(0x10,&pSStack_18);
					if ((uVar2 & 1) == 0) {
						bVar1 = 1;
						uVar2 = SunsetCourt_Edition.<get_OnlineEdition>g__Has_34_0(1,&pSStack_18);
						if ((uVar2 & 1) == 0) {
							bVar1 = SunsetCourt_Edition.<get_OnlineEdition>g__Has_34_0(7,&pSStack_18);
							bVar1 = bVar1 & 1;
						}
					}
					else {
						bVar1 = 2;
					}
				}
			}
			else {
				bVar1 = 3;
			}
		}
		return bVar1;
	}

	public static Edition.Role[] Wearable()
	{
		uint uVar1;
		System_Collections_Generic_List_Edition_Role__c *pSVar2;
		SunsetCourt_PlayerIds_c *pSVar3;
		MethodInfo *pMVar4;
		byte bVar5;
		bool bVar6;
		int iVar7;
		SunsetCourt_Edition_c *pSVar8;
		System_Collections_Generic_List_T__o *this;
		SunsetCourt_Edition_Role_array *pSVar9;
		SunsetCourt_Edition_Role_array *pSVar10;
		Il2CppRuntimeInterfaceOffsetPair *pIVar11;
		ulong uVar12;
		System_Object_array *pSVar13;
		ulong uVar14;

		pSVar8 = SunsetCourt_Edition_TypeInfo;
		if (*(int *)&SunsetCourt_Edition_TypeInfo.field_0xdc == 0) {
			pSVar8 = func_0x02615088();
		}
		bVar5 = SunsetCourt_Edition.get_Current(pSVar8);
		pSVar3 = SunsetCourt_PlayerIds_TypeInfo;
		pIVar11 = SunsetCourt_Edition_TypeInfo.interfaceOffsets;
		if ((pIVar11[3].interfaceType == null) || ((byte)pIVar11[3].offset != bVar5)) {
			*(byte *)&pIVar11[3].offset = bVar5;
			if (*(int *)&pSVar3.field_0xdc == 0) {
				func_0x02615088();
			}
		}
		else {
			iVar7 = *(int *)&pIVar11[3].field_0xc;
			if (*(int *)&SunsetCourt_PlayerIds_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (*(int *)&SunsetCourt_PlayerIds_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (iVar7 == *(int *)&SunsetCourt_PlayerIds_TypeInfo.interfaceOffsets[4].interfaceType) {
				return  SunsetCourt_Edition_TypeInfo.interfaceOffsets[3].interfaceType;
			}
			*(byte *)&SunsetCourt_Edition_TypeInfo.interfaceOffsets[3].offset = bVar5;
		}
		if (*(int *)&SunsetCourt_PlayerIds_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pSVar2 = System_Collections_Generic_List<Edition_Role>_TypeInfo;
		*(undefined4 *)&SunsetCourt_Edition_TypeInfo.interfaceOffsets[3].field_0xc = *(undefined4 *)&SunsetCourt_PlayerIds_TypeInfo.interfaceOffsets[4].interfaceType;
		this = func_0x02615454(pSVar2);
		System_Collections_Generic_List<__Il2CppByteEnum>.ctor(this, Method_System_Collections_Generic_List<Edition_Role>__ctor__);
		pSVar9 = SunsetCourt_PlayerIds.get_MyTitles();
		pSVar10 = SunsetCourt_Edition.get_DiscordOrder(pSVar9);
		if (pSVar10 != null) {
			if (0 < (int)pSVar10.Length) {
				uVar14 = 0;
				uVar12 = pSVar10.Length & 0xffffffff;
				do {
					if (uVar12 <= uVar14) {
		LAB_029f8254:
						ThrowIndexOutOfRangeException();
					}
					bVar5 = pSVar10[uVar14];
					if (((0x29 < bVar5) || ((1L << ((ulong)bVar5 & 0x3f) & 0x20000008008U) == 0)) && (iVar7 = System_Array.IndexOf<__Il2CppByteEnum>(pSVar9,bVar5, Method_System_Array_IndexOf<Edition_Role>__), -1 < iVar7)) {
						if (this == null) goto LAB_029f8258;
						bVar6 = System_Collections_Generic_List<__Il2CppByteEnum>.Contains(this,bVar5,  Method_System_Collections_Generic_List<Edition_Role>_Contains__);
						pMVar4 = Method_System_Collections_Generic_List<Edition_Role>_Add__;
						if (!bVar6) {
							pSVar13 = this._items;
							this._version = this._version + 1;
							if (pSVar13 == null) goto LAB_029f8258;
							uVar1 = this._size;
							if (uVar1 < (uint)pSVar13.Length) {
								this._size = uVar1 + 1;
								if ((uint)pSVar13.Length <= uVar1) goto LAB_029f8254;
								*(byte *)((long)pSVar13.m_Items + (long)(int)uVar1) = bVar5;
							}
							else {
								System_Collections_Generic_List<__Il2CppByteEnum>.AddWithResize(this,bVar5,*(MethodInfo_35D6440 **)(*(long *)(pMVar4 + 0x38) + 0x58));
							}
						}
					}
					uVar1 = (uint)pSVar10.Length;
					uVar12 = (ulong)uVar1;
					uVar14 = uVar14 + 1;
				} while ((long)uVar14 < (long)(int)uVar1);
			}
			if (this != null) {
				pSVar9 =  System_Collections_Generic_List<__Il2CppByteEnum>.ToArray(this, Method_System_Collections_Generic_List<Edition_Role>_ToArray__);
				pSVar8 = SunsetCourt_Edition_TypeInfo;
				SunsetCourt_Edition_TypeInfo.interfaceOffsets[3].interfaceType = pSVar9;
				func_0x02614f88(pSVar8.interfaceOffsets + 3,pSVar9);
				return pSVar9;
			}
		}
		LAB_029f8258:
		ThrowNullReferenceException();
	}

	public static Edition.Role get_Shown()
	{
		bool bVar1;
		int iVar2;
		int iVar3;
		SunsetCourt_Edition_c *method_00;
		SunsetCourt_Edition_Role_array *array;

		if (*(int *)&SunsetCourt_PlayerProfile_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = SunsetCourt_PlayerProfile.get_BadgeOn();
		if (bVar1) {
			method_00 = SunsetCourt_Edition_TypeInfo;
			if (*(int *)&SunsetCourt_Edition_TypeInfo.field_0xdc == 0) {
				method_00 = func_0x02615088();
			}
			array = SunsetCourt_Edition.Wearable(method_00);
			if (array.Length != 0) {
				iVar2 = SunsetCourt_PlayerProfile.get_BadgePick();
				iVar3 = System_Array.IndexOf<__Il2CppByteEnum>(array,(byte)iVar2, Method_System_Array_IndexOf<Edition_Role>__);
				if (-1 < iVar3) {
					return (byte)iVar2;
				}
				if ((int)array.Length != 0) {
					return array[0];
				}
				ThrowIndexOutOfRangeException();
			}
		}
		return 0;
	}

	public static bool get_HasStudio()
	{
		bool bVar1;
		byte bVar2;
		SunsetCourt_Edition_c *method_00;

		method_00 = SunsetCourt_Edition_TypeInfo;
		if (*(int *)&SunsetCourt_Edition_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		bVar2 = SunsetCourt_Edition.get_Current(method_00);
		if (bVar2 == 2) {
			bVar1 = true;
		}
		else {
			bVar2 = SunsetCourt_Edition.get_Current((ulong)bVar2);
			bVar1 = bVar2 == 3;
		}
		return bVar1;
	}

	public static bool get_IsOwner()
	{
		byte bVar1;
		SunsetCourt_Edition_c *method_00;

		method_00 = SunsetCourt_Edition_TypeInfo;
		if (*(int *)&SunsetCourt_Edition_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		bVar1 = SunsetCourt_Edition.get_Current(method_00);
		return bVar1 == 3;
	}

	public static bool get_IsProduction()
	{
		byte bVar1;
		SunsetCourt_Edition_c *method_00;

		method_00 = SunsetCourt_Edition_TypeInfo;
		if (*(int *)&SunsetCourt_Edition_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		bVar1 = SunsetCourt_Edition.get_Current(method_00);
		return bVar1 == 2;
	}

	public static string get_TabName()
	{
		byte bVar1;
		SunsetCourt_Edition_c *method_00;
		System_String_o *pSVar2;

		method_00 = SunsetCourt_Edition_TypeInfo;
		if (*(int *)&SunsetCourt_Edition_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		bVar1 = SunsetCourt_Edition.get_Current(method_00);
		pSVar2 = "STUDIO";
		if ((bVar1 != 3) && (bVar1 = SunsetCourt_Edition.get_Current((ulong)bVar1), pSVar2 = "STUDIO", bVar1 != 2)) {
			pSVar2 = 0x0;
		}
		return pSVar2;
	}

	public static string Title(Edition.Role r)
	{
		bool bVar1;
		SunsetCourt_Edition_Look_array *pSVar2;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		System_String_o **ppSVar3;

		if (*(int *)&SunsetCourt_Edition_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method = extraout_x1_00;
		}
		bVar1 = SunsetCourt_Edition.Valid(r,method);
		if (bVar1) {
			ppSVar3 = &"OWNER";
			if ((r != 3) && (r != 0xf)) {
				pSVar2 = SunsetCourt_Edition.get_Looks((ulong)bVar1);
				if (pSVar2 != null) {
					if (pSVar2[r] != null) {
						ppSVar3 = &pSVar2[r].title;
						goto LAB_029f85ac;
					}
				}
				ThrowNullReferenceException();
			}
		}
		else {
			ppSVar3 = &"";
		}
		LAB_029f85ac:
		return *ppSVar3;
	}

	public static bool Shows(Edition.Role r)
	{
		bool bVar1;
		MethodInfo *extraout_x1;
		MethodInfo *in_x3;
		UnityEngine_Color_o UStack_40;
		UnityEngine_Color_o UStack_30;

		if (*(int *)&SunsetCourt_Edition_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_Edition_TypeInfo,method);
		}
		bVar1 = SunsetCourt_Edition.Gradient(r,&UStack_30,&UStack_40,in_x3);
		return bVar1;
	}

	public static bool Gradient(Edition.Role r, out Color a, out Color b)
	{
		byte bVar1;
		uint uVar2;
		bool bVar3;
		SunsetCourt_Edition_Look_array *pSVar4;
		UnityEngine_Color_o *extraout_x1;
		UnityEngine_Color_o *extraout_x1_00;
		UnityEngine_Color_o *method_00;
		float fVar5;
		ulong uVar6;
		undefined8 uVar7;
		float fVar8;
		undefined1 auVar9 [16];

		method_00 = a;
		if (*(int *)&SunsetCourt_Edition_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method_00 = extraout_x1_00;
		}
		bVar3 = SunsetCourt_Edition.Valid(r,method_00);
		if (bVar3) {
			bVar1 = 0xf;
			if (r != 3) {
				bVar1 = r;
			}
			if ((bVar1 != 0x29) && (bVar1 != 0xf)) {
				pSVar4 = SunsetCourt_Edition.get_Looks(0x1);
				if (pSVar4 == null) goto LAB_029f87bc;
				if ((uint)pSVar4.Length <= (uint)bVar1) {
		LAB_029f87c0:
					ThrowIndexOutOfRangeException();
				}
				if (pSVar4[bVar1] == null) {
		LAB_029f87bc:
					ThrowNullReferenceException();
				}
				uVar2 = pSVar4[bVar1].a;
				a.a = 1.0;
				uVar6 = NEON_ushl(CONCAT44(uVar2,uVar2),0xfffffff8fffffff0,4);
				uVar7 = NEON_ucvtf(uVar6 & 0xff000000ff,4);
				a.b = (float)(uVar2 & 0xff) / 255.0;
				a.r = (float)uVar7 / 255.0;
				a.g = (float)((ulong)uVar7 >> 0x20) / 255.0;
				pSVar4 = SunsetCourt_Edition.get_Looks(pSVar4);
				if (pSVar4 == null) goto LAB_029f87bc;
				if ((uint)pSVar4.Length <= (uint)bVar1) goto LAB_029f87c0;
				if (pSVar4[bVar1] == null) goto LAB_029f87bc;
				uVar2 = pSVar4[bVar1].b;
				bVar3 = true;
				fVar5 = (float)(uVar2 >> 8 & 0xff) / 255.0;
				b.r = (float)(uVar2 >> 0x10 & 0xff) / 255.0;
				fVar8 = (float)(uVar2 & 0xff) / 255.0;
				a = b;
				goto LAB_029f86cc;
			}
		}
		auVar9 = NEON_fmov(0x3f800000,4);
		bVar3 = false;
		fVar5 = 1.0;
		fVar8 = 1.0;
		b.b = (float)(int)auVar9._8_8_;
		b.a = (float)(int)((ulong)auVar9._8_8_ >> 0x20);
		b.r = (float)(int)auVar9._0_8_;
		b.g = (float)(int)((ulong)auVar9._0_8_ >> 0x20);
		a.r = 1.0;
		LAB_029f86cc:
		a.g = fVar5;
		a.b = fVar8;
		a.a = 1.0;
		return bVar3;
	}

	private static Color Hex(int v)
	{
		UnityEngine_Color_o UVar1;

		UVar1.r = (float)((uint)v >> 0x10 & 0xff) / 255.0;
		UVar1.g = (float)((uint)v >> 8 & 0xff) / 255.0;
		UVar1.b = (float)(v & 0xff) / 255.0;
		UVar1.a = 1.0;
		return UVar1;
	}

	public static Sprite Badge(Edition.Role r)
	{
		return 0x0;
	}

	public static string GradientName(string name, Edition.Role r)
	{
		int iVar1;
		bool bVar2;
		ushort value;
		System_Text_StringBuilder_o *this;
		System_Text_StringBuilder_o *pSVar3;
		System_String_o *pSVar4;
		MethodInfo *in_x3;
		int index;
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
		UnityEngine_Color_o UStack_90;
		UnityEngine_Color_o UStack_80;
		UnityEngine_Color_o UStack_70;

		UStack_80.r = 0.0;
		UStack_80.g = 0.0;
		UStack_80.b = 0.0;
		UStack_80.a = 0.0;
		UStack_90.r = 0.0;
		UStack_90.g = 0.0;
		UStack_90.b = 0.0;
		UStack_90.a = 0.0;
		bVar2 = System_String.IsNullOrEmpty(name);
		if (!bVar2) {
			if (*(int *)&SunsetCourt_Edition_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			bVar2 = SunsetCourt_Edition.Gradient(r,&UStack_80,&UStack_90,in_x3);
			if (bVar2) {
				if (name != null) {
					iVar1 = name._stringLength;
					this = func_0x02615454(System_Text_StringBuilder_TypeInfo);
					System_Text_StringBuilder.ctor(this,iVar1 * 0x18);
					iVar1 = name._stringLength;
					if (0 < iVar1) {
						index = 0;
						fVar7 = UStack_90.r;
						fVar11 = UStack_80.r;
						fVar8 = UStack_90.g;
						fVar12 = UStack_80.g;
						fVar9 = UStack_90.b;
						fVar13 = UStack_80.b;
						fVar10 = UStack_90.a;
						fVar14 = UStack_80.a;
						do {
							value = System_String.get_Chars(name,index);
							if ((value | 2) != 0x3e) {
								fVar5 = 0.0;
								if (((iVar1 != 1) && (fVar6 = (float)index / ((float)iVar1 + -1.0), 0.0 <= fVar6)) && (fVar5 = fVar6, 1.0 < fVar6)) {
									fVar5 = 1.0;
								}
								if (this == null) goto LAB_029f8a20;
								pSVar3 = System_Text_StringBuilder.Append(this,"<color=#");
								UStack_70.r = fVar11 + (fVar7 - fVar11) * fVar5;
								UStack_70.g = fVar12 + (fVar8 - fVar12) * fVar5;
								UStack_70.b = fVar13 + (fVar9 - fVar13) * fVar5;
								UStack_70.a = fVar14 + (fVar10 - fVar14) * fVar5;
								pSVar4 = UnityEngine_ColorUtility.ToHtmlStringRGB(&UStack_70);
								if (((pSVar3 == null) || (pSVar3 = System_Text_StringBuilder.Append(pSVar3,pSVar4), pSVar3 == null)) || ((pSVar3 = System_Text_StringBuilder.Append(pSVar3,0x3e), pSVar3 == 0x0 || (pSVar3 = System_Text_StringBuilder.Append(pSVar3,value), pSVar3 == null)))) goto LAB_029f8a20;
								System_Text_StringBuilder.Append(pSVar3,"</color>");
							}
							index = index + 1;
						} while (iVar1 != index);
					}
					if (this != null) {
						pSVar4 =  (*(code *)(this.klass.vtable)._2_GetHashCode.method) (this,(this.klass.vtable)._3_ToString.methodPtr);
						return pSVar4;
					}
				}
		LAB_029f8a20:
				ThrowNullReferenceException();
			}
		}
		return name;
	}

	public static void Paint(TMP_Text t, string name, Edition.Role r, Color plain)
	{
		bool bVar1;
		MethodInfo *method_00;
		float fVar2;
		float fVar3;
		float fVar4;
		float fVar5;
		UnityEngine_Color_o UStack_70;
		UnityEngine_Color_o UStack_60;

		fVar5 = plain.a;
		fVar4 = plain.b;
		fVar3 = plain.g;
		fVar2 = plain.r;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Equality(t,null);
		if (bVar1) {
			return;
		}
		if (*(int *)&SunsetCourt_Edition_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = SunsetCourt_Edition.Gradient(r,&UStack_60,&UStack_70,method);
		if (t != null) {
			method_00 = 0x0;
			TMPro_TMP_Text.set_richText(t,true);
			if (bVar1) {
				name = SunsetCourt_Edition.GradientName(name,r,method_00);
				fVar5 = 1.0;
				fVar4 = 1.0;
				fVar3 = 1.0;
				fVar2 = 1.0;
			}
			(*(code *)(t.klass.vtable)._63_get_text.method) (t,name,(t.klass.vtable)._64_set_text.methodPtr);
			(*(code *)(t.klass.vtable)._22_get_color.method) (fVar2,fVar3,fVar4,fVar5,t,(t.klass.vtable)._23_set_color.methodPtr);
			return;
		}
		ThrowNullReferenceException();
	}

	private static void .cctor()
	{
		SunsetCourt_Edition_c *pSVar1;
		long *plVar2;
		SunsetCourt_Edition_Look_o *pSVar3;
		long lVar4;
		Il2CppClass *pIVar5;
		undefined8 uVar6;

		plVar2 = (long *)func_0x02614ff8(SunsetCourt_Edition_Look___TypeInfo,0x21);
		pSVar3 = func_0x02615454(SunsetCourt_Edition_Look_TypeInfo);
		SunsetCourt_Edition_Look.ctor(pSVar3,"",0x0,0xffffff,0xffffff, "",true);
		if ((pSVar3 == null) || (lVar4 = func_0x0261508c(pSVar3,*(undefined8 *)(*plVar2 + 0x40)), lVar4 != 0)) {
			if ((int)plVar2[3] == 0) {
		LAB_029fa1b0:
				ThrowIndexOutOfRangeException();
			}
			plVar2[4] = (long)pSVar3;
			func_0x02614f88(plVar2 + 4,pSVar3);
			pSVar3 = func_0x02615454(SunsetCourt_Edition_Look_TypeInfo);
			SunsetCourt_Edition_Look.ctor(pSVar3,"BETA","badge_beta",0x7ea0ff,0x3a3cdc, "BTA",true);
			if ((pSVar3 == null) || (lVar4 = func_0x0261508c(pSVar3,*(undefined8 *)(*plVar2 + 0x40)), lVar4 != 0)) {
				if ((*(uint *)(plVar2 + 3) & 0xfffffffe) == 0) goto LAB_029fa1b0;
				plVar2[5] = (long)pSVar3;
				func_0x02614f88(plVar2 + 5,pSVar3);
				pSVar3 = func_0x02615454(SunsetCourt_Edition_Look_TypeInfo);
				SunsetCourt_Edition_Look.ctor(pSVar3,"PRODUCTION TEAM","badge_production",0x52c7ff,0x3445d8, "PT",true);
				if ((pSVar3 == null) || (lVar4 = func_0x0261508c(pSVar3,*(undefined8 *)(*plVar2 + 0x40)), lVar4 != 0)) {
					if (*(uint *)(plVar2 + 3) < 3) goto LAB_029fa1b0;
					plVar2[6] = (long)pSVar3;
					func_0x02614f88(plVar2 + 6,pSVar3);
					pSVar3 = func_0x02615454(SunsetCourt_Edition_Look_TypeInfo);
					SunsetCourt_Edition_Look.ctor(pSVar3,"OWNER","badge_owner",0xb66bff,0xffd34d, "OWN",true);
					if ((pSVar3 == null) || (lVar4 = func_0x0261508c(pSVar3,*(undefined8 *)(*plVar2 + 0x40)), lVar4 != 0)) {
						if ((*(uint *)(plVar2 + 3) & 0xfffffffc) == 0) goto LAB_029fa1b0;
						plVar2[7] = (long)pSVar3;
						func_0x02614f88(plVar2 + 7,pSVar3);
						pSVar3 = func_0x02615454(SunsetCourt_Edition_Look_TypeInfo);
						SunsetCourt_Edition_Look.ctor(pSVar3,"COMMUNITY MODERATOR","badge_cmod",0xff55a8,0x6f2ac0, "CM",true);
						if ((pSVar3 == null) || (lVar4 = func_0x0261508c(pSVar3,*(undefined8 *)(*plVar2 + 0x40)), lVar4 != 0)) {
							if (*(uint *)(plVar2 + 3) < 5) goto LAB_029fa1b0;
							plVar2[8] = (long)pSVar3;
							func_0x02614f88(plVar2 + 8,pSVar3);
							pSVar3 =  func_0x02615454(SunsetCourt_Edition_Look_TypeInfo);
							SunsetCourt_Edition_Look.ctor(pSVar3,"COMMUNITY ASSISTANT","badge_cassist",0xff9ac0,0xd8456f, "CA",true);
							if ((pSVar3 == null) || (lVar4 = func_0x0261508c(pSVar3,*(undefined8 *)(*plVar2 + 0x40)), lVar4 != 0)) {
								if (*(uint *)(plVar2 + 3) < 6) goto LAB_029fa1b0;
								plVar2[9] = (long)pSVar3;
								func_0x02614f88(plVar2 + 9,pSVar3);
								pSVar3 =  func_0x02615454(SunsetCourt_Edition_Look_TypeInfo);
								SunsetCourt_Edition_Look.ctor(pSVar3,"ASSISTANCE UNIT","badge_assist_unit",0xb58cff,0x4f36cf, "AU",true);
								if ((pSVar3 == null) || (lVar4 = func_0x0261508c(pSVar3,*(undefined8 *)(*plVar2 + 0x40)), lVar4 != 0)) {
									if (*(uint *)(plVar2 + 3) < 7) goto LAB_029fa1b0;
									plVar2[10] = (long)pSVar3;
									func_0x02614f88(plVar2 + 10,pSVar3);
									pSVar3 =  func_0x02615454(SunsetCourt_Edition_Look_TypeInfo);
									SunsetCourt_Edition_Look.ctor(pSVar3,"BETA LEAD","badge_beta_lead",0x4b78ff,0x16227a, "BL",true);
									if ((pSVar3 == null) || (lVar4 = func_0x0261508c(pSVar3,*(undefined8 *)(*plVar2 + 0x40)), lVar4 != 0)) {
										if ((*(uint *)(plVar2 + 3) & 0xfffffff8) == 0) goto LAB_029fa1b0;
										plVar2[0xb] = (long)pSVar3;
										func_0x02614f88(plVar2 + 0xb,pSVar3);
										pSVar3 =  func_0x02615454(SunsetCourt_Edition_Look_TypeInfo);
										SunsetCourt_Edition_Look.ctor(pSVar3,"EC LEAD","badge_ec_lead",0x19e3a6,0xa7590, "ECL",true);
										if ((pSVar3 == null) || (lVar4 = func_0x0261508c(pSVar3,*(undefined8 *)(*plVar2 + 0x40)), lVar4 != 0))
										{
											if (*(uint *)(plVar2 + 3) < 9) goto LAB_029fa1b0;
											plVar2[0xc] = (long)pSVar3;
											func_0x02614f88(plVar2 + 0xc,pSVar3);
											pSVar3 =  func_0x02615454(SunsetCourt_Edition_Look_TypeInfo);
											SunsetCourt_Edition_Look.ctor(pSVar3,"ELITE CIRCUIT CHAMP","badge_ec_champ",0xffe27a,0xee6f14, "ECC",true);
											if ((pSVar3 == null) || (lVar4 = func_0x0261508c(pSVar3,*(undefined8 *)(*plVar2 + 0x40)), lVar4 != 0)) {
												if (*(uint *)(plVar2 + 3) < 10) goto LAB_029fa1b0;
												plVar2[0xd] = (long)pSVar3;
												func_0x02614f88(plVar2 + 0xd,pSVar3);
												pSVar3 =  func_0x02615454(SunsetCourt_Edition_Look_TypeInfo);
												SunsetCourt_Edition_Look.ctor(pSVar3,"EC EXPERIENCED OFFICIAL","badge_ec_exp_official",0x30d6c4,0xa6567,"EEO",true);
												if ((pSVar3 == null) || (lVar4 = func_0x0261508c(pSVar3,*(undefined8 *)(*plVar2 + 0x40)), lVar4 != 0)) {
													if (*(uint *)(plVar2 + 3) < 0xb) goto LAB_029fa1b0;
													plVar2[0xe] = (long)pSVar3;
													func_0x02614f88(plVar2 + 0xe,pSVar3);
													pSVar3 =  func_0x02615454(SunsetCourt_Edition_Look_TypeInfo);
													SunsetCourt_Edition_Look.ctor(pSVar3,"EC OFFICIAL","badge_ec_official",0x8df2a8, 0x27af95,"ECO",true);
													if ((pSVar3 == null) || (lVar4 = func_0x0261508c(pSVar3,*(undefined8 *)(*plVar2 + 0x40)), lVar4 != 0)) {
														if (*(uint *)(plVar2 + 3) < 0xc) goto LAB_029fa1b0;
														plVar2[0xf] = (long)pSVar3;
														func_0x02614f88(plVar2 + 0xf,pSVar3);
														pSVar3 =  func_0x02615454(SunsetCourt_Edition_Look_TypeInfo);
														SunsetCourt_Edition_Look.ctor(pSVar3,"CC OF THE MONTH","badge_cc_month",0xff5e7c, 0xc523c0,"CCM",true);
														if ((pSVar3 == null) || (lVar4 = func_0x0261508c(pSVar3,*(undefined8 *)(*plVar2 + 0x40)), lVar4 != 0)) {
															if (*(uint *)(plVar2 + 3) < 0xd) goto LAB_029fa1b0;
															plVar2[0x10] = (long)pSVar3;
															func_0x02614f88(plVar2 + 0x10,pSVar3);
															pSVar3 =  func_0x02615454(SunsetCourt_Edition_Look_TypeInfo);
															SunsetCourt_Edition_Look.ctor(pSVar3,"TIKTOK CC","badge_tiktok",0x2ef2e6, 0xff3a6c,"TCC",true);
															if ((pSVar3 == null) || (lVar4 = func_0x0261508c(pSVar3,*(undefined8 *)(*plVar2 + 0x40)), lVar4 != 0)) {
																if (*(uint *)(plVar2 + 3) < 0xe) goto LAB_029fa1b0;
																plVar2[0x11] = (long)pSVar3;
																func_0x02614f88(plVar2 + 0x11,pSVar3);
																pSVar3 =  func_0x02615454(SunsetCourt_Edition_Look_TypeInfo);
																SunsetCourt_Edition_Look.ctor(pSVar3,"YOUTUBE CC","badge_youtube",0xff5a52,0xb0100e,"YCC",true);
																if ((pSVar3 == null) || (lVar4 = func_0x0261508c(pSVar3,*(undefined8 *)(*plVar2 + 0x40)), lVar4 != 0)) {
																	if (*(uint *)(plVar2 + 3) < 0xf) goto LAB_029fa1b0;
																	plVar2[0x12] = (long)pSVar3;
																	func_0x02614f88(plVar2 + 0x12,pSVar3);
																	pSVar3 =  func_0x02615454(SunsetCourt_Edition_Look_TypeInfo);
																	SunsetCourt_Edition_Look.ctor(pSVar3,"FOUNDER","badge_founder", 0xb66bff,0xffd34d,"FND",true);
																	if ((pSVar3 == null) || (lVar4 = func_0x0261508c(pSVar3,*(undefined8 *)(*plVar2 + 0x40)), lVar4 != 0)) {
																		if ((*(uint *)(plVar2 + 3) & 0xfffffff0) == 0) goto LAB_029fa1b0;
																		plVar2[0x13] = (long)pSVar3;
																		func_0x02614f88(plVar2 + 0x13,pSVar3);
																		pSVar3 =  func_0x02615454(SunsetCourt_Edition_Look_TypeInfo);
																		SunsetCourt_Edition_Look.ctor(pSVar3,"DEVELOPER","badge_developer", 0x4fe3ff,0x2f63ff,"DEV",true);
																		if ((pSVar3 == null) || (lVar4 = func_0x0261508c(pSVar3,*(undefined8 *)(*plVar2 + 0x40)), lVar4 != 0)) {
																			if (*(uint *)(plVar2 + 3) < 0x11) goto LAB_029fa1b0;
																			plVar2[0x14] = (long)pSVar3;
																			func_0x02614f88(plVar2 + 0x14,pSVar3);
																			pSVar3 =  func_0x02615454(SunsetCourt_Edition_Look_TypeInfo);
																			SunsetCourt_Edition_Look.ctor(pSVar3,"MANAGER","badge_manager", 0x6ef0ae,0x12915f,"MGR",true);
																			if ((pSVar3 == null) || (lVar4 = func_0x0261508c(pSVar3,*(undefined8 *) (*plVar2 + 0x40)), lVar4 != 0)) {
																				if (*(uint *)(plVar2 + 3) < 0x12) goto LAB_029fa1b0;
																				plVar2[0x15] = (long)pSVar3;
																				func_0x02614f88(plVar2 + 0x15,pSVar3);
																				pSVar3 =  func_0x02615454(SunsetCourt_Edition_Look_TypeInfo);
																				SunsetCourt_Edition_Look.ctor(pSVar3,"SR. COMMUNITY MODERATOR","badge_sr_cmod", 0xff5f7f,0xa8123c,"SCM",true);
																				if ((pSVar3 == null) || (lVar4 = func_0x0261508c(pSVar3,*(undefined8 *) (*plVar2 + 0x40)), lVar4 != 0)) {
																					if (*(uint *)(plVar2 + 3) < 0x13) goto LAB_029fa1b0;
																					plVar2[0x16] = (long)pSVar3;
																					func_0x02614f88(plVar2 + 0x16,pSVar3);
																					pSVar3 =  func_0x02615454(SunsetCourt_Edition_Look_TypeInfo);
																					SunsetCourt_Edition_Look.ctor(pSVar3,"MEMBER SUPPORT LEAD", "badge_support_lead",0x2fe0bc,0xe5f8f, "MSL",true);
																					if ((pSVar3 == null) || (lVar4 = func_0x0261508c(pSVar3,*(undefined8 *) (*plVar2 + 0x40)), lVar4 != 0)) {
																						if (*(uint *)(plVar2 + 3) < 0x14) goto LAB_029fa1b0;
																						plVar2[0x17] = (long)pSVar3;
																						func_0x02614f88(plVar2 + 0x17,pSVar3);
																						pSVar3 =  func_0x02615454(SunsetCourt_Edition_Look_TypeInfo);
																						SunsetCourt_Edition_Look.ctor(pSVar3,"COACH LEAD", "badge_coach_lead",0xffc443,0xe8601a, "CL",true);
																						if ((pSVar3 == null) || (lVar4 = func_0x0261508c(pSVar3,*(undefined8 *) (*plVar2 + 0x40)), lVar4 != 0)) {
																							if (*(uint *)(plVar2 + 3) < 0x15) goto LAB_029fa1b0;
																							plVar2[0x18] = (long)pSVar3;
																							func_0x02614f88(plVar2 + 0x18,pSVar3);
																							pSVar3 =  func_0x02615454(SunsetCourt_Edition_Look_TypeInfo);
																							SunsetCourt_Edition_Look.ctor(pSVar3,"OFFICIAL LEAD", "badge_official_lead",0xf1f4fa,0x6a7890, "OL",true);
																							if ((pSVar3 == null) || (lVar4 = func_0x0261508c(pSVar3,*(undefined8 *) (*plVar2 + 0x40)), lVar4 != 0)) {
																								if (*(uint *)(plVar2 + 3) < 0x16) goto LAB_029fa1b0;
																								plVar2[0x19] = (long)pSVar3;
																								func_0x02614f88(plVar2 + 0x19,pSVar3);
																								pSVar3 =  func_0x02615454(SunsetCourt_Edition_Look_TypeInfo);
																								SunsetCourt_Edition_Look.ctor(pSVar3,"MEMBER SUPPORT", "badge_support",0x5febd3,0x1d86bc, "MS",true);
																								if ((pSVar3 == null) || (lVar4 = func_0x0261508c(pSVar3,*(undefined8 *) (*plVar2 + 0x40)), lVar4 != 0)) {
																									if (*(uint *)(plVar2 + 3) < 0x17) goto LAB_029fa1b0;
																									plVar2[0x1a] = (long)pSVar3;
																									func_0x02614f88(plVar2 + 0x1a,pSVar3);
																									pSVar3 =  func_0x02615454(SunsetCourt_Edition_Look_TypeInfo);
																									SunsetCourt_Edition_Look.ctor(pSVar3,"HIGHLIGHT CREW EDITOR", "badge_hl_editor",0xffea66,0xff8a2b, "HCE",true);
																									if ((pSVar3 == null) || (lVar4 = func_0x0261508c(pSVar3,*(undefined8 *) (*plVar2 + 0x40)), lVar4 != 0)) {
																										if (*(uint *)(plVar2 + 3) < 0x18) goto LAB_029fa1b0;
																										plVar2[0x1b] = (long)pSVar3;
																										func_0x02614f88(plVar2 + 0x1b,pSVar3);
																										pSVar3 =  func_0x02615454(SunsetCourt_Edition_Look_TypeInfo);
																										SunsetCourt_Edition_Look.ctor(pSVar3,"HIGHLIGHT CREW CLIPPER", "badge_hl_clipper",0xcdef5a,0xf29a12,"HCC",true);
																										if ((pSVar3 == null) || (lVar4 = func_0x0261508c(pSVar3,*(undefined8 *)(*plVar2 + 0x40)), lVar4 != 0)) {
																											if (*(uint *)(plVar2 + 3) < 0x19) goto LAB_029fa1b0;
																											plVar2[0x1c] = (long)pSVar3;
																											func_0x02614f88(plVar2 + 0x1c,pSVar3);
																											pSVar3 =  func_0x02615454(SunsetCourt_Edition_Look_TypeInfo);
																										SunsetCourt_Edition_Look.ctor(pSVar3,"EXPERIENCED COACH", "badge_coach3",0xfba53a,0xd4440c,"EXC",true);
																										if ((pSVar3 == null) || (lVar4 = func_0x0261508c(pSVar3,*(undefined8 *)(*plVar2 + 0x40)), lVar4 != 0)) {
																											if (*(uint *)(plVar2 + 3) < 0x1a) goto LAB_029fa1b0;
																											plVar2[0x1d] = (long)pSVar3;
																											func_0x02614f88(plVar2 + 0x1d,pSVar3);
																											pSVar3 =  func_0x02615454(SunsetCourt_Edition_Look_TypeInfo);
																										SunsetCourt_Edition_Look.ctor(pSVar3,"COACH", "badge_coach2",0xffc26a,0xee8420,"CH",true);
																										if ((pSVar3 == null) || (lVar4 = func_0x0261508c(pSVar3,*(undefined8 *)(*plVar2 + 0x40)), lVar4 != 0)) {
																											if (*(uint *)(plVar2 + 3) < 0x1b) goto LAB_029fa1b0;
																											plVar2[0x1e] = (long)pSVar3;
																											func_0x02614f88(plVar2 + 0x1e,pSVar3);
																											pSVar3 =  func_0x02615454(SunsetCourt_Edition_Look_TypeInfo);
																										SunsetCourt_Edition_Look.ctor(pSVar3,"BEGINNER COACH", "badge_coach1",0xffdc8a,0xf5a63c,"BC",true);
																										if ((pSVar3 == null) || (lVar4 = func_0x0261508c(pSVar3,*(undefined8 *)(*plVar2 + 0x40)), lVar4 != 0)) {
																											if (*(uint *)(plVar2 + 3) < 0x1c) goto LAB_029fa1b0;
																											plVar2[0x1f] = (long)pSVar3;
																											func_0x02614f88(plVar2 + 0x1f,pSVar3);
																											pSVar3 =  func_0x02615454(SunsetCourt_Edition_Look_TypeInfo);
																										SunsetCourt_Edition_Look.ctor(pSVar3,"EXPERIENCED OFFICIAL", "badge_official3",0x58b0ff,0x2a39c8,"EXO",true);
																										if ((pSVar3 == null) || (lVar4 = func_0x0261508c(pSVar3,*(undefined8 *)(*plVar2 + 0x40)), lVar4 != 0)) {
																											if (*(uint *)(plVar2 + 3) < 0x1d) goto LAB_029fa1b0;
																											plVar2[0x20] = (long)pSVar3;
																											func_0x02614f88(plVar2 + 0x20,pSVar3);
																											pSVar3 =  func_0x02615454(SunsetCourt_Edition_Look_TypeInfo);
																										SunsetCourt_Edition_Look.ctor(pSVar3,"OFFICIAL", "badge_official2",0x80cff5,0x1783c6,"OFF",true);
																										if ((pSVar3 == null) || (lVar4 = func_0x0261508c(pSVar3,*(undefined8 *)(*plVar2 + 0x40)), lVar4 != 0)) {
																											if (*(uint *)(plVar2 + 3) < 0x1e) goto LAB_029fa1b0;
																											plVar2[0x21] = (long)pSVar3;
																											func_0x02614f88(plVar2 + 0x21,pSVar3);
																											pSVar3 =  func_0x02615454(SunsetCourt_Edition_Look_TypeInfo);
																										SunsetCourt_Edition_Look.ctor(pSVar3,"BEGINNER OFFICIAL", "badge_official1",0xb6e2f7,0x5ca9d6,"BO",true);
																										if ((pSVar3 == null) || (lVar4 = func_0x0261508c(pSVar3,*(undefined8 *)(*plVar2 + 0x40)), lVar4 != 0)) {
																											if (*(uint *)(plVar2 + 3) < 0x1f) goto LAB_029fa1b0;
																											plVar2[0x22] = (long)pSVar3;
																											func_0x02614f88(plVar2 + 0x22,pSVar3);
																											pSVar3 =  func_0x02615454(SunsetCourt_Edition_Look_TypeInfo);
																										SunsetCourt_Edition_Look.ctor(pSVar3,"EVENT WINNER", "badge_event_winner",0xffd76a,0xee3f6c,"EW",true);
																										if ((pSVar3 == null) || (lVar4 = func_0x0261508c(pSVar3,*(undefined8 *)(*plVar2 + 0x40)), lVar4 != 0)) {
																											if ((*(uint *)(plVar2 + 3) & 0xffffffe0) == 0) goto LAB_029fa1b0;
																											plVar2[0x23] = (long)pSVar3;
																											func_0x02614f88(plVar2 + 0x23,pSVar3);
																											pSVar3 =  func_0x02615454(SunsetCourt_Edition_Look_TypeInfo);
																										SunsetCourt_Edition_Look.ctor(pSVar3,"SERVER BALLER", "badge_server_baller",0xf58bff,0x7444f0,"SB",true);
																										if ((pSVar3 == null) || (lVar4 = func_0x0261508c(pSVar3,*(undefined8 *)(*plVar2 + 0x40)), lVar4 != 0)) {
																											if (*(uint *)(plVar2 + 3) < 0x21) goto LAB_029fa1b0;
																											plVar2[0x24] = (long)pSVar3;
																											func_0x02614f88(plVar2 + 0x24,pSVar3);
																											pSVar1 = SunsetCourt_Edition_TypeInfo;
																											*(long **)&SunsetCourt_Edition_TypeInfo. interfaceOffsets.offset = plVar2;
																											func_0x02614f88(&pSVar1.interfaceOffsets. offset,plVar2);
																											pIVar5 =  func_0x02614ff8(SunsetCourt_Edition_Role___TypeInfo,7);
																										if (pIVar5 == null) {
																											uVar6 = func_0x02615498(&UNK_0118a677 /* constant table: int[] {1634890337, 1699151993, 1751336308, 1718960751} */);
																										}
																										else {
																											if ((long)pIVar5.namespaze * (ulong)*(uint *)(pIVar5.image + 0xfc) < 8)
																											{
																												func_0x05c33a00(&pIVar5.byval_arg, _DAT_06081990);
																												pSVar1 = SunsetCourt_Edition_TypeInfo;
																												SunsetCourt_Edition_TypeInfo.interfaceOffsets [1].interfaceType = pIVar5;
																												func_0x02614f88(pSVar1.interfaceOffsets + 1, pIVar5);
																												*(undefined4 *) &SunsetCourt_Edition_TypeInfo. interfaceOffsets[3].field_0xc = 0xffffffff;
																												return;
																											}
																											uVar6 = func_0x02615494(&UNK_011247a7 /* constant table: int[] {1818585446, 1634230116, 1701602414, 1851867904} */, &UNK_0111ef14 /* constant table: int[] {1818585414, 1869488228, 1634476148, 543516530} */);
																										}
																										goto LAB_029fa1b8;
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
										}
									}
								}
							}
						}
					}
				}
			}
		}
		uVar6 = func_0x0261549c();
		LAB_029fa1b8:
		FUN_02615078(uVar6,0);
	}

	[CompilerGenerated]
	internal static bool <get_OnlineEdition>g__Has|34_0(Edition.Role r, ref Edition.<>c__DisplayClass34_0 )
	{
		uint uVar1;

		uVar1 = System_Array.IndexOf<__Il2CppByteEnum>(*param_2,param_1, Method_System_Array_IndexOf<Edition_Role>__);
		return ~uVar1 >> 0x1f;
	}
}

