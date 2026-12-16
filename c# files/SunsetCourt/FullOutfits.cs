// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public struct FullOutfits.Outfit // TypeDefIndex: 2005
{
	// Fields
	public string name; // 0x0
	public string item; // 0x8
	public string blurb; // 0x10
	public int shirt; // 0x18
	public int pants; // 0x1C
	public int shoe; // 0x20
	public int arms; // 0x24
}

// Namespace: SunsetCourt
public static class FullOutfits // TypeDefIndex: 2006
{
	// Fields
	public const string DiscordItem = "outfit.discord";
	public const int Discord = 1;
	public const int DiscordShirt = 18;
	public const int DiscordPants = 16;
	public const int DiscordShoes = 17;
	public const int DiscordBands = 15;
	public static readonly FullOutfits.Outfit[] All; // 0x0
	private static string[] names; // 0x8

	// Properties
	public static string[] Names { get; }

	// Methods

	public static string[] get_Names()
	{
		SunsetCourt_FullOutfits_c *pSVar1;
		System_String_array *pSVar2;
		undefined8 uVar3;
		Il2CppClass *pIVar4;
		Il2CppRuntimeInterfaceOffsetPair *pIVar5;
		ulong uVar6;
		long lVar7;
		long lVar8;

		if (*(int *)&SunsetCourt_FullOutfits_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pSVar2 = *(System_String_array **)&SunsetCourt_FullOutfits_TypeInfo.interfaceOffsets.offset;
		if (pSVar2 != null) {
			return pSVar2;
		}
		pIVar4 = SunsetCourt_FullOutfits_TypeInfo.interfaceOffsets.interfaceType;
		if (pIVar4 != null) {
			uVar3 = func_0x02614ff8(string___TypeInfo,*(undefined4 *)&pIVar4.namespaze);
			pSVar1 = SunsetCourt_FullOutfits_TypeInfo;
			*(undefined8 *)&SunsetCourt_FullOutfits_TypeInfo.interfaceOffsets.offset = uVar3;
			func_0x02614f88(&pSVar1.interfaceOffsets.offset,uVar3);
			pIVar5 = SunsetCourt_FullOutfits_TypeInfo.interfaceOffsets;
			pIVar4 = pIVar5.interfaceType;
			if (pIVar4 != null) {
				uVar6 = 0;
				lVar7 = 0x20;
				lVar8 = 0x20;
				do {
					pSVar2 = *(System_String_array **)&pIVar5.offset;
					if ((long)(int)*(uint *)&pIVar4.namespaze <= (long)uVar6) {
						return pSVar2;
					}
					if (*(uint *)&pIVar4.namespaze <= uVar6) {
		LAB_02a00110:
						ThrowIndexOutOfRangeException();
					}
					if (pSVar2 == null) break;
					if ((uint)pSVar2.Length <= uVar6) goto LAB_02a00110;
					pSVar2[uVar6] = *(System_String_o **)((long)&pIVar4.image + lVar8);
					func_0x02614f88((long)pSVar2.m_Items + lVar7 + -0x20);
					uVar6 = uVar6 + 1;
					lVar8 = lVar8 + 0x28;
					lVar7 = lVar7 + 8;
					pIVar5 = SunsetCourt_FullOutfits_TypeInfo.interfaceOffsets;
					pIVar4 = pIVar5.interfaceType;
				} while (pIVar4 != null);
			}
		}
		ThrowNullReferenceException();
	}

	public static AvatarStyle Wear(AvatarStyle s)
	{
		int iVar1;
		int iVar2;
		uint uVar3;
		SunsetCourt_PlayerProfile_c *pSVar4;
		bool bVar5;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		Il2CppClass *pIVar6;
		undefined8 uVar7;

		iVar2 = s.outfit;
		if (0 < iVar2) {
			if (*(int *)&SunsetCourt_FullOutfits_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_FullOutfits_TypeInfo,method);
				method = extraout_x1_00;
			}
			pIVar6 = SunsetCourt_FullOutfits_TypeInfo.interfaceOffsets.interfaceType;
			if (iVar2 < (int)*(uint *)&pIVar6.namespaze) {
				uVar3 = s.outfit;
				uVar7 = *(undefined8 *)((long)&pIVar6.this_arg + (long)(int)uVar3 * 0x28 + 8);
				iVar2 = *(int *)(&pIVar6.element_class + (long)(int)uVar3 * 5);
				iVar1 = *(int *)((long)&pIVar6.element_class + (long)(int)uVar3 * 0x28 + 4);
				s.shirtType = (int)uVar7;
				s.pantsType = (int)((ulong)uVar7 >> 0x20);
				s.wristCol = 0;
				s.wristColR = 0;
				s.shoeAcc = 0;
				s.shirtAcc = 0;
				s.pantsAcc = 0;
				s.shoeType = iVar2;
				iVar2 = s.shoes;
				s.wristR = iVar1;
				pSVar4 = SunsetCourt_PlayerProfile_TypeInfo;
				s.wrist = iVar1;
				s.shoeSole = 0;
				s.shoeLace = 0;
				if (*(int *)&pSVar4.field_0xdc == 0) {
					func_0x02615088(pSVar4,method);
				}
				bVar5 = SunsetCourt_PlayerProfile.IsBarefoot(iVar2);
				if (bVar5) {
					s.shoes = 0;
				}
				s.sockLen = 2;
				s.sockCol = 1;
				goto LAB_02a00218;
			}
		}
		s.outfit = 0;
		LAB_02a00218:
		memcpy(__return_storage_ptr__,s,0xc0);
		return;
	}

