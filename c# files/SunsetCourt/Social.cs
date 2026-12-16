// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public struct Social.Person // TypeDefIndex: 2409
{
	// Fields
	public string id; // 0x0
	public string name; // 0x8
}

// Namespace: 
public class Social.Presence // TypeDefIndex: 2410
{
	// Fields
	public bool online; // 0x10
	public int lobby; // 0x14
	public string code; // 0x18
	public string lobbyName; // 0x20
	public float seen; // 0x28
	public float asked; // 0x2C

	// Methods

	public void .ctor()
	{
		this.lobby = -1;
		this.seen = -999.0;
		this.asked = -999.0;
		return;
	}
}

// Namespace: 
public enum Social.NoticeKind // TypeDefIndex: 2411
{
	// Fields
	public int value__; // 0x0
	public const Social.NoticeKind FriendRequest = 0;
	public const Social.NoticeKind SquadInvite = 1;
	public const Social.NoticeKind Info = 2;
	public const Social.NoticeKind LobbyInvite = 3;
}

// Namespace: 
public class Social.Notice // TypeDefIndex: 2412
{
	// Fields
	public Social.NoticeKind kind; // 0x10
	public string id; // 0x18
	public string name; // 0x20
	public string text; // 0x28
	public string code; // 0x30
	public float until; // 0x38

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
public struct Social.Blocked // TypeDefIndex: 2413
{
	// Fields
	public string id; // 0x0
	public string alt; // 0x8
	public string name; // 0x10
}

// Namespace: 
public enum Social.PopupKind // TypeDefIndex: 2414
{
	// Fields
	public int value__; // 0x0
	public const Social.PopupKind FriendRequest = 0;
	public const Social.PopupKind FriendAccepted = 1;
	public const Social.PopupKind SquadInvite = 2;
	public const Social.PopupKind SquadKicked = 3;
	public const Social.PopupKind LobbyInvite = 4;
}

// Namespace: 
private class Social.Flow // TypeDefIndex: 2415
{
	// Fields
	public float start; // 0x10
	public float askStart; // 0x14
	public int count; // 0x18
	public int asks; // 0x1C

	// Methods