	public static string ItemOf(int i)
	{
		MethodInfo *extraout_x1;
		Il2CppClass *pIVar1;

		if (0 < i) {
			if (*(int *)&SunsetCourt_FullOutfits_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_FullOutfits_TypeInfo,method);
			}
			pIVar1 = SunsetCourt_FullOutfits_TypeInfo.interfaceOffsets.interfaceType;
			if (i < (int)*(uint *)&pIVar1.namespaze) {
				if ((uint)i < *(uint *)&pIVar1.namespaze) {
					return *(System_String_o **)((long)&pIVar1.byval_arg + (ulong)(uint)i * 0x28 + 8);
				}
				ThrowIndexOutOfRangeException();
			}
		}
		return 0x0;
	}

	public static bool IsPiece(ShopItems.Cloth c, int i)
	{
		uint uVar1;
		int iVar2;
		Il2CppClass *pIVar3;
		long lVar4;
		ulong uVar5;

		uVar5 = 1;
		lVar4 = 0;
		if (*(int *)&SunsetCourt_FullOutfits_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		do {
			pIVar3 = SunsetCourt_FullOutfits_TypeInfo.interfaceOffsets.interfaceType;
			uVar1 = *(uint *)&pIVar3.namespaze;
			if ((long)(int)uVar1 <= (long)uVar5) goto LAB_02a003c4;
			if (c < 2) {
				if (c == 0) {
					iVar2 = *(int *)(&pIVar3.field_0x60 + lVar4);
					goto LAB_02a003ac;
				}
				if (c == 1) {
					iVar2 = *(int *)(&pIVar3.field_0x64 + lVar4);
					goto LAB_02a003ac;
				}
			}
			else {
				if (c == 2) {
					iVar2 = *(int *)(&pIVar3.field_0x68 + lVar4);
				}
				else if ((c != 6) || (iVar2 = *(int *)(&pIVar3.field_0x6c + lVar4), iVar2 < 1)) goto LAB_02a003b4;
		LAB_02a003ac:
				if (iVar2 == i) {
		LAB_02a003c4:
					return (long)uVar5 < (long)(int)uVar1;
				}
			}
		LAB_02a003b4:
			uVar5 = uVar5 + 1;
			lVar4 = lVar4 + 0x28;
		} while( true );
	}

	public static string ItemOfPiece(ShopItems.Cloth c, int i)
	{
		int iVar1;
		Il2CppClass *pIVar2;
		long lVar3;
		ulong uVar4;

		uVar4 = 1;
		lVar3 = 0;
		if (*(int *)&SunsetCourt_FullOutfits_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		do {
			pIVar2 = SunsetCourt_FullOutfits_TypeInfo.interfaceOffsets.interfaceType;
			if ((long)(int)*(uint *)&pIVar2.namespaze <= (long)uVar4) {
				return 0x0;
			}
			if (c < 2) {
				if (c == 0) {
					iVar1 = *(int *)(&pIVar2.field_0x60 + lVar3);
					goto LAB_02a004cc;
				}
				if (c == 1) {
					iVar1 = *(int *)(&pIVar2.field_0x64 + lVar3);
					goto LAB_02a004cc;
				}
			}
			else {
				if (c == 2) {
					iVar1 = *(int *)(&pIVar2.field_0x68 + lVar3);
				}
				else if ((c != 6) || (iVar1 = *(int *)(&pIVar2.field_0x6c + lVar3), iVar1 < 1)) goto LAB_02a004d4;
		LAB_02a004cc:
				if (iVar1 == i) {
					return *(System_String_o **)(&pIVar2.field_0x50 + lVar3);
				}
			}
		LAB_02a004d4:
			uVar4 = uVar4 + 1;
			lVar3 = lVar3 + 0x28;
		} while( true );
	}

	public static bool AnyOwned()
	{
		long lVar1;
		uint uVar2;
		bool bVar3;
		bool bVar4;
		bool bVar5;
		Il2CppClass *pIVar6;
		System_String_o *item;
		ulong uVar7;
		long lVar8;

		uVar7 = 0;
		bVar3 = false;
		bVar4 = false;
		lVar8 = 0x50;
		do {
			if (!bVar3) {
				if (*(int *)&SunsetCourt_FullOutfits_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar3 = true;
			}
			pIVar6 = SunsetCourt_FullOutfits_TypeInfo.interfaceOffsets.interfaceType;
			uVar2 = *(uint *)&pIVar6.namespaze;
			lVar1 = uVar7 + 1;
			if ((int)uVar2 <= lVar1) break;
			uVar7 = uVar7 + 1;
			item = *(System_String_o **)((long)&pIVar6.image + lVar8);
			if (!bVar4) {
				if (*(int *)&SunsetCourt_ShopService_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				bVar4 = true;
			}
			lVar8 = lVar8 + 0x28;
			bVar5 = SunsetCourt_ShopService.Owns(item);
		} while (!bVar5);
		return lVar1 < (int)uVar2;
	}

	private static void .cctor()
	{
		Il2CppClass *pIVar1;
		Il2CppClass *pIStack_58;
		System_String_o *pSStack_50;
		System_String_o *pSStack_48;
		undefined8 uStack_40;
		Il2CppClass *pIStack_38;

		pIVar1 = func_0x02614ff8(SunsetCourt_FullOutfits_Outfit___TypeInfo,2);
		pIStack_58 = "NONE";
		pSStack_48 = 0x0;
		pSStack_50 = 0x0;
		pIStack_38 = 0x0;
		uStack_40 = 0;
		func_0x02614f88(&pIStack_58);
		pSStack_48 = "YOUR OWN CLOTHES";
		func_0x02614f88(&pSStack_48);
		if (pIVar1 != null) {
			if (*(int *)&pIVar1.namespaze != 0) {
				*(System_String_o **)&(pIVar1.byval_arg).bits = pSStack_50;
				(pIVar1.byval_arg).data = pIStack_58;
				*(undefined8 *)&(pIVar1.this_arg).bits = uStack_40;
				(pIVar1.this_arg).data = pSStack_48;
				pIVar1.element_class = pIStack_38;
				func_0x02614f88(&pIVar1.byval_arg,0);
				pIStack_58 = "DISCORD SET";
				pSStack_48 = 0x0;
				pSStack_50 = 0x0;
				pIStack_38 = 0x0;
				uStack_40 = 0;
				func_0x02614f88(&pIStack_58);
				pSStack_50 = "outfit.discord";
				func_0x02614f88(&pSStack_50);
				pSStack_48 = "LINK YOUR DISCORD TO UNLOCK";
				func_0x02614f88(&pSStack_48);
				pIStack_38 = 0xf00000011;
				uStack_40 = 0x1000000012;
				if (((ulong)pIVar1.namespaze & 0xfffffffe) != 0) {
					*(undefined8 *)&pIVar1.field_0x68 = 0xf00000011;
					*(undefined8 *)&pIVar1.field_0x60 = 0x1000000012;
					*(System_String_o **)&pIVar1.field_0x58 = pSStack_48;
					*(System_String_o **)&pIVar1.field_0x50 = pSStack_50;
					pIVar1.castClass = pIStack_58;
					func_0x02614f88(&pIVar1.castClass,0);
					SunsetCourt_FullOutfits_TypeInfo.interfaceOffsets.interfaceType = pIVar1;
					func_0x02614f88(SunsetCourt_FullOutfits_TypeInfo.interfaceOffsets,pIVar1);
					return;
				}
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}
}