	public void .ctor()
	{
		return;
	}
}

// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class Social.<>c // TypeDefIndex: 2416
{
	// Fields
	public static readonly Social.<>c <>9; // 0x0
	public static Predicate<Social.Notice> <>9__93_0; // 0x8

	// Methods

	private static void .cctor()
	{
		Il2CppClass *this;

		this = func_0x02615454(SunsetCourt_Social_<>c_TypeInfo);
		System_Object.ctor(this);
		SunsetCourt_Social_<>c_TypeInfo.interfaceOffsets.interfaceType = this;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)SunsetCourt_Social_<>c_TypeInfo.interfaceOffsets >> 0xc & 0x3f), ((ulong)SunsetCourt_Social_<>c_TypeInfo.interfaceOffsets >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	public void .ctor()
	{
		return;
	}

	internal bool <Info>b__93_0(Social.Notice n)
	{
		if (n != null) {
			return n.kind == 2;
		}
		ThrowNullReferenceException();
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class Social.<>c__DisplayClass51_0 // TypeDefIndex: 2417
{
	// Fields
	public string id; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <IsFriend>b__0(Social.Person f)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		long lVar4;
		undefined8 uVar5;
		ulong uVar6;
		ulong uVar7;
		System_String_o *pSVar8;
		long lVar9;
		System_String_o *pSVar10;

		pSVar8 = f.id;
		pSVar10 = this.id;
		if (pSVar8 == pSVar10) {
			return true;
		}
		if (pSVar8 == null) {
			return false;
		}
		if (pSVar10 == null) {
			return false;
		}
		if (pSVar8._stringLength == pSVar10._stringLength) {
			lVar9 = (long)pSVar8._stringLength << 1;
			puVar1 = &pSVar8._firstChar;
			puVar2 = &pSVar10._firstChar;
			if (puVar1 != puVar2) {
				lVar4 = FUN_048f03bc(0,0,lVar9,0);
				uVar5 = FUN_048f03c8(lVar9,0);
				uVar6 = FUN_048f03d4(uVar5,0);
				if (7 < uVar6) {
					lVar9 = FUN_048f03e8(uVar5,8,0);
					while( true ) {
						uVar6 = FUN_048f03d4(lVar9,0);
						uVar7 = FUN_048f03d4(lVar4,0);
						if (uVar6 <= uVar7) {
							return *(long *)((long)puVar1 + lVar9) == *(long *)((long)puVar2 + lVar9);
						}
						uVar6 = FUN_048fe85c(*(undefined8 *)((long)puVar1 + lVar4), *(undefined8 *)((long)puVar2 + lVar4),0);
						if ((uVar6 & 1) != 0) break;
						lVar4 = FUN_048f03e0(lVar4,8,0);
					}
					return false;
				}
				uVar6 = FUN_048f03d4(uVar5,0);
				uVar7 = FUN_048f03d4(lVar4,0);
				if (uVar7 < uVar6) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar4) == *(char *)((long)puVar2 + lVar4);
						if (!bVar3) {
							return bVar3;
						}
						lVar4 = FUN_048f03e0(lVar4,1,0);
						uVar6 = FUN_048f03d4(uVar5,0);
						uVar7 = FUN_048f03d4(lVar4,0);
					} while (uVar7 < uVar6);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class Social.<>c__DisplayClass52_0 // TypeDefIndex: 2418
{
	// Fields
	public string id; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <InMySquad>b__0(Social.Person p)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		long lVar4;
		undefined8 uVar5;
		ulong uVar6;
		ulong uVar7;
		System_String_o *pSVar8;
		long lVar9;
		System_String_o *pSVar10;

		pSVar8 = p.id;
		pSVar10 = this.id;
		if (pSVar8 == pSVar10) {
			return true;
		}
		if (pSVar8 == null) {
			return false;
		}
		if (pSVar10 == null) {
			return false;
		}
		if (pSVar8._stringLength == pSVar10._stringLength) {
			lVar9 = (long)pSVar8._stringLength << 1;
			puVar1 = &pSVar8._firstChar;
			puVar2 = &pSVar10._firstChar;
			if (puVar1 != puVar2) {
				lVar4 = FUN_048f03bc(0,0,lVar9,0);
				uVar5 = FUN_048f03c8(lVar9,0);
				uVar6 = FUN_048f03d4(uVar5,0);
				if (7 < uVar6) {
					lVar9 = FUN_048f03e8(uVar5,8,0);
					while( true ) {
						uVar6 = FUN_048f03d4(lVar9,0);
						uVar7 = FUN_048f03d4(lVar4,0);
						if (uVar6 <= uVar7) {
							return *(long *)((long)puVar1 + lVar9) == *(long *)((long)puVar2 + lVar9);
						}
						uVar6 = FUN_048fe85c(*(undefined8 *)((long)puVar1 + lVar4), *(undefined8 *)((long)puVar2 + lVar4),0);
						if ((uVar6 & 1) != 0) break;
						lVar4 = FUN_048f03e0(lVar4,8,0);
					}
					return false;
				}
				uVar6 = FUN_048f03d4(uVar5,0);
				uVar7 = FUN_048f03d4(lVar4,0);
				if (uVar7 < uVar6) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar4) == *(char *)((long)puVar2 + lVar4);
						if (!bVar3) {
							return bVar3;
						}
						lVar4 = FUN_048f03e0(lVar4,1,0);
						uVar6 = FUN_048f03d4(uVar5,0);
						uVar7 = FUN_048f03d4(lVar4,0);
					} while (uVar7 < uVar6);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class Social.<>c__DisplayClass59_0 // TypeDefIndex: 2419
{
	// Fields
	public string id; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <RemoveFriend>b__0(Social.Person f)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		long lVar4;
		undefined8 uVar5;
		ulong uVar6;
		ulong uVar7;
		System_String_o *pSVar8;
		long lVar9;
		System_String_o *pSVar10;

		pSVar8 = f.id;
		pSVar10 = this.id;
		if (pSVar8 == pSVar10) {
			return true;
		}
		if (pSVar8 == null) {
			return false;
		}
		if (pSVar10 == null) {
			return false;
		}
		if (pSVar8._stringLength == pSVar10._stringLength) {
			lVar9 = (long)pSVar8._stringLength << 1;
			puVar1 = &pSVar8._firstChar;
			puVar2 = &pSVar10._firstChar;
			if (puVar1 != puVar2) {
				lVar4 = FUN_048f03bc(0,0,lVar9,0);
				uVar5 = FUN_048f03c8(lVar9,0);
				uVar6 = FUN_048f03d4(uVar5,0);
				if (7 < uVar6) {
					lVar9 = FUN_048f03e8(uVar5,8,0);
					while( true ) {
						uVar6 = FUN_048f03d4(lVar9,0);
						uVar7 = FUN_048f03d4(lVar4,0);
						if (uVar6 <= uVar7) {
							return *(long *)((long)puVar1 + lVar9) == *(long *)((long)puVar2 + lVar9);
						}
						uVar6 = FUN_048fe85c(*(undefined8 *)((long)puVar1 + lVar4), *(undefined8 *)((long)puVar2 + lVar4),0);
						if ((uVar6 & 1) != 0) break;
						lVar4 = FUN_048f03e0(lVar4,8,0);
					}
					return false;
				}
				uVar6 = FUN_048f03d4(uVar5,0);
				uVar7 = FUN_048f03d4(lVar4,0);
				if (uVar7 < uVar6) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar4) == *(char *)((long)puVar2 + lVar4);
						if (!bVar3) {
							return bVar3;
						}
						lVar4 = FUN_048f03e0(lVar4,1,0);
						uVar6 = FUN_048f03d4(uVar5,0);
						uVar7 = FUN_048f03d4(lVar4,0);
					} while (uVar7 < uVar6);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class Social.<>c__DisplayClass60_0 // TypeDefIndex: 2420
{
	// Fields
	public string id; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <AddFriend>b__0(Social.Person f)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		long lVar4;
		undefined8 uVar5;
		ulong uVar6;
		ulong uVar7;
		System_String_o *pSVar8;
		long lVar9;
		System_String_o *pSVar10;

		pSVar8 = f.id;
		pSVar10 = this.id;
		if (pSVar8 == pSVar10) {
			return true;
		}
		if (pSVar8 == null) {
			return false;
		}
		if (pSVar10 == null) {
			return false;
		}
		if (pSVar8._stringLength == pSVar10._stringLength) {
			lVar9 = (long)pSVar8._stringLength << 1;
			puVar1 = &pSVar8._firstChar;
			puVar2 = &pSVar10._firstChar;
			if (puVar1 != puVar2) {
				lVar4 = FUN_048f03bc(0,0,lVar9,0);
				uVar5 = FUN_048f03c8(lVar9,0);
				uVar6 = FUN_048f03d4(uVar5,0);
				if (7 < uVar6) {
					lVar9 = FUN_048f03e8(uVar5,8,0);
					while( true ) {
						uVar6 = FUN_048f03d4(lVar9,0);
						uVar7 = FUN_048f03d4(lVar4,0);
						if (uVar6 <= uVar7) {
							return *(long *)((long)puVar1 + lVar9) == *(long *)((long)puVar2 + lVar9);
						}
						uVar6 = FUN_048fe85c(*(undefined8 *)((long)puVar1 + lVar4), *(undefined8 *)((long)puVar2 + lVar4),0);
						if ((uVar6 & 1) != 0) break;
						lVar4 = FUN_048f03e0(lVar4,8,0);
					}
					return false;
				}
				uVar6 = FUN_048f03d4(uVar5,0);
				uVar7 = FUN_048f03d4(lVar4,0);
				if (uVar7 < uVar6) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar4) == *(char *)((long)puVar2 + lVar4);
						if (!bVar3) {
							return bVar3;
						}
						lVar4 = FUN_048f03e0(lVar4,1,0);
						uVar6 = FUN_048f03d4(uVar5,0);
						uVar7 = FUN_048f03d4(lVar4,0);
					} while (uVar7 < uVar6);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class Social.<>c__DisplayClass67_0 // TypeDefIndex: 2421
{
	// Fields
	public string id; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <Block>b__0(Social.Blocked b)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		long lVar4;
		undefined8 uVar5;
		ulong uVar6;
		ulong uVar7;
		System_String_o *pSVar8;
		long lVar9;
		System_String_o *pSVar10;

		pSVar10 = b.id;
		pSVar8 = this.id;
		if (pSVar10 == pSVar8) {
			return true;
		}
		if (pSVar10 == null) {
			return false;
		}
		if (pSVar8 == null) {
			return false;
		}
		if (pSVar10._stringLength == pSVar8._stringLength) {
			lVar9 = (long)pSVar10._stringLength << 1;
			puVar1 = &pSVar10._firstChar;
			puVar2 = &pSVar8._firstChar;
			if (puVar1 != puVar2) {
				lVar4 = FUN_048f03bc(0,0,lVar9,0);
				uVar5 = FUN_048f03c8(lVar9,0);
				uVar6 = FUN_048f03d4(uVar5,0);
				if (7 < uVar6) {
					lVar9 = FUN_048f03e8(uVar5,8,0);
					while( true ) {
						uVar6 = FUN_048f03d4(lVar9,0);
						uVar7 = FUN_048f03d4(lVar4,0);
						if (uVar6 <= uVar7) {
							return *(long *)((long)puVar1 + lVar9) == *(long *)((long)puVar2 + lVar9);
						}
						uVar6 = FUN_048fe85c(*(undefined8 *)((long)puVar1 + lVar4), *(undefined8 *)((long)puVar2 + lVar4),0);
						if ((uVar6 & 1) != 0) break;
						lVar4 = FUN_048f03e0(lVar4,8,0);
					}
					return false;
				}
				uVar6 = FUN_048f03d4(uVar5,0);
				uVar7 = FUN_048f03d4(lVar4,0);
				if (uVar7 < uVar6) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar4) == *(char *)((long)puVar2 + lVar4);
						if (!bVar3) {
							return bVar3;
						}
						lVar4 = FUN_048f03e0(lVar4,1,0);
						uVar6 = FUN_048f03d4(uVar5,0);
						uVar7 = FUN_048f03d4(lVar4,0);
					} while (uVar7 < uVar6);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}

	internal bool <Block>b__1(Social.Person f)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		long lVar4;
		undefined8 uVar5;
		ulong uVar6;
		ulong uVar7;
		System_String_o *pSVar8;
		long lVar9;
		System_String_o *pSVar10;

		pSVar8 = f.id;
		pSVar10 = this.id;
		if (pSVar8 == pSVar10) {
			return true;
		}
		if (pSVar8 == null) {
			return false;
		}
		if (pSVar10 == null) {
			return false;
		}
		if (pSVar8._stringLength == pSVar10._stringLength) {
			lVar9 = (long)pSVar8._stringLength << 1;
			puVar1 = &pSVar8._firstChar;
			puVar2 = &pSVar10._firstChar;
			if (puVar1 != puVar2) {
				lVar4 = FUN_048f03bc(0,0,lVar9,0);
				uVar5 = FUN_048f03c8(lVar9,0);
				uVar6 = FUN_048f03d4(uVar5,0);
				if (7 < uVar6) {
					lVar9 = FUN_048f03e8(uVar5,8,0);
					while( true ) {
						uVar6 = FUN_048f03d4(lVar9,0);
						uVar7 = FUN_048f03d4(lVar4,0);
						if (uVar6 <= uVar7) {
							return *(long *)((long)puVar1 + lVar9) == *(long *)((long)puVar2 + lVar9);
						}
						uVar6 = FUN_048fe85c(*(undefined8 *)((long)puVar1 + lVar4), *(undefined8 *)((long)puVar2 + lVar4),0);
						if ((uVar6 & 1) != 0) break;
						lVar4 = FUN_048f03e0(lVar4,8,0);
					}
					return false;
				}
				uVar6 = FUN_048f03d4(uVar5,0);
				uVar7 = FUN_048f03d4(lVar4,0);
				if (uVar7 < uVar6) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar4) == *(char *)((long)puVar2 + lVar4);
						if (!bVar3) {
							return bVar3;
						}
						lVar4 = FUN_048f03e0(lVar4,1,0);
						uVar6 = FUN_048f03d4(uVar5,0);
						uVar7 = FUN_048f03d4(lVar4,0);
					} while (uVar7 < uVar6);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}

	internal bool <Block>b__2(Social.Notice n)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		long lVar4;
		undefined8 uVar5;
		ulong uVar6;
		ulong uVar7;
		System_String_o *pSVar8;
		long lVar9;
		System_String_o *pSVar10;

		if (n.kind == 2) {
			return false;
		}
		pSVar10 = n.id;
		pSVar8 = this.id;
		if (pSVar10 == pSVar8) {
			return true;
		}
		if (pSVar10 != null) {
			if (pSVar8 == null) {
				return false;
			}
			if (pSVar10._stringLength != pSVar8._stringLength) {
				return false;
			}
			lVar9 = (long)pSVar10._stringLength << 1;
			puVar1 = &pSVar10._firstChar;
			puVar2 = &pSVar8._firstChar;
			if (puVar1 != puVar2) {
				lVar4 = FUN_048f03bc(0,0,lVar9,0);
				uVar5 = FUN_048f03c8(lVar9,0);
				uVar6 = FUN_048f03d4(uVar5,0);
				if (7 < uVar6) {
					lVar9 = FUN_048f03e8(uVar5,8,0);
					while( true ) {
						uVar6 = FUN_048f03d4(lVar9,0);
						uVar7 = FUN_048f03d4(lVar4,0);
						if (uVar6 <= uVar7) {
							return *(long *)((long)puVar1 + lVar9) == *(long *)((long)puVar2 + lVar9);
						}
						uVar6 = FUN_048fe85c(*(undefined8 *)((long)puVar1 + lVar4), *(undefined8 *)((long)puVar2 + lVar4),0);
						if ((uVar6 & 1) != 0) break;
						lVar4 = FUN_048f03e0(lVar4,8,0);
					}
					return false;
				}
				uVar6 = FUN_048f03d4(uVar5,0);
				uVar7 = FUN_048f03d4(lVar4,0);
				if (uVar7 < uVar6) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar4) == *(char *)((long)puVar2 + lVar4);
						if (!bVar3) {
							return bVar3;
						}
						lVar4 = FUN_048f03e0(lVar4,1,0);
						uVar6 = FUN_048f03d4(uVar5,0);
						uVar7 = FUN_048f03d4(lVar4,0);
					} while (uVar7 < uVar6);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class Social.<>c__DisplayClass68_0 // TypeDefIndex: 2422
{
	// Fields
	public string id; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <Unblock>b__0(Social.Blocked b)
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

		bVar3 = System_String.op_Equality(b.id,this.id);
		if (bVar3) {
			return true;
		}
		pSVar4 = b.alt;
		if (pSVar4._stringLength < 1) {
			return false;
		}
		pSVar9 = this.id;
		if (pSVar4 != pSVar9) {
			if (pSVar4 == null) {
				return false;
			}
			if (pSVar9 == null) {
				return false;
			}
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
		return true;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class Social.<>c__DisplayClass73_0 // TypeDefIndex: 2423
{
	// Fields
	public string id; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <Kick>b__0(Social.Person p)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		long lVar4;
		undefined8 uVar5;
		ulong uVar6;
		ulong uVar7;
		System_String_o *pSVar8;
		long lVar9;
		System_String_o *pSVar10;

		pSVar8 = p.id;
		pSVar10 = this.id;
		if (pSVar8 == pSVar10) {
			return true;
		}
		if (pSVar8 == null) {
			return false;
		}
		if (pSVar10 == null) {
			return false;
		}
		if (pSVar8._stringLength == pSVar10._stringLength) {
			lVar9 = (long)pSVar8._stringLength << 1;
			puVar1 = &pSVar8._firstChar;
			puVar2 = &pSVar10._firstChar;
			if (puVar1 != puVar2) {
				lVar4 = FUN_048f03bc(0,0,lVar9,0);
				uVar5 = FUN_048f03c8(lVar9,0);
				uVar6 = FUN_048f03d4(uVar5,0);
				if (7 < uVar6) {
					lVar9 = FUN_048f03e8(uVar5,8,0);
					while( true ) {
						uVar6 = FUN_048f03d4(lVar9,0);
						uVar7 = FUN_048f03d4(lVar4,0);
						if (uVar6 <= uVar7) {
							return *(long *)((long)puVar1 + lVar9) == *(long *)((long)puVar2 + lVar9);
						}
						uVar6 = FUN_048fe85c(*(undefined8 *)((long)puVar1 + lVar4), *(undefined8 *)((long)puVar2 + lVar4),0);
						if ((uVar6 & 1) != 0) break;
						lVar4 = FUN_048f03e0(lVar4,8,0);
					}
					return false;
				}
				uVar6 = FUN_048f03d4(uVar5,0);
				uVar7 = FUN_048f03d4(lVar4,0);
				if (uVar7 < uVar6) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar4) == *(char *)((long)puVar2 + lVar4);
						if (!bVar3) {
							return bVar3;
						}
						lVar4 = FUN_048f03e0(lVar4,1,0);
						uVar6 = FUN_048f03d4(uVar5,0);
						uVar7 = FUN_048f03d4(lVar4,0);
					} while (uVar7 < uVar6);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class Social.<>c__DisplayClass74_0 // TypeDefIndex: 2424
{
	// Fields
	public string id; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <MakeLeader>b__0(Social.Person p)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		long lVar4;
		undefined8 uVar5;
		ulong uVar6;
		ulong uVar7;
		System_String_o *pSVar8;
		long lVar9;
		System_String_o *pSVar10;

		pSVar8 = p.id;
		pSVar10 = this.id;
		if (pSVar8 == pSVar10) {
			return true;
		}
		if (pSVar8 == null) {
			return false;
		}
		if (pSVar10 == null) {
			return false;
		}
		if (pSVar8._stringLength == pSVar10._stringLength) {
			lVar9 = (long)pSVar8._stringLength << 1;
			puVar1 = &pSVar8._firstChar;
			puVar2 = &pSVar10._firstChar;
			if (puVar1 != puVar2) {
				lVar4 = FUN_048f03bc(0,0,lVar9,0);
				uVar5 = FUN_048f03c8(lVar9,0);
				uVar6 = FUN_048f03d4(uVar5,0);
				if (7 < uVar6) {
					lVar9 = FUN_048f03e8(uVar5,8,0);
					while( true ) {
						uVar6 = FUN_048f03d4(lVar9,0);
						uVar7 = FUN_048f03d4(lVar4,0);
						if (uVar6 <= uVar7) {
							return *(long *)((long)puVar1 + lVar9) == *(long *)((long)puVar2 + lVar9);
						}
						uVar6 = FUN_048fe85c(*(undefined8 *)((long)puVar1 + lVar4), *(undefined8 *)((long)puVar2 + lVar4),0);
						if ((uVar6 & 1) != 0) break;
						lVar4 = FUN_048f03e0(lVar4,8,0);
					}
					return false;
				}
				uVar6 = FUN_048f03d4(uVar5,0);
				uVar7 = FUN_048f03d4(lVar4,0);
				if (uVar7 < uVar6) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar4) == *(char *)((long)puVar2 + lVar4);
						if (!bVar3) {
							return bVar3;
						}
						lVar4 = FUN_048f03e0(lVar4,1,0);
						uVar6 = FUN_048f03d4(uVar5,0);
						uVar7 = FUN_048f03d4(lVar4,0);
					} while (uVar7 < uVar6);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class Social.<>c__DisplayClass92_0 // TypeDefIndex: 2425
{
	// Fields
	public string from; // 0x10

	// Methods

	public void .ctor()
	{
		return;
	}

	internal bool <Handle>b__0(Social.Notice n)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		long lVar4;
		undefined8 uVar5;
		ulong uVar6;
		ulong uVar7;
		System_String_o *pSVar8;
		long lVar9;
		System_String_o *pSVar10;

		if (n.kind != 0) {
			return false;
		}
		pSVar10 = n.id;
		pSVar8 = this.from;
		if (pSVar10 == pSVar8) {
			return true;
		}
		if (pSVar10 != null) {
			if (pSVar8 == null) {
				return false;
			}
			if (pSVar10._stringLength != pSVar8._stringLength) {
				return false;
			}
			lVar9 = (long)pSVar10._stringLength << 1;
			puVar1 = &pSVar10._firstChar;
			puVar2 = &pSVar8._firstChar;
			if (puVar1 != puVar2) {
				lVar4 = FUN_048f03bc(0,0,lVar9,0);
				uVar5 = FUN_048f03c8(lVar9,0);
				uVar6 = FUN_048f03d4(uVar5,0);
				if (7 < uVar6) {
					lVar9 = FUN_048f03e8(uVar5,8,0);
					while( true ) {
						uVar6 = FUN_048f03d4(lVar9,0);
						uVar7 = FUN_048f03d4(lVar4,0);
						if (uVar6 <= uVar7) {
							return *(long *)((long)puVar1 + lVar9) == *(long *)((long)puVar2 + lVar9);
						}
						uVar6 = FUN_048fe85c(*(undefined8 *)((long)puVar1 + lVar4), *(undefined8 *)((long)puVar2 + lVar4),0);
						if ((uVar6 & 1) != 0) break;
						lVar4 = FUN_048f03e0(lVar4,8,0);
					}
					return false;
				}
				uVar6 = FUN_048f03d4(uVar5,0);
				uVar7 = FUN_048f03d4(lVar4,0);
				if (uVar7 < uVar6) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar4) == *(char *)((long)puVar2 + lVar4);
						if (!bVar3) {
							return bVar3;
						}
						lVar4 = FUN_048f03e0(lVar4,1,0);
						uVar6 = FUN_048f03d4(uVar5,0);
						uVar7 = FUN_048f03d4(lVar4,0);
					} while (uVar7 < uVar6);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}

	internal bool <Handle>b__1(Social.Person f)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		long lVar4;
		undefined8 uVar5;
		ulong uVar6;
		ulong uVar7;
		System_String_o *pSVar8;
		long lVar9;
		System_String_o *pSVar10;

		pSVar8 = f.id;
		pSVar10 = this.from;
		if (pSVar8 == pSVar10) {
			return true;
		}
		if (pSVar8 == null) {
			return false;
		}
		if (pSVar10 == null) {
			return false;
		}
		if (pSVar8._stringLength == pSVar10._stringLength) {
			lVar9 = (long)pSVar8._stringLength << 1;
			puVar1 = &pSVar8._firstChar;
			puVar2 = &pSVar10._firstChar;
			if (puVar1 != puVar2) {
				lVar4 = FUN_048f03bc(0,0,lVar9,0);
				uVar5 = FUN_048f03c8(lVar9,0);
				uVar6 = FUN_048f03d4(uVar5,0);
				if (7 < uVar6) {
					lVar9 = FUN_048f03e8(uVar5,8,0);
					while( true ) {
						uVar6 = FUN_048f03d4(lVar9,0);
						uVar7 = FUN_048f03d4(lVar4,0);
						if (uVar6 <= uVar7) {
							return *(long *)((long)puVar1 + lVar9) == *(long *)((long)puVar2 + lVar9);
						}
						uVar6 = FUN_048fe85c(*(undefined8 *)((long)puVar1 + lVar4), *(undefined8 *)((long)puVar2 + lVar4),0);
						if ((uVar6 & 1) != 0) break;
						lVar4 = FUN_048f03e0(lVar4,8,0);
					}
					return false;
				}
				uVar6 = FUN_048f03d4(uVar5,0);
				uVar7 = FUN_048f03d4(lVar4,0);
				if (uVar7 < uVar6) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar4) == *(char *)((long)puVar2 + lVar4);
						if (!bVar3) {
							return bVar3;
						}
						lVar4 = FUN_048f03e0(lVar4,1,0);
						uVar6 = FUN_048f03d4(uVar5,0);
						uVar7 = FUN_048f03d4(lVar4,0);
					} while (uVar7 < uVar6);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}

	internal bool <Handle>b__2(Social.Notice n)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		long lVar4;
		undefined8 uVar5;
		ulong uVar6;
		ulong uVar7;
		System_String_o *pSVar8;
		long lVar9;
		System_String_o *pSVar10;

		if (n.kind != 1) {
			return false;
		}
		pSVar10 = n.id;
		pSVar8 = this.from;
		if (pSVar10 == pSVar8) {
			return true;
		}
		if (pSVar10 != null) {
			if (pSVar8 == null) {
				return false;
			}
			if (pSVar10._stringLength != pSVar8._stringLength) {
				return false;
			}
			lVar9 = (long)pSVar10._stringLength << 1;
			puVar1 = &pSVar10._firstChar;
			puVar2 = &pSVar8._firstChar;
			if (puVar1 != puVar2) {
				lVar4 = FUN_048f03bc(0,0,lVar9,0);
				uVar5 = FUN_048f03c8(lVar9,0);
				uVar6 = FUN_048f03d4(uVar5,0);
				if (7 < uVar6) {
					lVar9 = FUN_048f03e8(uVar5,8,0);
					while( true ) {
						uVar6 = FUN_048f03d4(lVar9,0);
						uVar7 = FUN_048f03d4(lVar4,0);
						if (uVar6 <= uVar7) {
							return *(long *)((long)puVar1 + lVar9) == *(long *)((long)puVar2 + lVar9);
						}
						uVar6 = FUN_048fe85c(*(undefined8 *)((long)puVar1 + lVar4), *(undefined8 *)((long)puVar2 + lVar4),0);
						if ((uVar6 & 1) != 0) break;
						lVar4 = FUN_048f03e0(lVar4,8,0);
					}
					return false;
				}
				uVar6 = FUN_048f03d4(uVar5,0);
				uVar7 = FUN_048f03d4(lVar4,0);
				if (uVar7 < uVar6) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar4) == *(char *)((long)puVar2 + lVar4);
						if (!bVar3) {
							return bVar3;
						}
						lVar4 = FUN_048f03e0(lVar4,1,0);
						uVar6 = FUN_048f03d4(uVar5,0);
						uVar7 = FUN_048f03d4(lVar4,0);
					} while (uVar7 < uVar6);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}

	internal bool <Handle>b__3(Social.Person p)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		long lVar4;
		undefined8 uVar5;
		ulong uVar6;
		ulong uVar7;
		System_String_o *pSVar8;
		long lVar9;
		System_String_o *pSVar10;

		pSVar8 = p.id;
		pSVar10 = this.from;
		if (pSVar8 == pSVar10) {
			return true;
		}
		if (pSVar8 == null) {
			return false;
		}
		if (pSVar10 == null) {
			return false;
		}
		if (pSVar8._stringLength == pSVar10._stringLength) {
			lVar9 = (long)pSVar8._stringLength << 1;
			puVar1 = &pSVar8._firstChar;
			puVar2 = &pSVar10._firstChar;
			if (puVar1 != puVar2) {
				lVar4 = FUN_048f03bc(0,0,lVar9,0);
				uVar5 = FUN_048f03c8(lVar9,0);
				uVar6 = FUN_048f03d4(uVar5,0);
				if (7 < uVar6) {
					lVar9 = FUN_048f03e8(uVar5,8,0);
					while( true ) {
						uVar6 = FUN_048f03d4(lVar9,0);
						uVar7 = FUN_048f03d4(lVar4,0);
						if (uVar6 <= uVar7) {
							return *(long *)((long)puVar1 + lVar9) == *(long *)((long)puVar2 + lVar9);
						}
						uVar6 = FUN_048fe85c(*(undefined8 *)((long)puVar1 + lVar4), *(undefined8 *)((long)puVar2 + lVar4),0);
						if ((uVar6 & 1) != 0) break;
						lVar4 = FUN_048f03e0(lVar4,8,0);
					}
					return false;
				}
				uVar6 = FUN_048f03d4(uVar5,0);
				uVar7 = FUN_048f03d4(lVar4,0);
				if (uVar7 < uVar6) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar4) == *(char *)((long)puVar2 + lVar4);
						if (!bVar3) {
							return bVar3;
						}
						lVar4 = FUN_048f03e0(lVar4,1,0);
						uVar6 = FUN_048f03d4(uVar5,0);
						uVar7 = FUN_048f03d4(lVar4,0);
					} while (uVar7 < uVar6);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}

	internal bool <Handle>b__4(Social.Notice n)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		long lVar4;
		undefined8 uVar5;
		ulong uVar6;
		ulong uVar7;
		System_String_o *pSVar8;
		long lVar9;
		System_String_o *pSVar10;

		if (n.kind != 3) {
			return false;
		}
		pSVar10 = n.id;
		pSVar8 = this.from;
		if (pSVar10 == pSVar8) {
			return true;
		}
		if (pSVar10 != null) {
			if (pSVar8 == null) {
				return false;
			}
			if (pSVar10._stringLength != pSVar8._stringLength) {
				return false;
			}
			lVar9 = (long)pSVar10._stringLength << 1;
			puVar1 = &pSVar10._firstChar;
			puVar2 = &pSVar8._firstChar;
			if (puVar1 != puVar2) {
				lVar4 = FUN_048f03bc(0,0,lVar9,0);
				uVar5 = FUN_048f03c8(lVar9,0);
				uVar6 = FUN_048f03d4(uVar5,0);
				if (7 < uVar6) {
					lVar9 = FUN_048f03e8(uVar5,8,0);
					while( true ) {
						uVar6 = FUN_048f03d4(lVar9,0);
						uVar7 = FUN_048f03d4(lVar4,0);
						if (uVar6 <= uVar7) {
							return *(long *)((long)puVar1 + lVar9) == *(long *)((long)puVar2 + lVar9);
						}
						uVar6 = FUN_048fe85c(*(undefined8 *)((long)puVar1 + lVar4), *(undefined8 *)((long)puVar2 + lVar4),0);
						if ((uVar6 & 1) != 0) break;
						lVar4 = FUN_048f03e0(lVar4,8,0);
					}
					return false;
				}
				uVar6 = FUN_048f03d4(uVar5,0);
				uVar7 = FUN_048f03d4(lVar4,0);
				if (uVar7 < uVar6) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar4) == *(char *)((long)puVar2 + lVar4);
						if (!bVar3) {
							return bVar3;
						}
						lVar4 = FUN_048f03e0(lVar4,1,0);
						uVar6 = FUN_048f03d4(uVar5,0);
						uVar7 = FUN_048f03d4(lVar4,0);
					} while (uVar7 < uVar6);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}

	internal bool <Handle>b__5(Social.Notice n)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		long lVar4;
		undefined8 uVar5;
		ulong uVar6;
		ulong uVar7;
		System_String_o *pSVar8;
		long lVar9;
		System_String_o *pSVar10;

		if (n.kind != 3) {
			return false;
		}
		pSVar10 = n.id;
		pSVar8 = this.from;
		if (pSVar10 == pSVar8) {
			return true;
		}
		if (pSVar10 != null) {
			if (pSVar8 == null) {
				return false;
			}
			if (pSVar10._stringLength != pSVar8._stringLength) {
				return false;
			}
			lVar9 = (long)pSVar10._stringLength << 1;
			puVar1 = &pSVar10._firstChar;
			puVar2 = &pSVar8._firstChar;
			if (puVar1 != puVar2) {
				lVar4 = FUN_048f03bc(0,0,lVar9,0);
				uVar5 = FUN_048f03c8(lVar9,0);
				uVar6 = FUN_048f03d4(uVar5,0);
				if (7 < uVar6) {
					lVar9 = FUN_048f03e8(uVar5,8,0);
					while( true ) {
						uVar6 = FUN_048f03d4(lVar9,0);
						uVar7 = FUN_048f03d4(lVar4,0);
						if (uVar6 <= uVar7) {
							return *(long *)((long)puVar1 + lVar9) == *(long *)((long)puVar2 + lVar9);
						}
						uVar6 = FUN_048fe85c(*(undefined8 *)((long)puVar1 + lVar4), *(undefined8 *)((long)puVar2 + lVar4),0);
						if ((uVar6 & 1) != 0) break;
						lVar4 = FUN_048f03e0(lVar4,8,0);
					}
					return false;
				}
				uVar6 = FUN_048f03d4(uVar5,0);
				uVar7 = FUN_048f03d4(lVar4,0);
				if (uVar7 < uVar6) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar4) == *(char *)((long)puVar2 + lVar4);
						if (!bVar3) {
							return bVar3;
						}
						lVar4 = FUN_048f03e0(lVar4,1,0);
						uVar6 = FUN_048f03d4(uVar5,0);
						uVar7 = FUN_048f03d4(lVar4,0);
					} while (uVar7 < uVar6);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}

	internal bool <Handle>b__6(Social.Person f)
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		long lVar4;
		undefined8 uVar5;
		ulong uVar6;
		ulong uVar7;
		System_String_o *pSVar8;
		long lVar9;
		System_String_o *pSVar10;

		pSVar8 = f.id;
		pSVar10 = this.from;
		if (pSVar8 == pSVar10) {
			return true;
		}
		if (pSVar8 == null) {
			return false;
		}
		if (pSVar10 == null) {
			return false;
		}
		if (pSVar8._stringLength == pSVar10._stringLength) {
			lVar9 = (long)pSVar8._stringLength << 1;
			puVar1 = &pSVar8._firstChar;
			puVar2 = &pSVar10._firstChar;
			if (puVar1 != puVar2) {
				lVar4 = FUN_048f03bc(0,0,lVar9,0);
				uVar5 = FUN_048f03c8(lVar9,0);
				uVar6 = FUN_048f03d4(uVar5,0);
				if (7 < uVar6) {
					lVar9 = FUN_048f03e8(uVar5,8,0);
					while( true ) {
						uVar6 = FUN_048f03d4(lVar9,0);
						uVar7 = FUN_048f03d4(lVar4,0);
						if (uVar6 <= uVar7) {
							return *(long *)((long)puVar1 + lVar9) == *(long *)((long)puVar2 + lVar9);
						}
						uVar6 = FUN_048fe85c(*(undefined8 *)((long)puVar1 + lVar4), *(undefined8 *)((long)puVar2 + lVar4),0);
						if ((uVar6 & 1) != 0) break;
						lVar4 = FUN_048f03e0(lVar4,8,0);
					}
					return false;
				}
				uVar6 = FUN_048f03d4(uVar5,0);
				uVar7 = FUN_048f03d4(lVar4,0);
				if (uVar7 < uVar6) {
					do {
						bVar3 = *(char *)((long)puVar1 + lVar4) == *(char *)((long)puVar2 + lVar4);
						if (!bVar3) {
							return bVar3;
						}
						lVar4 = FUN_048f03e0(lVar4,1,0);
						uVar6 = FUN_048f03d4(uVar5,0);
						uVar7 = FUN_048f03d4(lVar4,0);
					} while (uVar7 < uVar6);
					return bVar3;
				}
			}
			return true;
		}
		return false;
	}
}

// Namespace: 
[CompilerGenerated]
private struct Social.<Send>d__86 : IAsyncStateMachine // TypeDefIndex: 2426
{
	// Fields
	public int <>1__state; // 0x0
	public AsyncVoidMethodBuilder <>t__builder; // 0x8
	public string to; // 0x28
	public Social <>4__this; // 0x30
	public string type; // 0x38
	public string payload; // 0x40
	private TaskAwaiter<bool> <>u__1; // 0x48
	private TaskAwaiter <>u__2; // 0x50

	// Methods

	private void MoveNext()
	{
		uint uVar1;
		bool bVar2;
		SunsetCourt_Social__Send_d__86_o *method_00;
		System_String_o *pSVar3;
		MethodInfo *pMVar4;
		System_Threading_Tasks_Task_TResult__o *__this_00;
		System_String_array *values;
		System_Threading_Tasks_Task_o *__this_01;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_01;
		MethodInfo *in_x2;
		Il2CppImage *pIVar5;
		ulong uVar6;
		int *piVar7;
		SunsetCourt_Social_o *__this_02;
		System_String_o *pSVar8;
		Il2CppClass *pIVar9;
		System_Runtime_CompilerServices_TaskAwaiter_o SStack_40;
		System_Runtime_CompilerServices_TaskAwaiter_bool__o SStack_38;

		method_00 = this;
		uVar1 = this.__1__state;
		__this_02 = this.__4__this;
		SStack_40.m_task = 0x0;
		SStack_38.m_task = 0x0;
		if (1 < uVar1) {
			bVar2 = System_String.IsNullOrEmpty(this.to);
			if (bVar2) goto LAB_0287f810;
			pSVar8 = this.to;
			pSVar3 = SunsetCourt_Social.get_Me();
			in_x2 = 0x0;
			bVar2 = System_String.op_Equality(pSVar8,pSVar3);
			method_00 = (ulong)bVar2;
			if (bVar2) goto LAB_0287f810;
		}
		if (uVar1 == 0) {
			SStack_38.m_task = (this.__u__1).m_task;
			(this.__u__1).m_task = 0x0;
			this.__1__state = -1;
		LAB_0287f4dc:
			bVar2 = System_Runtime_CompilerServices_TaskAwaiter<bool>.GetResult(&SStack_38,null);
			pMVar4 = (ulong)bVar2;
		LAB_0287f610:
			bVar2 = SunsetCourt_Social.VoiceReady(pMVar4);
			if (!bVar2) {
				SunsetCourt_Social.Info(__this_02,"CAN'T REACH THE SERVER: JOIN A LOBBY FIRST",in_x2);
				goto LAB_0287f810;
			}
			pSVar3 = this.to;
			pIVar9 = Unity_Services_Vivox_VivoxService_TypeInfo.interfaceOffsets.interfaceType;
			values = func_0x02614ff8(string___TypeInfo,6);
			values[0] = "CW1|";
			func_0x02614f88();
			values[1] = this.type;
			func_0x02614f88();
			values[2] = "|";
			func_0x02614f88();
			if (*(int *)&SunsetCourt_PlayerProfile_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pSVar8 = SunsetCourt_PlayerProfile.get_Name();
			pSVar8 = SunsetCourt_Social.Clean(pSVar8,method_01);
			values[3] = pSVar8;
			func_0x02614f88();
			values[4] = "|";
			func_0x02614f88();
			values[5] = this.payload;
			func_0x02614f88();
			pSVar8 = System_String.Concat(values);
			pIVar5 = pIVar9.image;
			uVar6 = (ulong)*(ushort *)(pIVar5 + 0x126);
			if (uVar6 != 0) {
				piVar7 = (int *)(*(long *)(pIVar5 + 0x90) + 8);
				do {
					if (*(Unity_Services_Vivox_IVivoxService_c **)(piVar7 + -2) == Unity_Services_Vivox_IVivoxService_TypeInfo) {
						pIVar5 = pIVar5 + (long)(*piVar7 + 0x61) * 0x10 + 0x130;
						goto LAB_0287f7cc;
					}
					uVar6 = uVar6 - 1;
					piVar7 = piVar7 + 4;
				} while (uVar6 != 0);
			}
			pIVar5 = (Il2CppImage *)func_0x0265150c(pIVar9,Unity_Services_Vivox_IVivoxService_TypeInfo,0x61);
		LAB_0287f7cc:
			__this_01 =  (**(code **)pIVar5)(pIVar9,pSVar3,pSVar8,0,*(undefined8 *)(pIVar5 + 8));
			SStack_40 = System_Threading_Tasks_Task.GetAwaiter(__this_01);
			bVar2 = System_Runtime_CompilerServices_TaskAwaiter.get_IsCompleted(&SStack_40);
			if (!bVar2) {
				this.__1__state = 1;
				(this.__u__2).m_task = SStack_40.m_task;
				func_0x02614f88(&this.__u__2,0);
				System_Runtime_CompilerServices_AsyncVoidMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter,_Social_<Send>d__86>(&this.__t__builder,&SStack_40,this,  Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter,_Social_<Send>d__86>__);
				return;
			}
		}
		else {
			if (uVar1 != 1) {
				bVar2 = SunsetCourt_Social.VoiceReady(method_00);
				pMVar4 = (ulong)bVar2;
				if (!bVar2) {
					if (*(int *)&SunsetCourt_VoiceChat_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					if (*(int *)&SunsetCourt_VoiceChat_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					pIVar9 = SunsetCourt_VoiceChat_TypeInfo.interfaceOffsets[1].interfaceType;
					if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
						func_0x02615088(UnityEngine_Object_TypeInfo);
					}
					in_x2 = 0x0;
					bVar2 = UnityEngine_Object.op_Inequality(pIVar9,null);
					pMVar4 = (ulong)bVar2;
					if (bVar2) {
						pMVar4 = extraout_x1;
						if (*(int *)&SunsetCourt_VoiceChat_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
							pMVar4 = extraout_x1_01;
						}
						pIVar9 = SunsetCourt_VoiceChat_TypeInfo.interfaceOffsets[1].interfaceType;
						__this_00 =  SunsetCourt_VoiceChat.EnsureLogin(pIVar9,pMVar4);
						SStack_38.m_task =  System_Threading_Tasks_Task<__Il2CppFullySharedGenericType>.GetAwaiter(__this_00,null);
						bVar2 = System_Runtime_CompilerServices_TaskAwaiter<__Il2CppFullySharedGenericType>.get_IsCompleted(&SStack_38, 0x0);
						if (!bVar2) {
							this.__1__state = 0;
							(this.__u__1).m_task = SStack_38.m_task;
							func_0x02614f88(&this.__u__1,0);
							System_Runtime_CompilerServices_AsyncVoidMethodBuilder.AwaitUnsafeOnCompleted<TaskAwaiter<bool>,_Social_<Send>d__86>(&this.__t__builder,&SStack_38,this,  Method_System_Runtime_CompilerServices_AsyncVoidMethodBuilder_AwaitUnsafeOnCompleted<TaskAwaiter<bool>,_Social_<Send>d__86>__);
							return;
						}
						goto LAB_0287f4dc;
					}
				}
				goto LAB_0287f610;
			}
			SStack_40.m_task = (this.__u__2).m_task;
			(this.__u__2).m_task = 0x0;
			this.__1__state = -1;
		}
		System_Runtime_CompilerServices_TaskAwaiter.GetResult(&SStack_40);
		LAB_0287f810:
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

// Namespace: SunsetCourt
public class Social : MonoBehaviour // TypeDefIndex: 2427
{
	// Fields
	[CompilerGenerated]
	private static Social <I>k__BackingField; // 0x0
	public const int SquadMax = 4;
	public readonly List<Social.Person> Friends; // 0x20
	public readonly List<Social.Notice> Notices; // 0x28
	public readonly HashSet<string> RequestSent; // 0x30
	public readonly HashSet<string> InviteSent; // 0x38
	public readonly Dictionary<string, Social.Presence> Online; // 0x40
	public readonly List<Social.Person> Squad; // 0x48
	[CompilerGenerated]
	private Action Changed; // 0x50
	[CompilerGenerated]
	private static Action<Social.PopupKind, string, string> Popup; // 0x8
	private const string Tag = "CW1|";
	private const string PrefsKey = "Courtwork.Friends";
	private const string AskedKey = "Courtwork.FriendAsks";
	private const string BlockKey = "Courtwork.Blocked";
	private bool hooked; // 0x58
	private int lastLobby; // 0x5C
	private string lastCode; // 0x60
	private float nextPing; // 0x68
	private const int MaxMessage = 1024;
	private const int NoticeMax = 10;
	private const int AskedMax = 64;
	private const float JoinWait = 120;
	private readonly List<string> asked; // 0x70
	private readonly Dictionary<string, float> joining; // 0x78
	private readonly List<Social.Person> rosterTmp; // 0x80
	public readonly HashSet<string> LobbyInviteSent; // 0x88
	public const int BlockMax = 200;
	public readonly List<Social.Blocked> BlockedPlayers; // 0x90
	private readonly HashSet<string> blockedIds; // 0x98
	private readonly Dictionary<string, Social.Flow> flows; // 0xA0

	// Properties
	public static Social I { get; set; }
	public string LeaderId { get; }
	public bool InSquad { get; }
	public bool IsLeader { get; }
	private static string Me { get; }

	// Methods

	[CompilerGenerated]
	public static Social get_I()
	{
		return SunsetCourt_Social_TypeInfo.interfaceOffsets.interfaceType;
	}

	[CompilerGenerated]
	private static void set_I(Social value)
	{
		SunsetCourt_Social_TypeInfo.interfaceOffsets.interfaceType = value;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)SunsetCourt_Social_TypeInfo.interfaceOffsets >> 0xc & 0x3f), ((ulong)SunsetCourt_Social_TypeInfo.interfaceOffsets >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	[RuntimeInitializeOnLoadMethod(4)]
	private static void ResetStatics()
	{
		SunsetCourt_Social_TypeInfo.interfaceOffsets.interfaceType = 0x0;
		if (iRam00000000065d2fc8 != 0) {
			func_0x027089a0(1L << ((ulong)SunsetCourt_Social_TypeInfo.interfaceOffsets >> 0xc & 0x3f), ((ulong)SunsetCourt_Social_TypeInfo.interfaceOffsets >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
		}
		return;
	}

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Boot()
	{
		bool bVar1;
		UnityEngine_Object_o *target;
		Il2CppClass *pIVar2;

		pIVar2 = SunsetCourt_Social_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Inequality(pIVar2,null);
		if (bVar1) {
			return;
		}
		target = func_0x02615454(UnityEngine_GameObject_TypeInfo);
		UnityEngine_GameObject.ctor(target,"Social");
		UnityEngine_Object.DontDestroyOnLoad(target);
		if (target != null) {
			pIVar2 =  UnityEngine_GameObject.AddComponent<__Canon>(target, Method_UnityEngine_GameObject_AddComponent<Social>__);
			SunsetCourt_Social_TypeInfo.interfaceOffsets.interfaceType = pIVar2;
			if (iRam00000000065d2fc8 != 0) {
				func_0x027089a0(1L << ((ulong)SunsetCourt_Social_TypeInfo.interfaceOffsets >> 0xc & 0x3f), ((ulong)SunsetCourt_Social_TypeInfo.interfaceOffsets >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
			}
			return;
		}
		ThrowNullReferenceException();
	}

	public string get_LeaderId()
	{
		System_Collections_Generic_List_Social_Person__o *__this_00;
		System_String_o *pSVar1;
		SunsetCourt_Social_Person_o SVar2;

		__this_00 = this.Squad;
		if (__this_00 != null) {
			if (__this_00._size < 1) {
				pSVar1 = 0x0;
			}
			else {
				SVar2 = System_Collections_Generic_List<Social_Person>.get_Item(__this_00,0,null);
				pSVar1 = SVar2.id;
			}
			return pSVar1;
		}
		ThrowNullReferenceException();
	}

	public bool get_InSquad()
	{
		if (this.Squad != null) {
			return 0 < this.Squad._size;
		}
		ThrowNullReferenceException();
	}

	public bool get_IsLeader()
	{
		ushort *puVar1;
		ushort *puVar2;
		bool bVar3;
		System_String_o *method_00;
		System_String_o *pSVar4;
		long lVar5;
		undefined8 uVar6;
		ulong uVar7;
		ulong uVar8;
		long lVar9;

		if (this.Squad._size < 1) {
			return false;
		}
		method_00 = SunsetCourt_Social.get_LeaderId(this,method);
		pSVar4 = SunsetCourt_Social.get_Me(method_00);
		if (method_00 == pSVar4) {
			return true;
		}
		if (method_00 != null) {
			if (pSVar4 == null) {
				return false;
			}
			if (method_00._stringLength != pSVar4._stringLength) {
				return false;
			}
			lVar9 = (long)method_00._stringLength << 1;
			puVar1 = &method_00._firstChar;
			puVar2 = &pSVar4._firstChar;
			if (puVar1 != puVar2) {
				lVar5 = FUN_048f03bc(0,0,lVar9,0);
				uVar6 = FUN_048f03c8(lVar9,0);
				uVar7 = FUN_048f03d4(uVar6,0);
				if (7 < uVar7) {
					lVar9 = FUN_048f03e8(uVar6,8,0);
					while( true ) {
						uVar7 = FUN_048f03d4(lVar9,0);
						uVar8 = FUN_048f03d4(lVar5,0);
						if (uVar7 <= uVar8) {
							return *(long *)((long)puVar1 + lVar9) == *(long *)((long)puVar2 + lVar9);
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

	[CompilerGenerated]
	public void add_Changed(Action value)
	{
		System_Action_o *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		System_Action_o *pSVar4;
		System_Action_o **ppSVar5;
		System_Action_o *a;

		ppSVar5 = &this.Changed;
		a = *ppSVar5;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			if ((pSVar3 != null) && (pSVar3.klass != System_Action_TypeInfo)) {
				FUN_026156ac(pSVar3);
			}
			pSVar4 = func_0x02708750(a,pSVar3,ppSVar5);
			DataMemoryBarrier(2,3);
			pSVar1 = a;
			if (pSVar4 != a) {
				pSVar1 = pSVar4;
			}
			func_0x026166d0(ppSVar5);
			bVar2 = pSVar1 != a;
			a = pSVar1;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public void remove_Changed(Action value)
	{
		System_Action_o *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		System_Action_o *pSVar4;
		System_Action_o **ppSVar5;
		System_Action_o *source;

		ppSVar5 = &this.Changed;
		source = *ppSVar5;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			if ((pSVar3 != null) && (pSVar3.klass != System_Action_TypeInfo)) {
				FUN_026156ac(pSVar3);
			}
			pSVar4 = func_0x02708750(source,pSVar3,ppSVar5);
			DataMemoryBarrier(2,3);
			pSVar1 = source;
			if (pSVar4 != source) {
				pSVar1 = pSVar4;
			}
			func_0x026166d0(ppSVar5);
			bVar2 = pSVar1 != source;
			source = pSVar1;
		} while (bVar2);
		return;
	}

	[CompilerGenerated]
	public static void add_Popup(Action<Social.PopupKind, string, string> value)
	{
		System_Action_Social_PopupKind__string__string__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Delegate_o *pSVar5;
		System_Delegate_o *a;
		Il2CppRuntimeInterfaceOffsetPair *pIVar6;

		a = *(System_Delegate_o **)&SunsetCourt_Social_TypeInfo.interfaceOffsets.offset;
		do {
			pSVar3 = System_Delegate.Combine(a,value);
			pSVar1 = System_Action<Social_PopupKind,_string,_string>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x0261508c(pSVar3,System_Action<Social_PopupKind,_string,_string>_TypeInfo);
				if (lVar4 == 0) {
					FUN_026156ac(pSVar3,pSVar1);
				}
			}
			pIVar6 = SunsetCourt_Social_TypeInfo.interfaceOffsets;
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

	[CompilerGenerated]
	public static void remove_Popup(Action<Social.PopupKind, string, string> value)
	{
		System_Action_Social_PopupKind__string__string__c *pSVar1;
		bool bVar2;
		System_Delegate_o *pSVar3;
		long lVar4;
		System_Delegate_o *pSVar5;
		System_Delegate_o *source;
		Il2CppRuntimeInterfaceOffsetPair *pIVar6;

		source = *(System_Delegate_o **)&SunsetCourt_Social_TypeInfo.interfaceOffsets.offset;
		do {
			pSVar3 = System_Delegate.Remove(source,value);
			pSVar1 = System_Action<Social_PopupKind,_string,_string>_TypeInfo;
			if (pSVar3 == null) {
				lVar4 = 0;
			}
			else {
				lVar4 = func_0x0261508c(pSVar3,System_Action<Social_PopupKind,_string,_string>_TypeInfo);
				if (lVar4 == 0) {
					FUN_026156ac(pSVar3,pSVar1);
				}
			}
			pIVar6 = SunsetCourt_Social_TypeInfo.interfaceOffsets;
			pSVar5 = func_0x02708750(source,lVar4,&pIVar6.offset);
			DataMemoryBarrier(2,3);
			pSVar3 = source;
			if (pSVar5 != source) {
				pSVar3 = pSVar5;
			}
			func_0x026166d0(&pIVar6.offset);
			bVar2 = pSVar3 != source;
			source = pSVar3;
		} while (bVar2);
		return;
	}

	private static void Pop(Social.PopupKind k, string title, string text)
	{
		long lVar1;

		lVar1 = *(long *)&SunsetCourt_Social_TypeInfo.interfaceOffsets.offset;
		if (lVar1 != 0) {
			(**(code **)(lVar1 + 0x18)) (*(undefined8 *)(lVar1 + 0x40),k,title,text,*(undefined8 *)(lVar1 + 0x28));
		}
		return;
	}

	private static string get_Me()
	{
		bool bVar1;
		Unity_Services_Authentication_IAuthenticationService_o *pUVar2;
		undefined8 *puVar3;
		System_String_o *pSVar4;
		long lVar5;
		ulong uVar6;
		int *piVar7;
		Il2CppClass *x;

		if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		x = SunsetCourt_NetSession_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo);
		}
		bVar1 = UnityEngine_Object.op_Inequality(x,null);
		if (!bVar1) {
			return "";
		}
		if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pUVar2 = Unity_Services_Authentication_AuthenticationService.get_Instance();
		if (pUVar2 == null) {
			return "";
		}
		pUVar2 = Unity_Services_Authentication_AuthenticationService.get_Instance();
		if (pUVar2 != null) {
			lVar5 = *(long *)pUVar2;
			uVar6 = (ulong)*(ushort *)(lVar5 + 0x126);
			if (uVar6 != 0) {
				piVar7 = (int *)(*(long *)(lVar5 + 0x90) + 8);
				do {
					if (*(Unity_Services_Authentication_IAuthenticationService_c **)(piVar7 + -2) == Unity_Services_Authentication_IAuthenticationService_TypeInfo) {
						puVar3 = (undefined8 *)(lVar5 + (long)(*piVar7 + 0x13) * 0x10 + 0x130);
						goto LAB_02859324;
					}
					uVar6 = uVar6 - 1;
					piVar7 = piVar7 + 4;
				} while (uVar6 != 0);
			}
			puVar3 = (undefined8 *) func_0x0265150c(pUVar2,Unity_Services_Authentication_IAuthenticationService_TypeInfo, 0x13);
		LAB_02859324:
			uVar6 = (*(code *)*puVar3)(pUVar2,puVar3[1]);
			if ((uVar6 & 1) == 0) {
				return "";
			}
			pUVar2 = Unity_Services_Authentication_AuthenticationService.get_Instance();
			if (pUVar2 != null) {
				lVar5 = *(long *)pUVar2;
				uVar6 = (ulong)*(ushort *)(lVar5 + 0x126);
				if (uVar6 != 0) {
					piVar7 = (int *)(*(long *)(lVar5 + 0x90) + 8);
					do {
						if (*(Unity_Services_Authentication_IAuthenticationService_c **)(piVar7 + -2) == Unity_Services_Authentication_IAuthenticationService_TypeInfo) {
							puVar3 = (undefined8 *)(lVar5 + (long)(*piVar7 + 0x17) * 0x10 + 0x130);
							goto LAB_028593ac;
						}
						uVar6 = uVar6 - 1;
						piVar7 = piVar7 + 4;
					} while (uVar6 != 0);
				}
				puVar3 = (undefined8 *) func_0x0265150c(pUVar2,Unity_Services_Authentication_IAuthenticationService_TypeInfo, 0x17);
		LAB_028593ac:
				pSVar4 = (*(code *)*puVar3)(pUVar2,puVar3[1]);
				return pSVar4;
			}
		}
		ThrowNullReferenceException();
	}

	private void Awake()
	{
		int length;
		uint uVar1;
		System_String_o *__this_00;
		System_String_array *pSVar2;
		System_String_array *pSVar3;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *pMVar4;
		System_Collections_Generic_List_Social_Blocked__o *pSVar5;
		SunsetCourt_Social_Blocked_array *pSVar6;
		uint uVar7;
		System_String_o *pSStack_88;
		System_String_o *pSStack_80;
		System_String_o *pSStack_78;
		SunsetCourt_Social_Blocked_o aSStack_70 [2];

		SunsetCourt_Social.Load(this,method);
		SunsetCourt_Social.LoadAsked(this,method_00);
		pSVar5 = this.BlockedPlayers;
		pSStack_88 = 0x0;
		pSStack_80 = 0x0;
		pSStack_78 = 0x0;
		if (pSVar5 != null) {
			length = pSVar5._size;
			pSVar5._size = 0;
			pSVar5._version = pSVar5._version + 1;
			if (0 < length) {
				System_Array.Clear(pSVar5._items,0,length);
			}
			__this_00 = UnityEngine_PlayerPrefs.GetString("Courtwork.Blocked","");
			if ((__this_00 != null) && (pSVar2 = System_String.Split(__this_00,0x3b,0), pSVar2 != null)) {
				uVar1 = (uint)pSVar2.Length;
				pMVar4 = extraout_x1;
				if (0 < (int)uVar1) {
					uVar7 = 0;
					do {
						if (uVar1 <= uVar7) goto LAB_02878b78;
						if ((pSVar2[(int)uVar7] == null) || (pSVar3 = System_String.Split(pSVar2[(int)uVar7],0x7e,0), pSVar3 == null)) goto LAB_02878b74;
						pMVar4 = extraout_x1_00;
						if (2 < (int)pSVar3.Length) {
							if (pSVar3[0] == null) goto LAB_02878b74;
							if (pSVar3[0]._stringLength != 0) {
								pSVar5 = this.BlockedPlayers;
								if (pSVar5 == null) goto LAB_02878b74;
								if (pSVar5._size < 200) {
									pSStack_80 = 0x0;
									pSStack_78 = 0x0;
									pSStack_88 = pSVar3[0];
									func_0x02614f88(&pSStack_88);
									if ((pSVar3.Length & 0xfffffffe) == 0) {
		LAB_02878b78:
										ThrowIndexOutOfRangeException();
									}
									pSStack_80 = pSVar3[1];
									func_0x02614f88(&pSStack_80);
									if ((uint)pSVar3.Length < 3) goto LAB_02878b78;
									pSStack_78 = SunsetCourt_Social.SafeName(pSVar3[2],method_01);
									func_0x02614f88(&pSStack_78,pSStack_78);
									pMVar4 = Method_System_Collections_Generic_List<Social_Blocked>_Add__;
									pSVar6 = pSVar5._items;
									pSVar5._version = pSVar5._version + 1;
									if (pSVar6 == null) goto LAB_02878b74;
									uVar1 = pSVar5._size;
									if (uVar1 < (uint)pSVar6.Length) {
										pSVar5._size = uVar1 + 1;
										if ((uint)pSVar6.Length <= uVar1) goto LAB_02878b78;
										pSVar6[(int)uVar1].name = pSStack_78;
										pSVar6[(int)uVar1].alt = pSStack_80;
										pSVar6[(int)uVar1].id = pSStack_88;
										func_0x02614f88(pSVar6.m_Items + (int)uVar1,0);
										pMVar4 = extraout_x1_01;
									}
									else {
										aSStack_70[0].alt = pSStack_80;
										aSStack_70[0].id = pSStack_88;
										aSStack_70[0].name = pSStack_78;
										System_Collections_Generic_List<Social_Blocked>.AddWithResize(pSVar5,aSStack_70, *(MethodInfo_3679E10 **)(*(long *)(pMVar4 + 0x38) + 0x58));
										pMVar4 = extraout_x1_02;
									}
								}
							}
						}
						uVar1 = (uint)pSVar2.Length;
						uVar7 = uVar7 + 1;
					} while ((int)uVar7 < (int)uVar1);
				}
				SunsetCourt_Social.RebuildBlocked(this,pMVar4);
				return;
			}
		}
		LAB_02878b74:
		ThrowNullReferenceException();
	}

	private void OnDestroy()
	{
		bool bVar1;
		System_Action_T__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		Il2CppImage *pIVar2;
		ulong uVar3;
		int *piVar4;
		Il2CppClass *pIVar5;

		if (this.hooked != false) {
			pIVar5 = Unity_Services_Vivox_VivoxService_TypeInfo.interfaceOffsets.interfaceType;
			__this_00 = func_0x02615454(System_Action<VivoxMessage>_TypeInfo);
			System_Action<__Canon>.ctor(__this_00,this,(longlong)Method_SunsetCourt_Social_OnMessage__, 0x0);
			pIVar2 = pIVar5.image;
			uVar3 = (ulong)*(ushort *)(pIVar2 + 0x126);
			if (uVar3 != 0) {
				piVar4 = (int *)(*(long *)(pIVar2 + 0x90) + 8);
				do {
					if (*(Unity_Services_Vivox_IVivoxService_c **)(piVar4 + -2) == Unity_Services_Vivox_IVivoxService_TypeInfo) {
						pIVar2 = pIVar2 + (long)(*piVar4 + 0x25) * 0x10 + 0x130;
						goto LAB_02878c90;
					}
					uVar3 = uVar3 - 1;
					piVar4 = piVar4 + 4;
				} while (uVar3 != 0);
			}
			pIVar2 = (Il2CppImage *)func_0x0265150c(pIVar5,Unity_Services_Vivox_IVivoxService_TypeInfo,0x25);
		LAB_02878c90:
			(**(code **)pIVar2)(pIVar5,__this_00,*(undefined8 *)(pIVar2 + 8));
			this.hooked = false;
			method = extraout_x1_00;
		}
		pIVar5 = SunsetCourt_Social_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar1 = UnityEngine_Object.op_Equality(pIVar5,this);
		if (bVar1) {
			SunsetCourt_Social_TypeInfo.interfaceOffsets.interfaceType = 0x0;
			if (iRam00000000065d2fc8 != 0) {
				func_0x027089a0(1L << ((ulong)SunsetCourt_Social_TypeInfo.interfaceOffsets >> 0xc & 0x3f), ((ulong)SunsetCourt_Social_TypeInfo.interfaceOffsets >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
			}
			return;
		}
		return;
	}

	public bool IsFriend(string id)
	{
		int iVar1;
		Il2CppObject *__this_00;
		System_Predicate_Social_Person__o *__this_01;
		System_Collections_Generic_List_Social_Person__o *pSVar2;

		__this_00 = func_0x02615454(SunsetCourt_Social_<>c__DisplayClass51_0_TypeInfo);
		System_Object.ctor(__this_00);
		if (__this_00 != null) {
			__this_00[1].klass = id;
			func_0x02614f88(__this_00 + 1,id);
			pSVar2 = this.Friends;
			__this_01 =  func_0x02615454(System_Predicate<Social_Person>_TypeInfo);
			System_Predicate<Social_Person>.ctor(__this_01,__this_00, (longlong)Method_SunsetCourt_Social_<>c__DisplayClass51_0_<IsFriend>b__0__, 0x0);
			if (pSVar2 != null) {
				iVar1 = FUN_0377cf70(pSVar2,0,pSVar2._size,__this_01);
				return iVar1 != -1;
			}
		}
		ThrowNullReferenceException();
	}

	public bool InMySquad(string id)
	{
		int iVar1;
		Il2CppObject *__this_00;
		System_Predicate_Social_Person__o *__this_01;
		System_Collections_Generic_List_Social_Person__o *pSVar2;

		__this_00 = func_0x02615454(SunsetCourt_Social_<>c__DisplayClass52_0_TypeInfo);
		System_Object.ctor(__this_00);
		if (__this_00 != null) {
			__this_00[1].klass = id;
			func_0x02614f88(__this_00 + 1,id);
			pSVar2 = this.Squad;
			__this_01 =  func_0x02615454(System_Predicate<Social_Person>_TypeInfo);
			System_Predicate<Social_Person>.ctor(__this_01,__this_00, (longlong)Method_SunsetCourt_Social_<>c__DisplayClass52_0_<InMySquad>b__0__, 0x0);
			if (pSVar2 != null) {
				iVar1 = FUN_0377cf70(pSVar2,0,pSVar2._size,__this_01);
				return iVar1 != -1;
			}
		}
		ThrowNullReferenceException();
	}

	public void SendFriendRequest(string id, string name)
	{
		uint uVar1;
		SunsetCourt_Social___c_c *pSVar2;
		bool bVar3;
		System_String_o *pSVar4;
		System_Collections_Generic_List_string__o *__this_00;
		SunsetCourt_Social_Notice_o *item;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *pMVar5;
		MethodInfo *in_x4;
		SunsetCourt_Social_Notice_array *pSVar6;
		System_Action_o *pSVar7;
		System_String_array *pSVar8;
		System_Collections_Generic_List_Social_Notice__o *pSVar9;
		System_Predicate_T__o *__this_01;
		Il2CppClass *object;
		float fVar10;

		pSVar4 = name;
		bVar3 = System_String.IsNullOrEmpty(id);
		if (!bVar3) {
			bVar3 = SunsetCourt_Social.IsFriend(this,id,pSVar4);
			if (!bVar3) {
				pSVar4 = SunsetCourt_Social.get_Me();
				pMVar5 = 0x0;
				bVar3 = System_String.op_Equality(id,pSVar4);
				if (!bVar3) {
					bVar3 = SunsetCourt_Social.IsBlocked(this,id,pMVar5);
					if (bVar3) {
						pSVar4 = System_String.Concat("UNBLOCK ",name," FIRST");
		LAB_0287918c:
						pSVar9 = this.Notices;
						if (*(int *)&SunsetCourt_Social_<>c_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						__this_01 = *(System_Predicate_T__o **) &SunsetCourt_Social_<>c_TypeInfo.interfaceOffsets.offset;
						if (__this_01 == null) {
							object = SunsetCourt_Social_<>c_TypeInfo.interfaceOffsets.interfaceType;
							__this_01 =  func_0x02615454(System_Predicate<Social_Notice>_TypeInfo);
							System_Predicate<__Canon>.ctor(__this_01,object, (longlong)Method_SunsetCourt_Social_<>c_<Info>b__93_0__, 0x0);
							pSVar2 = SunsetCourt_Social_<>c_TypeInfo;
							*(System_Predicate_T__o **)&SunsetCourt_Social_<>c_TypeInfo.interfaceOffsets.offset = __this_01;
							func_0x02614f88(&pSVar2.interfaceOffsets.offset,__this_01);
						}
						if (pSVar9 != null) {
							System_Collections_Generic_List<__Canon>.RemoveAll(pSVar9,__this_01, 0x0);
							pSVar9 = this.Notices;
							item =  func_0x02615454(SunsetCourt_Social_Notice_TypeInfo);
							System_Object.ctor(item);
							if (item != null) {
								item.text = pSVar4;
								item.kind = 2;
								func_0x02614f88(&item.text,pSVar4);
								fVar10 = UnityEngine_Time.get_unscaledTime();
								item.until = fVar10 + 5.0;
								pMVar5 = Method_System_Collections_Generic_List<Social_Notice>_Add__;
								if (pSVar9 != null) {
									pSVar6 = pSVar9._items;
									pSVar9._version = pSVar9._version + 1;
									if (pSVar6 != null) {
										uVar1 = pSVar9._size;
										if (uVar1 < (uint)pSVar6.Length) {
											pSVar9._size = uVar1 + 1;
											pSVar6[(int)uVar1] = item;
											func_0x02614f88(pSVar6.m_Items + (int)uVar1,item);
										}
										else {
											System_Collections_Generic_List<__Canon>.AddWithResize(pSVar9, item, *(MethodInfo_35D41F4 **)(*(long *)(pMVar5 + 0x38) + 0x58));
										}
										pSVar7 = this.Changed;
										if (pSVar7 != null) {
											(*(code *)pSVar7.invoke_impl)(pSVar7.method_code,pSVar7.method);
											return;
										}
										return;
									}
								}
							}
						}
						ThrowNullReferenceException();
					}
					if (this.RequestSent != null) {
						System_Collections_Generic_HashSet<__Canon>.Add(this.RequestSent, id, Method_System_Collections_Generic_HashSet<string>_Add__);
						if (this.asked != null) {
							System_Collections_Generic_List<__Canon>.Remove(this.asked,id, Method_System_Collections_Generic_List<string>_Remove__);
							while (pMVar5 = Method_System_Collections_Generic_List<string>_Add__, __this_00 = this.asked, __this_00 != null) {
								uVar1 = __this_00._size;
								if ((int)uVar1 < 0x40) {
									pSVar8 = __this_00._items;
									__this_00._version = __this_00._version + 1;
									if (pSVar8 != null) {
										if (uVar1 < (uint)pSVar8.Length) {
											__this_00._size = uVar1 + 1;
											pSVar8[(int)uVar1] = id;
											func_0x02614f88(pSVar8.m_Items + (int)uVar1,id);
											pMVar5 = extraout_x1;
										}
										else {
											System_Collections_Generic_List<__Canon>.AddWithResize(__this_00, id, *(MethodInfo_35D41F4 **)(*(long *)(pMVar5 + 0x38) + 0x58));
											pMVar5 = extraout_x1_00;
										}
										SunsetCourt_Social.SaveAsked(this,pMVar5);
										SunsetCourt_Social.Send(this,id,"FREQ","",in_x4);
										pSVar4 = System_String.Concat("FRIEND REQUEST SENT TO ",name);
										goto LAB_0287918c;
									}
									break;
								}
								System_Collections_Generic_List<__Canon>.RemoveAt(__this_00,0, 0x0);
							}
						}
					}
					ThrowNullReferenceException();
				}
			}
		}
		return;
	}

	public void AcceptFriend(Social.Notice n)
	{
		uint uVar1;
		SunsetCourt_Social___c_c *pSVar2;
		MethodInfo *pMVar3;
		SunsetCourt_Social_Notice_o *item;
		System_String_o *pSVar4;
		MethodInfo *in_x3;
		MethodInfo *in_x4;
		SunsetCourt_Social_Notice_array *pSVar5;
		System_Action_o *pSVar6;
		System_Collections_Generic_List_Social_Notice__o *pSVar7;
		System_Predicate_T__o *__this_00;
		Il2CppClass *object;
		float fVar8;

		if (n != null) {
			SunsetCourt_Social.AddFriend(this,n.id,n.name,in_x3);
			SunsetCourt_Social.Send(this,n.id,"FACC","",in_x4);
			if (this.Notices != null) {
				System_Collections_Generic_List<__Canon>.Remove(this.Notices,n,  Method_System_Collections_Generic_List<Social_Notice>_Remove__);
				pSVar4 = System_String.Concat("YOU AND ",n.name," ARE NOW FRIENDS");
				pSVar7 = this.Notices;
				if (*(int *)&SunsetCourt_Social_<>c_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				__this_00 = *(System_Predicate_T__o **) &SunsetCourt_Social_<>c_TypeInfo.interfaceOffsets.offset;
				if (__this_00 == null) {
					object = SunsetCourt_Social_<>c_TypeInfo.interfaceOffsets.interfaceType;
					__this_00 =  func_0x02615454(System_Predicate<Social_Notice>_TypeInfo);
					System_Predicate<__Canon>.ctor(__this_00,object, (longlong)Method_SunsetCourt_Social_<>c_<Info>b__93_0__,null);
					pSVar2 = SunsetCourt_Social_<>c_TypeInfo;
					*(System_Predicate_T__o **)&SunsetCourt_Social_<>c_TypeInfo.interfaceOffsets.offset = __this_00;
					func_0x02614f88(&pSVar2.interfaceOffsets.offset,__this_00);
				}
				if (pSVar7 != null) {
					System_Collections_Generic_List<__Canon>.RemoveAll(pSVar7,__this_00, 0x0);
					pSVar7 = this.Notices;
					item = func_0x02615454(SunsetCourt_Social_Notice_TypeInfo);
					System_Object.ctor(item);
					if (item != null) {
						item.text = pSVar4;
						item.kind = 2;
						func_0x02614f88(&item.text,pSVar4);
						fVar8 = UnityEngine_Time.get_unscaledTime();
						item.until = fVar8 + 5.0;
						pMVar3 = Method_System_Collections_Generic_List<Social_Notice>_Add__;
						if (pSVar7 != null) {
							pSVar5 = pSVar7._items;
							pSVar7._version = pSVar7._version + 1;
							if (pSVar5 != null) {
								uVar1 = pSVar7._size;
								if (uVar1 < (uint)pSVar5.Length) {
									pSVar7._size = uVar1 + 1;
									pSVar5[(int)uVar1] = item;
									func_0x02614f88(pSVar5.m_Items + (int)uVar1,item);
								}
								else {
									System_Collections_Generic_List<__Canon>.AddWithResize(pSVar7,item, *(MethodInfo_35D41F4 **)(*(long *)(pMVar3 + 0x38) + 0x58));
								}
								pSVar6 = this.Changed;
								if (pSVar6 != null) {
									(*(code *)pSVar6.invoke_impl)(pSVar6.method_code,pSVar6.method);
									return;
								}
								return;
							}
						}
					}
				}
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException();
	}

	public void Decline(Social.Notice n)
	{
		System_String_o **ppSVar1;
		bool bVar2;
		MethodInfo *in_x4;
		System_Action_o *pSVar3;

		bVar2 = false;
		if (this.Notices != null) {
			bVar2 = System_Collections_Generic_List<__Canon>.Remove(this.Notices,n, Method_System_Collections_Generic_List<Social_Notice>_Remove__);
			if (n != null) {
				if (n.kind != 3) {
					ppSVar1 = &"FDEC";
					if (n.kind != 0) {
						ppSVar1 = &"SDEC";
					}
					SunsetCourt_Social.Send(this,n.id,*ppSVar1,"",in_x4);
				}
				pSVar3 = this.Changed;
				if (pSVar3 != null) {
					(*(code *)pSVar3.invoke_impl)(pSVar3.method_code,pSVar3.method);
					return;
				}
				return;
			}
		}
		ThrowNullReferenceException(bVar2);
	}

	public void InviteToLobby(string id, string name)
	{
		uint uVar1;
		SunsetCourt_Social___c_c *pSVar2;
		bool bVar3;
		SunsetCourt_Social_Notice_o *item;
		System_String_o *pSVar4;
		MethodInfo *pMVar5;
		MethodInfo *in_x4;
		SunsetCourt_Social_Notice_array *pSVar6;
		System_Action_o *pSVar7;
		System_Collections_Generic_List_Social_Notice__o *pSVar8;
		System_Predicate_T__o *__this_00;
		Il2CppClass *pIVar9;
		float fVar10;

		if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pIVar9 = SunsetCourt_NetSession_TypeInfo.interfaceOffsets.interfaceType;
		bVar3 = System_String.IsNullOrEmpty(id);
		pSVar4 = "JOIN OR MAKE A CODE FIRST";
		if (!bVar3) {
			pSVar4 = SunsetCourt_Social.get_Me();
			bVar3 = System_String.op_Equality(id,pSVar4);
			pSVar4 = "JOIN OR MAKE A CODE FIRST";
			if (!bVar3) {
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				pMVar5 = 0x0;
				bVar3 = UnityEngine_Object.op_Equality(pIVar9,null);
				pSVar4 = "JOIN OR MAKE A CODE FIRST";
				if (!bVar3) {
					if (pIVar9 == null) {
		LAB_02879b8c:
						ThrowNullReferenceException();
					}
					bVar3 = SunsetCourt_NetSession.get_IsOnline(pIVar9);
					pSVar4 = "JOIN OR MAKE A CODE FIRST";
					if ((bVar3) && (bVar3 = SunsetCourt_NetSession.get_InPrivate(pIVar9), pSVar4 = "JOIN OR MAKE A CODE FIRST", bVar3)) {
						bVar3 = SunsetCourt_Social.IsBlocked(this,id,pMVar5);
						if (bVar3) {
							pSVar4 = System_String.Concat("UNBLOCK ",name," FIRST");
						}
						else {
							if (this.LobbyInviteSent == null) goto LAB_02879b8c;
							System_Collections_Generic_HashSet<__Canon>.Add(this.LobbyInviteSent, id, Method_System_Collections_Generic_HashSet<string>_Add__);
							SunsetCourt_Social.Send(this,id,"PLI",pIVar9.castClass,in_x4);
							pSVar4 = System_String.Concat("INVITED ",name," TO CODE ", pIVar9.castClass);
						}
					}
				}
			}
		}
		pSVar8 = this.Notices;
		if (*(int *)&SunsetCourt_Social_<>c_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		__this_00 = *(System_Predicate_T__o **)&SunsetCourt_Social_<>c_TypeInfo.interfaceOffsets.offset;
		if (__this_00 == null) {
			pIVar9 = SunsetCourt_Social_<>c_TypeInfo.interfaceOffsets.interfaceType;
			__this_00 = func_0x02615454(System_Predicate<Social_Notice>_TypeInfo);
			System_Predicate<__Canon>.ctor(__this_00,pIVar9, (longlong)Method_SunsetCourt_Social_<>c_<Info>b__93_0__,null);
			pSVar2 = SunsetCourt_Social_<>c_TypeInfo;
			*(System_Predicate_T__o **)&SunsetCourt_Social_<>c_TypeInfo.interfaceOffsets.offset = __this_00;
			func_0x02614f88(&pSVar2.interfaceOffsets.offset,__this_00);
		}
		if (pSVar8 != null) {
			System_Collections_Generic_List<__Canon>.RemoveAll(pSVar8,__this_00,null);
			pSVar8 = this.Notices;
			item = func_0x02615454(SunsetCourt_Social_Notice_TypeInfo);
			System_Object.ctor(item);
			if (item != null) {
				item.text = pSVar4;
				item.kind = 2;
				func_0x02614f88(&item.text,pSVar4);
				fVar10 = UnityEngine_Time.get_unscaledTime();
				item.until = fVar10 + 5.0;
				pMVar5 = Method_System_Collections_Generic_List<Social_Notice>_Add__;
				if (pSVar8 != null) {
					pSVar6 = pSVar8._items;
					pSVar8._version = pSVar8._version + 1;
					if (pSVar6 != null) {
						uVar1 = pSVar8._size;
						if (uVar1 < (uint)pSVar6.Length) {
							pSVar8._size = uVar1 + 1;
							pSVar6[(int)uVar1] = item;
							func_0x02614f88(pSVar6.m_Items + (int)uVar1,item);
						}
						else {
							System_Collections_Generic_List<__Canon>.AddWithResize(pSVar8,item, *(MethodInfo_35D41F4 **)(*(long *)(pMVar5 + 0x38) + 0x58));
						}
						pSVar7 = this.Changed;
						if (pSVar7 == null) {
							return;
						}
						(*(code *)pSVar7.invoke_impl)(pSVar7.method_code,pSVar7.method);
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void AcceptLobby(Social.Notice n)
	{
		bool bVar1;
		System_String_o *text;
		System_String_o *method_00;
		System_Action_o *pSVar2;
		Il2CppClass *pIVar3;

		if (this.Notices != null) {
			System_Collections_Generic_List<__Canon>.Remove(this.Notices,n, Method_System_Collections_Generic_List<Social_Notice>_Remove__);
			if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pIVar3 = SunsetCourt_NetSession_TypeInfo.interfaceOffsets.interfaceType;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088(UnityEngine_Object_TypeInfo);
			}
			bVar1 = UnityEngine_Object.op_Inequality(pIVar3,null);
			if (bVar1) {
				if (n == null) goto LAB_02879d60;
				bVar1 = System_String.IsNullOrEmpty(n.code);
				if (!bVar1) {
					if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					pIVar3 = SunsetCourt_NetSession_TypeInfo.interfaceOffsets.interfaceType;
					if (pIVar3 == null) goto LAB_02879d60;
					SunsetCourt_NetSession.JoinCode(pIVar3,n.code,-1,-1);
					method_00 = " IN CODE ";
					text = System_String.Concat("JOINING ",n.name," IN CODE ",n.code);
					SunsetCourt_Social.Info(this,text,method_00);
				}
			}
			pSVar2 = this.Changed;
			if (pSVar2 != null) {
				(*(code *)pSVar2.invoke_impl)(pSVar2.method_code,pSVar2.method);
				return;
			}
			return;
		}
		LAB_02879d60:
		ThrowNullReferenceException();
	}

	public void RemoveFriend(string id)
	{
		Il2CppObject *__this_00;
		System_Predicate_Social_Person__o *__this_01;
		MethodInfo *method_00;
		MethodInfo *in_x4;
		System_Action_o *pSVar1;
		System_Collections_Generic_List_Social_Person__o *__this_02;
		Il2CppObject *pIVar2;

		__this_00 = func_0x02615454(SunsetCourt_Social_<>c__DisplayClass59_0_TypeInfo);
		System_Object.ctor(__this_00);
		if (__this_00 != null) {
			pIVar2 = __this_00 + 1;
			pIVar2.klass = id;
			func_0x02614f88(pIVar2,id);
			__this_02 = this.Friends;
			__this_01 =  func_0x02615454(System_Predicate<Social_Person>_TypeInfo);
			System_Predicate<Social_Person>.ctor(__this_01,__this_00, (longlong)Method_SunsetCourt_Social_<>c__DisplayClass59_0_<RemoveFriend>b__0__, 0x0);
			if (__this_02 != null) {
				System_Collections_Generic_List<Social_Person>.RemoveAll(__this_02,__this_01,null);
				SunsetCourt_Social.Save(this,method_00);
				SunsetCourt_Social.Send(this,pIVar2.klass,"FREM","",in_x4);
				pSVar1 = this.Changed;
				if (pSVar1 != null) {
					(*(code *)pSVar1.invoke_impl)(pSVar1.method_code,pSVar1.method);
					return;
				}
				return;
			}
		}
		ThrowNullReferenceException();
	}

	private void AddFriend(string id, string name)
	{
		uint uVar1;
		SunsetCourt_Social_Person_o item;
		bool bVar2;
		Il2CppObject *__this_00;
		System_Predicate_Social_Person__o *__this_01;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1;
		MethodInfo *pMVar3;
		MethodInfo *method_02;
		SunsetCourt_Social_Person_array *pSVar4;
		System_Action_o *pSVar5;
		Il2CppObject *pIVar6;
		System_Collections_Generic_List_Social_Person__o *pSVar7;
		Il2CppClass *pIStack_50;
		System_String_o *pSStack_48;

		__this_00 = func_0x02615454(SunsetCourt_Social_<>c__DisplayClass60_0_TypeInfo);
		System_Object.ctor(__this_00);
		if (__this_00 != null) {
			pIVar6 = __this_00 + 1;
			pIVar6.klass = id;
			func_0x02614f88(pIVar6,id);
			pSVar7 = this.Friends;
			__this_01 =  func_0x02615454(System_Predicate<Social_Person>_TypeInfo);
			System_Predicate<Social_Person>.ctor(__this_01,__this_00, (longlong)Method_SunsetCourt_Social_<>c__DisplayClass60_0_<AddFriend>b__0__, 0x0);
			if (pSVar7 != null) {
				System_Collections_Generic_List<Social_Person>.RemoveAll(pSVar7,__this_01,null);
				pIStack_50 = pIVar6.klass;
				pSVar7 = this.Friends;
				pSStack_48 = 0x0;
				func_0x02614f88(&pIStack_50);
				pSStack_48 = SunsetCourt_Social.SafeName(name,method_00);
				func_0x02614f88(&pSStack_48,pSStack_48);
				pMVar3 = Method_System_Collections_Generic_List<Social_Person>_Add__;
				if (pSVar7 != null) {
					pSVar4 = pSVar7._items;
					item.name = pSStack_48;
					item.id = pIStack_50;
					pSVar7._version = pSVar7._version + 1;
					if (pSVar4 != null) {
						uVar1 = pSVar7._size;
						if (uVar1 < (uint)pSVar4.Length) {
							pSVar7._size = uVar1 + 1;
							pSVar4[(int)uVar1].id = pIStack_50;
							pSVar4[(int)uVar1].name = pSStack_48;
							func_0x02614f88(pSVar4.m_Items + (int)uVar1,0);
						}
						else {
							System_Collections_Generic_List<Social_Person>.AddWithResize(pSVar7,item,*(MethodInfo_367C370 **)(*(long *)(pMVar3 + 0x38) + 0x58));
						}
						if (this.RequestSent != null) {
							System_Collections_Generic_HashSet<__Canon>.Remove(this.RequestSent, pIVar6.klass,  Method_System_Collections_Generic_HashSet<string>_Remove__);
							if (this.asked != null) {
								method_02 = Method_System_Collections_Generic_List<string>_Remove__;
								bVar2 = System_Collections_Generic_List<__Canon>.Remove(this.asked, pIVar6.klass,  Method_System_Collections_Generic_List<string>_Remove__);
								pMVar3 = method_01;
								if (bVar2) {
									SunsetCourt_Social.SaveAsked(this,method_01);
									pMVar3 = extraout_x1;
								}
								SunsetCourt_Social.Save(this,pMVar3);
								SunsetCourt_Social.Ping(this,pIVar6.klass,method_02);
								pSVar5 = this.Changed;
								if (pSVar5 != null) {
									(*(code *)pSVar5.invoke_impl)(pSVar5.method_code,pSVar5.method);
								}
								return;
							}
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public bool IsBlocked(string id)
	{
		uint uVar1;
		uint uVar2;
		MethodInfo *pMVar3;
		bool bVar4;
		int iVar5;
		System_Collections_Generic_HashSet_string__o *pSVar6;
		MethodInfo **ppMVar7;
		System_InvalidOperationException_o *__this_00;
		System_String_o *message;
		long lVar8;
		System_Int32_array *pSVar9;
		ulonglong uVar10;
		System_Collections_Generic_IEqualityComparer_T__c *pSVar11;
		ulong uVar12;
		int *piVar13;
		System_Collections_Generic_IEqualityComparer_T__o *pSVar14;
		Il2CppObject *pIVar15;
		System_Collections_Generic_HashSet_Slot_T__array *pSVar16;
		int iVar17;

		bVar4 = System_String.IsNullOrEmpty(id);
		pMVar3 = Method_System_Collections_Generic_HashSet<string>_Contains__;
		if (bVar4) {
			return false;
		}
		pSVar6 = this.blockedIds;
		if (pSVar6._buckets != null) {
			iVar5 = FUN_045d6e5c(pSVar6,id, *(undefined8 *) (*(long *)(Method_System_Collections_Generic_HashSet<string>_Contains__ + 0x38) + 0x98));
			pSVar9 = pSVar6._buckets;
			if (pSVar9 == null) {
		LAB_045d2270:
				ThrowNullReferenceException();
			}
			uVar2 = (uint)pSVar9.Length;
			iVar17 = 0;
			if (uVar2 != 0) {
				iVar17 = iVar5 / (int)uVar2;
			}
			uVar1 = iVar5 - iVar17 * uVar2;
			if (uVar2 <= uVar1) {
		LAB_045d2230:
				ThrowIndexOutOfRangeException();
			}
			uVar2 = pSVar9[uVar1] - 1;
			if (-1 < (int)uVar2) {
				pSVar16 = pSVar6._slots;
				if (pSVar16 == null) goto LAB_045d2270;
				uVar10 = pSVar16.Length;
				iVar17 = 0;
				do {
					if ((uint)uVar10 <= uVar2) goto LAB_045d2230;
					if (pSVar16[uVar2].hashCode == iVar5) {
						pSVar14 = pSVar6._comparer;
						if (pSVar14 == null) goto LAB_045d2270;
						pIVar15 = pSVar16[uVar2].value;
						lVar8 = *(long *)(*(long *)(pMVar3 + 0x38) + 0xa0);
						if ((*(ushort *)(lVar8 + 0x12d) & 1) == 0) {
							lVar8 = func_0x02650e4c(lVar8);
						}
						pSVar11 = pSVar14.klass;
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
						ppMVar7 = (MethodInfo **)func_0x0265150c(pSVar14,lVar8,0);
		LAB_045d21d0:
						uVar12 = (*(code *)*ppMVar7)(pSVar14,pIVar15,id,ppMVar7[1]);
						if ((uVar12 & 1) != 0) {
							return true;
						}
						uVar10 = pSVar16.Length;
					}
					if ((int)(uint)uVar10 <= iVar17) {
						func_0x02614fe8(&System_InvalidOperationException_TypeInfo);
						__this_00 = func_0x02615454();
						message = func_0x02614fe8(&"Operations that change non-concurrent collections must have exclusive access. A concurrent update was performed on this collection and corrupted its state. The collection's state is no longer correct.");
						System_InvalidOperationException.ctor(__this_00,message);
						FUN_02615078(__this_00,pMVar3);
					}
					if ((uint)uVar10 <= uVar2) goto LAB_045d2230;
					uVar2 = pSVar16[uVar2].next;
					iVar17 = iVar17 + 1;
				} while (-1 < (int)uVar2);
			}
		}
		return false;
	}

	public static bool Blocks(string id)
	{
		long lVar1;
		uint uVar2;
		uint uVar3;
		MethodInfo *pMVar4;
		bool bVar5;
		int iVar6;
		Il2CppRuntimeInterfaceOffsetPair *pIVar7;
		System_InvalidOperationException_o *this;
		System_String_o *message;
		MethodInfo *extraout_x1;
		long lVar8;
		undefined8 uVar9;
		Il2CppImage *pIVar10;
		ulong uVar11;
		int *piVar12;
		Il2CppClass *pIVar13;
		long lVar14;
		int iVar15;

		pIVar13 = SunsetCourt_Social_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar5 = UnityEngine_Object.op_Inequality(pIVar13,null);
		if (bVar5) {
			pIVar13 = SunsetCourt_Social_TypeInfo.interfaceOffsets.interfaceType;
			if (0 < *(int *)&pIVar13.interfaceOffsets[2].interfaceType) {
				bVar5 = System_String.IsNullOrEmpty(id);
				pMVar4 = Method_System_Collections_Generic_HashSet<string>_Contains__;
				if (bVar5) {
					return false;
				}
				pIVar7 = pIVar13.interfaceOffsets;
				if (pIVar7[1].interfaceType != null) {
					iVar6 = FUN_045d6e5c(pIVar7,id, *(undefined8 *) (*(long *)(Method_System_Collections_Generic_HashSet<string>_Contains__ + 0x38) + 0x98));
					pIVar13 = pIVar7[1].interfaceType;
					if (pIVar13 == null) {
		LAB_045d2270:
						ThrowNullReferenceException();
					}
					uVar2 = *(uint *)&pIVar13.namespaze;
					iVar15 = 0;
					if (uVar2 != 0) {
						iVar15 = iVar6 / (int)uVar2;
					}
					uVar3 = iVar6 - iVar15 * uVar2;
					if (uVar2 <= uVar3) {
		LAB_045d2230:
						ThrowIndexOutOfRangeException();
					}
					uVar2 = *(int *)((long)&(pIVar13.byval_arg).data + (ulong)uVar3 * 4) - 1;
					if (-1 < (int)uVar2) {
						lVar14 = *(long *)&pIVar7[1].offset;
						if (lVar14 == 0) goto LAB_045d2270;
						uVar9 = *(undefined8 *)(lVar14 + 0x18);
						iVar15 = 0;
						do {
							if ((uint)uVar9 <= uVar2) goto LAB_045d2230;
							lVar1 = lVar14 + 0x20 + (ulong)uVar2 * 0x10;
							if (*(int *)(lVar14 + 0x20 + (ulong)uVar2 * 0x10) == iVar6) {
								pIVar13 = pIVar7[3].interfaceType;
								if (pIVar13 == null) goto LAB_045d2270;
								uVar9 = *(undefined8 *)(lVar1 + 8);
								lVar8 = *(long *)(*(long *)(pMVar4 + 0x38) + 0xa0);
								if ((*(ushort *)(lVar8 + 0x12d) & 1) == 0) {
									lVar8 = func_0x02650e4c(lVar8);
								}
								pIVar10 = pIVar13.image;
								uVar11 = (ulong)*(ushort *)(pIVar10 + 0x126);
								if (uVar11 != 0) {
									piVar12 = (int *)(*(long *)(pIVar10 + 0x90) + 8);
									do {
										if (*(long *)(piVar12 + -2) == lVar8) {
											pIVar10 = pIVar10 + (long)*piVar12 * 0x10 + 0x130;
											goto LAB_045d21d0;
										}
										uVar11 = uVar11 - 1;
										piVar12 = piVar12 + 4;
									} while (uVar11 != 0);
								}
								pIVar10 = (Il2CppImage *)func_0x0265150c(pIVar13,lVar8,0);
		LAB_045d21d0:
								uVar11 = (**(code **)pIVar10)(pIVar13,uVar9,id,*(undefined8 *)(pIVar10 + 8));
								if ((uVar11 & 1) != 0) {
									return true;
								}
								uVar9 = *(undefined8 *)(lVar14 + 0x18);
							}
							if ((int)(uint)uVar9 <= iVar15) {
								func_0x02614fe8(&System_InvalidOperationException_TypeInfo);
								this = func_0x02615454();
								message = func_0x02614fe8(&"Operations that change non-concurrent collections must have exclusive access. A concurrent update was performed on this collection and corrupted its state. The collection's state is no longer correct.");
								System_InvalidOperationException.ctor(this,message);
								FUN_02615078(this,pMVar4);
							}
							if ((uint)uVar9 <= uVar2) goto LAB_045d2230;
							uVar2 = *(uint *)(lVar1 + 4);
							iVar15 = iVar15 + 1;
						} while (-1 < (int)uVar2);
					}
				}
				return false;
			}
		}
		return false;
	}

	public static bool Blocks(NetPlayer np)
	{
		long lVar1;
		uint uVar2;
		uint uVar3;
		bool bVar4;
		int iVar5;
		Il2CppRuntimeInterfaceOffsetPair *pIVar6;
		System_String_o *pSVar7;
		System_InvalidOperationException_o *this;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		long lVar8;
		MethodInfo *pMVar9;
		undefined8 uVar10;
		Il2CppImage *pIVar11;
		ulong uVar12;
		int *piVar13;
		ulonglong clientId;
		Il2CppClass *pIVar14;
		long lVar15;
		int iVar16;

		pIVar14 = SunsetCourt_Social_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar4 = UnityEngine_Object.op_Equality(pIVar14,null);
		if (!bVar4) {
			pMVar9 = 0x0;
			bVar4 = UnityEngine_Object.op_Equality(np,null);
			if (!bVar4) {
				pIVar14 = SunsetCourt_Social_TypeInfo.interfaceOffsets.interfaceType;
				if ((pIVar14 != null) && (pIVar14.interfaceOffsets != (Il2CppRuntimeInterfaceOffsetPair *)0x0)) {
					if (*(int *)&pIVar14.interfaceOffsets[2].interfaceType == 0) {
						return false;
					}
					if (np != null) {
						pSVar7 = SunsetCourt_NetPlayer.get_AuthId(np);
						bVar4 = SunsetCourt_Social.IsBlocked(pIVar14,pSVar7,pMVar9);
						if (bVar4) {
							return true;
						}
						pMVar9 = extraout_x1_00;
						clientId._0_4_ = (np._NPic)._data._data509;
						clientId._4_4_ = (np._NPic)._data._data510;
						pIVar14 = SunsetCourt_Social_TypeInfo.interfaceOffsets.interfaceType;
						if (*(int *)&SunsetCourt_ServerLink_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
							pMVar9 = extraout_x1_02;
						}
						pSVar7 = SunsetCourt_ServerLink.UserOf(clientId,pMVar9);
						if (pIVar14 != null) {
							bVar4 = System_String.IsNullOrEmpty(pSVar7);
							pMVar9 = Method_System_Collections_Generic_HashSet<string>_Contains__;
							if (bVar4) {
								return false;
							}
							pIVar6 = pIVar14.interfaceOffsets;
							if (pIVar6[1].interfaceType != null) {
								iVar5 = FUN_045d6e5c(pIVar6,pSVar7, *(undefined8 *) (*(long *)(Method_System_Collections_Generic_HashSet<string>_Contains__ + 0x38) + 0x98));
								pIVar14 = pIVar6[1].interfaceType;
								if (pIVar14 == null) {
		LAB_045d2270:
									ThrowNullReferenceException();
								}
								uVar2 = *(uint *)&pIVar14.namespaze;
								iVar16 = 0;
								if (uVar2 != 0) {
									iVar16 = iVar5 / (int)uVar2;
								}
								uVar3 = iVar5 - iVar16 * uVar2;
								if (uVar2 <= uVar3) {
		LAB_045d2230:
									ThrowIndexOutOfRangeException();
								}
								uVar2 = *(int *)((long)&(pIVar14.byval_arg).data + (ulong)uVar3 * 4) - 1;
								if (-1 < (int)uVar2) {
									lVar15 = *(long *)&pIVar6[1].offset;
									if (lVar15 == 0) goto LAB_045d2270;
									uVar10 = *(undefined8 *)(lVar15 + 0x18);
									iVar16 = 0;
									do {
										if ((uint)uVar10 <= uVar2) goto LAB_045d2230;
										lVar1 = lVar15 + 0x20 + (ulong)uVar2 * 0x10;
										if (*(int *)(lVar15 + 0x20 + (ulong)uVar2 * 0x10) == iVar5) {
											pIVar14 = pIVar6[3].interfaceType;
											if (pIVar14 == null) goto LAB_045d2270;
											uVar10 = *(undefined8 *)(lVar1 + 8);
											lVar8 = *(long *)(*(long *)(pMVar9 + 0x38) + 0xa0);
											if ((*(ushort *)(lVar8 + 0x12d) & 1) == 0) {
												lVar8 = func_0x02650e4c(lVar8);
											}
											pIVar11 = pIVar14.image;
											uVar12 = (ulong)*(ushort *)(pIVar11 + 0x126);
											if (uVar12 != 0) {
												piVar13 = (int *)(*(long *)(pIVar11 + 0x90) + 8);
												do {
													if (*(long *)(piVar13 + -2) == lVar8) {
														pIVar11 = pIVar11 + (long)*piVar13 * 0x10 + 0x130;
														goto LAB_045d21d0;
													}
													uVar12 = uVar12 - 1;
													piVar13 = piVar13 + 4;
												} while (uVar12 != 0);
											}
											pIVar11 = (Il2CppImage *)func_0x0265150c(pIVar14,lVar8,0);
		LAB_045d21d0:
											uVar12 = (**(code **)pIVar11) (pIVar14,uVar10,pSVar7,*(undefined8 *)(pIVar11 + 8));
											if ((uVar12 & 1) != 0) {
												return true;
											}
											uVar10 = *(undefined8 *)(lVar15 + 0x18);
										}
										if ((int)(uint)uVar10 <= iVar16) {
											func_0x02614fe8(&System_InvalidOperationException_TypeInfo);
											this = func_0x02615454();
											pSVar7 = func_0x02614fe8(&"Operations that change non-concurrent collections must have exclusive access. A concurrent update was performed on this collection and corrupted its state. The collection's state is no longer correct.");
											System_InvalidOperationException.ctor(this,pSVar7);
											FUN_02615078(this,pMVar9);
										}
										if ((uint)uVar10 <= uVar2) goto LAB_045d2230;
										uVar2 = *(uint *)(lVar1 + 4);
										iVar16 = iVar16 + 1;
									} while (-1 < (int)uVar2);
								}
							}
							return false;
						}
					}
				}
				ThrowNullReferenceException();
			}
		}
		return false;
	}

	public void Block(string id, string alt, string name)
	{
		uint uVar1;
		bool bVar2;
		int iVar3;
		Il2CppObject *__this_00;
		System_String_o *pSVar4;
		System_Predicate_Social_Blocked__o *__this_01;
		System_Predicate_Social_Person__o *__this_02;
		System_Predicate_T__o *__this_03;
		System_String_o *a;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *extraout_x1_04;
		MethodInfo *extraout_x1_05;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *extraout_x1_06;
		MethodInfo *extraout_x1_07;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *pMVar5;
		SunsetCourt_Social_Blocked_array *pSVar6;
		Il2CppObject *pIVar7;
		System_Collections_Generic_List_Social_Person__o *__this_04;
		System_Collections_Generic_List_Social_Notice__o *__this_05;
		Il2CppClass *a_00;
		System_Collections_Generic_List_Social_Blocked__o *pSVar8;
		Il2CppClass *pIStack_78;
		System_String_o *pSStack_70;
		System_String_o *pSStack_68;
		SunsetCourt_Social_Blocked_o SStack_60;

		pIStack_78 = 0x0;
		pSStack_70 = 0x0;
		pSStack_68 = 0x0;
		__this_00 = func_0x02615454(SunsetCourt_Social_<>c__DisplayClass67_0_TypeInfo);
		System_Object.ctor(__this_00);
		if (__this_00 == null) goto LAB_0287aa84;
		pIVar7 = __this_00 + 1;
		pIVar7.klass = id;
		func_0x02614f88(pIVar7,id);
		bVar2 = System_String.IsNullOrEmpty(pIVar7.klass);
		if (bVar2) {
			return;
		}
		a_00 = pIVar7.klass;
		pSVar4 = SunsetCourt_Social.get_Me();
		bVar2 = System_String.op_Equality(a_00,pSVar4);
		if (bVar2) {
			return;
		}
		if (pIVar7.klass == null) goto LAB_0287aa84;
		iVar3 = System_String.IndexOf(pIVar7.klass,0x7e);
		if (-1 < iVar3) {
			return;
		}
		if (pIVar7.klass == null) goto LAB_0287aa84;
		iVar3 = System_String.IndexOf(pIVar7.klass,0x3b);
		if (-1 < iVar3) {
			return;
		}
		bVar2 = System_String.IsNullOrEmpty(alt);
		pMVar5 = extraout_x1;
		if ((bVar2) || (bVar2 = System_String.op_Equality(alt,pIVar7.klass), pMVar5 = extraout_x1_00, bVar2)) {
		LAB_0287a74c:
			alt = "";
		}
		else {
			pSVar4 = SunsetCourt_Social.get_Me();
			bVar2 = System_String.op_Equality(alt,pSVar4);
			pMVar5 = extraout_x1_01;
			if (bVar2) goto LAB_0287a74c;
			if (alt == null) goto LAB_0287aa84;
			iVar3 = System_String.IndexOf(alt,0x7e);
			pMVar5 = extraout_x1_02;
			if ((-1 < iVar3) || (iVar3 = System_String.IndexOf(alt,0x3b), pMVar5 = extraout_x1_03, -1 < iVar3)) goto LAB_0287a74c;
		}
		pSVar4 = SunsetCourt_Social.SafeName(name,pMVar5);
		pSVar8 = this.BlockedPlayers;
		__this_01 =  func_0x02615454(System_Predicate<Social_Blocked>_TypeInfo);
		System_Predicate<Social_Blocked>.ctor(__this_01,__this_00, (longlong)Method_SunsetCourt_Social_<>c__DisplayClass67_0_<Block>b__0__, 0x0);
		if (pSVar8 != null) {
			System_Collections_Generic_List<Social_Blocked>.RemoveAll(pSVar8,__this_01,null);
			while (pSVar8 = this.BlockedPlayers, pSVar8 != null) {
				if (pSVar8._size < 200) {
					pSStack_70 = 0x0;
					pSStack_68 = 0x0;
					pIStack_78 = pIVar7.klass;
					func_0x02614f88(&pIStack_78);
					pSStack_70 = alt;
					func_0x02614f88(&pSStack_70,alt);
					pSStack_68 = pSVar4;
					func_0x02614f88(&pSStack_68,pSVar4);
					pMVar5 = Method_System_Collections_Generic_List<Social_Blocked>_Add__;
					pSVar6 = pSVar8._items;
					pSVar8._version = pSVar8._version + 1;
					if (pSVar6 == null) break;
					uVar1 = pSVar8._size;
					if (uVar1 < (uint)pSVar6.Length) {
						pSVar8._size = uVar1 + 1;
						pSVar6[(int)uVar1].name = pSStack_68;
						pSVar6[(int)uVar1].alt = pSStack_70;
						pSVar6[(int)uVar1].id = pIStack_78;
						func_0x02614f88(pSVar6.m_Items + (int)uVar1,0);
						pMVar5 = extraout_x1_04;
					}
					else {
						SStack_60.alt = pSStack_70;
						SStack_60.id = pIStack_78;
						SStack_60.name = pSStack_68;
						System_Collections_Generic_List<Social_Blocked>.AddWithResize(pSVar8,&SStack_60,*(MethodInfo_3679E10 **)(*(long *)(pMVar5 + 0x38) + 0x58));
						pMVar5 = extraout_x1_05;
					}
					SunsetCourt_Social.RebuildBlocked(this,pMVar5);
					SunsetCourt_Social.SaveBlocked(this,method_00);
					__this_04 = this.Friends;
					__this_02 =  func_0x02615454(System_Predicate<Social_Person>_TypeInfo);
					System_Predicate<Social_Person>.ctor(__this_02,__this_00, (longlong)Method_SunsetCourt_Social_<>c__DisplayClass67_0_<Block>b__1__, 0x0);
					if (__this_04 == null) break;
					iVar3 = System_Collections_Generic_List<Social_Person>.RemoveAll(__this_04,__this_02,null);
					if (0 < iVar3) {
						SunsetCourt_Social.Save(this,method_01);
					}
					if (this.RequestSent == null) break;
					System_Collections_Generic_HashSet<__Canon>.Remove(this.RequestSent, pIVar7.klass, Method_System_Collections_Generic_HashSet<string>_Remove__);
					if (this.asked == null) break;
					bVar2 = System_Collections_Generic_List<__Canon>.Remove(this.asked, pIVar7.klass,  Method_System_Collections_Generic_List<string>_Remove__);
					if (bVar2) {
						SunsetCourt_Social.SaveAsked(this,method_02);
					}
					if (this.InviteSent == null) break;
					System_Collections_Generic_HashSet<__Canon>.Remove(this.InviteSent, pIVar7.klass, Method_System_Collections_Generic_HashSet<string>_Remove__);
					if (this.LobbyInviteSent == null) break;
					System_Collections_Generic_HashSet<__Canon>.Remove(this.LobbyInviteSent, pIVar7.klass, Method_System_Collections_Generic_HashSet<string>_Remove__);
					if (this.joining == null) break;
					System_Collections_Generic_Dictionary<__Canon,_float>.Remove(this.joining, pIVar7.klass,  Method_System_Collections_Generic_Dictionary<string,_float>_Remove__);
					if (this.Online == null) break;
					System_Collections_Generic_Dictionary<__Canon,___Canon>.Remove(this.Online, __this_00[1].klass,  Method_System_Collections_Generic_Dictionary<string,_Social_Presence>_Remove__);
					__this_05 = this.Notices;
					__this_03 =  func_0x02615454(System_Predicate<Social_Notice>_TypeInfo);
					System_Predicate<__Canon>.ctor(__this_03,__this_00, (longlong)Method_SunsetCourt_Social_<>c__DisplayClass67_0_<Block>b__2__, 0x0);
					if (__this_05 == null) break;
					method_05 = 0x0;
					System_Collections_Generic_List<__Canon>.RemoveAll(__this_05,__this_03, 0x0);
					bVar2 = SunsetCourt_Social.get_IsLeader(this,method_03);
					pMVar5 = extraout_x1_06;
					if ((bVar2) && (bVar2 = SunsetCourt_Social.InMySquad(this,pIVar7.klass,method_05), pMVar5 = extraout_x1_07, bVar2)) {
						SunsetCourt_Social.Kick(this,pIVar7.klass,method_05);
					}
					else {
						if (this.Squad == null) break;
						if (0 < this.Squad._size) {
							a = SunsetCourt_Social.get_LeaderId(this,pMVar5);
							bVar2 = System_String.op_Equality(a,pIVar7.klass);
							if (bVar2) {
								SunsetCourt_Social.LeaveSquad(this,method_04);
							}
						}
					}
					pMVar5 = 0x0;
					pSVar4 = System_String.Concat("BLOCKED ",pSVar4);
					SunsetCourt_Social.Info(this,pSVar4,pMVar5);
					return;
				}
				System_Collections_Generic_List<Social_Blocked>.RemoveAt(pSVar8,0,null);
			}
		}
		LAB_0287aa84:
		ThrowNullReferenceException();
	}

	public void Unblock(string id)
	{
		uint uVar1;
		SunsetCourt_Social___c_c *pSVar2;
		MethodInfo *pMVar3;
		System_String_o *pSVar4;
		int iVar5;
		SunsetCourt_Social_Notice_o *item;
		Il2CppObject *__this_00;
		System_Predicate_Social_Blocked__o *__this_01;
		MethodInfo *method_00;
		MethodInfo *method_01;
		SunsetCourt_Social_Notice_array *pSVar6;
		System_Action_o *pSVar7;
		System_Collections_Generic_List_Social_Blocked__o *__this_02;
		System_Collections_Generic_List_Social_Notice__o *pSVar8;
		System_Predicate_T__o *__this_03;
		Il2CppClass *object;
		float fVar9;

		__this_00 = func_0x02615454(SunsetCourt_Social_<>c__DisplayClass68_0_TypeInfo);
		System_Object.ctor(__this_00);
		if (__this_00 != null) {
			__this_00[1].klass = id;
			func_0x02614f88(__this_00 + 1,id);
			__this_02 = this.BlockedPlayers;
			__this_01 =  func_0x02615454(System_Predicate<Social_Blocked>_TypeInfo);
			System_Predicate<Social_Blocked>.ctor(__this_01,__this_00, (longlong)Method_SunsetCourt_Social_<>c__DisplayClass68_0_<Unblock>b__0__, 0x0);
			if (__this_02 != null) {
				iVar5 = System_Collections_Generic_List<Social_Blocked>.RemoveAll(__this_02,__this_01,null);
				if (iVar5 == 0) {
					return;
				}
				SunsetCourt_Social.RebuildBlocked(this,method_00);
				SunsetCourt_Social.SaveBlocked(this,method_01);
				pSVar4 = "UNBLOCKED";
				pSVar8 = this.Notices;
				if (*(int *)&SunsetCourt_Social_<>c_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				__this_03 = *(System_Predicate_T__o **) &SunsetCourt_Social_<>c_TypeInfo.interfaceOffsets.offset;
				if (__this_03 == null) {
					object = SunsetCourt_Social_<>c_TypeInfo.interfaceOffsets.interfaceType;
					__this_03 =  func_0x02615454(System_Predicate<Social_Notice>_TypeInfo);
					System_Predicate<__Canon>.ctor(__this_03,object, (longlong)Method_SunsetCourt_Social_<>c_<Info>b__93_0__,null);
					pSVar2 = SunsetCourt_Social_<>c_TypeInfo;
					*(System_Predicate_T__o **)&SunsetCourt_Social_<>c_TypeInfo.interfaceOffsets.offset = __this_03;
					func_0x02614f88(&pSVar2.interfaceOffsets.offset,__this_03);
				}
				if (pSVar8 != null) {
					System_Collections_Generic_List<__Canon>.RemoveAll(pSVar8,__this_03, 0x0);
					pSVar8 = this.Notices;
					item = func_0x02615454(SunsetCourt_Social_Notice_TypeInfo);
					System_Object.ctor(item);
					if (item != null) {
						item.text = pSVar4;
						item.kind = 2;
						func_0x02614f88(&item.text,pSVar4);
						fVar9 = UnityEngine_Time.get_unscaledTime();
						item.until = fVar9 + 5.0;
						pMVar3 = Method_System_Collections_Generic_List<Social_Notice>_Add__;
						if (pSVar8 != null) {
							pSVar6 = pSVar8._items;
							pSVar8._version = pSVar8._version + 1;
							if (pSVar6 != null) {
								uVar1 = pSVar8._size;
								if (uVar1 < (uint)pSVar6.Length) {
									pSVar8._size = uVar1 + 1;
									pSVar6[(int)uVar1] = item;
									func_0x02614f88(pSVar6.m_Items + (int)uVar1,item);
								}
								else {
									System_Collections_Generic_List<__Canon>.AddWithResize(pSVar8,item, *(MethodInfo_35D41F4 **)(*(long *)(pMVar3 + 0x38) + 0x58));
								}
								pSVar7 = this.Changed;
								if (pSVar7 != null) {
									(*(code *)pSVar7.invoke_impl)(pSVar7.method_code,pSVar7.method);
									return;
								}
								return;
							}
						}
					}
				}
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException();
	}

	private void RebuildBlocked()
	{
		undefined8 value;
		bool bVar1;
		undefined1 auStack_78 [8];
		undefined8 uStack_70;
		char cStack_68;
		undefined7 uStack_67;
		System_String_o *pSStack_60;
		Il2CppObject *pIStack_58;
		undefined1 auStack_50 [32];
		Il2CppObject *pIStack_30;

		if (this.blockedIds != null) {
			System_Collections_Generic_HashSet<__Il2CppFullySharedGenericType>.Clear(this.blockedIds, 0x0);
			if (this.BlockedPlayers != null) {
				System_Collections_Generic_List<Social_Blocked>.GetEnumerator(auStack_78, this.BlockedPlayers,null);
				auStack_50._8_8_ = uStack_70;
				auStack_50._16_8_ = CONCAT71(uStack_67,cStack_68);
				uStack_70._0_4_ = 0;
				uStack_70._4_4_ = 0;
				auStack_50._0_8_ = auStack_78;
				auStack_50._24_8_ = pSStack_60;
				pIStack_30 = pIStack_58;
				cStack_68 = '\0';
				auStack_78 = (undefined1  [8])auStack_50;
				while( true ) {
					bVar1 = System_Collections_Generic_List_Enumerator<Social_Blocked>.MoveNext(auStack_50, 0x0);
					value = auStack_50._24_8_;
					if (!bVar1) {
						System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_78, 0x0);
						if (cStack_68 == '\0') {
							return;
						}
						FUN_0264fc44();
					}
					if (this.blockedIds == null) break;
					System_Collections_Generic_HashSet<__Canon>.Add(this.blockedIds, auStack_50._16_8_, Method_System_Collections_Generic_HashSet<string>_Add__);
					bVar1 = System_String.IsNullOrEmpty(value);
					if (!bVar1) {
						System_Collections_Generic_HashSet<__Canon>.Add(this.blockedIds, value, Method_System_Collections_Generic_HashSet<string>_Add__);
					}
				}
				ThrowNullReferenceException();
			}
		}
		ThrowNullReferenceException();
	}

	public void InviteToSquad(string id, string name)
	{
		uint uVar1;
		SunsetCourt_Social___c_c *pSVar2;
		bool bVar3;
		byte bVar4;
		SunsetCourt_Social_Notice_o *item;
		System_String_o *pSVar5;
		MethodInfo *method_00;
		MethodInfo *pMVar6;
		MethodInfo *in_x4;
		SunsetCourt_Social_Notice_array *pSVar7;
		System_Action_o *pSVar8;
		System_String_o **ppSVar9;
		System_Collections_Generic_List_Social_Notice__o *pSVar10;
		System_Predicate_T__o *__this_00;
		System_Collections_Generic_List_Social_Person__o *pSVar11;
		Il2CppClass *object;
		float fVar12;
		System_String_o *pSStack_40;
		System_String_o *pSStack_38;

		pSStack_40 = 0x0;
		pSStack_38 = 0x0;
		bVar3 = System_String.IsNullOrEmpty(id);
		if (bVar3) {
			return;
		}
		pSVar5 = SunsetCourt_Social.get_Me();
		pMVar6 = 0x0;
		bVar3 = System_String.op_Equality(id,pSVar5);
		if (bVar3) {
			return;
		}
		bVar3 = SunsetCourt_Social.InMySquad(this,id,pMVar6);
		if (bVar3) {
			return;
		}
		bVar3 = SunsetCourt_Social.IsBlocked(this,id,pMVar6);
		if (bVar3) {
			pSVar5 = System_String.Concat("UNBLOCK ",name," FIRST");
			goto code_r0x02879224;
		}
		pSVar11 = this.Squad;
		if (pSVar11 == null) goto LAB_0287b714;
		bVar4 = 0;
		if (pSVar11._size < 1) {
		LAB_0287b604:
			if (pSVar11._size < 4) {
				if (pSVar11._size < 1) {
					pSStack_38 = 0x0;
					pSStack_40 = SunsetCourt_Social.get_Me((ulong)bVar4);
					func_0x02614f88(&pSStack_40,pSStack_40);
					if (*(int *)&SunsetCourt_PlayerProfile_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					pSStack_38 = SunsetCourt_PlayerProfile.get_Name();
					func_0x02614f88(&pSStack_38,pSStack_38);
					func_0x02888e7c(pSVar11,pSStack_40,pSStack_38, Method_System_Collections_Generic_List<Social_Person>_Add__);
				}
				if (this.InviteSent != null) {
					System_Collections_Generic_HashSet<__Canon>.Add(this.InviteSent, id, Method_System_Collections_Generic_HashSet<string>_Add__);
					SunsetCourt_Social.Send(this,id,"SINV","",in_x4);
					pMVar6 = 0x0;
					pSVar5 = System_String.Concat("SQUAD INVITE SENT TO ",name);
					SunsetCourt_Social.Info(this,pSVar5,pMVar6);
					return;
				}
		LAB_0287b714:
				ThrowNullReferenceException();
			}
			ppSVar9 = &"YOUR SQUAD IS FULL";
		}
		else {
			bVar3 = SunsetCourt_Social.get_IsLeader(this,method_00);
			if (bVar3) {
				pSVar11 = this.Squad;
				bVar4 = 1;
				if (pSVar11 == null) goto LAB_0287b714;
				goto LAB_0287b604;
			}
			ppSVar9 = &"ONLY THE SQUAD LEADER CAN INVITE";
		}
		pSVar5 = *ppSVar9;
		code_r0x02879224:
		pSVar10 = this.Notices;
		if (*(int *)&SunsetCourt_Social_<>c_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		__this_00 = *(System_Predicate_T__o **)&SunsetCourt_Social_<>c_TypeInfo.interfaceOffsets.offset;
		if (__this_00 == null) {
			object = SunsetCourt_Social_<>c_TypeInfo.interfaceOffsets.interfaceType;
			__this_00 = func_0x02615454(System_Predicate<Social_Notice>_TypeInfo);
			System_Predicate<__Canon>.ctor(__this_00,object, (longlong)Method_SunsetCourt_Social_<>c_<Info>b__93_0__,null);
			pSVar2 = SunsetCourt_Social_<>c_TypeInfo;
			*(System_Predicate_T__o **)&SunsetCourt_Social_<>c_TypeInfo.interfaceOffsets.offset = __this_00;
			func_0x02614f88(&pSVar2.interfaceOffsets.offset,__this_00);
		}
		if (pSVar10 != null) {
			System_Collections_Generic_List<__Canon>.RemoveAll(pSVar10,__this_00,null);
			pSVar10 = this.Notices;
			item = func_0x02615454(SunsetCourt_Social_Notice_TypeInfo);
			System_Object.ctor(item);
			if (item != null) {
				item.text = pSVar5;
				item.kind = 2;
				func_0x02614f88(&item.text,pSVar5);
				fVar12 = UnityEngine_Time.get_unscaledTime();
				item.until = fVar12 + 5.0;
				pMVar6 = Method_System_Collections_Generic_List<Social_Notice>_Add__;
				if (pSVar10 != null) {
					pSVar7 = pSVar10._items;
					pSVar10._version = pSVar10._version + 1;
					if (pSVar7 != null) {
						uVar1 = pSVar10._size;
						if (uVar1 < (uint)pSVar7.Length) {
							pSVar10._size = uVar1 + 1;
							pSVar7[(int)uVar1] = item;
							func_0x02614f88(pSVar7.m_Items + (int)uVar1,item);
						}
						else {
							System_Collections_Generic_List<__Canon>.AddWithResize(pSVar10,item, *(MethodInfo_35D41F4 **)(*(long *)(pMVar6 + 0x38) + 0x58));
						}
						pSVar8 = this.Changed;
						if (pSVar8 == null) {
							return;
						}
						(*(code *)pSVar8.invoke_impl)(pSVar8.method_code,pSVar8.method);
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	public void AcceptSquad(Social.Notice n)
	{
		uint uVar1;
		SunsetCourt_Social___c_c *pSVar2;
		MethodInfo *pMVar3;
		bool bVar4;
		SunsetCourt_Social_Notice_o *item;
		System_String_o *pSVar5;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *in_x4;
		SunsetCourt_Social_Notice_array *pSVar6;
		System_Action_o *pSVar7;
		System_Collections_Generic_List_Social_Notice__o *pSVar8;
		System_Collections_Generic_Dictionary_string__float__o *__this_00;
		System_Predicate_T__o *__this_01;
		Il2CppClass *object;
		float fVar9;

		if (this.Notices != null) {
			System_Collections_Generic_List<__Canon>.Remove(this.Notices,n, Method_System_Collections_Generic_List<Social_Notice>_Remove__);
			if (this.Squad != null) {
				if (0 < this.Squad._size) {
					pSVar5 = SunsetCourt_Social.get_LeaderId(this,method_00);
					if (n == null) goto LAB_0287b898;
					bVar4 = System_String.op_Inequality(pSVar5,n.id);
					if (bVar4) {
						SunsetCourt_Social.LeaveSquad(this,method_01);
					}
				}
				if ((this.joining != null) && (System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Clear(this.joining, 0x0), n != null)) {
					bVar4 = System_String.IsNullOrEmpty(n.id);
					if (!bVar4) {
						__this_00 = this.joining;
						pSVar5 = n.id;
						fVar9 = UnityEngine_Time.get_unscaledTime();
						if (__this_00 == null) goto LAB_0287b898;
						System_Collections_Generic_Dictionary<__Canon,_float>.set_Item(__this_00, pSVar5,fVar9 + 120.0,  Method_System_Collections_Generic_Dictionary<string,_float>_set_Item__);
					}
					SunsetCourt_Social.Send(this,n.id,"SACC","",in_x4);
					pSVar5 = System_String.Concat("JOINING ",n.name,"'S SQUAD");
					pSVar8 = this.Notices;
					if (*(int *)&SunsetCourt_Social_<>c_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					__this_01 = *(System_Predicate_T__o **) &SunsetCourt_Social_<>c_TypeInfo.interfaceOffsets.offset;
					if (__this_01 == null) {
						object = SunsetCourt_Social_<>c_TypeInfo.interfaceOffsets.interfaceType;
						__this_01 =  func_0x02615454(System_Predicate<Social_Notice>_TypeInfo);
						System_Predicate<__Canon>.ctor(__this_01,object, (longlong)Method_SunsetCourt_Social_<>c_<Info>b__93_0__, 0x0);
						pSVar2 = SunsetCourt_Social_<>c_TypeInfo;
						*(System_Predicate_T__o **)&SunsetCourt_Social_<>c_TypeInfo.interfaceOffsets.offset = __this_01;
						func_0x02614f88(&pSVar2.interfaceOffsets.offset,__this_01);
					}
					if (pSVar8 != null) {
						System_Collections_Generic_List<__Canon>.RemoveAll(pSVar8,__this_01, 0x0);
						pSVar8 = this.Notices;
						item = func_0x02615454(SunsetCourt_Social_Notice_TypeInfo);
						System_Object.ctor(item);
						if (item != null) {
							item.text = pSVar5;
							item.kind = 2;
							func_0x02614f88(&item.text,pSVar5);
							fVar9 = UnityEngine_Time.get_unscaledTime();
							item.until = fVar9 + 5.0;
							pMVar3 = Method_System_Collections_Generic_List<Social_Notice>_Add__;
							if (pSVar8 != null) {
								pSVar6 = pSVar8._items;
								pSVar8._version = pSVar8._version + 1;
								if (pSVar6 != null) {
									uVar1 = pSVar8._size;
									if (uVar1 < (uint)pSVar6.Length) {
										pSVar8._size = uVar1 + 1;
										pSVar6[(int)uVar1] = item;
										func_0x02614f88(pSVar6.m_Items + (int)uVar1,item);
									}
									else {
										System_Collections_Generic_List<__Canon>.AddWithResize(pSVar8,item,*(MethodInfo_35D41F4 **)(*(long *)(pMVar3 + 0x38) + 0x58));
									}
									pSVar7 = this.Changed;
									if (pSVar7 != null) {
										(*(code *)pSVar7.invoke_impl)(pSVar7.method_code,pSVar7.method);
										return;
									}
									return;
								}
							}
						}
					}
					ThrowNullReferenceException();
				}
			}
		}
		LAB_0287b898:
		ThrowNullReferenceException();
	}

	public void LeaveSquad()
	{
		System_String_o **ppSVar1;
		uint length;
		System_Object_array *to;
		bool bVar2;
		System_Collections_Generic_List_Social_Person__o *pSVar3;
		System_String_o *pSVar4;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *in_x4;
		System_String_o *type;
		undefined1 auStack_80 [8];
		void *pvStack_78;
		char cStack_70;
		undefined7 uStack_6f;
		int iStack_68;
		int iStack_64;
		System_Collections_Generic_List_T__c *pSStack_60;
		void *pvStack_58;
		System_Object_array *pSStack_50;
		int iStack_48;
		int iStack_44;

		pvStack_58 = (void *)0x0;
		pSStack_60 = 0x0;
		iStack_48 = 0;
		iStack_44 = 0;
		pSStack_50 = 0x0;
		if (this.Squad != null) {
			if (this.Squad._size < 1) {
				return;
			}
			bVar2 = SunsetCourt_Social.get_IsLeader(this,method);
			if (bVar2) {
				pSVar3 = this.Squad;
				if ((pSVar3 == null) || (pSVar3 =  System_Collections_Generic_List<Social_Person>.GetRange(pSVar3,1,pSVar3._size + -1,  Method_System_Collections_Generic_List<Social_Person>_GetRange__), pSVar3 == null)) goto LAB_0287b2f8;
				System_Collections_Generic_List<Social_Person>.GetEnumerator(auStack_80,pSVar3, 0x0);
				pSStack_50 = CONCAT71(uStack_6f,cStack_70);
				pvStack_58 = pvStack_78;
				pSStack_60 = auStack_80;
				iStack_48 = iStack_68;
				iStack_44 = iStack_64;
				pvStack_78 = (void *)0x0;
				cStack_70 = '\0';
				auStack_80 = (undefined1  [8])&stack0xffffffffffffffa0;
				while (bVar2 = System_Collections_Generic_List_Enumerator<Social_Person>.MoveNext( &stack0xffffffffffffffa0,null), to = pSStack_50, bVar2) {
					ppSVar1 = &"SROS";
					if (pSVar3._size < 2) {
						ppSVar1 = &"SEND";
					}
					type = *ppSVar1;
					pSVar4 = "";
					if (1 < pSVar3._size) {
						pSVar4 = SunsetCourt_Social.Roster(pSVar3,method_01);
					}
					SunsetCourt_Social.Send(this,to,type,pSVar4,in_x4);
				}
				System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_80, 0x0);
				if (cStack_70 != '\0') {
					FUN_0264fc44();
				}
			}
			else {
				pSVar4 = SunsetCourt_Social.get_LeaderId(this,method_00);
				SunsetCourt_Social.Send(this,pSVar4,"SLEV","",in_x4);
			}
			pSVar3 = this.Squad;
			if (pSVar3 != null) {
				length = pSVar3._size;
				method_02 = (ulong)length;
				pSVar3._size = 0;
				pSVar3._version = pSVar3._version + 1;
				if (0 < (int)length) {
					System_Array.Clear(pSVar3._items,0,length);
				}
				if (this.InviteSent != null) {
					System_Collections_Generic_HashSet<__Il2CppFullySharedGenericType>.Clear(this.InviteSent, 0x0);
					SunsetCourt_Social.Info(this,"YOU LEFT THE SQUAD",method_02);
					return;
				}
			}
		}
		LAB_0287b2f8:
		ThrowNullReferenceException();
	}

	public void Kick(string id)
	{
		bool bVar1;
		Il2CppObject *pIVar2;
		System_String_o *pSVar3;
		System_Predicate_Social_Person__o *__this_00;
		System_String_o *b;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_01;
		MethodInfo *in_x4;
		System_Action_o *pSVar4;
		Il2CppObject *pIVar5;
		Il2CppClass *a;
		System_Collections_Generic_List_Social_Person__o *pSVar6;
		System_Collections_Generic_List_Enumerator_T__o SStack_50;
		undefined8 uStack_38;

		pIVar2 = func_0x02615454(SunsetCourt_Social_<>c__DisplayClass73_0_TypeInfo);
		System_Object.ctor(pIVar2);
		if (pIVar2 == null) {
		LAB_0287b0e0:
			ThrowNullReferenceException();
		}
		pIVar5 = pIVar2 + 1;
		pIVar5.klass = id;
		func_0x02614f88(pIVar5,id);
		bVar1 = SunsetCourt_Social.get_IsLeader(this,method_00);
		if (bVar1) {
			a = pIVar5.klass;
			pSVar3 = SunsetCourt_Social.get_Me(0x1);
			bVar1 = System_String.op_Equality(a,pSVar3);
			if (!bVar1) {
				pSVar6 = this.Squad;
				__this_00 =  func_0x02615454(System_Predicate<Social_Person>_TypeInfo);
				System_Predicate<Social_Person>.ctor(__this_00,pIVar2, (longlong)Method_SunsetCourt_Social_<>c__DisplayClass73_0_<Kick>b__0__, 0x0);
				if (pSVar6 == null) goto LAB_0287b0e0;
				System_Collections_Generic_List<Social_Person>.RemoveAll(pSVar6,__this_00,null);
				SunsetCourt_Social.Send(this,pIVar5.klass,"SKIK","",in_x4);
				method_01 = extraout_x1;
				pSVar6 = this.Squad;
				SStack_50._index = 0;
				SStack_50._version = 0;
				SStack_50._list = 0x0;
				uStack_38 = 0;
				SStack_50._current = 0x0;
				if (pSVar6 != null) {
					if (pSVar6._size < 2) {
						if (pSVar6._size == 1) {
							SunsetCourt_Social.get_IsLeader(this,method_01);
						}
						pSVar4 = this.Changed;
						if (pSVar4 != null) {
							(*(code *)pSVar4.invoke_impl)(pSVar4.method_code,pSVar4.method);
							return;
						}
					}
					else {
						pSVar3 = SunsetCourt_Social.Roster(pSVar6,method_01);
						if (this.Squad == null) goto LAB_0287bc18;
						System_Collections_Generic_List<Social_Person>.GetEnumerator(&SStack_50,this.Squad,null);
						while( true ) {
							bVar1 = System_Collections_Generic_List_Enumerator<Social_Person>.MoveNext(&SStack_50,null);
							pIVar2 = SStack_50._current;
							if (!bVar1) break;
							b = SunsetCourt_Social.get_Me((ulong)bVar1);
							bVar1 = System_String.op_Inequality(pIVar2,b);
							if (bVar1) {
								SunsetCourt_Social.Send(this,pIVar2,"SROS",pSVar3,in_x4);
							}
						}
						System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(&SStack_50,null);
						pSVar4 = this.Changed;
						if (pSVar4 != null) {
							(*(code *)pSVar4.invoke_impl)(pSVar4.method_code,pSVar4.method);
						}
					}
					return;
				}
		LAB_0287bc18:
				ThrowNullReferenceException();
			}
		}
		return;
	}

	public void MakeLeader(string id)
	{
		bool bVar1;
		int index;
		System_String_o *payload;
		System_String_o *b;
		Il2CppObject *pIVar2;
		System_Predicate_Social_Person__o *__this_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_02;
		System_Action_o *pSVar3;
		System_Collections_Generic_List_Social_Person__o *pSVar4;
		SunsetCourt_Social_Person_o item;
		System_Collections_Generic_List_Enumerator_T__o SStack_50;
		undefined8 uStack_38;

		pIVar2 = func_0x02615454(SunsetCourt_Social_<>c__DisplayClass74_0_TypeInfo);
		System_Object.ctor(pIVar2);
		if (pIVar2 != null) {
			pIVar2[1].klass = id;
			func_0x02614f88(pIVar2 + 1,id);
			bVar1 = SunsetCourt_Social.get_IsLeader(this,method_01);
			if (!bVar1) {
				return;
			}
			pSVar4 = this.Squad;
			__this_00 =  func_0x02615454(System_Predicate<Social_Person>_TypeInfo);
			System_Predicate<Social_Person>.ctor(__this_00,pIVar2, (longlong)Method_SunsetCourt_Social_<>c__DisplayClass74_0_<MakeLeader>b__0__, 0x0);
			if (pSVar4 != null) {
				index = System_Collections_Generic_List<Social_Person>.FindIndex(pSVar4,__this_00,null);
				if (index < 1) {
					return;
				}
				if (this.Squad != null) {
					item = System_Collections_Generic_List<Social_Person>.get_Item(this.Squad,index,null);
					if (this.Squad != null) {
						System_Collections_Generic_List<Social_Person>.RemoveAt(this.Squad,index,null);
						if (this.Squad != null) {
							method_02 = Method_System_Collections_Generic_List<Social_Person>_Insert__;
							System_Collections_Generic_List<Social_Person>.Insert(this.Squad,0,item,  Method_System_Collections_Generic_List<Social_Person>_Insert__);
							method_00 = extraout_x1_00;
							pSVar4 = this.Squad;
							SStack_50._index = 0;
							SStack_50._version = 0;
							SStack_50._list = 0x0;
							uStack_38 = 0;
							SStack_50._current = 0x0;
							if (pSVar4 == null) {
		LAB_0287bc18:
								ThrowNullReferenceException();
							}
							if (pSVar4._size < 2) {
								if (pSVar4._size == 1) {
									SunsetCourt_Social.get_IsLeader(this,method_00);
								}
								pSVar3 = this.Changed;
								if (pSVar3 != null) {
									(*(code *)pSVar3.invoke_impl)(pSVar3.method_code,pSVar3.method);
									return;
								}
							}
							else {
								payload = SunsetCourt_Social.Roster(pSVar4,method_00);
								if (this.Squad == null) goto LAB_0287bc18;
								System_Collections_Generic_List<Social_Person>.GetEnumerator(&SStack_50,this.Squad,null);
								while( true ) {
									bVar1 = System_Collections_Generic_List_Enumerator<Social_Person>.MoveNext(&SStack_50,null);
									pIVar2 = SStack_50._current;
									if (!bVar1) break;
									b = SunsetCourt_Social.get_Me((ulong)bVar1);
									bVar1 = System_String.op_Inequality(pIVar2,b);
									if (bVar1) {
										SunsetCourt_Social.Send(this,pIVar2,"SROS",payload, method_02);
									}
								}
								System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(&SStack_50,null);
								pSVar3 = this.Changed;
								if (pSVar3 != null) {
									(*(code *)pSVar3.invoke_impl)(pSVar3.method_code,pSVar3.method);
								}
							}
							return;
						}
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private void BroadcastRoster()
	{
		Il2CppObject *a;
		bool bVar1;
		System_Collections_Generic_List_Social_Person__o *list;
		System_String_o *payload;
		System_String_o *b;
		MethodInfo *extraout_x1;
		MethodInfo *in_x4;
		System_Action_o *pSVar2;
		System_Collections_Generic_List_Enumerator_T__o SStack_50;
		undefined8 uStack_38;

		list = this.Squad;
		SStack_50._index = 0;
		SStack_50._version = 0;
		SStack_50._list = 0x0;
		uStack_38 = 0;
		SStack_50._current = 0x0;
		if (list != null) {
			if (list._size < 2) {
				if (list._size == 1) {
					SunsetCourt_Social.get_IsLeader(this,method);
				}
				pSVar2 = this.Changed;
				if (pSVar2 != null) {
					(*(code *)pSVar2.invoke_impl)(pSVar2.method_code,pSVar2.method);
					return;
				}
			}
			else {
				payload = SunsetCourt_Social.Roster(list,method);
				if (this.Squad == null) goto LAB_0287bc18;
				System_Collections_Generic_List<Social_Person>.GetEnumerator(&SStack_50,this.Squad,null);
				while( true ) {
					bVar1 = System_Collections_Generic_List_Enumerator<Social_Person>.MoveNext(&SStack_50,null);
					a = SStack_50._current;
					if (!bVar1) break;
					b = SunsetCourt_Social.get_Me((ulong)bVar1);
					bVar1 = System_String.op_Inequality(a,b);
					if (bVar1) {
						SunsetCourt_Social.Send(this,a,"SROS",payload,in_x4);
					}
				}
				System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(&SStack_50,null);
				pSVar2 = this.Changed;
				if (pSVar2 != null) {
					(*(code *)pSVar2.invoke_impl)(pSVar2.method_code,pSVar2.method);
				}
			}
			return;
		}
		LAB_0287bc18:
		ThrowNullReferenceException();
	}

	private static string Roster(List<Social.Person> list)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		System_Collections_Generic_List_T__o *this;
		System_String_o *pSVar4;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		System_Object_array *pSVar5;
		undefined1 auStack_70 [8];
		undefined8 uStack_68;
		char cStack_60;
		undefined7 uStack_5f;
		System_String_o *pSStack_58;
		undefined1 auStack_50 [16];
		System_Object_array *pSStack_40;
		System_String_o *pSStack_38;

		this =  func_0x02615454(System_Collections_Generic_List<string>_TypeInfo,method);
		System_Collections_Generic_List<__Canon>.ctor(this,Method_System_Collections_Generic_List<string>__ctor__);
		System_Collections_Generic_List<Social_Person>.GetEnumerator(auStack_70,list, 0x0);
		auStack_50._8_8_ = uStack_68;
		pSStack_40 = CONCAT71(uStack_5f,cStack_60);
		uStack_68._0_4_ = 0;
		uStack_68._4_4_ = 0;
		cStack_60 = '\0';
		auStack_50._0_8_ = auStack_70;
		pSStack_38 = pSStack_58;
		auStack_70 = (undefined1  [8])auStack_50;
		while( true ) {
			bVar3 = System_Collections_Generic_List_Enumerator<Social_Person>.MoveNext(auStack_50, 0x0);
			pSVar5 = pSStack_40;
			if (!bVar3) {
				System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_70, 0x0);
				if (cStack_60 == '\0') {
					pSVar4 = System_String.Join(",", this);
					return pSVar4;
				}
				FUN_0264fc44();
			}
			pSVar4 = SunsetCourt_Social.Clean(pSStack_38,method_00);
			pSVar4 = System_String.Concat(pSVar5,"~",pSVar4);
			pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
			if (this == null) break;
			pSVar5 = this._items;
			this._version = this._version + 1;
			if (pSVar5 == null) break;
			uVar1 = this._size;
			if (uVar1 < (uint)pSVar5.Length) {
				this._size = uVar1 + 1;
				pSVar5[(int)uVar1] = pSVar4;
				func_0x02614f88();
			}
			else {
				System_Collections_Generic_List<__Canon>.AddWithResize(this,pSVar4, *(MethodInfo_35D41F4 **)(*(long *)(pMVar2 + 0x38) + 0x58));
			}
		}
		ThrowNullReferenceException();
	}

	private bool ApplyRoster(string payload, string from, bool fresh)
	{
		MethodInfo *pMVar1;
		bool bVar2;
		uint uVar3;
		System_String_array *pSVar4;
		System_String_array *b;
		System_String_array *method_00;
		System_String_array *extraout_x0;
		MethodInfo *method_01;
		System_Collections_Generic_List_Social_Person__o *pSVar5;
		SunsetCourt_Social_Person_array *pSVar6;
		bool bVar7;
		byte bVar8;
		System_String_o *pSVar9;
		int iVar10;
		uint uVar11;
		SunsetCourt_Social_Person_o SVar12;
		System_String_array *pSStack_70;
		System_String_o *pSStack_68;

		pSVar5 = this.rosterTmp;
		pSStack_70 = 0x0;
		pSStack_68 = 0x0;
		if (pSVar5 != null) {
			iVar10 = pSVar5._size;
			pSVar5._size = 0;
			pSVar5._version = pSVar5._version + 1;
			if (0 < iVar10) {
				System_Array.Clear(pSVar5._items,0,iVar10);
			}
			if ((payload != null) && (pSVar4 = System_String.Split(payload,0x2c,0), pSVar4 != null)) {
				uVar3 = (uint)pSVar4.Length;
				method_00 = pSVar4;
				if (0 < (int)uVar3) {
					uVar11 = 0;
					do {
						if (uVar3 <= uVar11) {
		LAB_0287c29c:
							ThrowIndexOutOfRangeException();
						}
						pSVar9 = pSVar4[(int)uVar11];
						if (pSVar9 == null) goto LAB_0287c1a0;
						uVar3 = System_String.IndexOf(pSVar9,0x7e);
						method_00 = (ulong)uVar3;
						if (0xffffff7f < uVar3 - 0x81) {
							if (this.rosterTmp == null) goto LAB_0287c1a0;
							if (this.rosterTmp._size < 4) {
								b = System_String.Substring(pSVar9,0,uVar3);
								pSVar5 = this.rosterTmp;
								if (pSVar5 == null) goto LAB_0287c1a0;
								bVar8 = 0;
								iVar10 = 0;
								method_00 = b;
								while (iVar10 < pSVar5._size) {
									SVar12 = System_Collections_Generic_List<Social_Person>.get_Item(pSVar5,iVar10,null);
									bVar2 = System_String.op_Equality(SVar12.id,b);
									method_00 = (ulong)bVar2;
									pSVar5 = this.rosterTmp;
									bVar8 = bVar2 | bVar8;
									iVar10 = iVar10 + 1;
									if (pSVar5 == null) goto LAB_0287c1a0;
								}
								if (bVar8 == 0) {
									pSStack_68 = 0x0;
									pSStack_70 = b;
									func_0x02614f88(&pSStack_70,b);
									pSVar9 = System_String.Substring(pSVar9,uVar3 + 1);
									pSStack_68 = SunsetCourt_Social.SafeName(pSVar9,method_01);
									func_0x02614f88(&pSStack_68,pSStack_68);
									pMVar1 = Method_System_Collections_Generic_List<Social_Person>_Add__;
									SVar12.name = pSStack_68;
									SVar12.id = pSStack_70;
									pSVar6 = pSVar5._items;
									pSVar5._version = pSVar5._version + 1;
									if (pSVar6 == null) goto LAB_0287c1a0;
									uVar3 = pSVar5._size;
									if (uVar3 < (uint)pSVar6.Length) {
										pSVar5._size = uVar3 + 1;
										if ((uint)pSVar6.Length <= uVar3) goto LAB_0287c29c;
										pSVar6[(int)uVar3].id = pSStack_70;
										pSVar6[(int)uVar3].name = pSStack_68;
										method_00 = func_0x02614f88(pSVar6.m_Items + (int)uVar3,0);
									}
									else {
										System_Collections_Generic_List<Social_Person>.AddWithResize(pSVar5,SVar12,*(MethodInfo_367C370 **)(*(long *)(pMVar1 + 0x38) + 0x58));
										method_00 = extraout_x0;
									}
								}
							}
						}
						uVar3 = (uint)pSVar4.Length;
						uVar11 = uVar11 + 1;
					} while ((int)uVar11 < (int)uVar3);
				}
				pSVar9 = SunsetCourt_Social.get_Me(method_00);
				pSVar5 = this.rosterTmp;
				if (pSVar5 != null) {
					bVar8 = 0;
					iVar10 = 0;
					do {
						if (pSVar5._size <= iVar10) {
							if (fresh) {
								if (bVar8 != 0) {
									SVar12 = System_Collections_Generic_List<Social_Person>.get_Item(pSVar5,0,null);
									bVar2 = System_String.op_Inequality(SVar12.id,from);
									if (!bVar2) goto LAB_0287c1f8;
									pSVar5 = this.rosterTmp;
									if (pSVar5 == null) break;
								}
								iVar10 = pSVar5._size;
								bVar7 = false;
								bVar2 = false;
								pSVar5._size = 0;
								pSVar5._version = pSVar5._version + 1;
							}
							else {
		LAB_0287c1f8:
								pSVar5 = this.Squad;
								if (pSVar5 == null) break;
								iVar10 = pSVar5._size;
								pSVar5._size = 0;
								pSVar5._version = pSVar5._version + 1;
								if (0 < iVar10) {
									System_Array.Clear(pSVar5._items,0,iVar10);
								}
								if (bVar8 != 0) {
									if (this.Squad == null) break;
									System_Collections_Generic_List<Social_Person>.AddRange(this.Squad, this.rosterTmp,  Method_System_Collections_Generic_List<Social_Person>_AddRange__);
								}
								pSVar5 = this.rosterTmp;
								if (pSVar5 == null) break;
								iVar10 = pSVar5._size;
								bVar7 = true;
								bVar2 = true;
								pSVar5._size = 0;
								pSVar5._version = pSVar5._version + 1;
							}
							if (0 < iVar10) {
								System_Array.Clear(pSVar5._items,0,iVar10);
								bVar2 = bVar7;
							}
							return bVar2;
						}
						SVar12 = System_Collections_Generic_List<Social_Person>.get_Item(pSVar5,iVar10,null);
						bVar2 = System_String.op_Equality(SVar12.id,pSVar9);
						pSVar5 = this.rosterTmp;
						bVar8 = bVar2 | bVar8;
						iVar10 = iVar10 + 1;
					} while (pSVar5 != null);
				}
			}
		}
		LAB_0287c1a0:
		ThrowNullReferenceException();
	}

	public static void TestPopup(int kind, string name)
	{
		System_String_o *pSVar1;
		System_String_o *pSVar2;
		long lVar3;
		System_String_o **ppSVar4;
		ulong uVar5;
		System_String_o **ppSVar6;

		uVar5 = (ulong)(uint)kind;
		if ((uint)kind < 3) {
			ppSVar4 = *(System_String_o ***)(&UNK_05c39f18 + uVar5 * 8);
			ppSVar6 = *(System_String_o ***)(&UNK_05c39f30 + (ulong)(uint)kind * 8);
		}
		else {
			uVar5 = 3;
			ppSVar6 = &"REMOVED FROM SQUAD";
			ppSVar4 = &" KICKED YOU FROM THE SQUAD";
		}
		pSVar1 = System_String.Concat(name,*ppSVar4);
		pSVar2 = *ppSVar6;
		lVar3 = *(long *)&SunsetCourt_Social_TypeInfo.interfaceOffsets.offset;
		if (lVar3 != 0) {
			(**(code **)(lVar3 + 0x18)) (*(undefined8 *)(lVar3 + 0x40),uVar5,pSVar2,pSVar1,*(undefined8 *)(lVar3 + 0x28));
		}
		return;
	}

	public Social.Presence StatusOf(string id)
	{
		bool bVar1;
		SunsetCourt_Social_Presence_o *pSStack_28;

		pSStack_28 = 0x0;
		if (this.Online != null) {
			bVar1 = System_Collections_Generic_Dictionary<__Canon,___Canon>.TryGetValue(this.Online, id,(System___Canon_o **)&pSStack_28,  Method_System_Collections_Generic_Dictionary<string,_Social_Presence>_TryGetValue__);
			if (!bVar1) {
				pSStack_28 = 0x0;
			}
			return pSStack_28;
		}
		ThrowNullReferenceException();
	}

	private void Ping(string id)
	{
		bool bVar1;
		System___Canon_o *pSVar2;
		MethodInfo *in_x4;
		System_Collections_Generic_Dictionary_string__Social_Presence__o *__this_00;
		float fVar3;
		System___Canon_o *pSStack_28;

		pSStack_28 = 0x0;
		if (this.Online != null) {
			bVar1 = System_Collections_Generic_Dictionary<__Canon,___Canon>.TryGetValue(this.Online, id,&pSStack_28,  Method_System_Collections_Generic_Dictionary<string,_Social_Presence>_TryGetValue__);
			if (!bVar1) {
				__this_00 = this.Online;
				pSVar2 = func_0x02615454(SunsetCourt_Social_Presence_TypeInfo);
				*(undefined4 *)&pSVar2.field_0x14 = 0xffffffff;
				*(undefined8 *)&pSVar2[1].field_0x10 = 0xc479c000c479c000;
				System_Object.ctor(pSVar2);
				pSStack_28 = pSVar2;
				if (__this_00 == null) goto LAB_0287a2d8;
				System_Collections_Generic_Dictionary<__Canon,___Canon>.set_Item(__this_00, id,pSVar2,  Method_System_Collections_Generic_Dictionary<string,_Social_Presence>_set_Item__);
			}
			pSVar2 = pSStack_28;
			fVar3 = UnityEngine_Time.get_unscaledTime();
			if (pSVar2 != null) {
				*(float *)&pSVar2[1].field_0x14 = fVar3;
				SunsetCourt_Social.Send(this,id,"PING","",in_x4);
				return;
			}
		}
		LAB_0287a2d8:
		ThrowNullReferenceException();
	}

	private string Where()
	{
		Il2CppClass **ppIVar1;
		bool bVar2;
		System_String_array *values;
		System_String_o *pSVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *method_00;
		Il2CppClass *__this_00;
		int iStack_24;

		if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_NetSession_TypeInfo,method);
			method = extraout_x1_00;
		}
		if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_NetSession_TypeInfo,method);
			method = extraout_x1_02;
		}
		__this_00 = SunsetCourt_NetSession_TypeInfo.interfaceOffsets.interfaceType;
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar2 = UnityEngine_Object.op_Equality(__this_00,null);
		if (bVar2) {
			return "-1||OFFLINE";
		}
		if (__this_00 != null) {
			bVar2 = SunsetCourt_NetSession.get_IsOnline(__this_00);
			if (!bVar2) {
				return "-1||OFFLINE";
			}
			values = func_0x02614ff8(string___TypeInfo,5);
			iStack_24 = *(int *)&__this_00.element_class;
			pSVar3 = System_Int32.ToString((int)&iStack_24);
			if (values != null) {
				if ((int)values.Length != 0) {
					values[0] = pSVar3;
					func_0x02614f88(values.m_Items,pSVar3);
					if ((values.Length & 0xfffffffe) != 0) {
						values[1] = "|";
						func_0x02614f88(values.m_Items + 1);
						bVar2 = SunsetCourt_NetSession.get_InPrivate(__this_00);
						if (2 < (uint)values.Length) {
							ppIVar1 = &__this_00.castClass;
							if (!bVar2) {
								ppIVar1 = (Il2CppClass **)&"";
							}
							values[2] = *ppIVar1;
							func_0x02614f88(values.m_Items + 2);
							if ((values.Length & 0xfffffffc) != 0) {
								values[3] = "|";
								func_0x02614f88(values.m_Items + 3);
								pSVar3 = SunsetCourt_Social.Clean((__this_00.this_arg).data,method_00);
								if (4 < (uint)values.Length) {
									values[4] = pSVar3;
									func_0x02614f88();
									pSVar3 = System_String.Concat(values);
									return pSVar3;
								}
							}
						}
					}
				}
				ThrowIndexOutOfRangeException();
			}
		}
		ThrowNullReferenceException();
	}

	public bool JoinFriend(string id)
	{
		bool bVar1;
		SunsetCourt_Social_Presence_o *pSVar2;
		MethodInfo *method_00;
		Il2CppClass *pIVar3;

		pSVar2 = SunsetCourt_Social.StatusOf(this,id,method);
		if (pSVar2 == null) {
			return false;
		}
		if (pSVar2.online != false) {
			if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			pIVar3 = SunsetCourt_NetSession_TypeInfo.interfaceOffsets.interfaceType;
			if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
				func_0x02615088(UnityEngine_Object_TypeInfo);
			}
			method_00 = 0x0;
			bVar1 = UnityEngine_Object.op_Equality(pIVar3,null);
			if (!bVar1) {
				bVar1 = System_String.IsNullOrEmpty(pSVar2.code);
				if (bVar1) {
					if (pSVar2.lobby < 0) {
						if (pSVar2.lobby != -3) {
							return false;
						}
						SunsetCourt_Social.Info(this,"THEY'RE IN AN INVITE-ONLY PRIVATE LOBBY",method_00);
						return false;
					}
					if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					pIVar3 = SunsetCourt_NetSession_TypeInfo.interfaceOffsets.interfaceType;
					if (pIVar3 == null) {
		LAB_0287c824:
						ThrowNullReferenceException();
					}
					SunsetCourt_NetSession.JoinLobby(pIVar3,pSVar2.lobby);
				}
				else {
					if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					pIVar3 = SunsetCourt_NetSession_TypeInfo.interfaceOffsets.interfaceType;
					if (pIVar3 == null) goto LAB_0287c824;
					SunsetCourt_NetSession.JoinCode(pIVar3,pSVar2.code,-1,-1);
				}
				return true;
			}
		}
		return false;
	}

	public bool CanJoin(string id)
	{
		bool bVar1;
		SunsetCourt_Social_Presence_o *pSVar2;

		pSVar2 = SunsetCourt_Social.StatusOf(this,id,method);
		if (pSVar2 == null) {
			bVar1 = false;
		}
		else {
			bVar1 = false;
			if (pSVar2.online != false) {
				if (pSVar2.lobby < 0) {
					bVar1 = System_String.IsNullOrEmpty(pSVar2.code);
					bVar1 = !bVar1;
				}
				else {
					bVar1 = true;
				}
			}
		}
		return bVar1;
	}

	private void Update()
	{
		Il2CppClass **ppIVar1;
		System_Object_array *a;
		bool bVar2;
		bool bVar3;
		SunsetCourt_Social_o *method_00;
		System_Action_T__o *__this_00;
		System___Canon_o *pSVar4;
		System_Collections_Generic_List_Social_Person__o *__this_01;
		System_String_o *pSVar5;
		System_String_o *pSVar6;
		MethodInfo *method_01;
		MethodInfo *in_x2;
		MethodInfo *in_x4;
		Il2CppImage *pIVar7;
		System_Action_o *pSVar8;
		ulong uVar9;
		int *piVar10;
		int iVar11;
		int index;
		Il2CppClass *pIVar12;
		float fVar13;
		undefined1 auStack_c8 [8];
		void *pvStack_c0;
		char cStack_b8;
		undefined7 uStack_b7;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSStack_b0;
		void *pvStack_a8;
		undefined1 auStack_a0 [48];
		System_Collections_Generic_List_T__c *pSStack_70;
		void *pvStack_68;
		System_Object_array *pSStack_60;
		System_Collections_Generic_Dictionary_Entry_TKey__TValue__array *pSStack_58;
		int iStack_44;

		method_00 = this;
		auStack_a0._32_8_ = (void *)0x0;
		iStack_44 = 0;
		auStack_a0._8_8_ = (void *)0x0;
		auStack_a0._0_8_ = 0x0;
		auStack_a0._24_8_ = 0x0;
		auStack_a0._16_8_ = 0x0;
		pvStack_68 = (void *)0x0;
		pSStack_70 = 0x0;
		pSStack_58 = 0x0;
		pSStack_60 = 0x0;
		if ((this.hooked == false) && (bVar2 = SunsetCourt_Social.VoiceReady(method_00), bVar2)) {
			pIVar12 = Unity_Services_Vivox_VivoxService_TypeInfo.interfaceOffsets.interfaceType;
			__this_00 = func_0x02615454(System_Action<VivoxMessage>_TypeInfo);
			System_Action<__Canon>.ctor(__this_00,this,(longlong)Method_SunsetCourt_Social_OnMessage__, 0x0);
			pIVar7 = pIVar12.image;
			uVar9 = (ulong)*(ushort *)(pIVar7 + 0x126);
			if (uVar9 != 0) {
				piVar10 = (int *)(*(long *)(pIVar7 + 0x90) + 8);
				do {
					if (*(Unity_Services_Vivox_IVivoxService_c **)(piVar10 + -2) == Unity_Services_Vivox_IVivoxService_TypeInfo) {
						pIVar7 = pIVar7 + (long)(*piVar10 + 0x24) * 0x10 + 0x130;
						goto LAB_0287c9ec;
					}
					uVar9 = uVar9 - 1;
					piVar10 = piVar10 + 4;
				} while (uVar9 != 0);
			}
			pIVar7 = (Il2CppImage *) func_0x0265150c(pIVar12,Unity_Services_Vivox_IVivoxService_TypeInfo,0x24);
		LAB_0287c9ec:
			in_x2 = *(MethodInfo **)(pIVar7 + 8);
			(**(code **)pIVar7)(pIVar12,__this_00);
			this.hooked = true;
		}
		fVar13 = UnityEngine_Time.get_unscaledTime();
		if (this.Notices != null) {
			index = this.Notices._size + -1;
			if (-1 < index) {
				bVar2 = false;
				do {
					while( true ) {
						iVar11 = index + -1;
						if (this.Notices == null) goto LAB_0287ce20;
						in_x2 = 0x0;
						pSVar4 = System_Collections_Generic_List<__Canon>.get_Item(this.Notices,index, 0x0);
						if (pSVar4 == null) goto LAB_0287ce20;
						if (0.0 < *(float *)&pSVar4[2].monitor) break;
		LAB_0287ca74:
						bVar3 = index < 1;
						index = iVar11;
						if (bVar3) {
							if (!bVar2) goto LAB_0287cac8;
							goto LAB_0287cab0;
						}
					}
					if (this.Notices == null) goto LAB_0287ce20;
					in_x2 = 0x0;
					pSVar4 = System_Collections_Generic_List<__Canon>.get_Item(this.Notices,index, 0x0);
					if (pSVar4 == null) goto LAB_0287ce20;
					if (fVar13 <= *(float *)&pSVar4[2].monitor) goto LAB_0287ca74;
					if (this.Notices == null) goto LAB_0287ce20;
					in_x2 = 0x0;
					System_Collections_Generic_List<__Canon>.RemoveAt(this.Notices,index, 0x0);
					bVar2 = true;
					index = iVar11;
				} while (iVar11 != -1);
		LAB_0287cab0:
				pSVar8 = this.Changed;
				if (pSVar8 != null) {
					(*(code *)pSVar8.invoke_impl)(pSVar8.method_code,pSVar8.method);
				}
			}
		LAB_0287cac8:
			if ((this.hooked != false) && (this.nextPing < fVar13)) {
				__this_01 = this.Friends;
				if (__this_01 == null) goto LAB_0287ce20;
				if (0 < __this_01._size) {
					this.nextPing = fVar13 + 25.0;
					System_Collections_Generic_List<Social_Person>.GetEnumerator(auStack_c8,__this_01, 0x0);
					pvStack_68 = pvStack_c0;
					pSStack_60 = CONCAT71(uStack_b7,cStack_b8);
					pvStack_c0 = (void *)0x0;
					pSStack_70 = auStack_c8;
					pSStack_58 = pSStack_b0;
					cStack_b8 = '\0';
					auStack_c8 = (undefined1  [8])&stack0xffffffffffffff90;
					while (bVar2 = System_Collections_Generic_List_Enumerator<Social_Person>.MoveNext( &stack0xffffffffffffff90,null), bVar2) {
						SunsetCourt_Social.Ping(this,pSStack_60,in_x2);
					}
					System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_c8, 0x0);
					if (cStack_b8 != '\0') goto LAB_0287ce28;
				}
			}
			if (this.Online != null) {
				System_Collections_Generic_Dictionary<__Canon,___Canon>.GetEnumerator(auStack_c8, this.Online, 0x0);
				auStack_a0._8_8_ = pvStack_c0;
				auStack_a0._16_8_ = CONCAT71(uStack_b7,cStack_b8);
				bVar2 = false;
				pvStack_c0 = (void *)0x0;
				auStack_a0._0_8_ = auStack_c8;
				auStack_a0._24_8_ = pSStack_b0;
				auStack_a0._32_8_ = pvStack_a8;
				cStack_b8 = '\0';
				auStack_c8 = (undefined1  [8])auStack_a0;
				while (bVar3 = System_Collections_Generic_Dictionary_Enumerator<__Canon,___Canon>.MoveNext( auStack_a0,null), bVar3) {
					if ((*(char *)(auStack_a0._24_8_ + 0x10) != '\0') && (33.0 < fVar13 - *(float *)&((auStack_a0._24_8_ + 0x20)).key)) {
						bVar2 = true;
						*(undefined1 *)(auStack_a0._24_8_ + 0x10) = 0;
					}
				}
				System_Collections_Generic_Dictionary_Enumerator<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Dispose(auStack_c8, 0x0);
				if (cStack_b8 != '\0') {
		LAB_0287ce28:
					FUN_0264fc44();
				}
				if ((bVar2) && (pSVar8 = this.Changed, pSVar8 != null)) {
					(*(code *)pSVar8.invoke_impl)(pSVar8.method_code,pSVar8.method);
				}
				if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				pIVar12 = SunsetCourt_NetSession_TypeInfo.interfaceOffsets.interfaceType;
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088(UnityEngine_Object_TypeInfo);
				}
				bVar2 = UnityEngine_Object.op_Inequality(pIVar12,null);
				if (bVar2) {
					if (pIVar12 == null) goto LAB_0287ce20;
					bVar2 = SunsetCourt_NetSession.get_IsOnline(pIVar12);
					if ((bVar2) && (pIVar12.field_0x70 == '\0')) {
						iStack_44 = *(int *)&pIVar12.element_class;
						bVar2 = SunsetCourt_NetSession.get_InPrivate(pIVar12);
						ppIVar1 = &pIVar12.castClass;
						if (!bVar2) {
							ppIVar1 = (Il2CppClass **)&"";
						}
						pIVar12 = *ppIVar1;
						if ((iStack_44 != this.lastLobby) || (bVar2 = System_String.op_Inequality(pIVar12,this.lastCode), bVar2)) {
							this.lastLobby = iStack_44;
							this.lastCode = pIVar12;
							func_0x02614f88(&this.lastCode,pIVar12);
							bVar2 = SunsetCourt_Social.get_IsLeader(this,method_01);
							if (bVar2) {
								if (this.Squad == null) goto LAB_0287ce20;
								System_Collections_Generic_List<Social_Person>.GetEnumerator(auStack_c8,this.Squad,null);
								pSStack_60 = CONCAT71(uStack_b7,cStack_b8);
								pvStack_68 = pvStack_c0;
								pSStack_70 = auStack_c8;
								pSStack_58 = pSStack_b0;
								pvStack_c0 = (void *)0x0;
								cStack_b8 = 0;
								auStack_c8 = (undefined1  [8])&stack0xffffffffffffff90;
								while( true ) {
									bVar2 = System_Collections_Generic_List_Enumerator<Social_Person>.MoveNext( &stack0xffffffffffffff90,null);
									a = pSStack_60;
									if (!bVar2) break;
									pSVar5 = SunsetCourt_Social.get_Me((ulong)bVar2);
									bVar2 = System_String.op_Inequality(a,pSVar5);
									pSVar5 = "SGO";
									if (bVar2) {
										if (*(int *)&pIVar12.name < 1) {
											pSVar6 = System_Int32.ToString((int)&stack0xffffffffffffffbc);
											pSVar6 = System_String.Concat("L:",pSVar6);
										}
										else {
											pSVar6 = System_String.Concat("C:",pIVar12);
										}
										SunsetCourt_Social.Send(this,a,pSVar5,pSVar6,in_x4);
									}
								}
								func_0x022edd70(auStack_c8);
							}
						}
					}
				}
				return;
			}
		}
		LAB_0287ce20:
		ThrowNullReferenceException();
	}

	private static bool VoiceReady()
	{
		byte bVar1;
		Il2CppImage *pIVar2;
		ulong uVar3;
		int *piVar4;
		Il2CppClass *pIVar5;

		pIVar5 = Unity_Services_Vivox_VivoxService_TypeInfo.interfaceOffsets.interfaceType;
		if (pIVar5 == null) {
			bVar1 = 0;
		}
		else {
			pIVar2 = pIVar5.image;
			uVar3 = (ulong)*(ushort *)(pIVar2 + 0x126);
			if (uVar3 != 0) {
				piVar4 = (int *)(*(long *)(pIVar2 + 0x90) + 8);
				do {
					if (*(Unity_Services_Vivox_IVivoxService_c **)(piVar4 + -2) == Unity_Services_Vivox_IVivoxService_TypeInfo) {
						pIVar2 = pIVar2 + (long)(*piVar4 + 0x2c) * 0x10 + 0x130;
						goto LAB_0287d0c8;
					}
					uVar3 = uVar3 - 1;
					piVar4 = piVar4 + 4;
				} while (uVar3 != 0);
			}
			pIVar2 = (Il2CppImage *)func_0x0265150c(pIVar5,Unity_Services_Vivox_IVivoxService_TypeInfo,0x2c);
		LAB_0287d0c8:
			bVar1 = (**(code **)pIVar2)(pIVar5,*(undefined8 *)(pIVar2 + 8));
		}
		return (bool)(bVar1 & 1);
	}

	[AsyncStateMachine(typeof(Social.<Send>d__86))]
	private void Send(string to, string type, string payload = "")
	{
		System_Runtime_CompilerServices_AsyncVoidMethodBuilder_o SStack_b0;
		SunsetCourt_Social__Send_d__86_o SStack_90;

		SStack_90.__u__2.m_task = 0x0;
		SStack_90.__t__builder.m_coreState.m_defaultContextAction = 0x0;
		SStack_90.__t__builder.m_coreState.m_stateMachine = 0x0;
		SStack_90.to = 0x0;
		SStack_90.__t__builder.m_task = 0x0;
		SStack_90.type = 0x0;
		SStack_90.__4__this = 0x0;
		SStack_90.__u__1.m_task = 0x0;
		SStack_90.payload = 0x0;
		SStack_90.__t__builder.m_synchronizationContext = 0x0;
		SStack_90.__1__state = 0;
		SStack_90._4_4_ = 0;
		System_Runtime_CompilerServices_AsyncVoidMethodBuilder.Create(&SStack_b0);
		SStack_90.__t__builder.m_coreState.m_stateMachine = SStack_b0.m_coreState.m_stateMachine;
		SStack_90.__t__builder.m_synchronizationContext = SStack_b0.m_synchronizationContext;
		SStack_90.__t__builder.m_task = SStack_b0.m_task;
		SStack_90.__t__builder.m_coreState.m_defaultContextAction = SStack_b0.m_coreState.m_defaultContextAction;
		func_0x02614f88((ulong)&SStack_90 | 8,0);
		SStack_90.__4__this = this;
		func_0x02614f88(&SStack_90.__4__this,this);
		SStack_90.to = to;
		func_0x02614f88(&SStack_90.to,to);
		SStack_90.type = type;
		func_0x02614f88(&SStack_90.type,type);
		SStack_90.payload = payload;
		func_0x02614f88(&SStack_90.payload,payload);
		SStack_90.__1__state = -1;
		System_Runtime_CompilerServices_AsyncVoidMethodBuilder.Start<Social_<Send>d__86>(((ulong)&SStack_90 | 8), &SStack_90,null);
		return;
	}

	private void OnMessage(VivoxMessage m)
	{
		bool bVar1;
		ushort uVar3;
		int iVar4;
		bool bVar2;
		System_String_o *pSVar5;
		System_Char_array *separator;
		System_String_array *pSVar6;
		Il2CppObject *__this_00;
		System_String_o *pSVar7;
		System_Predicate_Social_Person__o *pSVar8;
		UnityEngine_Object_o *x;
		System___Canon_o *pSVar9;
		SunsetCourt_NetSession_o *pSVar10;
		System_String_o *pSVar11;
		System___Canon_c *pSVar12;
		System_Predicate_T__o *pSVar13;
		SunsetCourt_Social_Notice_o *pSVar14;
		Il2CppClass *pIVar15;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_06;
		MethodInfo *method_07;
		MethodInfo *method_08;
		MethodInfo *method_09;
		MethodInfo *method_10;
		MethodInfo *extraout_x1_04;
		MethodInfo *pMVar16;
		System_String_o *pSVar17;
		System_String_o *pSVar18;
		System_String_o *method_11;
		uint uVar19;
		System_String_o **ppSVar20;
		System_Action_o *pSVar21;
		System_Collections_Generic_List_Social_Person__o *pSVar22;
		Il2CppObject *pIVar23;
		System_Collections_Generic_Dictionary_string__Social_Presence__o *__this_01;
		System_Collections_Generic_List_Social_Notice__o *pSVar24;
		System___Canon_o *pSVar25;
		void **ppvVar26;
		float now;
		SunsetCourt_Social_Person_o SVar27;
		int iStack_84;
		System___Canon_o *pSStack_80;
		int iStack_74;
		Il2CppClass *pIStack_70;
		System_String_o *pSStack_68;
		float fStack_58;
		int aiStack_54 [3];

		if (((m == null) || (m._FromSelf_k__BackingField != false)) || (bVar1 = System_String.IsNullOrEmpty(m._MessageText_k__BackingField), bVar1)) {
			return;
		}
		if (m._MessageText_k__BackingField == null) {
		LAB_0287d2b8:
			ThrowNullReferenceException();
		}
		pMVar16 = 0x4;
		bVar1 = System_String.StartsWith(m._MessageText_k__BackingField,"CW1|",4);
		if (!bVar1) {
			return;
		}
		if (m._MessageText_k__BackingField == null) goto LAB_0287d2b8;
		if (0x400 < m._MessageText_k__BackingField._stringLength) {
			return;
		}
		bVar1 = SunsetCourt_Social.IsBlocked(this,m._SenderPlayerId_k__BackingField,pMVar16);
		if (bVar1) {
			return;
		}
		if (("CW1|" == null) || (m._MessageText_k__BackingField == null)) goto LAB_0287d2b8;
		pSVar5 = System_String.Substring(m._MessageText_k__BackingField,"CW1|"._stringLength);
		separator = func_0x02614ff8(char___TypeInfo,1);
		if (separator == null) goto LAB_0287d2b8;
		separator[0] = 0x7c;
		if ((pSVar5 == null) || (pSVar6 = System_String.Split(pSVar5,separator,3), pSVar6 == null)) goto LAB_0287d2b8;
		iVar4 = (int)pSVar6.Length;
		if (iVar4 < 2) {
			return;
		}
		if (this == null) goto LAB_0287d2b8;
		pIVar15 = m._SenderPlayerId_k__BackingField;
		pSVar5 = pSVar6[0];
		pSVar11 = pSVar6[1];
		ppSVar20 = &"";
		if (iVar4 != 2) {
			ppSVar20 = pSVar6.m_Items + 2;
		}
		pSVar18 = *ppSVar20;
		pSVar17 = pSVar11;
		method_11 = pSVar18;
		_fStack_58 = 0;
		pIStack_70 = 0x0;
		pSStack_68 = 0x0;
		iStack_74 = 0;
		pSStack_80 = 0x0;
		iStack_84 = 0;
		__this_00 = func_0x02615454(SunsetCourt_Social_<>c__DisplayClass92_0_TypeInfo);
		System_Object.ctor(__this_00);
		if (__this_00 == null) goto LAB_0287e844;
		pIVar23 = __this_00 + 1;
		pIVar23.klass = pIVar15;
		func_0x02614f88(pIVar23,pIVar15);
		now = UnityEngine_Time.get_unscaledTime();
		bVar1 = System_String.IsNullOrEmpty(pIVar23.klass);
		if (bVar1) {
			return;
		}
		pIVar15 = pIVar23.klass;
		pSVar7 = SunsetCourt_Social.get_Me();
		pMVar16 = 0x0;
		bVar1 = System_String.op_Equality(pIVar15,pSVar7);
		if (bVar1) {
			return;
		}
		bVar1 = SunsetCourt_Social.IsBlocked(this,pIVar23.klass,pMVar16);
		if (bVar1) {
			return;
		}
		bVar1 = SunsetCourt_Social.Allow(this,pIVar23.klass,pSVar5,now,pSVar17);
		if (!bVar1) {
			return;
		}
		pSVar7 = SunsetCourt_Social.SafeName(pSVar11,method_00);
		pSVar11 = "";
		if (pSVar18 != null) {
			pSVar11 = pSVar18;
		}
		if (pSVar5 == null) goto LAB_0287e50c;
		iVar4 = pSVar5._stringLength;
		_fStack_58 = CONCAT44(iVar4,fStack_58);
		if (iVar4 == 3) {
			uVar3 = System_String.get_Chars(pSVar5,0);
			if (uVar3 == 0x50) {
				bVar1 = System_String.op_Equality(pSVar5,"PLI");
				if (!bVar1) goto LAB_0287e50c;
				if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				pSVar5 = SunsetCourt_NetSession.CleanCode(pSVar11);
				if (pSVar5 == null) goto LAB_0287e844;
				if (pSVar5._stringLength == 0) goto LAB_0287e50c;
				pSVar24 = this.Notices;
				pSVar13 = func_0x02615454(System_Predicate<Social_Notice>_TypeInfo);
				System_Predicate<__Canon>.ctor(pSVar13,__this_00, (longlong)Method_SunsetCourt_Social_<>c__DisplayClass92_0_<Handle>b__5__, 0x0);
				if (pSVar24 == null) goto LAB_0287e844;
				System_Collections_Generic_List<__Canon>.RemoveAll(pSVar24,pSVar13,null);
				pSVar14 = func_0x02615454(SunsetCourt_Social_Notice_TypeInfo);
				System_Object.ctor(pSVar14);
				if (pSVar14 == null) goto LAB_0287e844;
				pSVar14.kind = 3;
				pSVar14.id = pIVar23.klass;
				func_0x02614f88();
				pSVar14.name = pSVar7;
				func_0x02614f88(&pSVar14.name,pSVar7);
				pSVar14.code = pSVar5;
				func_0x02614f88(&pSVar14.code,pSVar5);
				pSVar11 = pSVar5;
				pSVar17 = System_String.Concat(pSVar7," INVITED YOU TO CODE ",pSVar5);
				pSVar14.text = pSVar17;
				func_0x02614f88();
				pSVar14.until = now + 120.0;
				SunsetCourt_Social.AddNotice(this,pSVar14,pSVar11);
				pSVar17 = 0x0;
				pSVar5 = System_String.Concat(pSVar7," INVITED YOU TO CODE ",pSVar5);
				ppSVar20 = &"CODE INVITE";
			}
			else {
				if ((uVar3 != 0x53) || (bVar1 = System_String.op_Equality(pSVar5,"SGO"), !bVar1)) goto LAB_0287e50c;
				pSVar5 = SunsetCourt_Social.get_LeaderId(this,method_01);
				bVar1 = System_String.op_Inequality(pSVar5,pIVar23.klass);
				if (bVar1) goto LAB_0287e50c;
				if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				x = func_0x02888ddc(0);
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Equality(x,null);
				if (bVar1) goto LAB_0287e50c;
				pSVar10 = func_0x02888ddc(0);
				if (pSVar11 == null) goto LAB_0287e844;
				bVar1 = System_String.StartsWith(pSVar11,"C:",4);
				if (!bVar1) {
					bVar1 = System_String.StartsWith(pSVar11,"L:",4);
					if (bVar1) {
						pSVar5 = System_String.Substring(pSVar11,2);
						pMVar16 = 0x0;
						bVar1 = System_Int32.TryParse(pSVar5,&iStack_74);
						if ((bVar1) && (-1 < iStack_74)) {
							if (pSVar10 == null) goto LAB_0287e844;
							bVar1 = SunsetCourt_NetSession.get_IsOnline(pSVar10);
							if (((!bVar1) || (bVar1 = SunsetCourt_NetSession.get_InPrivate(pSVar10), bVar1)) || (pSVar10._CurrentLobby_k__BackingField != iStack_74)) {
								SunsetCourt_Social.Info(this,"FOLLOWING YOUR SQUAD LEADER",pMVar16);
								SunsetCourt_NetSession.JoinLobby(pSVar10,iStack_74);
							}
						}
					}
					goto LAB_0287e50c;
				}
				pSVar5 = System_String.Substring(pSVar11,2);
				pSVar5 = SunsetCourt_NetSession.CleanCode(pSVar5);
				if (pSVar5 == null) goto LAB_0287e844;
				if (pSVar5._stringLength == 0) goto LAB_0287e50c;
				if (pSVar10 == null) goto LAB_0287e844;
				bVar1 = SunsetCourt_NetSession.get_IsOnline(pSVar10);
				if (((bVar1) && (bVar1 = SunsetCourt_NetSession.get_InPrivate(pSVar10), bVar1)) && (bVar1 = System_String.op_Equality(pSVar10._PrivateCode_k__BackingField,pSVar5), bVar1)) goto LAB_0287e50c;
				pSVar24 = this.Notices;
				pSVar13 = func_0x02615454(System_Predicate<Social_Notice>_TypeInfo);
				System_Predicate<__Canon>.ctor(pSVar13,__this_00, (longlong)Method_SunsetCourt_Social_<>c__DisplayClass92_0_<Handle>b__4__, 0x0);
				if (pSVar24 == null) goto LAB_0287e844;
				System_Collections_Generic_List<__Canon>.RemoveAll(pSVar24,pSVar13,null);
				pSVar14 = func_0x02615454(SunsetCourt_Social_Notice_TypeInfo);
				System_Object.ctor(pSVar14);
				if (pSVar14 == null) goto LAB_0287e844;
				pSVar14.kind = 3;
				pSVar14.id = pIVar23.klass;
				func_0x02614f88();
				pSVar14.name = pSVar7;
				func_0x02614f88(&pSVar14.name,pSVar7);
				pSVar14.code = pSVar5;
				func_0x02614f88(&pSVar14.code,pSVar5);
				pSVar11 = pSVar5;
				pSVar17 = System_String.Concat(pSVar7," TOOK THE SQUAD TO CODE ",pSVar5);
				pSVar14.text = pSVar17;
				func_0x02614f88();
				pSVar14.until = now + 120.0;
				SunsetCourt_Social.AddNotice(this,pSVar14,pSVar11);
				pSVar17 = 0x0;
				pSVar5 = System_String.Concat(pSVar7," TOOK THE SQUAD TO CODE ",pSVar5);
				ppSVar20 = &"SQUAD MOVED";
			}
			pSVar11 = *ppSVar20;
			iVar4 = 4;
		LAB_0287dc70:
			SunsetCourt_Social.Pop(iVar4,pSVar11,pSVar5,pSVar17);
			goto LAB_0287e50c;
		}
		if (iVar4 != 4) goto LAB_0287e50c;
		uVar3 = System_String.get_Chars(pSVar5,3);
		uVar19 = (uint)uVar3;
		if (uVar3 < 0x52) {
			if (uVar3 < 0x48) {
				if (uVar3 < 0x45) {
					if (uVar19 == 0x43) {
						bVar1 = System_String.op_Equality(pSVar5,"FACC");
						if (bVar1) {
							if (this.RequestSent == null) goto LAB_0287e844;
							bVar1 = System_Collections_Generic_HashSet<__Canon>.Contains(this.RequestSent, pIVar23.klass,  Method_System_Collections_Generic_HashSet<string>_Contains__);
							if (!bVar1) {
								if (this.asked == null) goto LAB_0287e844;
								bVar1 = System_Collections_Generic_List<__Canon>.Contains(this.asked, pIVar23.klass,  Method_System_Collections_Generic_List<string>_Contains__);
								if (!bVar1) goto LAB_0287e50c;
							}
							SunsetCourt_Social.AddFriend(this,pIVar23.klass,pSVar7,pSVar17);
							pMVar16 = 0x0;
							pSVar5 = System_String.Concat(pSVar7," ACCEPTED YOUR FRIEND REQUEST");
							SunsetCourt_Social.Info(this,pSVar5,pMVar16);
							pSVar5 = System_String.Concat(pSVar7," ACCEPTED YOUR FRIEND REQUEST");
							iVar4 = 1;
							ppSVar20 = &"NEW FRIEND";
							goto LAB_0287db0c;
						}
						bVar1 = System_String.op_Equality(pSVar5,"FDEC");
						if (bVar1) {
							if (this.RequestSent == null) goto LAB_0287e844;
							bVar1 = System_Collections_Generic_HashSet<__Canon>.Remove(this.RequestSent, pIVar23.klass,  Method_System_Collections_Generic_HashSet<string>_Remove__);
							if (this.asked == null) goto LAB_0287e844;
							bVar2 = System_Collections_Generic_List<__Canon>.Remove(this.asked, pIVar23.klass,  Method_System_Collections_Generic_List<string>_Remove__);
							if (bVar2) {
								SunsetCourt_Social.SaveAsked(this,method_07);
							}
							else if (!bVar1) goto LAB_0287e50c;
							ppSVar20 = &" DECLINED YOUR FRIEND REQUEST";
							goto LAB_0287e4f0;
						}
						bVar1 = System_String.op_Equality(pSVar5,"SACC");
						if (!bVar1) {
							bVar1 = System_String.op_Equality(pSVar5,"SDEC");
							if (bVar1) {
								if (this.InviteSent == null) goto LAB_0287e844;
								bVar1 = System_Collections_Generic_HashSet<__Canon>.Remove(this.InviteSent, pIVar23.klass,  Method_System_Collections_Generic_HashSet<string>_Remove__);
								if (bVar1) {
									pMVar16 = 0x0;
									pSVar5 = System_String.Concat(pSVar7," DECLINED THE SQUAD INVITE");
									SunsetCourt_Social.Info(this,pSVar5,pMVar16);
									bVar1 = SunsetCourt_Social.get_IsLeader(this,method_10);
									if (bVar1) {
										pSVar22 = this.Squad;
										if (pSVar22 == null) goto LAB_0287e844;
										if (pSVar22._size == 1) {
											if (this.InviteSent == null) goto LAB_0287e844;
											if (this.InviteSent._count == 0) {
												func_0x02888ee4(pSVar22,0);
											}
										}
									}
								}
							}
							goto LAB_0287e50c;
						}
						bVar1 = SunsetCourt_Social.get_IsLeader(this,method_08);
						if (!bVar1) goto LAB_0287e50c;
						if (this.InviteSent == null) goto LAB_0287e844;
						bVar1 = System_Collections_Generic_HashSet<__Canon>.Contains(this.InviteSent, pIVar23.klass,  Method_System_Collections_Generic_HashSet<string>_Contains__);
						if (!bVar1) goto LAB_0287e50c;
						if (this.InviteSent == null) goto LAB_0287e844;
						pMVar16 = Method_System_Collections_Generic_HashSet<string>_Remove__;
						System_Collections_Generic_HashSet<__Canon>.Remove(this.InviteSent, pIVar23.klass,  Method_System_Collections_Generic_HashSet<string>_Remove__);
						bVar1 = SunsetCourt_Social.InMySquad(this,pIVar23.klass,pMVar16);
						if (bVar1) goto LAB_0287e50c;
						pSVar22 = this.Squad;
						if (pSVar22 == null) goto LAB_0287e844;
						if (pSVar22._size < 4) {
							pIStack_70 = pIVar23.klass;
							pSStack_68 = 0x0;
							func_0x02614f88(&pIStack_70);
							pSStack_68 = pSVar7;
							func_0x02614f88(&pSStack_68,pSVar7);
							func_0x02888e7c(pSVar22,pIStack_70,pSStack_68, Method_System_Collections_Generic_List<Social_Person>_Add__);
							SunsetCourt_Social.BroadcastRoster(this,method_09);
							pMVar16 = 0x0;
							pSVar5 = System_String.Concat(pSVar7," JOINED YOUR SQUAD");
							SunsetCourt_Social.Info(this,pSVar5,pMVar16);
							if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							pSVar10 = func_0x02888ddc(0);
							if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
								func_0x02615088(UnityEngine_Object_TypeInfo);
							}
							bVar1 = UnityEngine_Object.op_Inequality(pSVar10,null);
							if (!bVar1) goto LAB_0287e50c;
							if (pSVar10 == null) goto LAB_0287e844;
							bVar1 = SunsetCourt_NetSession.get_IsOnline(pSVar10);
							if (!bVar1) goto LAB_0287e50c;
							pIVar15 = pIVar23.klass;
							bVar1 = SunsetCourt_NetSession.get_InPrivate(pSVar10);
							pSVar5 = "SGO";
							if (bVar1) {
								pSVar11 = pSVar10._PrivateCode_k__BackingField;
								ppSVar20 = &"C:";
							}
							else {
								_fStack_58 = CONCAT44(pSVar10._CurrentLobby_k__BackingField,fStack_58);
								pSVar11 = System_Int32.ToString((int)aiStack_54);
								ppSVar20 = &"L:";
							}
							pSVar11 = System_String.Concat(*ppSVar20,pSVar11);
							goto LAB_0287e08c;
						}
						ppSVar20 = &"SFUL";
					}
					else {
						if (uVar19 == 0x44) {
							bVar1 = System_String.op_Equality(pSVar5,"SEND");
							if (!bVar1) goto LAB_0287e50c;
							pSVar11 = SunsetCourt_Social.get_LeaderId(this,method_04);
							pSVar5 = 0x0;
							bVar1 = System_String.op_Equality(pSVar11,pIVar23.klass);
							if (!bVar1) goto LAB_0287e50c;
							if (this.Squad == null) goto LAB_0287e844;
							func_0x02888ee4(this.Squad,0);
							ppSVar20 = &"THE SQUAD WAS DISBANDED";
							goto LAB_0287dfb0;
						}
		LAB_0287e03c:
						if (uVar3 != 0x51) goto LAB_0287e50c;
						pMVar16 = 0x0;
						bVar1 = System_String.op_Equality(pSVar5,"FREQ");
						if (!bVar1) goto LAB_0287e50c;
						bVar1 = SunsetCourt_Social.IsFriend(this,pIVar23.klass,pMVar16);
						if (!bVar1) {
							if (this.RequestSent == null) goto LAB_0287e844;
							bVar1 = System_Collections_Generic_HashSet<__Canon>.Contains(this.RequestSent, pIVar23.klass,  Method_System_Collections_Generic_HashSet<string>_Contains__);
							if (!bVar1) {
								if (this.asked == null) goto LAB_0287e844;
								bVar1 = System_Collections_Generic_List<__Canon>.Contains(this.asked, pIVar23.klass,  Method_System_Collections_Generic_List<string>_Contains__);
								if (!bVar1) {
									pSVar24 = this.Notices;
									pSVar13 =  func_0x02615454(System_Predicate<Social_Notice>_TypeInfo);
									pSVar17 = 0x0;
									System_Predicate<__Canon>.ctor(pSVar13,__this_00, (longlong)Method_SunsetCourt_Social_<>c__DisplayClass92_0_<Handle>b__0__, 0x0);
									if (pSVar24 == null) goto LAB_0287e844;
									System_Collections_Generic_List<__Canon>.RemoveAll(pSVar24,pSVar13, 0x0);
									pSVar14 =  func_0x02615454(SunsetCourt_Social_Notice_TypeInfo);
									System_Object.ctor(pSVar14);
									if (pSVar14 == null) goto LAB_0287e844;
									pSVar14.kind = 0;
									pSVar14.id = pIVar23.klass;
									func_0x02614f88();
									pSVar14.name = pSVar7;
									func_0x02614f88(&pSVar14.name,pSVar7);
									pMVar16 = 0x0;
									pSVar5 = System_String.Concat(pSVar7," SENT YOU A FRIEND REQUEST");
									pSVar14.text = pSVar5;
									func_0x02614f88();
									SunsetCourt_Social.AddNotice(this,pSVar14,pMVar16);
									pSVar5 = System_String.Concat(pSVar7," SENT YOU A FRIEND REQUEST");
									iVar4 = 0;
									ppSVar20 = &"FRIEND REQUEST";
									goto LAB_0287db0c;
								}
							}
							SunsetCourt_Social.AddFriend(this,pIVar23.klass,pSVar7,pSVar17);
							SunsetCourt_Social.Send(this,pIVar23.klass,"FACC", "",method_11);
							pSVar5 = " ARE NOW FRIENDS";
							pSVar11 = System_String.Concat("YOU AND ",pSVar7," ARE NOW FRIENDS");
							goto LAB_0287e504;
						}
						ppSVar20 = &"FACC";
					}
					pIVar15 = pIVar23.klass;
					pSVar5 = *ppSVar20;
					pSVar11 = "";
				}
				else {
					if (uVar19 - 0x45 < 2) goto LAB_0287e50c;
					if (uVar19 != 0x47) goto LAB_0287e03c;
					pMVar16 = 0x0;
					bVar1 = System_String.op_Equality(pSVar5,"PING");
					if (!bVar1) {
						pMVar16 = 0x0;
						bVar1 = System_String.op_Equality(pSVar5,"PONG");
						if ((!bVar1) || ((bVar1 = SunsetCourt_Social.IsFriend(this,pIVar23.klass,pMVar16), !bVar1 && (bVar1 = SunsetCourt_Social.InMySquad(this,pIVar23.klass,pMVar16), !bVar1)))) goto LAB_0287e50c;
						if (this.Online == null) goto LAB_0287e844;
						bVar1 = System_Collections_Generic_Dictionary<__Canon,___Canon>.TryGetValue(this.Online,pIVar23.klass,&pSStack_80,  Method_System_Collections_Generic_Dictionary<string,_Social_Presence>_TryGetValue__);
						if (!bVar1) {
							__this_01 = this.Online;
							pIVar15 = pIVar23.klass;
							pSVar9 = func_0x02615454(SunsetCourt_Social_Presence_TypeInfo);
							*(undefined4 *)&pSVar9.field_0x14 = 0xffffffff;
							*(undefined8 *)&pSVar9[1].field_0x10 = 0xc479c000c479c000;
							System_Object.ctor(pSVar9);
							pSStack_80 = pSVar9;
							if (__this_01 == null) goto LAB_0287e844;
							System_Collections_Generic_Dictionary<__Canon,___Canon>.set_Item(__this_01, pIVar15,pSVar9,  Method_System_Collections_Generic_Dictionary<string,_Social_Presence>_set_Item__);
						}
						if (pSVar11 == null) goto LAB_0287e844;
						pMVar16 = 0x0;
						pSVar6 = System_String.Split(pSVar11,0x7c,0);
						pSVar9 = pSStack_80;
						if ((pSStack_80 == null) || (*(float *)&pSStack_80[1].field_0x10 = now, pSVar6 == null)) goto LAB_0287e844;
						if (pSVar6.Length == 0) {
							iVar4 = -1;
						}
						else {
							pMVar16 = 0x0;
							bVar1 = System_Int32.TryParse(pSVar6[0],&iStack_84);
							iVar4 = iStack_84;
							if (!bVar1) {
								iVar4 = -1;
							}
						}
						pSVar25 = pSStack_80;
						*(int *)&pSVar9.field_0x14 = iVar4;
						pSVar12 = "";
						if (1 < (int)pSVar6.Length) {
							pSVar5 = pSVar6[1];
							if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							pSVar12 =  SunsetCourt_NetSession.CleanCode(pSVar5);
						}
						if (pSVar25 == null) goto LAB_0287e844;
						pSVar25 = pSVar25 + 1;
						pSVar25.klass = pSVar12;
						func_0x02614f88(pSVar25);
						pSVar9 = pSStack_80;
						pSVar5 = "";
						if (2 < (int)pSVar6.Length) {
							pSVar5 = SunsetCourt_Social.Plain(pSVar6[2],0x28,pMVar16);
						}
						if (pSVar9 == null) goto LAB_0287e844;
						ppvVar26 = &pSVar9[1].monitor;
						*ppvVar26 = pSVar5;
						func_0x02614f88(ppvVar26);
						pSVar9 = pSStack_80;
						if (pSStack_80 == null) goto LAB_0287e844;
						bVar1 = true;
						if ((*(int *)&pSStack_80.field_0x14 < 0) && (*(int *)&pSStack_80.field_0x14 != -3)) {
							bVar1 = System_String.IsNullOrEmpty(pSStack_80[1].klass);
							bVar1 = !bVar1;
						}
						pSVar9.field_0x10 = bVar1;
						pSVar22 = this.Friends;
						pSVar8 =  func_0x02615454(System_Predicate<Social_Person>_TypeInfo);
						System_Predicate<Social_Person>.ctor(pSVar8,__this_00, (longlong)Method_SunsetCourt_Social_<>c__DisplayClass92_0_<Handle>b__6__, 0x0);
						if (pSVar22 == null) goto LAB_0287e844;
						iVar4 = System_Collections_Generic_List<Social_Person>.FindIndex(pSVar22,pSVar8,null);
						if (iVar4 < 0) goto LAB_0287e50c;
						if (this.Friends == null) goto LAB_0287e844;
						SVar27 = System_Collections_Generic_List<Social_Person>.get_Item(this.Friends,iVar4,null);
						bVar1 = System_String.op_Inequality(SVar27.name,pSVar7);
						if (!bVar1) goto LAB_0287e50c;
						pIStack_70 = pIVar23.klass;
						pSVar22 = this.Friends;
						pSStack_68 = 0x0;
						func_0x02614f88(&pIStack_70);
						pSStack_68 = pSVar7;
						func_0x02614f88(&pSStack_68,pSVar7);
						if (pSVar22 == null) goto LAB_0287e844;
						SVar27.name = pSStack_68;
						SVar27.id = pIStack_70;
						System_Collections_Generic_List<Social_Person>.set_Item(pSVar22,iVar4,SVar27,null);
						pMVar16 = extraout_x1_04;
						goto LAB_0287d79c;
					}
					bVar1 = SunsetCourt_Social.IsFriend(this,pIVar23.klass,pMVar16);
					method_02 = extraout_x1_00;
					if ((!bVar1) && (bVar1 = SunsetCourt_Social.InMySquad(this,pIVar23.klass,pMVar16), method_02 = extraout_x1_01, !bVar1)) goto LAB_0287e50c;
					pIVar15 = pIVar23.klass;
					pSVar11 = SunsetCourt_Social.Where(0x1,method_02);
					pSVar5 = "PONG";
				}
		LAB_0287e08c:
				SunsetCourt_Social.Send(this,pIVar15,pSVar5,pSVar11,method_11);
				goto LAB_0287e50c;
			}
			if (uVar3 < 0x4b) goto LAB_0287e50c;
			if (uVar19 != 0x4b) {
				if (uVar19 == 0x4c) {
					bVar1 = System_String.op_Equality(pSVar5,"SFUL");
					if (!bVar1) goto LAB_0287e50c;
					if (this.joining == null) goto LAB_0287e844;
					pSVar5 =  Method_System_Collections_Generic_Dictionary<string,_float>_Remove__;
					bVar1 = System_Collections_Generic_Dictionary<__Canon,_float>.Remove(this.joining, pIVar23.klass,  Method_System_Collections_Generic_Dictionary<string,_float>_Remove__);
					if (!bVar1) goto LAB_0287e50c;
					ppSVar20 = &"THAT SQUAD IS FULL";
		LAB_0287dfb0:
					pSVar11 = *ppSVar20;
					goto LAB_0287e504;
				}
				if (uVar19 == 0x4d) {
					bVar1 = System_String.op_Equality(pSVar5,"FREM");
					if (!bVar1) goto LAB_0287e50c;
					pSVar22 = this.Friends;
					pSVar8 =  func_0x02615454(System_Predicate<Social_Person>_TypeInfo);
					System_Predicate<Social_Person>.ctor(pSVar8,__this_00, (longlong)Method_SunsetCourt_Social_<>c__DisplayClass92_0_<Handle>b__1__, 0x0);
					if (pSVar22 == null) goto LAB_0287e844;
					iVar4 = System_Collections_Generic_List<Social_Person>.RemoveAll(pSVar22,pSVar8,null);
					pMVar16 = extraout_x1;
					if (iVar4 < 1) goto LAB_0287e50c;
		LAB_0287d79c:
					SunsetCourt_Social.Save(this,pMVar16);
					goto LAB_0287e50c;
				}
				goto LAB_0287e03c;
			}
			bVar1 = System_String.op_Equality(pSVar5,"SKIK");
			if (!bVar1) goto LAB_0287e50c;
			pSVar5 = SunsetCourt_Social.get_LeaderId(this,method_06);
			pMVar16 = 0x0;
			bVar1 = System_String.op_Equality(pSVar5,pIVar23.klass);
			if (!bVar1) goto LAB_0287e50c;
			if (this.Squad == null) goto LAB_0287e844;
			func_0x02888ee4(this.Squad,0);
			SunsetCourt_Social.Info(this,"YOU WERE REMOVED FROM THE SQUAD",pMVar16);
			pSVar5 = System_String.Concat(pSVar7," KICKED YOU FROM THE SQUAD");
			iVar4 = 3;
			ppSVar20 = &"REMOVED FROM SQUAD";
		LAB_0287db0c:
			pSVar11 = *ppSVar20;
			goto LAB_0287dc70;
		}
		if (uVar19 != 0x53) {
			if (uVar19 != 0x56) goto LAB_0287e50c;
			bVar1 = System_String.op_Equality(pSVar5,"SINV");
			if (bVar1) {
				pSVar24 = this.Notices;
				pSVar13 = func_0x02615454(System_Predicate<Social_Notice>_TypeInfo);
				pSVar17 = 0x0;
				System_Predicate<__Canon>.ctor(pSVar13,__this_00, (longlong)Method_SunsetCourt_Social_<>c__DisplayClass92_0_<Handle>b__2__, 0x0);
				if (pSVar24 == null) goto LAB_0287e844;
				System_Collections_Generic_List<__Canon>.RemoveAll(pSVar24,pSVar13,null);
				pSVar14 = func_0x02615454(SunsetCourt_Social_Notice_TypeInfo);
				System_Object.ctor(pSVar14);
				if (pSVar14 == null) goto LAB_0287e844;
				pSVar14.kind = 1;
				pSVar14.id = pIVar23.klass;
				func_0x02614f88();
				pSVar14.name = pSVar7;
				func_0x02614f88(&pSVar14.name,pSVar7);
				pMVar16 = 0x0;
				pSVar5 = System_String.Concat(pSVar7," INVITED YOU TO SQUAD UP");
				pSVar14.text = pSVar5;
				func_0x02614f88();
				pSVar14.until = now + 60.0;
				SunsetCourt_Social.AddNotice(this,pSVar14,pMVar16);
				pSVar5 = System_String.Concat(pSVar7," INVITED YOU TO THEIR SQUAD");
				iVar4 = 2;
				ppSVar20 = &"SQUAD INVITE";
				goto LAB_0287db0c;
			}
			pMVar16 = 0x0;
			bVar1 = System_String.op_Equality(pSVar5,"SLEV");
			if (((!bVar1) || (bVar1 = SunsetCourt_Social.get_IsLeader(this,method_05), !bVar1)) || (bVar1 = SunsetCourt_Social.InMySquad(this,pIVar23.klass,pMVar16), !bVar1)) goto LAB_0287e50c;
			pSVar22 = this.Squad;
			pSVar8 =  func_0x02615454(System_Predicate<Social_Person>_TypeInfo);
			System_Predicate<Social_Person>.ctor(pSVar8,__this_00, (longlong)Method_SunsetCourt_Social_<>c__DisplayClass92_0_<Handle>b__3__, 0x0);
			if (pSVar22 == null) goto LAB_0287e844;
			System_Collections_Generic_List<Social_Person>.RemoveAll(pSVar22,pSVar8,null);
			pSVar22 = this.Squad;
			if (pSVar22 == null) goto LAB_0287e844;
			pMVar16 = extraout_x1_02;
			if (pSVar22._size < 2) {
				func_0x02888ee4(pSVar22,0);
				pMVar16 = extraout_x1_03;
			}
			SunsetCourt_Social.BroadcastRoster(this,pMVar16);
			ppSVar20 = &" LEFT THE SQUAD";
		LAB_0287e4f0:
			pSVar5 = 0x0;
			pSVar11 = System_String.Concat(pSVar7,*ppSVar20);
		LAB_0287e504:
			SunsetCourt_Social.Info(this,pSVar11,pSVar5);
			goto LAB_0287e50c;
		}
		bVar1 = System_String.op_Equality(pSVar5,"SROS");
		if (!bVar1) goto LAB_0287e50c;
		if (this.Squad == null) goto LAB_0287e844;
		if (this.Squad._size < 1) {
		LAB_0287de50:
			if (this.joining == null) goto LAB_0287e844;
			bVar1 = System_Collections_Generic_Dictionary<__Canon,_float>.TryGetValue(this.joining, pIVar23.klass,&fStack_58,  Method_System_Collections_Generic_Dictionary<string,_float>_TryGetValue__);
			if ((!bVar1) || (fStack_58 < now)) goto LAB_0287e50c;
			bVar1 = true;
		}
		else {
			pSVar5 = SunsetCourt_Social.get_LeaderId(this,method_03);
			bVar1 = System_String.op_Equality(pSVar5,pIVar23.klass);
			if (!bVar1) goto LAB_0287de50;
			bVar1 = false;
		}
		bVar1 = SunsetCourt_Social.ApplyRoster(this,pSVar11,pIVar23.klass,bVar1,method_11);
		if (bVar1) {
			if (this.joining == null) {
		LAB_0287e844:
				ThrowNullReferenceException();
			}
			System_Collections_Generic_Dictionary<__Canon,_float>.Remove(this.joining, pIVar23.klass,  Method_System_Collections_Generic_Dictionary<string,_float>_Remove__);
		}
		LAB_0287e50c:
		pSVar21 = this.Changed;
		if (pSVar21 != null) {
			(*(code *)pSVar21.invoke_impl)(pSVar21.method_code,pSVar21.method);
		}
		return;
	}

	private bool Allow(string from, string type, float now)
	{
		bool bVar1;
		int iVar2;
		System___Canon_o *value;
		System_Collections_Generic_Dictionary_string__Social_Flow__o *__this_00;
		System___Canon_o *pSStack_38;

		pSStack_38 = 0x0;
		if (this.flows == null) goto LAB_0287eaa4;
		bVar1 = System_Collections_Generic_Dictionary<__Canon,___Canon>.TryGetValue(this.flows, from,&pSStack_38,  Method_System_Collections_Generic_Dictionary<string,_Social_Flow>_TryGetValue__);
		if (!bVar1) {
			if (this.flows == null) goto LAB_0287eaa4;
			iVar2 = System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.get_Count(this.flows, 0x0);
			if (0xff < iVar2) {
				if (this.flows == null) goto LAB_0287eaa4;
				System_Collections_Generic_Dictionary<__Il2CppFullySharedGenericType,___Il2CppFullySharedGenericType>.Clear(this.flows, 0x0);
			}
			__this_00 = this.flows;
			value = func_0x02615454(SunsetCourt_Social_Flow_TypeInfo);
			System_Object.ctor(value);
			if (value == null) goto LAB_0287eaa4;
			*(float *)&value.field_0x10 = now;
			*(float *)&value.field_0x14 = now;
			pSStack_38 = value;
			if (__this_00 == null) goto LAB_0287eaa4;
			System_Collections_Generic_Dictionary<__Canon,___Canon>.set_Item(__this_00, from,value,  Method_System_Collections_Generic_Dictionary<string,_Social_Flow>_set_Item__);
		}
		if (pSStack_38 == null) goto LAB_0287eaa4;
		if (now - *(float *)&pSStack_38.field_0x10 <= 10.0) {
			iVar2 = *(int *)&pSStack_38[1].klass + 1;
			*(int *)&pSStack_38[1].klass = iVar2;
			if (iVar2 < 0xd) goto LAB_0287e9e8;
		LAB_0287ea88:
			bVar1 = false;
		}
		else {
			*(float *)&pSStack_38.field_0x10 = now;
			*(undefined4 *)&pSStack_38[1].klass = 1;
		LAB_0287e9e8:
			bVar1 = System_String.op_Equality(type,"FREQ");
			if (((bVar1) || (bVar1 = System_String.op_Equality(type,"SINV"), bVar1)) || (bVar1 = System_String.op_Equality(type,"PLI"), bVar1))
			{
				if (pSStack_38 == null) {
		LAB_0287eaa4:
					ThrowNullReferenceException();
				}
				if (now - *(float *)&pSStack_38.field_0x14 <= 60.0) {
					iVar2 = *(int *)((long)&pSStack_38[1].klass + 4) + 1;
					*(int *)((long)&pSStack_38[1].klass + 4) = iVar2;
					if (4 < iVar2) goto LAB_0287ea88;
				}
				else {
					*(float *)&pSStack_38.field_0x14 = now;
					*(undefined4 *)((long)&pSStack_38[1].klass + 4) = 1;
				}
			}
			bVar1 = true;
		}
		return bVar1;
	}

	private void AddNotice(Social.Notice n)
	{
		uint uVar1;
		MethodInfo *pMVar2;
		SunsetCourt_Social_Notice_o **ppSVar3;
		System_Collections_Generic_List_Social_Notice__o *__this_00;
		System___Canon_o *pSVar4;
		SunsetCourt_Social_Notice_array *pSVar5;
		int iVar6;
		int iVar7;

		__this_00 = this.Notices;
		if (__this_00 != null) {
			iVar7 = 0;
			iVar6 = 0;
			do {
				if (__this_00._size <= iVar6) {
					if (iVar7 < 10) goto LAB_0287eba0;
					iVar6 = 0;
					goto LAB_0287eb40;
				}
				pSVar4 = System_Collections_Generic_List<__Canon>.get_Item(__this_00,iVar6, 0x0);
				if (pSVar4 == null) break;
				__this_00 = this.Notices;
				iVar6 = iVar6 + 1;
				if (*(int *)&pSVar4.field_0x10 != 2) {
					iVar7 = iVar7 + 1;
				}
			} while (__this_00 != null);
		}
		goto LAB_0287eb30;
		while( true ) {
			if (__this_00._size <= iVar6) goto LAB_0287eba0;
			pSVar4 = System_Collections_Generic_List<__Canon>.get_Item(__this_00,iVar6, 0x0);
			if (pSVar4 == null) goto LAB_0287eb30;
			if (*(int *)&pSVar4.field_0x10 != 2) {
				if (this.Notices == null) goto LAB_0287eb30;
				System_Collections_Generic_List<__Canon>.RemoveAt(this.Notices,iVar6, 0x0);
				iVar6 = iVar6 + -1;
				iVar7 = iVar7 + -1;
			}
			iVar6 = iVar6 + 1;
			if (iVar7 < 10) break;
		LAB_0287eb40:
			__this_00 = this.Notices;
			if (__this_00 == null) goto LAB_0287eb30;
		}
		__this_00 = this.Notices;
		if (__this_00 != null) {
		LAB_0287eba0:
			pMVar2 = Method_System_Collections_Generic_List<Social_Notice>_Add__;
			pSVar5 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			if (pSVar5 != null) {
				uVar1 = __this_00._size;
				if (uVar1 < (uint)pSVar5.Length) {
					__this_00._size = uVar1 + 1;
					ppSVar3 = pSVar5.m_Items + (int)uVar1;
					*ppSVar3 = n;
				}
				else {
					uVar1 = __this_00._size;
					FUN_036d462c(__this_00,uVar1 + 1, *(undefined8 *) (*(long *)(*(long *)(*(long *)(pMVar2 + 0x38) + 0x58) + 0x38) + 0x60));
					pSVar5 = __this_00._items;
					__this_00._size = uVar1 + 1;
					ppSVar3 = pSVar5.m_Items + (int)uVar1;
					*ppSVar3 = n;
				}
				if (iRam00000000065d2fc8 != 0) {
					func_0x027089a0(1L << ((ulong)ppSVar3 >> 0xc & 0x3f), ((ulong)ppSVar3 >> 0x12 & 0x7fff) * 8 + 0x6406fa0);
				}
				return;
			}
		}
		LAB_0287eb30:
		ThrowNullReferenceException();
	}

	private void Handle(string from, string type, string name, string payload)
	{
		bool bVar1;
		ushort uVar3;
		int iVar4;
		bool bVar2;
		Il2CppObject *__this_00;
		System_String_o *pSVar5;
		System_String_o *str0;
		System_Predicate_Social_Person__o *pSVar6;
		UnityEngine_Object_o *x;
		System___Canon_o *pSVar7;
		System_String_array *pSVar8;
		SunsetCourt_NetSession_o *pSVar9;
		System_String_o *pSVar10;
		System___Canon_c *pSVar11;
		System_Predicate_T__o *pSVar12;
		SunsetCourt_Social_Notice_o *pSVar13;
		MethodInfo *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		MethodInfo *method_04;
		MethodInfo *method_05;
		MethodInfo *extraout_x1_02;
		MethodInfo *extraout_x1_03;
		MethodInfo *method_06;
		MethodInfo *method_07;
		MethodInfo *method_08;
		MethodInfo *method_09;
		MethodInfo *method_10;
		MethodInfo *extraout_x1_04;
		MethodInfo *pMVar14;
		System_String_o *pSVar15;
		uint uVar16;
		System_String_o **ppSVar17;
		System_Action_o *pSVar18;
		System_Collections_Generic_List_Social_Person__o *pSVar19;
		Il2CppObject *pIVar20;
		System_Collections_Generic_Dictionary_string__Social_Presence__o *__this_01;
		System_Collections_Generic_List_Social_Notice__o *pSVar21;
		System___Canon_o *pSVar22;
		void **ppvVar23;
		Il2CppClass *pIVar24;
		float now;
		SunsetCourt_Social_Person_o SVar25;
		int iStack_84;
		System___Canon_o *pSStack_80;
		int iStack_74;
		Il2CppClass *pIStack_70;
		System_String_o *pSStack_68;
		float fStack_58;
		int iStack_54;

		pSVar15 = name;
		pSVar10 = payload;
		_fStack_58 = 0;
		pIStack_70 = 0x0;
		pSStack_68 = 0x0;
		iStack_74 = 0;
		pSStack_80 = 0x0;
		iStack_84 = 0;
		__this_00 = func_0x02615454(SunsetCourt_Social_<>c__DisplayClass92_0_TypeInfo);
		System_Object.ctor(__this_00);
		if (__this_00 == null) goto LAB_0287e844;
		pIVar20 = __this_00 + 1;
		pIVar20.klass = from;
		func_0x02614f88(pIVar20,from);
		now = UnityEngine_Time.get_unscaledTime();
		bVar1 = System_String.IsNullOrEmpty(pIVar20.klass);
		if (bVar1) {
			return;
		}
		pIVar24 = pIVar20.klass;
		pSVar5 = SunsetCourt_Social.get_Me();
		pMVar14 = 0x0;
		bVar1 = System_String.op_Equality(pIVar24,pSVar5);
		if (bVar1) {
			return;
		}
		bVar1 = SunsetCourt_Social.IsBlocked(this,pIVar20.klass,pMVar14);
		if (bVar1) {
			return;
		}
		bVar1 = SunsetCourt_Social.Allow(this,pIVar20.klass,type,now,pSVar15);
		if (!bVar1) {
			return;
		}
		str0 = SunsetCourt_Social.SafeName(name,method_00);
		pSVar5 = "";
		if (payload != null) {
			pSVar5 = payload;
		}
		if (type == null) goto LAB_0287e50c;
		iVar4 = type._stringLength;
		_fStack_58 = CONCAT44(iVar4,fStack_58);
		if (iVar4 == 3) {
			uVar3 = System_String.get_Chars(type,0);
			if (uVar3 == 0x50) {
				bVar1 = System_String.op_Equality(type,"PLI");
				if (!bVar1) goto LAB_0287e50c;
				if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				pSVar10 = SunsetCourt_NetSession.CleanCode(pSVar5);
				if (pSVar10 == null) goto LAB_0287e844;
				if (pSVar10._stringLength == 0) goto LAB_0287e50c;
				pSVar21 = this.Notices;
				pSVar12 = func_0x02615454(System_Predicate<Social_Notice>_TypeInfo);
				System_Predicate<__Canon>.ctor(pSVar12,__this_00, (longlong)Method_SunsetCourt_Social_<>c__DisplayClass92_0_<Handle>b__5__, 0x0);
				if (pSVar21 == null) goto LAB_0287e844;
				System_Collections_Generic_List<__Canon>.RemoveAll(pSVar21,pSVar12,null);
				pSVar13 = func_0x02615454(SunsetCourt_Social_Notice_TypeInfo);
				System_Object.ctor(pSVar13);
				if (pSVar13 == null) goto LAB_0287e844;
				pSVar13.kind = 3;
				pSVar13.id = pIVar20.klass;
				func_0x02614f88();
				pSVar13.name = str0;
				func_0x02614f88(&pSVar13.name,str0);
				pSVar13.code = pSVar10;
				func_0x02614f88(&pSVar13.code,pSVar10);
				pSVar15 = pSVar10;
				pSVar5 = System_String.Concat(str0," INVITED YOU TO CODE ",pSVar10);
				pSVar13.text = pSVar5;
				func_0x02614f88();
				pSVar13.until = now + 120.0;
				SunsetCourt_Social.AddNotice(this,pSVar13,pSVar15);
				pSVar15 = 0x0;
				pSVar10 = System_String.Concat(str0," INVITED YOU TO CODE ",pSVar10);
				ppSVar17 = &"CODE INVITE";
			}
			else {
				if ((uVar3 != 0x53) || (bVar1 = System_String.op_Equality(type,"SGO"), !bVar1)) goto LAB_0287e50c;
				pSVar15 = SunsetCourt_Social.get_LeaderId(this,method_01);
				bVar1 = System_String.op_Inequality(pSVar15,pIVar20.klass);
				if (bVar1) goto LAB_0287e50c;
				if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
				}
				x = func_0x02888ddc(0);
				if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
					func_0x02615088(UnityEngine_Object_TypeInfo);
				}
				bVar1 = UnityEngine_Object.op_Equality(x,null);
				if (bVar1) goto LAB_0287e50c;
				pSVar9 = func_0x02888ddc(0);
				if (pSVar5 == null) goto LAB_0287e844;
				bVar1 = System_String.StartsWith(pSVar5,"C:",4);
				if (!bVar1) {
					bVar1 = System_String.StartsWith(pSVar5,"L:",4);
					if (bVar1) {
						pSVar15 = System_String.Substring(pSVar5,2);
						pMVar14 = 0x0;
						bVar1 = System_Int32.TryParse(pSVar15,&iStack_74);
						if ((bVar1) && (-1 < iStack_74)) {
							if (pSVar9 == null) goto LAB_0287e844;
							bVar1 = SunsetCourt_NetSession.get_IsOnline(pSVar9);
							if (((!bVar1) || (bVar1 = SunsetCourt_NetSession.get_InPrivate(pSVar9), bVar1)) || (pSVar9._CurrentLobby_k__BackingField != iStack_74)) {
								SunsetCourt_Social.Info(this,"FOLLOWING YOUR SQUAD LEADER",pMVar14);
								SunsetCourt_NetSession.JoinLobby(pSVar9,iStack_74);
							}
						}
					}
					goto LAB_0287e50c;
				}
				pSVar15 = System_String.Substring(pSVar5,2);
				pSVar10 = SunsetCourt_NetSession.CleanCode(pSVar15);
				if (pSVar10 == null) goto LAB_0287e844;
				if (pSVar10._stringLength == 0) goto LAB_0287e50c;
				if (pSVar9 == null) goto LAB_0287e844;
				bVar1 = SunsetCourt_NetSession.get_IsOnline(pSVar9);
				if (((bVar1) && (bVar1 = SunsetCourt_NetSession.get_InPrivate(pSVar9), bVar1)) && (bVar1 = System_String.op_Equality(pSVar9._PrivateCode_k__BackingField,pSVar10), bVar1)) goto LAB_0287e50c;
				pSVar21 = this.Notices;
				pSVar12 = func_0x02615454(System_Predicate<Social_Notice>_TypeInfo);
				System_Predicate<__Canon>.ctor(pSVar12,__this_00, (longlong)Method_SunsetCourt_Social_<>c__DisplayClass92_0_<Handle>b__4__, 0x0);
				if (pSVar21 == null) goto LAB_0287e844;
				System_Collections_Generic_List<__Canon>.RemoveAll(pSVar21,pSVar12,null);
				pSVar13 = func_0x02615454(SunsetCourt_Social_Notice_TypeInfo);
				System_Object.ctor(pSVar13);
				if (pSVar13 == null) goto LAB_0287e844;
				pSVar13.kind = 3;
				pSVar13.id = pIVar20.klass;
				func_0x02614f88();
				pSVar13.name = str0;
				func_0x02614f88(&pSVar13.name,str0);
				pSVar13.code = pSVar10;
				func_0x02614f88(&pSVar13.code,pSVar10);
				pSVar15 = pSVar10;
				pSVar5 = System_String.Concat(str0," TOOK THE SQUAD TO CODE ",pSVar10);
				pSVar13.text = pSVar5;
				func_0x02614f88();
				pSVar13.until = now + 120.0;
				SunsetCourt_Social.AddNotice(this,pSVar13,pSVar15);
				pSVar15 = 0x0;
				pSVar10 = System_String.Concat(str0," TOOK THE SQUAD TO CODE ",pSVar10);
				ppSVar17 = &"SQUAD MOVED";
			}
			pSVar5 = *ppSVar17;
			iVar4 = 4;
		LAB_0287dc70:
			SunsetCourt_Social.Pop(iVar4,pSVar5,pSVar10,pSVar15);
			goto LAB_0287e50c;
		}
		if (iVar4 != 4) goto LAB_0287e50c;
		uVar3 = System_String.get_Chars(type,3);
		uVar16 = (uint)uVar3;
		if (uVar3 < 0x52) {
			if (uVar3 < 0x48) {
				if (uVar3 < 0x45) {
					if (uVar16 == 0x43) {
						bVar1 = System_String.op_Equality(type,"FACC");
						if (bVar1) {
							if (this.RequestSent == null) goto LAB_0287e844;
							bVar1 = System_Collections_Generic_HashSet<__Canon>.Contains(this.RequestSent, pIVar20.klass,  Method_System_Collections_Generic_HashSet<string>_Contains__);
							if (!bVar1) {
								if (this.asked == null) goto LAB_0287e844;
								bVar1 = System_Collections_Generic_List<__Canon>.Contains(this.asked, pIVar20.klass,  Method_System_Collections_Generic_List<string>_Contains__);
								if (!bVar1) goto LAB_0287e50c;
							}
							SunsetCourt_Social.AddFriend(this,pIVar20.klass,str0,pSVar15);
							pMVar14 = 0x0;
							pSVar10 = System_String.Concat(str0," ACCEPTED YOUR FRIEND REQUEST");
							SunsetCourt_Social.Info(this,pSVar10,pMVar14);
							pSVar10 = System_String.Concat(str0," ACCEPTED YOUR FRIEND REQUEST");
							iVar4 = 1;
							ppSVar17 = &"NEW FRIEND";
							goto LAB_0287db0c;
						}
						bVar1 = System_String.op_Equality(type,"FDEC");
						if (bVar1) {
							if (this.RequestSent == null) goto LAB_0287e844;
							bVar1 = System_Collections_Generic_HashSet<__Canon>.Remove(this.RequestSent, pIVar20.klass,  Method_System_Collections_Generic_HashSet<string>_Remove__);
							if (this.asked == null) goto LAB_0287e844;
							bVar2 = System_Collections_Generic_List<__Canon>.Remove(this.asked, pIVar20.klass,  Method_System_Collections_Generic_List<string>_Remove__);
							if (bVar2) {
								SunsetCourt_Social.SaveAsked(this,method_07);
							}
							else if (!bVar1) goto LAB_0287e50c;
							ppSVar17 = &" DECLINED YOUR FRIEND REQUEST";
							goto LAB_0287e4f0;
						}
						bVar1 = System_String.op_Equality(type,"SACC");
						if (!bVar1) {
							bVar1 = System_String.op_Equality(type,"SDEC");
							if (bVar1) {
								if (this.InviteSent == null) goto LAB_0287e844;
								bVar1 = System_Collections_Generic_HashSet<__Canon>.Remove(this.InviteSent, pIVar20.klass,  Method_System_Collections_Generic_HashSet<string>_Remove__);
								if (bVar1) {
									pMVar14 = 0x0;
									pSVar15 = System_String.Concat(str0," DECLINED THE SQUAD INVITE");
									SunsetCourt_Social.Info(this,pSVar15,pMVar14);
									bVar1 = SunsetCourt_Social.get_IsLeader(this,method_10);
									if (bVar1) {
										pSVar19 = this.Squad;
										if (pSVar19 == null) goto LAB_0287e844;
										if (pSVar19._size == 1) {
											if (this.InviteSent == null) goto LAB_0287e844;
											if (this.InviteSent._count == 0) {
												func_0x02888ee4(pSVar19,0);
											}
										}
									}
								}
							}
							goto LAB_0287e50c;
						}
						bVar1 = SunsetCourt_Social.get_IsLeader(this,method_08);
						if (!bVar1) goto LAB_0287e50c;
						if (this.InviteSent == null) goto LAB_0287e844;
						bVar1 = System_Collections_Generic_HashSet<__Canon>.Contains(this.InviteSent, pIVar20.klass,  Method_System_Collections_Generic_HashSet<string>_Contains__);
						if (!bVar1) goto LAB_0287e50c;
						if (this.InviteSent == null) goto LAB_0287e844;
						pMVar14 = Method_System_Collections_Generic_HashSet<string>_Remove__;
						System_Collections_Generic_HashSet<__Canon>.Remove(this.InviteSent, pIVar20.klass,  Method_System_Collections_Generic_HashSet<string>_Remove__);
						bVar1 = SunsetCourt_Social.InMySquad(this,pIVar20.klass,pMVar14);
						if (bVar1) goto LAB_0287e50c;
						pSVar19 = this.Squad;
						if (pSVar19 == null) goto LAB_0287e844;
						if (pSVar19._size < 4) {
							pIStack_70 = pIVar20.klass;
							pSStack_68 = 0x0;
							func_0x02614f88(&pIStack_70);
							pSStack_68 = str0;
							func_0x02614f88(&pSStack_68,str0);
							func_0x02888e7c(pSVar19,pIStack_70,pSStack_68, Method_System_Collections_Generic_List<Social_Person>_Add__);
							SunsetCourt_Social.BroadcastRoster(this,method_09);
							pMVar14 = 0x0;
							pSVar15 = System_String.Concat(str0," JOINED YOUR SQUAD");
							SunsetCourt_Social.Info(this,pSVar15,pMVar14);
							if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							pSVar9 = func_0x02888ddc(0);
							if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
								func_0x02615088(UnityEngine_Object_TypeInfo);
							}
							bVar1 = UnityEngine_Object.op_Inequality(pSVar9,null);
							if (!bVar1) goto LAB_0287e50c;
							if (pSVar9 == null) goto LAB_0287e844;
							bVar1 = SunsetCourt_NetSession.get_IsOnline(pSVar9);
							if (!bVar1) goto LAB_0287e50c;
							pIVar24 = pIVar20.klass;
							bVar1 = SunsetCourt_NetSession.get_InPrivate(pSVar9);
							pSVar15 = "SGO";
							if (bVar1) {
								pSVar5 = pSVar9._PrivateCode_k__BackingField;
								ppSVar17 = &"C:";
							}
							else {
								_fStack_58 = CONCAT44(pSVar9._CurrentLobby_k__BackingField,fStack_58);
								pSVar5 = System_Int32.ToString((int)&iStack_54);
								ppSVar17 = &"L:";
							}
							pSVar5 = System_String.Concat(*ppSVar17,pSVar5);
							goto LAB_0287e08c;
						}
						ppSVar17 = &"SFUL";
					}
					else {
						if (uVar16 == 0x44) {
							bVar1 = System_String.op_Equality(type,"SEND");
							if (!bVar1) goto LAB_0287e50c;
							pSVar10 = SunsetCourt_Social.get_LeaderId(this,method_04);
							pSVar15 = 0x0;
							bVar1 = System_String.op_Equality(pSVar10,pIVar20.klass);
							if (!bVar1) goto LAB_0287e50c;
							if (this.Squad == null) goto LAB_0287e844;
							func_0x02888ee4(this.Squad,0);
							ppSVar17 = &"THE SQUAD WAS DISBANDED";
							goto LAB_0287dfb0;
						}
		LAB_0287e03c:
						if (uVar3 != 0x51) goto LAB_0287e50c;
						pMVar14 = 0x0;
						bVar1 = System_String.op_Equality(type,"FREQ");
						if (!bVar1) goto LAB_0287e50c;
						bVar1 = SunsetCourt_Social.IsFriend(this,pIVar20.klass,pMVar14);
						if (!bVar1) {
							if (this.RequestSent == null) goto LAB_0287e844;
							bVar1 = System_Collections_Generic_HashSet<__Canon>.Contains(this.RequestSent, pIVar20.klass,  Method_System_Collections_Generic_HashSet<string>_Contains__);
							if (!bVar1) {
								if (this.asked == null) goto LAB_0287e844;
								bVar1 = System_Collections_Generic_List<__Canon>.Contains(this.asked, pIVar20.klass,  Method_System_Collections_Generic_List<string>_Contains__);
								if (!bVar1) {
									pSVar21 = this.Notices;
									pSVar12 =  func_0x02615454(System_Predicate<Social_Notice>_TypeInfo);
									pSVar15 = 0x0;
									System_Predicate<__Canon>.ctor(pSVar12,__this_00, (longlong)Method_SunsetCourt_Social_<>c__DisplayClass92_0_<Handle>b__0__, 0x0);
									if (pSVar21 == null) goto LAB_0287e844;
									System_Collections_Generic_List<__Canon>.RemoveAll(pSVar21,pSVar12, 0x0);
									pSVar13 =  func_0x02615454(SunsetCourt_Social_Notice_TypeInfo);
									System_Object.ctor(pSVar13);
									if (pSVar13 == null) goto LAB_0287e844;
									pSVar13.kind = 0;
									pSVar13.id = pIVar20.klass;
									func_0x02614f88();
									pSVar13.name = str0;
									func_0x02614f88(&pSVar13.name,str0);
									pMVar14 = 0x0;
									pSVar10 = System_String.Concat(str0," SENT YOU A FRIEND REQUEST");
									pSVar13.text = pSVar10;
									func_0x02614f88();
									SunsetCourt_Social.AddNotice(this,pSVar13,pMVar14);
									pSVar10 = System_String.Concat(str0," SENT YOU A FRIEND REQUEST");
									iVar4 = 0;
									ppSVar17 = &"FRIEND REQUEST";
									goto LAB_0287db0c;
								}
							}
							SunsetCourt_Social.AddFriend(this,pIVar20.klass,str0,pSVar15);
							SunsetCourt_Social.Send(this,pIVar20.klass,"FACC", "",pSVar10);
							pSVar15 = " ARE NOW FRIENDS";
							pSVar10 = System_String.Concat("YOU AND ",str0," ARE NOW FRIENDS");
							goto LAB_0287e504;
						}
						ppSVar17 = &"FACC";
					}
					pIVar24 = pIVar20.klass;
					pSVar15 = *ppSVar17;
					pSVar5 = "";
				}
				else {
					if (uVar16 - 0x45 < 2) goto LAB_0287e50c;
					if (uVar16 != 0x47) goto LAB_0287e03c;
					pMVar14 = 0x0;
					bVar1 = System_String.op_Equality(type,"PING");
					if (!bVar1) {
						pMVar14 = 0x0;
						bVar1 = System_String.op_Equality(type,"PONG");
						if ((!bVar1) || ((bVar1 = SunsetCourt_Social.IsFriend(this,pIVar20.klass,pMVar14), !bVar1 && (bVar1 = SunsetCourt_Social.InMySquad(this,pIVar20.klass,pMVar14), !bVar1)))) goto LAB_0287e50c;
						if (this.Online == null) goto LAB_0287e844;
						bVar1 = System_Collections_Generic_Dictionary<__Canon,___Canon>.TryGetValue(this.Online,pIVar20.klass,&pSStack_80,  Method_System_Collections_Generic_Dictionary<string,_Social_Presence>_TryGetValue__);
						if (!bVar1) {
							__this_01 = this.Online;
							pIVar24 = pIVar20.klass;
							pSVar7 = func_0x02615454(SunsetCourt_Social_Presence_TypeInfo);
							*(undefined4 *)&pSVar7.field_0x14 = 0xffffffff;
							*(undefined8 *)&pSVar7[1].field_0x10 = 0xc479c000c479c000;
							System_Object.ctor(pSVar7);
							pSStack_80 = pSVar7;
							if (__this_01 == null) goto LAB_0287e844;
							System_Collections_Generic_Dictionary<__Canon,___Canon>.set_Item(__this_01, pIVar24,pSVar7,  Method_System_Collections_Generic_Dictionary<string,_Social_Presence>_set_Item__);
						}
						if (pSVar5 == null) goto LAB_0287e844;
						pMVar14 = 0x0;
						pSVar8 = System_String.Split(pSVar5,0x7c,0);
						pSVar7 = pSStack_80;
						if ((pSStack_80 == null) || (*(float *)&pSStack_80[1].field_0x10 = now, pSVar8 == null)) goto LAB_0287e844;
						if (pSVar8.Length == 0) {
							iVar4 = -1;
						}
						else {
							pMVar14 = 0x0;
							bVar1 = System_Int32.TryParse(pSVar8[0],&iStack_84);
							iVar4 = iStack_84;
							if (!bVar1) {
								iVar4 = -1;
							}
						}
						pSVar22 = pSStack_80;
						*(int *)&pSVar7.field_0x14 = iVar4;
						pSVar11 = "";
						if (1 < (int)pSVar8.Length) {
							pSVar15 = pSVar8[1];
							if (*(int *)&SunsetCourt_NetSession_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							pSVar11 =  SunsetCourt_NetSession.CleanCode(pSVar15);
						}
						if (pSVar22 == null) goto LAB_0287e844;
						pSVar22 = pSVar22 + 1;
						pSVar22.klass = pSVar11;
						func_0x02614f88(pSVar22);
						pSVar7 = pSStack_80;
						pSVar15 = "";
						if (2 < (int)pSVar8.Length) {
							pSVar15 = SunsetCourt_Social.Plain(pSVar8[2],0x28,pMVar14);
						}
						if (pSVar7 == null) goto LAB_0287e844;
						ppvVar23 = &pSVar7[1].monitor;
						*ppvVar23 = pSVar15;
						func_0x02614f88(ppvVar23);
						pSVar7 = pSStack_80;
						if (pSStack_80 == null) goto LAB_0287e844;
						bVar1 = true;
						if ((*(int *)&pSStack_80.field_0x14 < 0) && (*(int *)&pSStack_80.field_0x14 != -3)) {
							bVar1 = System_String.IsNullOrEmpty(pSStack_80[1].klass);
							bVar1 = !bVar1;
						}
						pSVar7.field_0x10 = bVar1;
						pSVar19 = this.Friends;
						pSVar6 =  func_0x02615454(System_Predicate<Social_Person>_TypeInfo);
						System_Predicate<Social_Person>.ctor(pSVar6,__this_00, (longlong)Method_SunsetCourt_Social_<>c__DisplayClass92_0_<Handle>b__6__, 0x0);
						if (pSVar19 == null) goto LAB_0287e844;
						iVar4 = System_Collections_Generic_List<Social_Person>.FindIndex(pSVar19,pSVar6,null);
						if (iVar4 < 0) goto LAB_0287e50c;
						if (this.Friends == null) goto LAB_0287e844;
						SVar25 = System_Collections_Generic_List<Social_Person>.get_Item(this.Friends,iVar4,null);
						bVar1 = System_String.op_Inequality(SVar25.name,str0);
						if (!bVar1) goto LAB_0287e50c;
						pIStack_70 = pIVar20.klass;
						pSVar19 = this.Friends;
						pSStack_68 = 0x0;
						func_0x02614f88(&pIStack_70);
						pSStack_68 = str0;
						func_0x02614f88(&pSStack_68,str0);
						if (pSVar19 == null) goto LAB_0287e844;
						SVar25.name = pSStack_68;
						SVar25.id = pIStack_70;
						System_Collections_Generic_List<Social_Person>.set_Item(pSVar19,iVar4,SVar25,null);
						pMVar14 = extraout_x1_04;
						goto LAB_0287d79c;
					}
					bVar1 = SunsetCourt_Social.IsFriend(this,pIVar20.klass,pMVar14);
					method_02 = extraout_x1_00;
					if ((!bVar1) && (bVar1 = SunsetCourt_Social.InMySquad(this,pIVar20.klass,pMVar14), method_02 = extraout_x1_01, !bVar1)) goto LAB_0287e50c;
					pIVar24 = pIVar20.klass;
					pSVar5 = SunsetCourt_Social.Where(0x1,method_02);
					pSVar15 = "PONG";
				}
		LAB_0287e08c:
				SunsetCourt_Social.Send(this,pIVar24,pSVar15,pSVar5,pSVar10);
				goto LAB_0287e50c;
			}
			if (uVar3 < 0x4b) goto LAB_0287e50c;
			if (uVar16 != 0x4b) {
				if (uVar16 == 0x4c) {
					bVar1 = System_String.op_Equality(type,"SFUL");
					if (!bVar1) goto LAB_0287e50c;
					if (this.joining == null) goto LAB_0287e844;
					pSVar15 =  Method_System_Collections_Generic_Dictionary<string,_float>_Remove__;
					bVar1 = System_Collections_Generic_Dictionary<__Canon,_float>.Remove(this.joining, pIVar20.klass,  Method_System_Collections_Generic_Dictionary<string,_float>_Remove__);
					if (!bVar1) goto LAB_0287e50c;
					ppSVar17 = &"THAT SQUAD IS FULL";
		LAB_0287dfb0:
					pSVar10 = *ppSVar17;
					goto LAB_0287e504;
				}
				if (uVar16 == 0x4d) {
					bVar1 = System_String.op_Equality(type,"FREM");
					if (!bVar1) goto LAB_0287e50c;
					pSVar19 = this.Friends;
					pSVar6 =  func_0x02615454(System_Predicate<Social_Person>_TypeInfo);
					System_Predicate<Social_Person>.ctor(pSVar6,__this_00, (longlong)Method_SunsetCourt_Social_<>c__DisplayClass92_0_<Handle>b__1__, 0x0);
					if (pSVar19 == null) goto LAB_0287e844;
					iVar4 = System_Collections_Generic_List<Social_Person>.RemoveAll(pSVar19,pSVar6,null);
					pMVar14 = extraout_x1;
					if (iVar4 < 1) goto LAB_0287e50c;
		LAB_0287d79c:
					SunsetCourt_Social.Save(this,pMVar14);
					goto LAB_0287e50c;
				}
				goto LAB_0287e03c;
			}
			bVar1 = System_String.op_Equality(type,"SKIK");
			if (!bVar1) goto LAB_0287e50c;
			pSVar10 = SunsetCourt_Social.get_LeaderId(this,method_06);
			pMVar14 = 0x0;
			bVar1 = System_String.op_Equality(pSVar10,pIVar20.klass);
			if (!bVar1) goto LAB_0287e50c;
			if (this.Squad == null) goto LAB_0287e844;
			func_0x02888ee4(this.Squad,0);
			SunsetCourt_Social.Info(this,"YOU WERE REMOVED FROM THE SQUAD",pMVar14);
			pSVar10 = System_String.Concat(str0," KICKED YOU FROM THE SQUAD");
			iVar4 = 3;
			ppSVar17 = &"REMOVED FROM SQUAD";
		LAB_0287db0c:
			pSVar5 = *ppSVar17;
			goto LAB_0287dc70;
		}
		if (uVar16 != 0x53) {
			if (uVar16 != 0x56) goto LAB_0287e50c;
			bVar1 = System_String.op_Equality(type,"SINV");
			if (bVar1) {
				pSVar21 = this.Notices;
				pSVar12 = func_0x02615454(System_Predicate<Social_Notice>_TypeInfo);
				pSVar15 = 0x0;
				System_Predicate<__Canon>.ctor(pSVar12,__this_00, (longlong)Method_SunsetCourt_Social_<>c__DisplayClass92_0_<Handle>b__2__, 0x0);
				if (pSVar21 == null) goto LAB_0287e844;
				System_Collections_Generic_List<__Canon>.RemoveAll(pSVar21,pSVar12,null);
				pSVar13 = func_0x02615454(SunsetCourt_Social_Notice_TypeInfo);
				System_Object.ctor(pSVar13);
				if (pSVar13 == null) goto LAB_0287e844;
				pSVar13.kind = 1;
				pSVar13.id = pIVar20.klass;
				func_0x02614f88();
				pSVar13.name = str0;
				func_0x02614f88(&pSVar13.name,str0);
				pMVar14 = 0x0;
				pSVar10 = System_String.Concat(str0," INVITED YOU TO SQUAD UP");
				pSVar13.text = pSVar10;
				func_0x02614f88();
				pSVar13.until = now + 60.0;
				SunsetCourt_Social.AddNotice(this,pSVar13,pMVar14);
				pSVar10 = System_String.Concat(str0," INVITED YOU TO THEIR SQUAD");
				iVar4 = 2;
				ppSVar17 = &"SQUAD INVITE";
				goto LAB_0287db0c;
			}
			pMVar14 = 0x0;
			bVar1 = System_String.op_Equality(type,"SLEV");
			if (((!bVar1) || (bVar1 = SunsetCourt_Social.get_IsLeader(this,method_05), !bVar1)) || (bVar1 = SunsetCourt_Social.InMySquad(this,pIVar20.klass,pMVar14), !bVar1)) goto LAB_0287e50c;
			pSVar19 = this.Squad;
			pSVar6 =  func_0x02615454(System_Predicate<Social_Person>_TypeInfo);
			System_Predicate<Social_Person>.ctor(pSVar6,__this_00, (longlong)Method_SunsetCourt_Social_<>c__DisplayClass92_0_<Handle>b__3__, 0x0);
			if (pSVar19 == null) goto LAB_0287e844;
			System_Collections_Generic_List<Social_Person>.RemoveAll(pSVar19,pSVar6,null);
			pSVar19 = this.Squad;
			if (pSVar19 == null) goto LAB_0287e844;
			pMVar14 = extraout_x1_02;
			if (pSVar19._size < 2) {
				func_0x02888ee4(pSVar19,0);
				pMVar14 = extraout_x1_03;
			}
			SunsetCourt_Social.BroadcastRoster(this,pMVar14);
			ppSVar17 = &" LEFT THE SQUAD";
		LAB_0287e4f0:
			pSVar15 = 0x0;
			pSVar10 = System_String.Concat(str0,*ppSVar17);
		LAB_0287e504:
			SunsetCourt_Social.Info(this,pSVar10,pSVar15);
			goto LAB_0287e50c;
		}
		bVar1 = System_String.op_Equality(type,"SROS");
		if (!bVar1) goto LAB_0287e50c;
		if (this.Squad == null) goto LAB_0287e844;
		if (this.Squad._size < 1) {
		LAB_0287de50:
			if (this.joining == null) goto LAB_0287e844;
			bVar1 = System_Collections_Generic_Dictionary<__Canon,_float>.TryGetValue(this.joining, pIVar20.klass,&fStack_58,  Method_System_Collections_Generic_Dictionary<string,_float>_TryGetValue__);
			if ((!bVar1) || (fStack_58 < now)) goto LAB_0287e50c;
			bVar1 = true;
		}
		else {
			pSVar15 = SunsetCourt_Social.get_LeaderId(this,method_03);
			bVar1 = System_String.op_Equality(pSVar15,pIVar20.klass);
			if (!bVar1) goto LAB_0287de50;
			bVar1 = false;
		}
		bVar1 = SunsetCourt_Social.ApplyRoster(this,pSVar5,pIVar20.klass,bVar1,pSVar10);
		if (bVar1) {
			if (this.joining == null) {
		LAB_0287e844:
				ThrowNullReferenceException();
			}
			System_Collections_Generic_Dictionary<__Canon,_float>.Remove(this.joining, pIVar20.klass,  Method_System_Collections_Generic_Dictionary<string,_float>_Remove__);
		}
		LAB_0287e50c:
		pSVar18 = this.Changed;
		if (pSVar18 != null) {
			(*(code *)pSVar18.invoke_impl)(pSVar18.method_code,pSVar18.method);
		}
		return;
	}

	public void Info(string text)
	{
		uint uVar1;
		SunsetCourt_Social___c_c *pSVar2;
		MethodInfo *pMVar3;
		SunsetCourt_Social_Notice_o *item;
		SunsetCourt_Social_Notice_array *pSVar4;
		System_Action_o *pSVar5;
		System_Collections_Generic_List_Social_Notice__o *pSVar6;
		System_Predicate_T__o *__this_00;
		Il2CppClass *object;
		float fVar7;

		pSVar6 = this.Notices;
		if (*(int *)&SunsetCourt_Social_<>c_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		__this_00 = *(System_Predicate_T__o **)&SunsetCourt_Social_<>c_TypeInfo.interfaceOffsets.offset;
		if (__this_00 == null) {
			object = SunsetCourt_Social_<>c_TypeInfo.interfaceOffsets.interfaceType;
			__this_00 = func_0x02615454(System_Predicate<Social_Notice>_TypeInfo);
			System_Predicate<__Canon>.ctor(__this_00,object, (longlong)Method_SunsetCourt_Social_<>c_<Info>b__93_0__,null);
			pSVar2 = SunsetCourt_Social_<>c_TypeInfo;
			*(System_Predicate_T__o **)&SunsetCourt_Social_<>c_TypeInfo.interfaceOffsets.offset = __this_00;
			func_0x02614f88(&pSVar2.interfaceOffsets.offset,__this_00);
		}
		if (pSVar6 != null) {
			System_Collections_Generic_List<__Canon>.RemoveAll(pSVar6,__this_00,null);
			pSVar6 = this.Notices;
			item = func_0x02615454(SunsetCourt_Social_Notice_TypeInfo);
			System_Object.ctor(item);
			if (item != null) {
				item.text = text;
				item.kind = 2;
				func_0x02614f88(&item.text,text);
				fVar7 = UnityEngine_Time.get_unscaledTime();
				item.until = fVar7 + 5.0;
				pMVar3 = Method_System_Collections_Generic_List<Social_Notice>_Add__;
				if (pSVar6 != null) {
					pSVar4 = pSVar6._items;
					pSVar6._version = pSVar6._version + 1;
					if (pSVar4 != null) {
						uVar1 = pSVar6._size;
						if (uVar1 < (uint)pSVar4.Length) {
							pSVar6._size = uVar1 + 1;
							pSVar4[(int)uVar1] = item;
							func_0x02614f88(pSVar4.m_Items + (int)uVar1,item);
						}
						else {
							System_Collections_Generic_List<__Canon>.AddWithResize(pSVar6,item, *(MethodInfo_35D41F4 **)(*(long *)(pMVar3 + 0x38) + 0x58));
						}
						pSVar5 = this.Changed;
						if (pSVar5 != null) {
							(*(code *)pSVar5.invoke_impl)(pSVar5.method_code,pSVar5.method);
							return;
						}
						return;
					}
				}
			}
		}
		ThrowNullReferenceException();
	}

	private static string Clean(string s)
	{
		int iVar1;
		MethodInfo *pMVar2;
		uint uVar3;
		bool bVar4;
		System_String_o *pSVar5;
		System_String_o *pSVar6;
		long lVar7;
		long *plVar8;
		undefined8 uVar9;
		undefined8 uVar10;
		undefined8 uVar11;
		ushort *puVar12;
		ulong uVar13;
		ushort *puVar14;
		Il2CppClass *pIVar15;
		uint uVar16;
		long lVar17;
		int iVar18;
		undefined1 auVar19 [16];
		undefined1 auStack_2a0 [520];
		long lStack_98;
		long lStack_90;
		undefined8 uStack_88;
		long lStack_80;
		undefined8 uStack_78;
		long lStack_68;

		bVar4 = System_String.IsNullOrEmpty(s);
		if (bVar4) {
			return "PLAYER";
		}
		lVar17 = tpidr_el0;
		lStack_68 = *(long *)(lVar17 + 0x28);
		uStack_88 = 0;
		lStack_90 = 0;
		uStack_78 = 0;
		lStack_80 = 0;
		if (pSVar5 == null) {
			func_0x02614fe8(&System_ArgumentNullException_TypeInfo);
			uVar9 = func_0x02615454();
			uVar10 = func_0x02614fe8(&"oldValue");
			FUN_048761ac(uVar9,uVar10,0);
		}
		else {
			if (pSVar5._stringLength != 0) {
				if (pIVar15 == null) {
					pIVar15 = string_TypeInfo.interfaceOffsets.interfaceType;
				}
				lStack_98 = lVar17;
				func_0x05c33a50(auStack_2a0,0,0x200);
				FUN_03e8e300(&lStack_90,auStack_2a0,0x80,0);
				uVar16 = pSVar5._stringLength;
				iVar1 = pSVar6._stringLength - uVar16;
				if (-1 < iVar1) {
					iVar18 = 0;
					do {
						if (0 < (int)uVar16) {
							uVar13 = (ulong)uVar16;
							puVar12 = &pSVar6._firstChar + iVar18;
							puVar14 = &pSVar5._firstChar;
							do {
								if (*puVar12 != *puVar14) {
									iVar18 = iVar18 + 1;
									goto LAB_047d6d74;
								}
								uVar13 = uVar13 - 1;
								puVar12 = puVar12 + 1;
								puVar14 = puVar14 + 1;
							} while (uVar13 != 0);
						}
						uVar3 = (uint)uStack_78;
						lVar17 = (long)(int)(uint)uStack_78;
						if ((int)(uint)uStack_88 <= (int)(uint)uStack_78) {
							lVar7 = *(long *)(Method_System_Collections_Generic_ValueListBuilder<int>_Append__ + 0x38);
							if (lVar7 == 0) {
								lVar7 = func_0x02650e78(Method_System_Collections_Generic_ValueListBuilder<int>_Append__);
							}
							FUN_03e8dce0(&lStack_90,*(undefined8 *)(lVar7 + 8));
						}
						if ((uint)uStack_88 <= uVar3) {
							goto LAB_047d6f3c;
						}
						*(int *)(lStack_90 + lVar17 * 4) = iVar18;
						uVar16 = pSVar5._stringLength;
						uStack_78 = CONCAT44(uStack_78._4_4_,uVar3 + 1);
						iVar18 = uVar16 + iVar18;
		LAB_047d6d74:
					} while (iVar18 <= iVar1);
				}
				lVar17 = lStack_98;
				if ((uint)uStack_78 != 0) {
					auVar19 = FUN_03e8de1c(&lStack_90,0);
					pSVar6 = FUN_047d7018(pSVar6,uVar16,pIVar15,auVar19._0_8_,auVar19._8_8_);
					lVar17 = lStack_98;
					pMVar2 = Method_System_Collections_Generic_ValueListBuilder<int>_Dispose__;
					if (lStack_80 != 0) {
						lVar7 = *(long *)(Method_System_Collections_Generic_ValueListBuilder<int>_Dispose__ + 0x38);
						if (lVar7 == 0) {
							lVar7 = func_0x02650e78(Method_System_Collections_Generic_ValueListBuilder<int>_Dispose__);
						}
						if (*(int *)(*(long *)(lVar7 + 0x38) + 0xdc) == 0) {
							func_0x02615088();
						}
						lVar7 = *(long *)(*(long *)(pMVar2 + 0x38) + 0x30);
						plVar8 = *(long **)(lVar7 + 0x38);
						if (plVar8 == (long *)0x0) {
							plVar8 = (long *)func_0x02650e78(lVar7);
						}
						if (*(int *)(*plVar8 + 0xdc) == 0) {
							func_0x02615088();
						}
						plVar8 = (long *)**(long **)(**(long **)(lVar7 + 0x38) + 0x98);
						if (plVar8 == (long *)0x0) {
							goto LAB_047d6f3c;
						}
						(**(code **)(*plVar8 + 0x180))(plVar8,lStack_80,0,*(undefined8 *)(*plVar8 + 0x188));
					}
				}
				if (*(long *)(lVar17 + 0x28) == lStack_68) {
					return pSVar6;
				}
				goto LAB_047d6f3c;
			}
			func_0x02614fe8(&System_ArgumentException_TypeInfo);
			uVar9 = func_0x02615454();
			uVar10 = func_0x02614fe8(&"String cannot be of zero length.");
			uVar11 = func_0x02614fe8(&"oldValue");
			FUN_04874afc(uVar9,uVar10,uVar11,0);
		}
		if (*(long *)(lVar17 + 0x28) == lStack_68) {
			uVar10 = func_0x02614fe8(&Method_System_String_Replace__);
			FUN_02615078(uVar9,uVar10);
		}
		LAB_047d6f3c:
		FUN_05c33a60();
	}

	private static string SafeName(string s)
	{
		System_String_o *pSVar1;
		System_String_o *pSVar2;
		MethodInfo *extraout_x1;

		if (*(int *)&SunsetCourt_PlayerProfile_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_PlayerProfile_TypeInfo,method);
		}
		pSVar2 = SunsetCourt_PlayerProfile.Sanitize(s);
		if (pSVar2 != null) {
			pSVar1 = "PLAYER";
			if (0 < pSVar2._stringLength) {
				pSVar1 = pSVar2;
			}
			return pSVar1;
		}
		ThrowNullReferenceException();
	}

	private static string Plain(string s, int max)
	{
		bool bVar1;
		bool bVar2;
		ushort c;
		int iVar3;
		System_Text_StringBuilder_o *this;
		System_String_o *pSVar4;
		int index;

		bVar1 = System_String.IsNullOrEmpty(s);
		if (bVar1) {
			return "";
		}
		this = func_0x02615454(System_Text_StringBuilder_TypeInfo);
		System_Text_StringBuilder.ctor(this);
		if (s != null) {
			if (0 < s._stringLength) {
				bVar1 = false;
				index = 0;
				do {
					c = System_String.get_Chars(s,index);
					if ((c | 2) != 0x3e) {
						if (!bVar1) {
							if (*(int *)&char_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							bVar1 = true;
						}
						bVar2 = System_Char.IsControl(c);
						if (!bVar2) {
							if (this == null) goto LAB_0287ed7c;
							iVar3 = System_Text_StringBuilder.get_Length(this);
							if (iVar3 < max) {
								System_Text_StringBuilder.Append(this,c);
							}
						}
					}
					index = index + 1;
				} while (index < s._stringLength);
			}
			if (this != null) {
				pSVar4 =  (*(code *)(this.klass.vtable)._2_GetHashCode.method) (this,(this.klass.vtable)._3_ToString.methodPtr);
				return pSVar4;
			}
		}
		LAB_0287ed7c:
		ThrowNullReferenceException();
	}

	private void Load()
	{
		uint uVar1;
		SunsetCourt_Social_Person_o item;
		MethodInfo *pMVar2;
		int iVar3;
		System_String_o *pSVar4;
		System_String_array *pSVar5;
		MethodInfo *method_00;
		System_Collections_Generic_List_Social_Person__o *pSVar6;
		SunsetCourt_Social_Person_array *pSVar7;
		uint uVar8;
		System_String_o *pSStack_60;
		System_String_o *pSStack_58;

		pSVar6 = this.Friends;
		pSStack_60 = 0x0;
		pSStack_58 = 0x0;
		if (pSVar6 != null) {
			iVar3 = pSVar6._size;
			pSVar6._size = 0;
			pSVar6._version = pSVar6._version + 1;
			if (0 < iVar3) {
				System_Array.Clear(pSVar6._items,0,iVar3);
			}
			pSVar4 = UnityEngine_PlayerPrefs.GetString("Courtwork.Friends","");
			if ((pSVar4 != null) && (pSVar5 = System_String.Split(pSVar4,0x3b,0), pSVar5 != null)) {
				uVar1 = (uint)pSVar5.Length;
				if (0 < (int)uVar1) {
					uVar8 = 0;
					do {
						if (uVar1 <= uVar8) {
		LAB_02878768:
							ThrowIndexOutOfRangeException();
						}
						pSVar4 = pSVar5[(int)uVar8];
						if (pSVar4 == null) goto LAB_02878764;
						iVar3 = System_String.IndexOf(pSVar4,0x7e);
						if (0 < iVar3) {
							pSVar6 = this.Friends;
							pSStack_60 = 0x0;
							pSStack_58 = 0x0;
							pSStack_60 = System_String.Substring(pSVar4,0,iVar3);
							func_0x02614f88(&pSStack_60,pSStack_60);
							pSVar4 = System_String.Substring(pSVar4,iVar3 + 1);
							pSStack_58 = SunsetCourt_Social.SafeName(pSVar4,method_00);
							func_0x02614f88(&pSStack_58,pSStack_58);
							pMVar2 = Method_System_Collections_Generic_List<Social_Person>_Add__;
							if (pSVar6 == null) goto LAB_02878764;
							item.name = pSStack_58;
							item.id = pSStack_60;
							pSVar7 = pSVar6._items;
							pSVar6._version = pSVar6._version + 1;
							if (pSVar7 == null) goto LAB_02878764;
							uVar1 = pSVar6._size;
							if (uVar1 < (uint)pSVar7.Length) {
								pSVar6._size = uVar1 + 1;
								if ((uint)pSVar7.Length <= uVar1) goto LAB_02878768;
								pSVar7[(int)uVar1].id = pSStack_60;
								pSVar7[(int)uVar1].name = pSStack_58;
								func_0x02614f88(pSVar7.m_Items + (int)uVar1,0);
							}
							else {
								System_Collections_Generic_List<Social_Person>.AddWithResize(pSVar6,item,*(MethodInfo_367C370 **)(*(long *)(pMVar2 + 0x38) + 0x58));
							}
						}
						uVar1 = (uint)pSVar5.Length;
						uVar8 = uVar8 + 1;
					} while ((int)uVar8 < (int)uVar1);
				}
				return;
			}
		}
		LAB_02878764:
		ThrowNullReferenceException();
	}

	private void Save()
	{
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		System_Collections_Generic_List_T__o *__this_00;
		System_String_o *pSVar4;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		System_Object_array *pSVar5;
		undefined1 auStack_80 [8];
		undefined8 uStack_78;
		char cStack_70;
		undefined7 uStack_6f;
		System_String_o *pSStack_68;
		undefined1 auStack_60 [16];
		System_Object_array *pSStack_50;
		System_String_o *pSStack_48;

		__this_00 =  func_0x02615454(System_Collections_Generic_List<string>_TypeInfo,method);
		System_Collections_Generic_List<__Canon>.ctor(__this_00,Method_System_Collections_Generic_List<string>__ctor__);
		System_Collections_Generic_List<Social_Person>.GetEnumerator(auStack_80,this.Friends, 0x0);
		auStack_60._8_8_ = uStack_78;
		pSStack_50 = CONCAT71(uStack_6f,cStack_70);
		uStack_78._0_4_ = 0;
		uStack_78._4_4_ = 0;
		cStack_70 = '\0';
		auStack_60._0_8_ = auStack_80;
		pSStack_48 = pSStack_68;
		auStack_80 = (undefined1  [8])auStack_60;
		while( true ) {
			bVar3 = System_Collections_Generic_List_Enumerator<Social_Person>.MoveNext(auStack_60, 0x0);
			pSVar5 = pSStack_50;
			if (!bVar3) {
				System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_80, 0x0);
				if (cStack_70 == '\0') {
					pSVar4 = System_String.Join(";", __this_00);
					UnityEngine_PlayerPrefs.SetString("Courtwork.Friends",pSVar4);
					UnityEngine_PlayerPrefs.Save();
					return;
				}
				FUN_0264fc44();
			}
			pSVar4 = SunsetCourt_Social.Clean(pSStack_48,method_00);
			pSVar4 = System_String.Concat(pSVar5,"~",pSVar4);
			pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
			if (__this_00 == null) break;
			pSVar5 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			if (pSVar5 == null) break;
			uVar1 = __this_00._size;
			if (uVar1 < (uint)pSVar5.Length) {
				__this_00._size = uVar1 + 1;
				pSVar5[(int)uVar1] = pSVar4;
				func_0x02614f88();
			}
			else {
				System_Collections_Generic_List<__Canon>.AddWithResize(__this_00,pSVar4, *(MethodInfo_35D41F4 **)(*(long *)(pMVar2 + 0x38) + 0x58));
			}
		}
		ThrowNullReferenceException();
	}

	private void LoadAsked()
	{
		int length;
		uint uVar1;
		MethodInfo *pMVar2;
		bool bVar3;
		System_String_o *pSVar4;
		System_String_array *pSVar5;
		System_Collections_Generic_List_string__o *pSVar6;
		System_String_array *pSVar7;
		uint uVar8;

		pSVar6 = this.asked;
		if (pSVar6 != null) {
			length = pSVar6._size;
			pSVar6._size = 0;
			pSVar6._version = pSVar6._version + 1;
			if (0 < length) {
				System_Array.Clear(pSVar6._items,0,length);
			}
			pSVar4 = UnityEngine_PlayerPrefs.GetString("Courtwork.FriendAsks","");
			if ((pSVar4 != null) && (pSVar5 = System_String.Split(pSVar4,0x3b,0), pSVar5 != null)) {
				uVar1 = (uint)pSVar5.Length;
				if (0 < (int)uVar1) {
					uVar8 = 0;
					do {
						if (uVar1 <= uVar8) {
		LAB_02878920:
							ThrowIndexOutOfRangeException();
						}
						pSVar4 = pSVar5[(int)uVar8];
						if (pSVar4 == null) goto LAB_0287891c;
						if (0 < pSVar4._stringLength) {
							pSVar6 = this.asked;
							if (pSVar6 == null) goto LAB_0287891c;
							if ((pSVar6._size < 0x40) && (bVar3 = System_Collections_Generic_List<__Canon>.Contains(pSVar6, pSVar4,  Method_System_Collections_Generic_List<string>_Contains__), pMVar2 = Method_System_Collections_Generic_List<string>_Add__, !bVar3)) {
								pSVar6 = this.asked;
								if (pSVar6 == null) goto LAB_0287891c;
								pSVar7 = pSVar6._items;
								pSVar6._version = pSVar6._version + 1;
								if (pSVar7 == null) goto LAB_0287891c;
								uVar1 = pSVar6._size;
								if (uVar1 < (uint)pSVar7.Length) {
									pSVar6._size = uVar1 + 1;
									if ((uint)pSVar7.Length <= uVar1) goto LAB_02878920;
									pSVar7[(int)uVar1] = pSVar4;
									func_0x02614f88(pSVar7.m_Items + (int)uVar1,pSVar4);
								}
								else {
									System_Collections_Generic_List<__Canon>.AddWithResize(pSVar6,pSVar4,*(MethodInfo_35D41F4 **)(*(long *)(pMVar2 + 0x38) + 0x58));
								}
							}
						}
						uVar1 = (uint)pSVar5.Length;
						uVar8 = uVar8 + 1;
					} while ((int)uVar8 < (int)uVar1);
				}
				return;
			}
		}
		LAB_0287891c:
		ThrowNullReferenceException();
	}

	private void SaveAsked()
	{
		System_String_o *value;

		value = System_String.Join(";", this.asked);
		UnityEngine_PlayerPrefs.SetString("Courtwork.FriendAsks",value);
		if (pcRam00000000063b9948 == (code *)0x0) {
			pcRam00000000063b9948 = (code *)func_0x02614fa0(&UNK_01136ae1 /* constant table: int[] {1953066581, 1735279993, 778399337, 2036427856} */);
		}
		(*pcRam00000000063b9948)();
		return;
	}

	private void LoadBlocked()
	{
		int length;
		uint uVar1;
		System_String_o *__this_00;
		System_String_array *pSVar2;
		System_String_array *pSVar3;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *extraout_x1_02;
		MethodInfo *pMVar4;
		System_Collections_Generic_List_Social_Blocked__o *pSVar5;
		SunsetCourt_Social_Blocked_array *pSVar6;
		uint uVar7;
		System_String_o *pSStack_88;
		System_String_o *pSStack_80;
		System_String_o *pSStack_78;
		SunsetCourt_Social_Blocked_o SStack_70;

		pSVar5 = this.BlockedPlayers;
		pSStack_88 = 0x0;
		pSStack_80 = 0x0;
		pSStack_78 = 0x0;
		if (pSVar5 != null) {
			length = pSVar5._size;
			pSVar5._size = 0;
			pSVar5._version = pSVar5._version + 1;
			if (0 < length) {
				System_Array.Clear(pSVar5._items,0,length);
			}
			__this_00 = UnityEngine_PlayerPrefs.GetString("Courtwork.Blocked","");
			if ((__this_00 != null) && (pSVar2 = System_String.Split(__this_00,0x3b,0), pSVar2 != null)) {
				uVar1 = (uint)pSVar2.Length;
				pMVar4 = extraout_x1;
				if (0 < (int)uVar1) {
					uVar7 = 0;
					do {
						if (uVar1 <= uVar7) goto LAB_02878b78;
						if ((pSVar2[(int)uVar7] == null) || (pSVar3 = System_String.Split(pSVar2[(int)uVar7],0x7e,0), pSVar3 == null)) goto LAB_02878b74;
						pMVar4 = extraout_x1_00;
						if (2 < (int)pSVar3.Length) {
							if (pSVar3[0] == null) goto LAB_02878b74;
							if (pSVar3[0]._stringLength != 0) {
								pSVar5 = this.BlockedPlayers;
								if (pSVar5 == null) goto LAB_02878b74;
								if (pSVar5._size < 200) {
									pSStack_80 = 0x0;
									pSStack_78 = 0x0;
									pSStack_88 = pSVar3[0];
									func_0x02614f88(&pSStack_88);
									if ((pSVar3.Length & 0xfffffffe) == 0) {
		LAB_02878b78:
										ThrowIndexOutOfRangeException();
									}
									pSStack_80 = pSVar3[1];
									func_0x02614f88(&pSStack_80);
									if ((uint)pSVar3.Length < 3) goto LAB_02878b78;
									pSStack_78 = SunsetCourt_Social.SafeName(pSVar3[2],method_00);
									func_0x02614f88(&pSStack_78,pSStack_78);
									pMVar4 = Method_System_Collections_Generic_List<Social_Blocked>_Add__;
									pSVar6 = pSVar5._items;
									pSVar5._version = pSVar5._version + 1;
									if (pSVar6 == null) goto LAB_02878b74;
									uVar1 = pSVar5._size;
									if (uVar1 < (uint)pSVar6.Length) {
										pSVar5._size = uVar1 + 1;
										if ((uint)pSVar6.Length <= uVar1) goto LAB_02878b78;
										pSVar6[(int)uVar1].name = pSStack_78;
										pSVar6[(int)uVar1].alt = pSStack_80;
										pSVar6[(int)uVar1].id = pSStack_88;
										func_0x02614f88(pSVar6.m_Items + (int)uVar1,0);
										pMVar4 = extraout_x1_01;
									}
									else {
										SStack_70.alt = pSStack_80;
										SStack_70.id = pSStack_88;
										SStack_70.name = pSStack_78;
										System_Collections_Generic_List<Social_Blocked>.AddWithResize(pSVar5,&SStack_70, *(MethodInfo_3679E10 **)(*(long *)(pMVar4 + 0x38) + 0x58));
										pMVar4 = extraout_x1_02;
									}
								}
							}
						}
						uVar1 = (uint)pSVar2.Length;
						uVar7 = uVar7 + 1;
					} while ((int)uVar7 < (int)uVar1);
				}
				SunsetCourt_Social.RebuildBlocked(this,pMVar4);
				return;
			}
		}
		LAB_02878b74:
		ThrowNullReferenceException();
	}

	private void SaveBlocked()
	{
		uint uVar1;
		MethodInfo *pMVar2;
		undefined8 uVar3;
		System_String_o *s;
		bool bVar4;
		System_Collections_Generic_List_T__o *__this_00;
		System_String_array *values;
		System_String_o *pSVar5;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		System_Object_array *pSVar6;
		undefined1 auStack_b8 [8];
		undefined8 uStack_b0;
		char cStack_a8;
		undefined7 uStack_a7;
		System_String_o *pSStack_a0;
		System_String_o *pSStack_98;
		undefined1 auStack_90 [24];
		undefined8 uStack_78;
		System_String_o *pSStack_70;

		pSStack_70 = 0x0;
		auStack_90._8_8_ = (void *)0x0;
		auStack_90._0_8_ = 0x0;
		uStack_78._0_4_ = 0;
		uStack_78._4_4_ = 0;
		auStack_90._16_8_ = 0x0;
		__this_00 =  func_0x02615454(System_Collections_Generic_List<string>_TypeInfo,method);
		System_Collections_Generic_List<__Canon>.ctor(__this_00,Method_System_Collections_Generic_List<string>__ctor__);
		System_Collections_Generic_List<Social_Blocked>.GetEnumerator(auStack_b8,this.BlockedPlayers, 0x0);
		auStack_90._8_8_ = uStack_b0;
		auStack_90._16_8_ = CONCAT71(uStack_a7,cStack_a8);
		uStack_b0._0_4_ = 0;
		uStack_b0._4_4_ = 0;
		auStack_90._0_8_ = auStack_b8;
		uStack_78 = pSStack_a0;
		pSStack_70 = pSStack_98;
		cStack_a8 = '\0';
		auStack_b8 = (undefined1  [8])auStack_90;
		while( true ) {
			bVar4 = System_Collections_Generic_List_Enumerator<Social_Blocked>.MoveNext(auStack_90, 0x0);
			s = pSStack_70;
			pSVar5 = uStack_78;
			uVar3 = auStack_90._16_8_;
			if (!bVar4) {
				System_Collections_Generic_List_Enumerator<__Il2CppFullySharedGenericType>.Dispose(auStack_b8, 0x0);
				if (cStack_a8 == '\0') {
					pSVar5 = System_String.Join(";", __this_00);
					UnityEngine_PlayerPrefs.SetString("Courtwork.Blocked",pSVar5);
					UnityEngine_PlayerPrefs.Save();
					return;
				}
				FUN_0264fc44();
			}
			values = func_0x02614ff8(string___TypeInfo,5);
			values[0] = uVar3;
			func_0x02614f88(values.m_Items,uVar3);
			values[1] = "~";
			func_0x02614f88();
			values[2] = pSVar5;
			func_0x02614f88(values.m_Items + 2,pSVar5);
			values[3] = "~";
			func_0x02614f88();
			pSVar5 = SunsetCourt_Social.Clean(s,method_00);
			values[4] = pSVar5;
			func_0x02614f88();
			pSVar5 = System_String.Concat(values);
			pMVar2 = Method_System_Collections_Generic_List<string>_Add__;
			if (__this_00 == null) break;
			pSVar6 = __this_00._items;
			__this_00._version = __this_00._version + 1;
			if (pSVar6 == null) break;
			uVar1 = __this_00._size;
			if (uVar1 < (uint)pSVar6.Length) {
				__this_00._size = uVar1 + 1;
				pSVar6[(int)uVar1] = pSVar5;
				func_0x02614f88();
			}
			else {
				System_Collections_Generic_List<__Canon>.AddWithResize(__this_00,pSVar5, *(MethodInfo_35D41F4 **)(*(long *)(pMVar2 + 0x38) + 0x58));
			}
		}
		ThrowNullReferenceException();
	}

	public void .ctor()
	{
		System_Collections_Generic_List_string__c *pSVar1;
		System_Collections_Generic_List_Social_Person__o *pSVar2;
		System_Collections_Generic_List_Social_Notice__o *__this_00;
		System_Collections_Generic_HashSet_string__o *pSVar3;
		System_Collections_Generic_Dictionary_string__Social_Presence__o *__this_01;
		System_Collections_Generic_List_string__o *__this_02;
		System_Collections_Generic_Dictionary_string__float__o *__this_03;
		System_Collections_Generic_List_Social_Blocked__o *__this_04;
		System_Collections_Generic_Dictionary_string__Social_Flow__o *__this_05;
		MethodInfo *extraout_x1;

		pSVar2 =  func_0x02615454(System_Collections_Generic_List<Social_Person>_TypeInfo,method);
		System_Collections_Generic_List<Social_Person>.ctor(pSVar2, Method_System_Collections_Generic_List<Social_Person>__ctor__);
		this.Friends = pSVar2;
		func_0x02614f88(&this.Friends,pSVar2);
		__this_00 =  func_0x02615454(System_Collections_Generic_List<Social_Notice>_TypeInfo);
		System_Collections_Generic_List<__Canon>.ctor(__this_00, Method_System_Collections_Generic_List<Social_Notice>__ctor__);
		this.Notices = __this_00;
		func_0x02614f88(&this.Notices,__this_00);
		pSVar3 =  func_0x02615454(System_Collections_Generic_HashSet<string>_TypeInfo);
		System_Collections_Generic_HashSet<__Canon>.ctor(pSVar3, Method_System_Collections_Generic_HashSet<string>__ctor__);
		this.RequestSent = pSVar3;
		func_0x02614f88(&this.RequestSent,pSVar3);
		pSVar3 =  func_0x02615454(System_Collections_Generic_HashSet<string>_TypeInfo);
		System_Collections_Generic_HashSet<__Canon>.ctor(pSVar3, Method_System_Collections_Generic_HashSet<string>__ctor__);
		this.InviteSent = pSVar3;
		func_0x02614f88(&this.InviteSent,pSVar3);
		__this_01 =  func_0x02615454(System_Collections_Generic_Dictionary<string,_Social_Presence>_TypeInfo);
		System_Collections_Generic_Dictionary<__Canon,___Canon>.ctor(__this_01,  Method_System_Collections_Generic_Dictionary<string,_Social_Presence>__ctor__);
		this.Online = __this_01;
		func_0x02614f88(&this.Online,__this_01);
		pSVar2 =  func_0x02615454(System_Collections_Generic_List<Social_Person>_TypeInfo);
		System_Collections_Generic_List<Social_Person>.ctor(pSVar2, Method_System_Collections_Generic_List<Social_Person>__ctor__);
		this.Squad = pSVar2;
		func_0x02614f88(&this.Squad,pSVar2);
		pSVar1 = System_Collections_Generic_List<string>_TypeInfo;
		this.lastLobby = -2;
		__this_02 = func_0x02615454(pSVar1);
		System_Collections_Generic_List<__Canon>.ctor(__this_02, Method_System_Collections_Generic_List<string>__ctor__);
		this.asked = __this_02;
		func_0x02614f88(&this.asked,__this_02);
		__this_03 =  func_0x02615454(System_Collections_Generic_Dictionary<string,_float>_TypeInfo);
		System_Collections_Generic_Dictionary<__Canon,_float>.ctor(__this_03,  Method_System_Collections_Generic_Dictionary<string,_float>__ctor__);
		this.joining = __this_03;
		func_0x02614f88(&this.joining,__this_03);
		pSVar2 =  func_0x02615454(System_Collections_Generic_List<Social_Person>_TypeInfo);
		System_Collections_Generic_List<Social_Person>.ctor(pSVar2, Method_System_Collections_Generic_List<Social_Person>__ctor__);
		this.rosterTmp = pSVar2;
		func_0x02614f88(&this.rosterTmp,pSVar2);
		pSVar3 =  func_0x02615454(System_Collections_Generic_HashSet<string>_TypeInfo);
		System_Collections_Generic_HashSet<__Canon>.ctor(pSVar3, Method_System_Collections_Generic_HashSet<string>__ctor__);
		this.LobbyInviteSent = pSVar3;
		func_0x02614f88(&this.LobbyInviteSent,pSVar3);
		__this_04 =  func_0x02615454(System_Collections_Generic_List<Social_Blocked>_TypeInfo);
		System_Collections_Generic_List<Social_Blocked>.ctor(__this_04, Method_System_Collections_Generic_List<Social_Blocked>__ctor__);
		this.BlockedPlayers = __this_04;
		func_0x02614f88(&this.BlockedPlayers,__this_04);
		pSVar3 =  func_0x02615454(System_Collections_Generic_HashSet<string>_TypeInfo);
		System_Collections_Generic_HashSet<__Canon>.ctor(pSVar3, Method_System_Collections_Generic_HashSet<string>__ctor__);
		this.blockedIds = pSVar3;
		func_0x02614f88(&this.blockedIds,pSVar3);
		__this_05 =  func_0x02615454(System_Collections_Generic_Dictionary<string,_Social_Flow>_TypeInfo);
		System_Collections_Generic_Dictionary<__Canon,___Canon>.ctor(__this_05,  Method_System_Collections_Generic_Dictionary<string,_Social_Flow>__ctor__);
		this.flows = __this_05;
		func_0x02614f88(&this.flows,__this_05);
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return;
	}
}

