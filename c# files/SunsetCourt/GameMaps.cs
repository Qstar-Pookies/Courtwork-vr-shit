// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: 
public struct GameMaps.Info // TypeDefIndex: 2014
{
	// Fields
	public string name; // 0x0
	public string shortName; // 0x8
	public string blurb; // 0x10
	public string scene; // 0x18
	public string shots; // 0x20
	public int firstLobby; // 0x28
	public int lobbies; // 0x2C
	public int teamFirst; // 0x30
	public string address; // 0x38
	public string[] lobbyNames; // 0x40
	public bool retired; // 0x48
	public bool mini; // 0x49
	public int ruleset; // 0x4C
	public bool noFour; // 0x50

	// Properties
	public bool Online { get; }

	// Methods

	public bool get_Online()
	{
		bool bVar1;

		bVar1 = System_String.IsNullOrEmpty(this.address);
		return (bool)((bVar1 ^ 0xffU) & 1);
	}
}

// Namespace: 
[CompilerGenerated]
private struct GameMaps.<>c__DisplayClass71_0 // TypeDefIndex: 2015
{
	// Fields
	public uint state; // 0x0
}

// Namespace: 
[CompilerGenerated]
private sealed class GameMaps.<LiveMaps>d__42 : IEnumerable<int>, IEnumerable, IEnumerator<int>, IEnumerator, IDisposable // TypeDefIndex: 2016
{
	// Fields
	private int <>1__state; // 0x10
	private int <>2__current; // 0x14
	private int <>l__initialThreadId; // 0x18
	private int <i>5__2; // 0x1C

	// Properties
	private int System.Collections.Generic.IEnumerator<System.Int32>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		int iVar1;

		System_Object.ctor(this);
		this.__1__state = __1__state;
		iVar1 = System_Environment.get_CurrentManagedThreadId();
		this.__l__initialThreadId = iVar1;
		return;
	}

	[DebuggerHidden]
	private void System.IDisposable.Dispose()
	{
		return;
	}

	private bool MoveNext()
	{
		bool bVar1;
		bool bVar2;
		long lVar3;
		int iVar4;

		if (this.__1__state == 1) {
			bVar2 = false;
			this.__1__state = -1;
			goto LAB_02a99e54;
		}
		if (this.__1__state == 0) {
			iVar4 = 0;
			bVar2 = false;
			this.__1__state = -1;
			this._i_5__2 = 0;
			while( true ) {
				if (!bVar2) {
					bVar2 = true;
					if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
						bVar2 = true;
					}
				}
				lVar3 = *(long *)&SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[1].offset;
				if (*(int *)(lVar3 + 0x18) <= iVar4) goto LAB_02a99e98;
				bVar1 = SunsetCourt_GameMaps.Live(this._i_5__2);
				if (bVar1) break;
		LAB_02a99e54:
				iVar4 = this._i_5__2 + 1;
				this._i_5__2 = iVar4;
			}
			bVar2 = true;
			this.__1__state = 1;
			this.__2__current = this._i_5__2;
		}
		else {
		LAB_02a99e98:
			bVar2 = false;
		}
		return bVar2;
	}

	[DebuggerHidden]
	private int System.Collections.Generic.IEnumerator<System.Int32>.get_Current()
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
		uVar1 = func_0x02614fe8(& Method_SunsetCourt_GameMaps_<LiveMaps>d__42_System_Collections_IEnumerator_Reset__);
		FUN_02615078(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		Il2CppObject *pIVar1;
		int iStack_4;

		iStack_4 = this.__2__current;
		pIVar1 = func_0x02615090(int_TypeInfo,&iStack_4);
		return pIVar1;
	}

	[DebuggerHidden]
	private IEnumerator<int> System.Collections.Generic.IEnumerable<System.Int32>.GetEnumerator()
	{
		int iVar1;
		int iVar2;

		if ((this.__1__state == -2) && (iVar2 = this.__l__initialThreadId, iVar1 = System_Environment.get_CurrentManagedThreadId(), iVar2 == iVar1)) {
			this.__1__state = 0;
		}
		else {
			this =  func_0x02615454(SunsetCourt_GameMaps_<LiveMaps>d__42_TypeInfo);
			System_Object.ctor(this);
			this.__1__state = 0;
			iVar2 = System_Environment.get_CurrentManagedThreadId();
			this.__l__initialThreadId = iVar2;
		}
		return this;
	}

	[DebuggerHidden]
	private IEnumerator System.Collections.IEnumerable.GetEnumerator()
	{
		int iVar1;
		int iVar2;

		if ((this.__1__state == -2) && (iVar2 = this.__l__initialThreadId, iVar1 = System_Environment.get_CurrentManagedThreadId(), iVar2 == iVar1)) {
			this.__1__state = 0;
		}
		else {
			this =  func_0x02615454(SunsetCourt_GameMaps_<LiveMaps>d__42_TypeInfo);
			System_Object.ctor(this);
			this.__1__state = 0;
			iVar2 = System_Environment.get_CurrentManagedThreadId();
			this.__l__initialThreadId = iVar2;
		}
		return this;
	}
}

// Namespace: 
[CompilerGenerated]
private sealed class GameMaps.<LobbiesOf>d__57 : IEnumerable<int>, IEnumerable, IEnumerator<int>, IEnumerator, IDisposable // TypeDefIndex: 2017
{
	// Fields
	private int <>1__state; // 0x10
	private int <>2__current; // 0x14
	private int <>l__initialThreadId; // 0x18
	private int map; // 0x1C
	public int <>3__map; // 0x20
	private int <i>5__2; // 0x24

	// Properties
	private int System.Collections.Generic.IEnumerator<System.Int32>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	public void .ctor(int <>1__state)
	{
		int iVar1;

		System_Object.ctor(this);
		this.__1__state = __1__state;
		iVar1 = System_Environment.get_CurrentManagedThreadId();
		this.__l__initialThreadId = iVar1;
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
		SunsetCourt_GameMaps_c *pSVar3;
		MethodInfo *extraout_x1;
		long lVar4;
		int *piVar5;
		int iVar6;

		iVar6 = this.__1__state;
		if (iVar6 == 2) {
			this.__1__state = -1;
			iVar6 = this._i_5__2 + 1;
			this._i_5__2 = iVar6;
			if (5 < iVar6) {
				return false;
			}
			pSVar3 = SunsetCourt_GameMaps_TypeInfo;
			if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_GameMaps_TypeInfo,method);
				pSVar3 = SunsetCourt_GameMaps_TypeInfo;
			}
		}
		else {
			if (iVar6 == 1) {
				this.__1__state = -1;
				iVar6 = this._i_5__2 + 1;
				this._i_5__2 = iVar6;
			}
			else {
				if (iVar6 != 0) {
					return false;
				}
				iVar6 = 0;
				this._i_5__2 = 0;
				this.__1__state = -1;
			}
			if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_GameMaps_TypeInfo,method);
			}
			pSVar3 = SunsetCourt_GameMaps_TypeInfo;
			lVar4 = *(long *)&SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[1].offset;
			if (lVar4 == 0) goto LAB_02a9a150;
			uVar2 = this.map;
			if (*(uint *)(lVar4 + 0x18) <= uVar2) goto LAB_02a9a154;
			if (iVar6 < *(int *)(lVar4 + 0x20 + (long)(int)uVar2 * 0x58 + 0x2c)) {
				piVar5 = (int *)(lVar4 + 0x20 + (long)(int)uVar2 * 0x58 + 0x28);
				iVar6 = 1;
				goto LAB_02a9a130;
			}
			this._i_5__2 = 0;
		}
		lVar4 = *(long *)&pSVar3.interfaceOffsets[1].offset;
		if (lVar4 != 0) {
			if ((uint)this.map < *(uint *)(lVar4 + 0x18)) {
				piVar5 = (int *)(lVar4 + (long)this.map * 0x58 + 0x50);
				iVar6 = 2;
		LAB_02a9a130:
				iVar1 = *piVar5;
				this.__1__state = iVar6;
				this.__2__current = this._i_5__2 + iVar1;
				return true;
			}
		LAB_02a9a154:
			ThrowIndexOutOfRangeException();
		}
		LAB_02a9a150:
		ThrowNullReferenceException();
	}

	[DebuggerHidden]
	private int System.Collections.Generic.IEnumerator<System.Int32>.get_Current()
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
		uVar1 = func_0x02614fe8(& Method_SunsetCourt_GameMaps_<LobbiesOf>d__57_System_Collections_IEnumerator_Reset__);
		FUN_02615078(__this_00,uVar1);
	}

	[DebuggerHidden]
	private object System.Collections.IEnumerator.get_Current()
	{
		Il2CppObject *pIVar1;
		int iStack_4;

		iStack_4 = this.__2__current;
		pIVar1 = func_0x02615090(int_TypeInfo,&iStack_4);
		return pIVar1;
	}

	[DebuggerHidden]
	private IEnumerator<int> System.Collections.Generic.IEnumerable<System.Int32>.GetEnumerator()
	{
		int iVar1;
		int iVar2;
		SunsetCourt_GameMaps__LobbiesOf_d__57_o *__this_00;

		if ((this.__1__state == -2) && (iVar2 = this.__l__initialThreadId, iVar1 = System_Environment.get_CurrentManagedThreadId(), iVar2 == iVar1)) {
			this.__1__state = 0;
			__this_00 = this;
		}
		else {
			__this_00 =  func_0x02615454(SunsetCourt_GameMaps_<LobbiesOf>d__57_TypeInfo);
			System_Object.ctor(__this_00);
			__this_00.__1__state = 0;
			iVar2 = System_Environment.get_CurrentManagedThreadId();
			__this_00.__l__initialThreadId = iVar2;
		}
		__this_00.map = this.__3__map;
		return __this_00;
	}

	[DebuggerHidden]
	private IEnumerator System.Collections.IEnumerable.GetEnumerator()
	{
		int iVar1;
		int iVar2;
		SunsetCourt_GameMaps__LobbiesOf_d__57_o *__this_00;

		if ((this.__1__state == -2) && (iVar2 = this.__l__initialThreadId, iVar1 = System_Environment.get_CurrentManagedThreadId(), iVar2 == iVar1)) {
			this.__1__state = 0;
			__this_00 = this;
		}
		else {
			__this_00 =  func_0x02615454(SunsetCourt_GameMaps_<LobbiesOf>d__57_TypeInfo);
			System_Object.ctor(__this_00);
			__this_00.__1__state = 0;
			iVar2 = System_Environment.get_CurrentManagedThreadId();
			__this_00.__l__initialThreadId = iVar2;
		}
		__this_00.map = this.__3__map;
		return __this_00;
	}
}

// Namespace: SunsetCourt
public static class GameMaps // TypeDefIndex: 2018
{
	// Fields
	public const int Streetball = 0;
	public const int Basketball = 1;
	public static readonly string[] RulesetNames; // 0x0
	public const int BuiltInCount = 36;
	public const int BuiltInLobbies = 396;
	public const int MaxOnlineMaps = 40;
	public const int LobbiesPerMap = 11;
	public const int LobbyCapacity = 836;
	[CompilerGenerated]
	private static int <Version>k__BackingField; // 0x8
	private static readonly GameMaps.Info[] builtIn; // 0x10
	public static GameMaps.Info[] All; // 0x18
	public const int OldLobbies = 25;
	public const int TeamLobbiesPerMap = 6;
	public const int FreeLobbiesPerMap = 2;
	public const int ModeFree = 0;
	public const int ModeOne = 1;
	public const int ModeTwo = 2;
	public const int ModeThree = 3;
	public const int ModeFour = 4;
	public static readonly string[] ModeNames; // 0x20
	public static readonly string[] ModeShort; // 0x28
	public const int MaxTeamSize = 4;
	public static readonly int[] PublicModes; // 0x30
	public static readonly int[] PrivateModes; // 0x38
	private static SceneHandle currentHandle; // 0x40
	private static bool haveCurrent; // 0x48
	private static int currentCount; // 0x4C
	private static int currentMap; // 0x50
	private static string[] names; // 0x58
	private static Texture2D[] shots; // 0x60
	private static readonly HashSet<Texture> builtInShots; // 0x68
	public const float ShotAspect = 1.7777778;

	// Properties
	public static int CurrentRuleset { get; }
	public static int Version { get; set; }
	private static GameMaps.Info[] BuiltIn { get; }
	public static int LobbyTotal { get; }
	public static int LiveCount { get; }
	public static int ListedCount { get; }
	public static int FirstLive { get; }
	public static int CurrentOrFirst { get; }
	public static int Current { get; }
	public static string CurrentName { get; }

	// Methods

	public static int RulesetOf(int map)
	{
		MethodInfo *extraout_x1;
		long lVar1;

		if (-1 < map) {
			if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_GameMaps_TypeInfo,method);
			}
			lVar1 = *(long *)&SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[1].offset;
			if (map < (int)*(uint *)(lVar1 + 0x18)) {
				if ((uint)map < *(uint *)(lVar1 + 0x18)) {
					return (uint)(*(int *)(lVar1 + (ulong)(uint)map * 0x58 + 0x6c) == 1);
				}
				ThrowIndexOutOfRangeException();
			}
		}
		return 0;
	}

	public static int get_CurrentRuleset()
	{
		uint uVar1;
		SunsetCourt_GameMaps_c *method_00;
		long lVar2;

		method_00 = SunsetCourt_GameMaps_TypeInfo;
		if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		uVar1 = SunsetCourt_GameMaps.get_Current(method_00);
		if (-1 < (int)uVar1) {
			if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			lVar2 = *(long *)&SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[1].offset;
			if ((int)uVar1 < (int)*(uint *)(lVar2 + 0x18)) {
				if (uVar1 < *(uint *)(lVar2 + 0x18)) {
					return (uint)(*(int *)(lVar2 + (ulong)uVar1 * 0x58 + 0x6c) == 1);
				}
				ThrowIndexOutOfRangeException();
			}
		}
		return 0;
	}

	public static string RulesetName(int ruleset)
	{
		MethodInfo *extraout_x1;
		Il2CppClass *pIVar1;

		if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_GameMaps_TypeInfo,method);
		}
		pIVar1 = SunsetCourt_GameMaps_TypeInfo.interfaceOffsets.interfaceType;
		if (pIVar1 != null) {
			if ((uint)(ruleset == 1) < *(uint *)&pIVar1.namespaze) {
				return (&(pIVar1.byval_arg).data)[ruleset == 1];
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	[CompilerGenerated]
	public static int get_Version()
	{
		if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return SunsetCourt_GameMaps_TypeInfo.interfaceOffsets.offset;
	}

	[CompilerGenerated]
	private static void set_Version(int value)
	{
		MethodInfo *extraout_x1;

		if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_GameMaps_TypeInfo,method);
		}
		SunsetCourt_GameMaps_TypeInfo.interfaceOffsets.offset = value;
		return;
	}

	public static void SetOnline(IList<GameMaps.Info> online)
	{
		int iVar1;
		uint uVar2;
		long lVar3;
		SunsetCourt_GameMaps_c *pSVar4;
		MethodInfo *pMVar5;
		int iVar6;
		System_Collections_Generic_List_GameMaps_Info__o *this;
		MethodInfo **ppMVar7;
		SunsetCourt_GameMaps_Info_array *pSVar8;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		System_Collections_Generic_IList_GameMaps_Info__c *pSVar9;
		ulong uVar10;
		int *piVar11;
		long lVar12;
		uint uVar13;
		Il2CppClass *collection;
		SunsetCourt_GameMaps_Info_o SStack_f0;
		undefined8 uStack_90;
		undefined8 uStack_88;
		undefined8 uStack_80;
		undefined8 uStack_78;
		undefined4 uStack_70;
		long lStack_68;

		lVar3 = tpidr_el0;
		lStack_68 = *(long *)(lVar3 + 0x28);
		uStack_70 = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		uStack_78._0_4_ = 0;
		uStack_78._4_1_ = false;
		uStack_78._5_3_ = 0;
		uStack_80 = 0;
		if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_GameMaps_TypeInfo,method);
			method = extraout_x1_00;
		}
		if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_GameMaps_TypeInfo,method);
		}
		collection = SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[1].interfaceType;
		this =  func_0x02615454(System_Collections_Generic_List<GameMaps_Info>_TypeInfo);
		System_Collections_Generic_List<GameMaps_Info>.ctor(this,collection, Method_System_Collections_Generic_List<GameMaps_Info>__ctor__);
		if (online != null) {
			uVar13 = 0;
			do {
				pSVar9 = online.klass;
				uVar10 = (ulong)*(ushort *)&pSVar9.field_0x126;
				if (uVar10 != 0) {
					piVar11 = (int *)(*(long *)&pSVar9.field_0x90 + 8);
					do {
						if (*(System_Collections_Generic_ICollection_GameMaps_Info__c **)(piVar11 + -2) == System_Collections_Generic_ICollection<GameMaps_Info>_TypeInfo) {
							ppMVar7 = &pSVar9.vtable[(long)*piVar11 + -1].method;
							goto LAB_02a085b4;
						}
						uVar10 = uVar10 - 1;
						piVar11 = piVar11 + 4;
					} while (uVar10 != 0);
				}
				ppMVar7 = (MethodInfo **) func_0x0265150c(online, System_Collections_Generic_ICollection<GameMaps_Info>_TypeInfo,0);
		LAB_02a085b4:
				iVar6 = (*(code *)*ppMVar7)(online,ppMVar7[1]);
				if ((0x27 < uVar13) || (iVar6 <= (int)uVar13)) break;
				pSVar9 = online.klass;
				uVar10 = (ulong)*(ushort *)&pSVar9.field_0x126;
				if (uVar10 != 0) {
					piVar11 = (int *)(*(long *)&pSVar9.field_0x90 + 8);
					do {
						if (*(System_Collections_Generic_IList_GameMaps_Info__c **)(piVar11 + -2) == System_Collections_Generic_IList<GameMaps_Info>_TypeInfo) {
							ppMVar7 = &pSVar9.vtable[(long)*piVar11 + -1].method;
							goto LAB_02a0861c;
						}
						uVar10 = uVar10 - 1;
						piVar11 = piVar11 + 4;
					} while (uVar10 != 0);
				}
				ppMVar7 = (MethodInfo **) func_0x0265150c(online,System_Collections_Generic_IList<GameMaps_Info>_TypeInfo,0);
		LAB_02a0861c:
				(*(code *)*ppMVar7)(&SStack_f0,online,uVar13,ppMVar7[1]);
				pMVar5 = Method_System_Collections_Generic_List<GameMaps_Info>_Add__;
				uStack_70 = SStack_f0._84_4_;
				uStack_88 = SStack_f0._60_8_;
				uStack_90 = SStack_f0._52_8_;
				uStack_78._0_4_ = SStack_f0.ruleset;
				uStack_78._4_1_ = SStack_f0.noFour;
				uStack_78._5_3_ = SStack_f0._81_3_;
				uStack_80 = SStack_f0._68_8_;
				if (this == null) goto LAB_02a08840;
				lVar12 = *(long *)(this + 0x10);
				*(int *)(this + 0x1c) = *(int *)(this + 0x1c) + 1;
				if (lVar12 == 0) goto LAB_02a08840;
				uVar2 = *(uint *)(this + 0x18);
				iVar6 = uVar13 * 0xb + 0x18c;
				iVar1 = uVar13 * 0xb + 0x191;
				if (uVar2 < *(uint *)(lVar12 + 0x18)) {
					*(uint *)(this + 0x18) = uVar2 + 1;
					if (*(uint *)(lVar12 + 0x18) <= uVar2) goto LAB_02a08858;
					lVar12 = lVar12 + (long)(int)uVar2 * 0x58;
					*(System_String_o **)(lVar12 + 0x28) = SStack_f0.shortName;
					*(System_String_o **)(lVar12 + 0x20) = SStack_f0.name;
					*(System_String_o **)(lVar12 + 0x38) = SStack_f0.scene;
					*(System_String_o **)(lVar12 + 0x30) = SStack_f0.blurb;
					*(int *)(lVar12 + 0x50) = iVar1;
					*(System_String_o **)(lVar12 + 0x40) = SStack_f0.shots;
					*(undefined8 *)(lVar12 + 0x5c) = SStack_f0._60_8_;
					*(undefined8 *)(lVar12 + 0x54) = SStack_f0._52_8_;
					*(int *)(lVar12 + 0x48) = iVar6;
					*(undefined4 *)(lVar12 + 0x4c) = 5;
					*(undefined8 *)(lVar12 + 0x6c) = SStack_f0._76_8_;
					*(undefined8 *)(lVar12 + 100) = SStack_f0._68_8_;
					*(undefined4 *)(lVar12 + 0x74) = SStack_f0._84_4_;
					func_0x02614f88(lVar12 + 0x20,0);
				}
				else {
					SStack_f0.lobbies = 5;
					SStack_f0.firstLobby = iVar6;
					SStack_f0.teamFirst = iVar1;
					System_Collections_Generic_List<GameMaps_Info>.AddWithResize(this,&SStack_f0,*(MethodInfo_3610524 **)(*(long *)(pMVar5 + 0x38) + 0x58));
				}
				uVar13 = uVar13 + 1;
			} while( true );
		}
		if (this == null) {
		LAB_02a08840:
		}
		else {
			pSVar8 = System_Collections_Generic_List<GameMaps_Info>.ToArray(this, Method_System_Collections_Generic_List<GameMaps_Info>_ToArray__);
			pSVar4 = SunsetCourt_GameMaps_TypeInfo;
			*(SunsetCourt_GameMaps_Info_array **)&SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[1].offset = pSVar8;
			func_0x02614f88(&pSVar4.interfaceOffsets[1].offset,pSVar8);
			pSVar4 = SunsetCourt_GameMaps_TypeInfo;
			*(undefined8 *)&SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[5].offset = 0;
			func_0x02614f88(&pSVar4.interfaceOffsets[5].offset,0);
			pSVar4 = SunsetCourt_GameMaps_TypeInfo;
			SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[6].interfaceType = 0x0;
			func_0x02614f88(pSVar4.interfaceOffsets + 6,0);
			if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			iVar6 = SunsetCourt_GameMaps_TypeInfo.interfaceOffsets.offset;
			if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			SunsetCourt_GameMaps_TypeInfo.interfaceOffsets.offset = iVar6 + 1;
			if (*(long *)(lVar3 + 0x28) == lStack_68) {
				return;
			}
		}
		LAB_02a08870:
		FUN_05c33a60();
		LAB_02a08858:
		goto LAB_02a08870;
	}

	private static GameMaps.Info[] get_BuiltIn()
	{
		if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		return  SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[1].interfaceType;
	}

	public static int get_LobbyTotal()
	{
		long lVar1;

		if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		lVar1 = *(long *)&SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[1].offset;
		if (lVar1 != 0) {
			return *(int *)(lVar1 + 0x18) * 0xb;
		}
		ThrowNullReferenceException();
	}

	public static string ModeName(int mode)
	{
		uint uVar1;
		uint uVar2;
		MethodInfo *extraout_x1;
		Il2CppClass *pIVar3;

		if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_GameMaps_TypeInfo,method);
		}
		pIVar3 = SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[2].interfaceType;
		if (pIVar3 != null) {
			uVar2 = *(uint *)&pIVar3.namespaze - 1;
			uVar1 = mode;
			if ((int)uVar2 <= mode) {
				uVar1 = uVar2;
			}
			uVar2 = 0;
			if (-1 < mode) {
				uVar2 = uVar1;
			}
			if (uVar2 < *(uint *)&pIVar3.namespaze) {
				return (&(pIVar3.byval_arg).data)[(int)uVar2];
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	public static string ModeShortName(int mode)
	{
		uint uVar1;
		uint uVar2;
		MethodInfo *extraout_x1;
		long lVar3;

		if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_GameMaps_TypeInfo,method);
		}
		lVar3 = *(long *)&SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[2].offset;
		if (lVar3 != 0) {
			uVar2 = *(uint *)(lVar3 + 0x18) - 1;
			uVar1 = mode;
			if ((int)uVar2 <= mode) {
				uVar1 = uVar2;
			}
			uVar2 = 0;
			if (-1 < mode) {
				uVar2 = uVar1;
			}
			if (uVar2 < *(uint *)(lVar3 + 0x18)) {
				return *(System_String_o **)(lVar3 + (long)(int)uVar2 * 8 + 0x20);
			}
			ThrowIndexOutOfRangeException();
		}
		ThrowNullReferenceException();
	}

	public static bool FullCourt(int mode)
	{
		return 2 < mode;
	}

	public static bool Live(int map)
	{
		MethodInfo *extraout_x1;
		long lVar1;

		if (-1 < map) {
			if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_GameMaps_TypeInfo,method);
			}
			lVar1 = *(long *)&SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[1].offset;
			if (map < (int)*(uint *)(lVar1 + 0x18)) {
				if ((uint)map < *(uint *)(lVar1 + 0x18)) {
					return *(char *)(lVar1 + (ulong)(uint)map * 0x58 + 0x68) == '\0';
				}
				ThrowIndexOutOfRangeException();
			}
		}
		return false;
	}

	public static bool Listed(int lobby)
	{
		bool bVar1;
		int iVar2;
		uint map;
		SunsetCourt_GameMaps_c *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *method_02;
		MethodInfo *method_03;
		long lVar3;

		if (-1 < lobby) {
			method_00 = SunsetCourt_GameMaps_TypeInfo;
			if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
				method_00 = func_0x02615088(SunsetCourt_GameMaps_TypeInfo,method);
			}
			iVar2 = SunsetCourt_GameMaps.get_LobbyTotal(method_00);
			if (lobby < iVar2) {
				map = SunsetCourt_GameMaps.MapOfLobby(lobby,method_01);
				bVar1 = SunsetCourt_GameMaps.Live(map,method_02);
				if (bVar1) {
					iVar2 = SunsetCourt_GameMaps.ModeOf(lobby,method_03);
					if (iVar2 == 0) {
						return false;
					}
					if (iVar2 != 4) {
						return true;
					}
					lVar3 = *(long *)&SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[1].offset;
					if (map < *(uint *)(lVar3 + 0x18)) {
						return *(char *)(lVar3 + (long)(int)map * 0x58 + 0x70) == '\0';
					}
					ThrowIndexOutOfRangeException();
				}
			}
		}
		return false;
	}

	[IteratorStateMachine(typeof(GameMaps.<LiveMaps>d__42))]
	public static IEnumerable<int> LiveMaps()
	{
		SunsetCourt_GameMaps__LiveMaps_d__42_o *this;

		this =  func_0x02615454(SunsetCourt_GameMaps_<LiveMaps>d__42_TypeInfo);
		SunsetCourt_GameMaps_<LiveMaps>d__42.ctor(this,-2);
		return this;
	}

	public static int get_LiveCount()
	{
		bool bVar1;
		bool bVar2;
		MethodInfo *in_x1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		long lVar3;
		int map;
		int iVar4;

		bVar1 = false;
		map = 0;
		iVar4 = 0;
		while( true ) {
			if (!bVar1) {
				if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
					in_x1 = extraout_x1_00;
				}
				bVar1 = true;
			}
			lVar3 = *(long *)&SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[1].offset;
			if (lVar3 == 0) break;
			if (*(int *)(lVar3 + 0x18) <= map) {
				return iVar4;
			}
			bVar2 = SunsetCourt_GameMaps.Live(map,in_x1);
			map = map + 1;
			iVar4 = iVar4 + (uint)bVar2;
			in_x1 = extraout_x1_01;
		}
		ThrowNullReferenceException();
	}

	public static int get_ListedCount()
	{
		bool bVar1;
		int iVar2;
		SunsetCourt_GameMaps_c *method_00;
		MethodInfo *method_01;
		int lobby;
		int iVar3;

		iVar3 = 0;
		lobby = 0;
		method_00 = SunsetCourt_GameMaps_TypeInfo;
		if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		for (; iVar2 = SunsetCourt_GameMaps.get_LobbyTotal(method_00), lobby < iVar2; lobby = lobby + 1) {
			bVar1 = SunsetCourt_GameMaps.Listed(lobby,method_01);
			iVar3 = iVar3 + (uint)bVar1;
			method_00 = (ulong)bVar1;
		}
		return iVar3;
	}

	public static int get_FirstLive()
	{
		bool bVar1;
		bool bVar2;
		MethodInfo *in_x1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		long lVar3;
		int map;

		bVar1 = false;
		map = 0;
		while( true ) {
			if (!bVar1) {
				if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
					func_0x02615088();
					in_x1 = extraout_x1_00;
				}
				bVar1 = true;
			}
			lVar3 = *(long *)&SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[1].offset;
			if (*(int *)(lVar3 + 0x18) <= map) {
				return 0;
			}
			bVar2 = SunsetCourt_GameMaps.Live(map,in_x1);
			if (bVar2) break;
			map = map + 1;
			in_x1 = extraout_x1_01;
		}
		return map;
	}

	public static int get_CurrentOrFirst()
	{
		bool bVar1;
		bool bVar2;
		int iVar3;
		System_String_o *a;
		SunsetCourt_GameMaps_c *pSVar4;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_02;
		Il2CppRuntimeInterfaceOffsetPair *pIVar5;
		long lVar6;
		ulong uVar7;
		System_String_o *b;
		ulong uVar8;
		long lVar9;
		UnityEngine_SceneManagement_SceneHandle_o UStack_50;
		UnityEngine_SceneManagement_Scene_o aUStack_48 [2];

		pSVar4 = SunsetCourt_GameMaps_TypeInfo;
		if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
			pSVar4 = func_0x02615088();
		}
		iVar3 = SunsetCourt_GameMaps.get_Current(pSVar4);
		bVar2 = SunsetCourt_GameMaps.Live(iVar3,method_01);
		if (!bVar2) {
			method_00 = extraout_x1_02;
			bVar2 = false;
			iVar3 = 0;
			while( true ) {
				if (!bVar2) {
					if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
						method_00 = extraout_x1_00;
					}
					bVar2 = true;
				}
				lVar6 = *(long *)&SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[1].offset;
				if (*(int *)(lVar6 + 0x18) <= iVar3) {
					return 0;
				}
				bVar1 = SunsetCourt_GameMaps.Live(iVar3,method_00);
				if (bVar1) break;
				iVar3 = iVar3 + 1;
				method_00 = extraout_x1_01;
			}
			return iVar3;
		}
		if (*(int *)&UnityEngine_SceneManagement_SceneManager_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		UStack_50.m_Value.m_rawData = (UnityEngine_EntityId_o) UnityEngine_SceneManagement_SceneManager.GetActiveScene();
		aUStack_48[0] = (UnityEngine_SceneManagement_Scene_o)UStack_50.m_Value.m_rawData;
		if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (((char)SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[4].offset != '\0') && (bVar2 = UnityEngine_SceneManagement_SceneHandle.Equals(&UStack_50, (UnityEngine_SceneManagement_SceneHandle_o) SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[4].interfaceType), bVar2)) {
			pIVar5 = SunsetCourt_GameMaps_TypeInfo.interfaceOffsets;
			if (*(long *)&pIVar5[1].offset == 0) goto LAB_02a01474;
			if (*(int *)&pIVar5[4].field_0xc == *(int *)(*(long *)&pIVar5[1].offset + 0x18)) {
				return *(int *)&pIVar5[5].interfaceType;
			}
		}
		a = UnityEngine_SceneManagement_Scene.get_name(aUStack_48);
		pIVar5 = SunsetCourt_GameMaps_TypeInfo.interfaceOffsets;
		lVar6 = *(long *)&pIVar5[1].offset;
		if (lVar6 != 0) {
			if ((int)*(ulong *)(lVar6 + 0x18) < 1) {
				iVar3 = -1;
			}
			else {
				uVar8 = 0;
				uVar7 = *(ulong *)(lVar6 + 0x18) & 0xffffffff;
				iVar3 = -1;
				lVar9 = 0x38;
				do {
					b = *(System_String_o **)(lVar6 + lVar9);
					bVar2 = System_String.op_Equality(a,b);
					if (bVar2) {
		LAB_02a013a4:
						iVar3 = (int)uVar8;
					}
					else if (b != null) {
						if (a == null) goto LAB_02a01474;
						if (((a._stringLength == b._stringLength + 6) && (bVar2 = System_String.EndsWith(a,"_Quest",4), bVar2)) && (bVar2 = System_String.StartsWith(a,b,4), bVar2)) goto LAB_02a013a4;
					}
					pIVar5 = SunsetCourt_GameMaps_TypeInfo.interfaceOffsets;
					lVar6 = *(long *)&pIVar5[1].offset;
					if (lVar6 == 0) goto LAB_02a01474;
					uVar7 = (ulong)*(uint *)(lVar6 + 0x18);
					uVar8 = uVar8 + 1;
				} while (((long)uVar8 < (long)(int)*(uint *)(lVar6 + 0x18)) && (lVar9 = lVar9 + 0x58, iVar3 < 0));
			}
			pSVar4 = SunsetCourt_GameMaps_TypeInfo;
			pIVar5[4].interfaceType = UStack_50.m_Value.m_rawData;
			*(undefined1 *)&pSVar4.interfaceOffsets[4].offset = 1;
			lVar6 = *(long *)&pSVar4.interfaceOffsets[1].offset;
			if (lVar6 != 0) {
				*(int *)&pSVar4.interfaceOffsets[4].field_0xc = (int)*(undefined8 *)(lVar6 + 0x18);
				*(int *)&pSVar4.interfaceOffsets[5].interfaceType = iVar3;
				return iVar3;
			}
		}
		LAB_02a01474:
		ThrowNullReferenceException();
	}

	public static bool MiniHoops(int map)
	{
		MethodInfo *extraout_x1;
		long lVar1;

		if (-1 < map) {
			if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_GameMaps_TypeInfo,method);
			}
			lVar1 = *(long *)&SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[1].offset;
			if (map < (int)*(uint *)(lVar1 + 0x18)) {
				if ((uint)map < *(uint *)(lVar1 + 0x18)) {
					return *(char *)(lVar1 + (ulong)(uint)map * 0x58 + 0x69) != '\0';
				}
				ThrowIndexOutOfRangeException();
			}
		}
		return false;
	}

	public static int ModeOf(int lobby)
	{
		int iVar1;
		uint uVar2;
		SunsetCourt_GameMaps_c *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		long lVar3;

		if (-1 < lobby) {
			method_00 = SunsetCourt_GameMaps_TypeInfo;
			if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
				method_00 = func_0x02615088(SunsetCourt_GameMaps_TypeInfo,method);
			}
			iVar1 = SunsetCourt_GameMaps.get_LobbyTotal(method_00);
			if (lobby < iVar1) {
				lVar3 = *(long *)&SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[1].offset;
				uVar2 = SunsetCourt_GameMaps.MapOfLobby(lobby,method_01);
				lVar3 = lVar3 + (long)(int)uVar2 * 0x58;
				iVar1 = *(int *)(lVar3 + 0x50);
				if ((lobby < iVar1) || (iVar1 + 6 <= lobby)) {
					return (uint)(1 < lobby - *(int *)(lVar3 + 0x48));
				}
				if (lobby - iVar1 < 3) {
					return 2;
				}
				if ((uint)(lobby - iVar1) < 5) {
					return 3;
				}
				return 4;
			}
		}
		return 0;
	}

	public static int TeamSize(int lobby)
	{
		int iVar1;
		uint uVar2;
		SunsetCourt_GameMaps_c *method_00;
		MethodInfo *extraout_x1;
		MethodInfo *method_01;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		long lVar3;

		if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_GameMaps_TypeInfo,method);
			method = extraout_x1_01;
		}
		if (-1 < lobby) {
			method_00 = SunsetCourt_GameMaps_TypeInfo;
			if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
				method_00 = func_0x02615088(SunsetCourt_GameMaps_TypeInfo,method);
			}
			iVar1 = SunsetCourt_GameMaps.get_LobbyTotal(method_00);
			if (lobby < iVar1) {
				lVar3 = *(long *)&SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[1].offset;
				uVar2 = SunsetCourt_GameMaps.MapOfLobby(lobby,method_01);
				lVar3 = lVar3 + (long)(int)uVar2 * 0x58;
				iVar1 = *(int *)(lVar3 + 0x50);
				if ((lobby < iVar1) || (iVar1 + 6 <= lobby)) {
					return (uint)(1 < lobby - *(int *)(lVar3 + 0x48));
				}
				if (lobby - iVar1 < 3) {
					return 2;
				}
				if ((uint)(lobby - iVar1) < 5) {
					return 3;
				}
				return 4;
			}
		}
		return 0;
	}

	public static bool IsGame(int lobby)
	{
		int iVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;

		if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method = extraout_x1_00;
		}
		iVar1 = SunsetCourt_GameMaps.ModeOf(lobby,method);
		return iVar1 != 0;
	}

	public static bool IsOneOnOne(int lobby)
	{
		int iVar1;
		MethodInfo *extraout_x1;
		MethodInfo *extraout_x1_00;

		if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
			method = extraout_x1_00;
		}
		iVar1 = SunsetCourt_GameMaps.ModeOf(lobby,method);
		return iVar1 == 1;
	}

	public static int MapOfLobby(int lobby)
	{
		MethodInfo *extraout_x1;
		long lVar1;
		ulong uVar2;
		long lVar3;

		lVar3 = 0;
		uVar2 = 0;
		if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_GameMaps_TypeInfo,method);
		}
		while (lVar1 = *(long *)&SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[1].offset, lVar1 != 0) {
			if ((long)(int)*(uint *)(lVar1 + 0x18) <= (long)uVar2) {
				uVar2 = 0;
		LAB_02a08be8:
				return (int)uVar2;
			}
			if (*(uint *)(lVar1 + 0x18) <= uVar2) {
		LAB_02a08c00:
				ThrowIndexOutOfRangeException();
			}
			lVar1 = lVar1 + lVar3;
			if ((*(int *)(lVar1 + 0x48) <= lobby) && (lobby < *(int *)(lVar1 + 0x4c) + *(int *)(lVar1 + 0x48))) goto LAB_02a08be8;
			if (*(int *)(lVar1 + 0x50) <= lobby) {
				lVar1 = *(long *)&SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[1].offset;
				if (lVar1 == 0) break;
				if (*(uint *)(lVar1 + 0x18) <= uVar2) goto LAB_02a08c00;
				if (lobby < *(int *)(lVar1 + lVar3 + 0x50) + 6) goto LAB_02a08be8;
			}
			uVar2 = uVar2 + 1;
			lVar3 = lVar3 + 0x58;
		}
		ThrowNullReferenceException();
	}

	[IteratorStateMachine(typeof(GameMaps.<LobbiesOf>d__57))]
	public static IEnumerable<int> LobbiesOf(int map)
	{
		SunsetCourt_GameMaps__LobbiesOf_d__57_o *this;
		MethodInfo *extraout_x1;

		this =  func_0x02615454(SunsetCourt_GameMaps_<LobbiesOf>d__57_TypeInfo,method);
		SunsetCourt_GameMaps_<LobbiesOf>d__57.ctor(this,-2);
		if (this != null) {
			this.__3__map = map;
			return this;
		}
		ThrowNullReferenceException();
	}

	public static int get_Current()
	{
		SunsetCourt_GameMaps_c *pSVar1;
		bool bVar2;
		System_String_o *a;
		Il2CppRuntimeInterfaceOffsetPair *pIVar3;
		long lVar4;
		ulong uVar5;
		System_String_o *b;
		int iVar6;
		ulong uVar7;
		long lVar8;
		UnityEngine_SceneManagement_SceneHandle_o UStack_50;
		UnityEngine_SceneManagement_Scene_o UStack_48;

		if (*(int *)&UnityEngine_SceneManagement_SceneManager_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		UStack_50.m_Value.m_rawData = (UnityEngine_EntityId_o) UnityEngine_SceneManagement_SceneManager.GetActiveScene();
		UStack_48 = (UnityEngine_SceneManagement_Scene_o)UStack_50.m_Value.m_rawData;
		if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		if (((char)SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[4].offset != '\0') && (bVar2 = UnityEngine_SceneManagement_SceneHandle.Equals(&UStack_50, (UnityEngine_SceneManagement_SceneHandle_o) SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[4].interfaceType), bVar2)) {
			pIVar3 = SunsetCourt_GameMaps_TypeInfo.interfaceOffsets;
			if (*(long *)&pIVar3[1].offset == 0) goto LAB_02a01474;
			if (*(int *)&pIVar3[4].field_0xc == *(int *)(*(long *)&pIVar3[1].offset + 0x18)) {
				return *(int *)&pIVar3[5].interfaceType;
			}
		}
		a = UnityEngine_SceneManagement_Scene.get_name(&UStack_48);
		pIVar3 = SunsetCourt_GameMaps_TypeInfo.interfaceOffsets;
		lVar4 = *(long *)&pIVar3[1].offset;
		if (lVar4 != 0) {
			if ((int)*(ulong *)(lVar4 + 0x18) < 1) {
				iVar6 = -1;
			}
			else {
				uVar7 = 0;
				uVar5 = *(ulong *)(lVar4 + 0x18) & 0xffffffff;
				iVar6 = -1;
				lVar8 = 0x38;
				do {
					b = *(System_String_o **)(lVar4 + lVar8);
					bVar2 = System_String.op_Equality(a,b);
					if (bVar2) {
		LAB_02a013a4:
						iVar6 = (int)uVar7;
					}
					else if (b != null) {
						if (a == null) goto LAB_02a01474;
						if (((a._stringLength == b._stringLength + 6) && (bVar2 = System_String.EndsWith(a,"_Quest",4), bVar2)) && (bVar2 = System_String.StartsWith(a,b,4), bVar2)) goto LAB_02a013a4;
					}
					pIVar3 = SunsetCourt_GameMaps_TypeInfo.interfaceOffsets;
					lVar4 = *(long *)&pIVar3[1].offset;
					if (lVar4 == 0) goto LAB_02a01474;
					uVar5 = (ulong)*(uint *)(lVar4 + 0x18);
					uVar7 = uVar7 + 1;
				} while (((long)uVar7 < (long)(int)*(uint *)(lVar4 + 0x18)) && (lVar8 = lVar8 + 0x58, iVar6 < 0));
			}
			pSVar1 = SunsetCourt_GameMaps_TypeInfo;
			pIVar3[4].interfaceType = UStack_50.m_Value.m_rawData;
			*(undefined1 *)&pSVar1.interfaceOffsets[4].offset = 1;
			lVar4 = *(long *)&pSVar1.interfaceOffsets[1].offset;
			if (lVar4 != 0) {
				*(int *)&pSVar1.interfaceOffsets[4].field_0xc = (int)*(undefined8 *)(lVar4 + 0x18);
				*(int *)&pSVar1.interfaceOffsets[5].interfaceType = iVar6;
				return iVar6;
			}
		}
		LAB_02a01474:
		ThrowNullReferenceException();
	}

	[RuntimeInitializeOnLoadMethod(4)]
	private static void ResetCurrent()
	{
		SunsetCourt_GameMaps_c *pSVar1;

		if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		pSVar1 = SunsetCourt_GameMaps_TypeInfo;
		*(undefined1 *)&SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[4].offset = 0;
		*(undefined4 *)&pSVar1.interfaceOffsets[4].field_0xc = 0xffffffff;
		*(undefined4 *)&pSVar1.interfaceOffsets[5].interfaceType = 0xffffffff;
		return;
	}

	public static string get_CurrentName()
	{
		bool bVar1;
		uint uVar2;
		SunsetCourt_GameMaps_c *method_00;
		System_String_o **ppSVar3;
		long lVar4;

		method_00 = SunsetCourt_GameMaps_TypeInfo;
		if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
			method_00 = func_0x02615088();
		}
		uVar2 = SunsetCourt_GameMaps.get_Current(method_00);
		if ((int)uVar2 < 0) {
			bVar1 = SunsetCourt_WaitingRoom.get_InHall();
			ppSVar3 = &"THE LOBBY HALL";
			if (!bVar1) {
				ppSVar3 = &"COURTWORK";
			}
		}
		else {
			lVar4 = *(long *)&SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[1].offset;
			uVar2 = SunsetCourt_GameMaps.get_Current((ulong)uVar2);
			ppSVar3 = (System_String_o **)(lVar4 + (long)(int)uVar2 * 0x58 + 0x20);
		}
		return *ppSVar3;
	}

	public static string SceneFor(int map)
	{
		bool bVar1;
		bool bVar2;
		System_String_o *levelName;
		MethodInfo *extraout_x1;
		long lVar3;
		System_String_o *str0;
		System_String_o *pSVar4;

		if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_GameMaps_TypeInfo,method);
		}
		lVar3 = *(long *)&SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[1].offset;
		str0 = *(System_String_o **)(lVar3 + (long)map * 0x58 + 0x38);
		levelName = System_String.Concat(str0,"_Quest");
		if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Application_TypeInfo);
		}
		bVar1 = UnityEngine_Application.CanStreamedLevelBeLoaded(levelName);
		bVar2 = UnityEngine_Application.CanStreamedLevelBeLoaded(str0);
		pSVar4 = str0;
		if ((bVar1) && (bVar1 = UnityEngine_Application.get_isMobilePlatform(), pSVar4 = levelName, !bVar1 && ((bVar2 ^ 0xffU) & 1) == 0)) {
			pSVar4 = str0;
		}
		return pSVar4;
	}

	public static bool Available(int map)
	{
		bool bVar1;
		byte bVar2;
		undefined8 uVar3;
		MethodInfo *extraout_x1;
		long lVar4;
		System_String_o *pSVar5;
		undefined8 uStack_50;
		undefined8 uStack_48;
		undefined8 uStack_40;
		ulong uStack_38;

		if (-1 < map) {
			if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
				func_0x02615088(SunsetCourt_GameMaps_TypeInfo,method);
			}
			lVar4 = *(long *)&SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[1].offset;
			if (lVar4 == 0) goto LAB_02a095ac;
			if (map < (int)*(uint *)(lVar4 + 0x18)) {
				if (*(uint *)(lVar4 + 0x18) <= (uint)map) goto LAB_02a095b0;
				if (*(char *)(lVar4 + 0x20 + (ulong)(uint)map * 0x58 + 0x48) == '\0') {
					bVar1 = SunsetCourt_GameMaps_Info.get_Online((lVar4 + 0x20 + (ulong)(uint)map * 0x58));
					if (bVar1) {
						if (*(int *)&SunsetCourt_OnlineContent_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						if (*(int *)&SunsetCourt_OnlineContent_TypeInfo.field_0xdc == 0) {
							func_0x02615088();
						}
						return *(char *)&SunsetCourt_OnlineContent_TypeInfo.interfaceOffsets.interfaceType != '\0';
					}
					lVar4 = *(long *)&SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[1].offset;
					if (lVar4 != 0) {
						if ((uint)map < *(uint *)(lVar4 + 0x18)) {
							pSVar5 = *(System_String_o **)(lVar4 + (ulong)(uint)map * 0x58 + 0x38);
							if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
								func_0x02615088();
							}
							bVar1 = UnityEngine_Application.CanStreamedLevelBeLoaded(pSVar5);
							if (bVar1) {
								return true;
							}
							lVar4 = *(long *)&SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[1].offset;
							if (lVar4 == 0) goto LAB_02a095ac;
							if ((uint)map < *(uint *)(lVar4 + 0x18)) {
								pSVar5 = System_String.Concat(*(System_String_o **)(lVar4 + (ulong)(uint)map * 0x58 + 0x38), "_Quest");
								uStack_40 = 0;
								uStack_38 = 0;
								uStack_50 = 0;
								uStack_48 = 0;
								if (pSVar5 == null) {
									uStack_50 = 0;
									uStack_48 = 0;
								}
								else if (pSVar5._stringLength == 0) {
									uVar3 = FUN_048fe86c(1,0);
									uVar3 = FUN_048fe870(uVar3,0);
									uStack_48 = 0;
									uStack_50 = 0;
								}
								else {
									uStack_40 = FUN_047d1670(pSVar5,0);
									uStack_38 = (ulong)(uint)pSVar5._stringLength;
									uVar3 = FUN_03bd1f94(&uStack_40,0);
								}
								if (*(int *)&UnityEngine_Application_TypeInfo.field_0xdc == 0) {
									func_0x02615088();
								}
								if (pcRam00000000063b82c0 == (code *)0x0) {
									pcRam00000000063b82c0 = (code *)func_0x02614fa0(&UNK_01112c1c /* constant table: int[] {1953066581, 1735279993, 778399337, 1819308097} */);
								}
								bVar2 = (*pcRam00000000063b82c0)(&uStack_50);
								return (bool)(bVar2 & 1);
							}
						}
		LAB_02a095b0:
						ThrowIndexOutOfRangeException();
					}
		LAB_02a095ac:
					ThrowNullReferenceException();
				}
			}
		}
		return false;
	}

	public static string LobbyName(int lobby)
	{
		MethodInfo *extraout_x1;
		long lVar1;
		System_String_o **ppSVar2;

		if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_GameMaps_TypeInfo,method);
		}
		if (*(long *)&SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[5].offset == 0) {
			SunsetCourt_GameMaps.Generate(SunsetCourt_GameMaps_TypeInfo);
		}
		if (-1 < lobby) {
			lVar1 = *(long *)&SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[5].offset;
			if (lobby < (int)*(uint *)(lVar1 + 0x18)) {
				ppSVar2 = (System_String_o **)(lVar1 + (ulong)(uint)lobby * 8 + 0x20);
				goto LAB_02a09658;
			}
		}
		ppSVar2 = &"LOBBY";
		LAB_02a09658:
		return *ppSVar2;
	}

	private static void Generate()
	{
		uint uVar1;
		int iVar2;
		SunsetCourt_GameMaps_c *pSVar3;
		bool bVar4;
		int iVar5;
		long lVar6;
		long lVar7;
		undefined8 uVar8;
		System_String_o *pSVar9;
		MethodInfo *pMVar10;
		uint uVar11;
		ulong uVar12;
		long lVar13;
		long lVar14;
		System_String_o *str0;
		uint uVar15;
		ulong uVar16;
		long lVar17;
		long lVar18;
		ulong uVar19;
		int aiStack_68 [2];

		if ((bRam000000000639e53f & 1) == 0) {
			func_0x02614fd4(&SunsetCourt_GameMaps_TypeInfo);
			func_0x02614fd4(&string_____TypeInfo);
			func_0x02614fd4(&string___TypeInfo);
			func_0x02614fd4(&"ZERO G");
			func_0x02614fd4(&"SPHINX");
			func_0x02614fd4(&"THE THRONE");
			func_0x02614fd4(&"SUNROOM");
			func_0x02614fd4(&"STARGAZER");
			func_0x02614fd4(&"PANTHER PAIR");
			func_0x02614fd4(&"PHARAOH");
			func_0x02614fd4(&"BIG STAGE");
			func_0x02614fd4(&"OUTLAW");
			func_0x02614fd4(&"UPTOWN");
			func_0x02614fd4(&"HILLTOP");
			func_0x02614fd4(&"GOLDEN");
			func_0x02614fd4(&"CRYSTAL CLEAR");
			func_0x02614fd4(&"SUBWAY STAIRS");
			func_0x02614fd4(&"FRESHMAN");
			func_0x02614fd4(&"LAKE MONSTERS");
			func_0x02614fd4(&"STEEL BEAMS");
			func_0x02614fd4(&"RUN");
			func_0x02614fd4(&"THIN AIR");
			func_0x02614fd4(&"SOLAR");
			func_0x02614fd4(&"SKY HIGH");
			func_0x02614fd4(&"BLOCK PARTY");
			func_0x02614fd4(&"KINGPINS");
			func_0x02614fd4(&"TWIN TIGERS");
			func_0x02614fd4(&"POST");
			func_0x02614fd4(&"THE TRENCHES");
			func_0x02614fd4(&"SWISH");
			func_0x02614fd4(&"DEEP BLUE");
			func_0x02614fd4(&"STOOP KIDS");
			func_0x02614fd4(&"BIG BUCKETS");
			func_0x02614fd4(&"THIRD RAIL");
			func_0x02614fd4(&"LAST STOP");
			func_0x02614fd4(&"GAME OVER");
			func_0x02614fd4(&"STRATOSPHERE");
			func_0x02614fd4(&"HIGH ALTITUDE");
			func_0x02614fd4(&"WILDFLOWER");
			func_0x02614fd4(&"TWIN PEAKS");
			func_0x02614fd4(&"PENTHOUSE");
			func_0x02614fd4(&"AFTERGLOW");
			func_0x02614fd4(&"IRON KNIGHTS");
			func_0x02614fd4(&"PALM BREEZE");
			func_0x02614fd4(&"LUCKY");
			func_0x02614fd4(&"SHERIFFS");
			func_0x02614fd4(&"ROOF RAIDERS");
			func_0x02614fd4(&"PREDATOR");
			func_0x02614fd4(&"QUICK DRAW");
			func_0x02614fd4(&"SENIOR NIGHT");
			func_0x02614fd4(&"DOUBLE SHIFT");
			func_0x02614fd4(&" ");
			func_0x02614fd4(&"BIG TWINS");
			func_0x02614fd4(&"HIGH TOPS");
			func_0x02614fd4(&"SUMMER NIGHTS");
			func_0x02614fd4(&"LANTERN LIGHT");
			func_0x02614fd4(&"HOMEROOM");
			func_0x02614fd4(&"WILD");
			func_0x02614fd4(&"QUAD SQUAD");
			func_0x02614fd4(&"THE AVENUE");
			func_0x02614fd4(&"CHAIN LINK");
			func_0x02614fd4(&"KINGS OF THE BLOCK");
			func_0x02614fd4(&"TWO PLAYER");
			func_0x02614fd4(&"VINE SWING");
			func_0x02614fd4(&"LEGENDS");
			func_0x02614fd4(&"LANE");
			func_0x02614fd4(&"RAPID");
			func_0x02614fd4(&"OVERGROWN");
			func_0x02614fd4(&"HOLD COURT");
			func_0x02614fd4(&"CLOUD NINE");
			func_0x02614fd4(&"WILD DUO");
			func_0x02614fd4(&"PICKUP");
			func_0x02614fd4(&"LOG CABIN");
			func_0x02614fd4(&"ROYAL FLUSH");
			func_0x02614fd4(&"CORNER STORE");
			func_0x02614fd4(&"DOUBLE DUTCH");
			func_0x02614fd4(&"PETAL PUSHERS");
			func_0x02614fd4(&"VENOM");
			func_0x02614fd4(&"BEACH HOUSE");
			func_0x02614fd4(&"BRICK CITY");
			func_0x02614fd4(&"ROOFTOP PAIR");
			func_0x02614fd4(&"GREEN THUMB");
			func_0x02614fd4(&"KING OF THE JUNGLE");
			func_0x02614fd4(&"BIG PAIR");
			func_0x02614fd4(&"HIGH RISE");
			func_0x02614fd4(&"TEMPO");
			func_0x02614fd4(&"TAG TEAM");
			func_0x02614fd4(&"BOARDS");
			func_0x02614fd4(&"THUNDER");
			func_0x02614fd4(&"PRIVATE RUN");
			func_0x02614fd4(&"PACKED HOUSE");
			func_0x02614fd4(&"MOUNTAIN MIST");
			func_0x02614fd4(&"CLUTCH");
			func_0x02614fd4(&"PHONE LINES");
			func_0x02614fd4(&"POOLSIDE");
			func_0x02614fd4(&"PINE NEEDLES");
			func_0x02614fd4(&"SAPPHIRE");
			func_0x02614fd4(&"SQUAD");
			func_0x02614fd4(&"BIG HOUSE");
			func_0x02614fd4(&"SKYLIGHT");
			func_0x02614fd4(&"LEVEL UP");
			func_0x02614fd4(&"QUARTZ CREW");
			func_0x02614fd4(&"HEAT");
			func_0x02614fd4(&"TITAN");
			func_0x02614fd4(&"TRAILHEAD");
			func_0x02614fd4(&"PROMENADE");
			func_0x02614fd4(&"MOONWALK");
			func_0x02614fd4(&"FULL YARD");
			func_0x02614fd4(&"FADEAWAY");
			func_0x02614fd4(&"INSERT COIN");
			func_0x02614fd4(&"SWORD & SHIELD");
			func_0x02614fd4(&"CANNONBALL");
			func_0x02614fd4(&"HIGH NOON");
			func_0x02614fd4(&"NOVA");
			func_0x02614fd4(&"WATER TOWER");
			func_0x02614fd4(&"SILENT");
			func_0x02614fd4(&"LAST LIGHT");
			func_0x02614fd4(&"PATIO PARTY");
			func_0x02614fd4(&"ROUND TABLE");
			func_0x02614fd4(&"LOCKED");
			func_0x02614fd4(&"BIG FOUR");
			func_0x02614fd4(&"OCEAN DRIVE");
			func_0x02614fd4(&"HIEROGLYPH");
			func_0x02614fd4(&"AFRO PICK");
			func_0x02614fd4(&"BIG OPEN");
			func_0x02614fd4(&"LOCKDOWN");
			func_0x02614fd4(&"STUDY BUDDIES");
			func_0x02614fd4(&"LOG ROLL");
			func_0x02614fd4(&"DRIVE");
			func_0x02614fd4(&"RIM");
			func_0x02614fd4(&"GOLDEN TOMB");
			func_0x02614fd4(&"LEVEL B2");
			func_0x02614fd4(&"CANOE CREW");
			func_0x02614fd4(&"GLASS HOUSE");
			func_0x02614fd4(&"PIER PRESSURE");
			func_0x02614fd4(&"SUMMER LEAGUE");
			func_0x02614fd4(&"THE CROWN");
			func_0x02614fd4(&"SPACEWALK");
			func_0x02614fd4(&"SQUIRRELS");
			func_0x02614fd4(&"TIMBERLINE");
			func_0x02614fd4(&"THRONE ROOM");
			func_0x02614fd4(&"GLOW UP");
			func_0x02614fd4(&"CORAL KING");
			func_0x02614fd4(&"LIFTOFF");
			func_0x02614fd4(&"THREE MAN");
			func_0x02614fd4(&"OUTLAW PAIR");
			func_0x02614fd4(&"DESERT KINGS");
			func_0x02614fd4(&"OPEN GYM");
			func_0x02614fd4(&"LAKE BREEZE");
			func_0x02614fd4(&"CHAIN GANG");
			func_0x02614fd4(&"NEON");
			func_0x02614fd4(&"THREAT");
			func_0x02614fd4(&"ROLL CALL");
			func_0x02614fd4(&"TEAM CAPTAINS");
			func_0x02614fd4(&"TOWERS");
			func_0x02614fd4(&"JUMPER");
			func_0x02614fd4(&"SAND STORM");
			func_0x02614fd4(&"ROCK STEADY");
			func_0x02614fd4(&"FRONT PORCH");
			func_0x02614fd4(&"RIDGELINE");
			func_0x02614fd4(&"CAVE KINGS");
			func_0x02614fd4(&"FLASH");
			func_0x02614fd4(&"TROPIC THUNDER");
			func_0x02614fd4(&"DOUBLE");
			func_0x02614fd4(&"BOSS LEVEL");
			func_0x02614fd4(&"BONUS ROUND");
			func_0x02614fd4(&"VELVET");
			func_0x02614fd4(&"MOUNTAIN MEN");
			func_0x02614fd4(&"SAVAGE");
			func_0x02614fd4(&"BASELINE");
			func_0x02614fd4(&"CUL-DE-SAC");
			func_0x02614fd4(&"TWILIGHT TWINS");
			func_0x02614fd4(&"HEADLINER");
			func_0x02614fd4(&"BIG TIMBER");
			func_0x02614fd4(&"DOUBLE DOOR");
			func_0x02614fd4(&"GRAVITY");
			func_0x02614fd4(&"SUNKEN CITY");
			func_0x02614fd4(&"DOWN UNDER");
			func_0x02614fd4(&"NIGHT");
			func_0x02614fd4(&"TUMBLEWEED");
			func_0x02614fd4(&"NORTHWEST");
			func_0x02614fd4(&"FROZEN");
			func_0x02614fd4(&"SKYBOX");
			func_0x02614fd4(&"PENT SQUAD");
			func_0x02614fd4(&"IRON PAIR");
			func_0x02614fd4(&"HIGH WIRE");
			func_0x02614fd4(&"FULL HOUSE");
			func_0x02614fd4(&"SAFE ROOM");
			func_0x02614fd4(&"PLAYER ONE");
			func_0x02614fd4(&"PARK BENCH");
			func_0x02614fd4(&"THE GATE");
			func_0x02614fd4(&"TOP FLOOR");
			func_0x02614fd4(&"EXTRA LIFE");
			func_0x02614fd4(&"DOUBLE SHINE");
			func_0x02614fd4(&"TREE BUDDIES");
			func_0x02614fd4(&"TROUBLE");
			func_0x02614fd4(&"ARC");
			func_0x02614fd4(&"BLAZE");
			func_0x02614fd4(&"OLD OAK");
			func_0x02614fd4(&"SUPERNOVA");
			func_0x02614fd4(&"FRONT STEPS");
			func_0x02614fd4(&"CROSSOVER");
			func_0x02614fd4(&"PIT BOSSES");
			func_0x02614fd4(&"PICNIC TABLE");
			func_0x02614fd4(&"COMBO");
			func_0x02614fd4(&"GYM RATS");
			func_0x02614fd4(&"TURBO");
			func_0x02614fd4(&"CANOPY");
			func_0x02614fd4(&"ROWHOUSE");
			func_0x02614fd4(&"NEWSSTAND");
			func_0x02614fd4(&"SHIFT");
			func_0x02614fd4(&"DEAN'S LIST");
			func_0x02614fd4(&"WAVE RUNNERS");
			func_0x02614fd4(&"HALL PASS");
			func_0x02614fd4(&"DIMES");
			func_0x02614fd4(&"CROWN DUO");
			func_0x02614fd4(&"TRIDENT");
			func_0x02614fd4(&"TIGHT SPACE");
			func_0x02614fd4(&"BUCKETS");
			func_0x02614fd4(&"FACET FORCE");
			func_0x02614fd4(&"PINE PRESSURE");
			func_0x02614fd4(&"DEEP END");
			func_0x02614fd4(&"RUSH HOUR");
			func_0x02614fd4(&"OLD SCHOOL");
			func_0x02614fd4(&"MOUNTAIN VIEW");
			func_0x02614fd4(&"CRIMSON");
			func_0x02614fd4(&"DUST DEVIL");
			func_0x02614fd4(&"EVERGREEN");
			func_0x02614fd4(&"LIGHTHOUSE");
			func_0x02614fd4(&"DEEP CORE");
			func_0x02614fd4(&"DRAWBRIDGE");
			func_0x02614fd4(&"ROYAL GUARD");
			func_0x02614fd4(&"LOBS");
			func_0x02614fd4(&"FERN GULLY");
			func_0x02614fd4(&"SEA LEGENDS");
			func_0x02614fd4(&"NEXT UP");
			func_0x02614fd4(&"CAMPUS");
			func_0x02614fd4(&"WINDY DAY");
			func_0x02614fd4(&"CAMPFIRE CLUTCH");
			func_0x02614fd4(&"TWIN TIDES");
			func_0x02614fd4(&"VISTA");
			func_0x02614fd4(&"LIMITS");
			func_0x02614fd4(&"PIXEL PAIR");
			func_0x02614fd4(&"SPLASH ZONE");
			func_0x02614fd4(&"POSEIDON");
			func_0x02614fd4(&"OFFICE HOURS");
			func_0x02614fd4(&"SUMMIT");
			func_0x02614fd4(&"PARAPET");
			func_0x02614fd4(&"BOATHOUSE");
			func_0x02614fd4(&"TEMPLE THREE");
			func_0x02614fd4(&"CANOPY CLUB");
			func_0x02614fd4(&"ALLEY");
			func_0x02614fd4(&"FASTBREAK");
			func_0x02614fd4(&"BIG DUO");
			func_0x02614fd4(&"TUBE SOCKS");
			func_0x02614fd4(&"STARTING FIVE");
			func_0x02614fd4(&"KINGS");
			func_0x02614fd4(&"SHADOW");
			func_0x02614fd4(&"BLACKTOP");
			func_0x02614fd4(&"CELL BLOCK");
			func_0x02614fd4(&"BLAST DOOR");
			func_0x02614fd4(&"TWIN CEDARS");
			func_0x02614fd4(&"RAINFOREST");
			func_0x02614fd4(&"SUNSET SWISH");
			func_0x02614fd4(&"BACKYARD BROS");
			func_0x02614fd4(&"BLOCK");
			func_0x02614fd4(&"TOP DECK");
			func_0x02614fd4(&"PREDATORS");
			func_0x02614fd4(&"SKYSCRAPERS");
			func_0x02614fd4(&"TWIN");
			func_0x02614fd4(&"WOOD FLOOR");
			func_0x02614fd4(&"SCREEN");
			func_0x02614fd4(&"DEAD EYE");
			func_0x02614fd4(&"TREETOP");
			func_0x02614fd4(&"SURGE");
			func_0x02614fd4(&"SPRAY PAINT");
			func_0x02614fd4(&"HOAGIE RUN");
			func_0x02614fd4(&"SMOOTH");
			func_0x02614fd4(&"CAGE MATCH");
			func_0x02614fd4(&"LOCKED IN");
			func_0x02614fd4(&"HIGH");
			func_0x02614fd4(&"WILD WEST");
			func_0x02614fd4(&"SALOON");
			func_0x02614fd4(&"HYPER");
			func_0x02614fd4(&"TWIN PYRAMIDS");
			func_0x02614fd4(&"STAIRWELL");
			func_0x02614fd4(&"MISSION CTRL");
			func_0x02614fd4(&"RIP CURRENT");
			func_0x02614fd4(&"HIGH TIDE");
			func_0x02614fd4(&"SUNNY SIDE");
			func_0x02614fd4(&"HIGH COUNTRY");
			func_0x02614fd4(&"BIRDS NEST");
			func_0x02614fd4(&"CREW");
			func_0x02614fd4(&"GLASS");
			func_0x02614fd4(&"SPLASH");
			func_0x02614fd4(&"STORM");
			func_0x02614fd4(&"FIRE ESCAPE");
			func_0x02614fd4(&"BACK DOOR");
			func_0x02614fd4(&"SHORE LEAVE");
			func_0x02614fd4(&"TIMBER TEAM");
			func_0x02614fd4(&"KINGDOM COME");
			func_0x02614fd4(&"RECESS");
			func_0x02614fd4(&"AMETHYST");
			func_0x02614fd4(&"IRON");
			func_0x02614fd4(&"IVY LEAGUE");
			func_0x02614fd4(&"GALAXY");
			func_0x02614fd4(&"PRISM PAIR");
			func_0x02614fd4(&"ORBIT");
			func_0x02614fd4(&"PARTY");
			func_0x02614fd4(&"GARDEN PARTY");
			func_0x02614fd4(&"MIDNIGHT");
			func_0x02614fd4(&"TEAM PICKS");
			func_0x02614fd4(&"SEA BREEZE");
			func_0x02614fd4(&"ZERO");
			func_0x02614fd4(&"OPEN REC");
			func_0x02614fd4(&"WEAVE");
			func_0x02614fd4(&"YARD TIME");
			func_0x02614fd4(&"DIAMOND");
			func_0x02614fd4(&"ROW KINGS");
			func_0x02614fd4(&"BOUNCE");
			func_0x02614fd4(&"SIDE STREET");
			func_0x02614fd4(&"BELL BOTTOMS");
			func_0x02614fd4(&"BOUNTY DUO");
			func_0x02614fd4(&"FALLOUT");
			func_0x02614fd4(&"STATE CHAMPS");
			func_0x02614fd4(&"ZONE");
			func_0x02614fd4(&"MUMMY MOB");
			func_0x02614fd4(&"HIGH SCORE");
			func_0x02614fd4(&"NO WAY OUT");
			func_0x02614fd4(&"PADDLE PAIR");
			func_0x02614fd4(&"PURPLE REIGN");
			func_0x02614fd4(&"BOARDWALK");
			func_0x02614fd4(&"SQUEAKY SHOES");
			func_0x02614fd4(&"APEX");
			func_0x02614fd4(&"FOREST FIRE");
			func_0x02614fd4(&"DRIVEWAY DUEL");
			func_0x02614fd4(&"LUNCH DUTY");
			func_0x02614fd4(&"FULL COURT PRESS");
			func_0x02614fd4(&"DOCK DIVE");
			func_0x02614fd4(&"CABIN FEVER");
			func_0x02614fd4(&"ROOF ACCESS");
			func_0x02614fd4(&"ALUMNI");
			func_0x02614fd4(&"NIGHT TRAIN");
			func_0x02614fd4(&"VINYL");
			func_0x02614fd4(&"CONCRETE");
			func_0x02614fd4(&"BELL TOWER");
			func_0x02614fd4(&"COSMIC");
			func_0x02614fd4(&"PICK");
			func_0x02614fd4(&"ATOMIC");
			func_0x02614fd4(&"MIDNIGHT VIEW");
			func_0x02614fd4(&"SEEDLINGS");
			func_0x02614fd4(&"REC LEAGUE");
			func_0x02614fd4(&"PALM ROW");
			func_0x02614fd4(&"PEP RALLY");
			func_0x02614fd4(&"BLITZ");
			func_0x02614fd4(&"HONOR ROLL");
			func_0x02614fd4(&"LIFEGUARD");
			func_0x02614fd4(&"BACK FIELD");
			func_0x02614fd4(&"SHORT SHORTS");
			func_0x02614fd4(&"SIGNAL");
			func_0x02614fd4(&"IN BLOOM");
			func_0x02614fd4(&"PIZZA SLICE");
			func_0x02614fd4(&"DEEP GLOW");
			func_0x02614fd4(&"RANGE");
			func_0x02614fd4(&"TWIN TOWERS");
			func_0x02614fd4(&"RAINY DAY");
			func_0x02614fd4(&"WATERFALL");
			func_0x02614fd4(&"MANTA RAY");
			func_0x02614fd4(&"BOOMBOX");
			func_0x02614fd4(&"SKYLINE CREW");
			func_0x02614fd4(&"VALLEY VIEW");
			func_0x02614fd4(&"CITY");
			func_0x02614fd4(&"JUNGLE JUICE");
			func_0x02614fd4(&"SCARAB DUO");
			func_0x02614fd4(&"RUN IT BACK");
			func_0x02614fd4(&"PARK RANGERS");
			func_0x02614fd4(&"UNDERGROUND");
			func_0x02614fd4(&"UNDERTOW");
			func_0x02614fd4(&"TIDAL WAVE");
			func_0x02614fd4(&"DOCKING BAY");
			func_0x02614fd4(&"NILE RUN");
			func_0x02614fd4(&"BIG THREE");
			func_0x02614fd4(&"ACORN");
			func_0x02614fd4(&"TIME");
			func_0x02614fd4(&"SUMMER CAMP");
			func_0x02614fd4(&"TIP-OFF");
			func_0x02614fd4(&"SANDBAR");
			func_0x02614fd4(&"MOAT");
			func_0x02614fd4(&"LEMONADE");
			func_0x02614fd4(&"KNIGHT FALL");
			func_0x02614fd4(&"MAIN EVENT");
			func_0x02614fd4(&"BIG SQUAD");
			func_0x02614fd4(&"THE COUNT");
			func_0x02614fd4(&"CITY LIGHTS");
			func_0x02614fd4(&"PAINT");
			func_0x02614fd4(&"HANDLES");
			func_0x02614fd4(&"LAUNCH PAD");
			func_0x02614fd4(&"SYNDICATE");
			func_0x02614fd4(&"BIG SPLASH");
			func_0x02614fd4(&"CEDAR");
			func_0x02614fd4(&"BIG WARMUP");
			func_0x02614fd4(&"LAGOON LOB");
			func_0x02614fd4(&"FLOODLIGHTS");
			func_0x02614fd4(&"SUBWAY SERIES");
			func_0x02614fd4(&"STRIKE");
			func_0x02614fd4(&"IRON DOME");
			func_0x02614fd4(&"FUNK FIVE");
			func_0x02614fd4(&"STOOP SEATS");
			func_0x02614fd4(&"BLEACHER SEATS");
			func_0x02614fd4(&"BRANCHES");
			func_0x02614fd4(&"CLEANERS");
			func_0x02614fd4(&"GHOST RIDERS");
			func_0x02614fd4(&"GEODE");
			func_0x02614fd4(&"ELECTRIC");
			func_0x02614fd4(&"MURAL WALL");
			func_0x02614fd4(&"BIG SHOT");
			func_0x02614fd4(&"SUNDOWN DUO");
			func_0x02614fd4(&"STORM FRONT");
			func_0x02614fd4(&"TRIPLE");
			func_0x02614fd4(&"RED TILE");
			func_0x02614fd4(&"MAMBA");
			func_0x02614fd4(&"HOME COURT");
			func_0x02614fd4(&"HUSTLE");
			func_0x02614fd4(&"OAK TREE");
			func_0x02614fd4(&"LAB PARTNERS");
			func_0x02614fd4(&"HARBOR HOOPS");
			func_0x02614fd4(&"VARSITY");
			func_0x02614fd4(&"STEEL");
			func_0x02614fd4(&"LOST EMPIRE");
			func_0x02614fd4(&"PRIME");
			func_0x02614fd4(&"ROYAL");
			func_0x02614fd4(&"DEEP");
			func_0x02614fd4(&"DUSK DUNKS");
			func_0x02614fd4(&"DISCO");
			func_0x02614fd4(&"VIP DUO");
			func_0x02614fd4(&"STREET");
			func_0x02614fd4(&"SCHOOL BUS");
			func_0x02614fd4(&"SKY WALKERS");
			func_0x02614fd4(&"MONKEY BARS");
			func_0x02614fd4(&"EL TRAIN");
			func_0x02614fd4(&"BACKUP");
			func_0x02614fd4(&"SMOKE SIGNAL");
			func_0x02614fd4(&"GROOVE");
			func_0x02614fd4(&"TWIN PINES");
			func_0x02614fd4(&"SPRING BREAK");
			func_0x02614fd4(&"CORNER MARKET");
			bRam000000000639e53f = 1;
		}
		aiStack_68[1] = 0;
		aiStack_68[0] = 0;
		lVar6 = func_0x02614ff8(string___TypeInfo,0x14);
		if (lVar6 == 0) goto LAB_02a10008;
		if (*(int *)(lVar6 + 0x18) != 0) {
			*(undefined8 *)(lVar6 + 0x20) = "MIDNIGHT";
			func_0x02614f88((undefined8 *)(lVar6 + 0x20));
			if ((*(uint *)(lVar6 + 0x18) & 0xfffffffe) != 0) {
				*(undefined8 *)(lVar6 + 0x28) = "NEON";
				func_0x02614f88((undefined8 *)(lVar6 + 0x28));
				if (2 < *(uint *)(lVar6 + 0x18)) {
					*(undefined8 *)(lVar6 + 0x30) = "GOLDEN";
					func_0x02614f88((undefined8 *)(lVar6 + 0x30));
					if ((*(uint *)(lVar6 + 0x18) & 0xfffffffc) != 0) {
						*(undefined8 *)(lVar6 + 0x38) = "IRON";
						func_0x02614f88((undefined8 *)(lVar6 + 0x38));
						if (4 < *(uint *)(lVar6 + 0x18)) {
							*(undefined8 *)(lVar6 + 0x40) = "VELVET";
							func_0x02614f88((undefined8 *)(lVar6 + 0x40));
							if (5 < *(uint *)(lVar6 + 0x18)) {
								*(undefined8 *)(lVar6 + 0x48) = "ELECTRIC";
								func_0x02614f88((undefined8 *)(lVar6 + 0x48));
								if (6 < *(uint *)(lVar6 + 0x18)) {
									*(undefined8 *)(lVar6 + 0x50) = "SILENT";
									func_0x02614f88((undefined8 *)(lVar6 + 0x50));
									if ((*(uint *)(lVar6 + 0x18) & 0xfffffff8) != 0) {
										*(undefined8 *)(lVar6 + 0x58) = "CRIMSON";
										func_0x02614f88((undefined8 *)(lVar6 + 0x58));
										if (8 < *(uint *)(lVar6 + 0x18)) {
											*(undefined8 *)(lVar6 + 0x60) = "LUCKY";
											func_0x02614f88((undefined8 *)(lVar6 + 0x60));
											if (9 < *(uint *)(lVar6 + 0x18)) {
												*(undefined8 *)(lVar6 + 0x68) = "RAPID";
												func_0x02614f88((undefined8 *)(lVar6 + 0x68));
												if (10 < *(uint *)(lVar6 + 0x18)) {
													*(undefined8 *)(lVar6 + 0x70) = "WILD";
													func_0x02614f88((undefined8 *)(lVar6 + 0x70));
													if (0xb < *(uint *)(lVar6 + 0x18)) {
														*(undefined8 *)(lVar6 + 0x78) = "COSMIC";
														func_0x02614f88((undefined8 *)(lVar6 + 0x78));
														if (0xc < *(uint *)(lVar6 + 0x18)) {
															*(undefined8 *)(lVar6 + 0x80) = "SAVAGE";
															func_0x02614f88((undefined8 *)(lVar6 + 0x80));
															if (0xd < *(uint *)(lVar6 + 0x18)) {
																*(undefined8 *)(lVar6 + 0x88) = "SMOOTH";
																func_0x02614f88((undefined8 *)(lVar6 + 0x88));
																if (0xe < *(uint *)(lVar6 + 0x18)) {
																	*(undefined8 *)(lVar6 + 0x90) = "FROZEN";
																	func_0x02614f88((undefined8 *)(lVar6 + 0x90));
																	if ((*(uint *)(lVar6 + 0x18) & 0xfffffff0) != 0) {
																		*(undefined8 *)(lVar6 + 0x98) = "SOLAR";
																		func_0x02614f88((undefined8 *)(lVar6 + 0x98));
																		if (0x10 < *(uint *)(lVar6 + 0x18)) {
																			*(undefined8 *)(lVar6 + 0xa0) = "SHADOW";
																			func_0x02614f88((undefined8 *)(lVar6 + 0xa0));
																			if (0x11 < *(uint *)(lVar6 + 0x18)) {
																				*(undefined8 *)(lVar6 + 0xa8) = "ROYAL";
																				func_0x02614f88((undefined8 *)(lVar6 + 0xa8));
																				if (0x12 < *(uint *)(lVar6 + 0x18)) {
																					*(undefined8 *)(lVar6 + 0xb0) = "TURBO";
																					func_0x02614f88((undefined8 *)(lVar6 + 0xb0));
																					if (0x13 < *(uint *)(lVar6 + 0x18)) {
																						*(System_String_o **)(lVar6 + 0xb8) = "PRIME";
																						func_0x02614f88();
																						lVar7 = func_0x02614ff8(string___TypeInfo,0x14);
																						if (lVar7 == 0) goto LAB_02a10008;
																						if (*(int *)(lVar7 + 0x18) != 0) {
																							*(undefined8 *)(lVar7 + 0x20) = "RUN";
																							func_0x02614f88((undefined8 *)(lVar7 + 0x20));
																							if ((*(uint *)(lVar7 + 0x18) & 0xfffffffe) != 0) {
																								*(undefined8 *)(lVar7 + 0x28) = "HEAT";
																								func_0x02614f88((undefined8 *)(lVar7 + 0x28));
																								if (2 < *(uint *)(lVar7 + 0x18)) {
																									*(undefined8 *)(lVar7 + 0x30) = "BUCKETS";
																									func_0x02614f88((undefined8 *)(lVar7 + 0x30));
																									if ((*(uint *)(lVar7 + 0x18) & 0xfffffffc) != 0) {
																										*(undefined8 *)(lVar7 + 0x38) = "ALLEY";
																										func_0x02614f88((undefined8 *)(lVar7 + 0x38));
																										if (4 < *(uint *)(lVar7 + 0x18)) {
																											*(undefined8 *)(lVar7 + 0x40) = "CROSSOVER";
																											func_0x02614f88((undefined8 *)(lVar7 + 0x40));
																											if (5 < *(uint *)(lVar7 + 0x18)) {
																												*(undefined8 *)(lVar7 + 0x48) = "SPLASH";
																												func_0x02614f88((undefined8 *)(lVar7 + 0x48));
																												if (6 < *(uint *)(lVar7 + 0x18)) {
																													*(undefined8 *)(lVar7 + 0x50) = "HANDLES";
																													func_0x02614f88((undefined8 *)(lVar7 + 0x50));
																													if ((*(uint *)(lVar7 + 0x18) & 0xfffffff8) != 0) {
																														*(undefined8 *)(lVar7 + 0x58) = "BOUNCE";
																														func_0x02614f88((undefined8 *) (lVar7 + 0x58));
																														if (8 < *(uint *)(lVar7 + 0x18)) {
																															*(undefined8 *)(lVar7 + 0x60) = "RIM";
																															func_0x02614f88((undefined8 *) (lVar7 + 0x60));
																															if (9 < *(uint *)(lVar7 + 0x18)) {
																																*(undefined8 *)(lVar7 + 0x68) = "TIP-OFF";
																																func_0x02614f88((undefined8 *) (lVar7 + 0x68));
																																if (10 < *(uint *)(lVar7 + 0x18)) {
																																	*(undefined8 *)(lVar7 + 0x70) = "PICKUP";
																																	func_0x02614f88((undefined8 *) (lVar7 + 0x70));
																																	if (0xb < *(uint *)(lVar7 + 0x18)) {
																																		*(undefined8 *)(lVar7 + 0x78) = "HUSTLE";
																																		func_0x02614f88((undefined8 *) (lVar7 + 0x78));
																																		if (0xc < *(uint *)(lVar7 + 0x18))
																																		{
																																			*(undefined8 *)(lVar7 + 0x80) = "FADEAWAY";
																																			func_0x02614f88((undefined8 *) (lVar7 + 0x80));
																																			if (0xd < *(uint *)(lVar7 + 0x18)) {
																																				*(undefined8 *)(lVar7 + 0x88) = "SWISH";
																																				func_0x02614f88((undefined8 *) (lVar7 + 0x88));
																																				if (0xe < *(uint *)(lVar7 + 0x18)) {
																											*(undefined8 *)(lVar7 + 0x90) = "BASELINE";
																											func_0x02614f88((undefined8 *)(lVar7 + 0x90));
																											if ((*(uint *)(lVar7 + 0x18) & 0xfffffff0) != 0)
																											{
																												*(undefined8 *)(lVar7 + 0x98) = "FASTBREAK";
																												func_0x02614f88((undefined8 *)(lVar7 + 0x98));
																												if (0x10 < *(uint *)(lVar7 + 0x18)) {
																													*(undefined8 *)(lVar7 + 0xa0) = "JUMPER";
																													func_0x02614f88((undefined8 *)(lVar7 + 0xa0));
																													if (0x11 < *(uint *)(lVar7 + 0x18)) {
																														*(undefined8 *)(lVar7 + 0xa8) = "PAINT";
																														func_0x02614f88((undefined8 *) (lVar7 + 0xa8));
																														if (0x12 < *(uint *)(lVar7 + 0x18)) {
																															*(undefined8 *)(lVar7 + 0xb0) = "ARC";
																															func_0x02614f88((undefined8 *) (lVar7 + 0xb0));
																															if (0x13 < *(uint *)(lVar7 + 0x18)) {
																																*(System_String_o **)(lVar7 + 0xb8) = "BLACKTOP";
																																func_0x02614f88();
																																aiStack_68[1] = 0x13528fc;
																																if (*(int *)& SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
																											func_0x02615088();
																										}
																										SunsetCourt_GameMaps.<Generate>g__Shuffle_71_1(lVar6,aiStack_68 + 1);
																										SunsetCourt_GameMaps.<Generate>g__Shuffle_71_1(lVar7,aiStack_68 + 1);
																										uVar8 = func_0x02614ff8(string___TypeInfo,0x344);
																										pSVar3 = SunsetCourt_GameMaps_TypeInfo;
																										*(undefined8 *) &SunsetCourt_GameMaps_TypeInfo.interfaceOffsets [5].offset = uVar8;
																										func_0x02614f88(&pSVar3.interfaceOffsets[5]. offset,uVar8);
																										if (0 < (int)*(ulong *)(lVar6 + 0x18)) {
																											uVar16 = 0;
																											uVar12 = *(ulong *)(lVar6 + 0x18) & 0xffffffff;
																											lVar18 = 0x20;
																											do {
																												if ((uVar12 <= uVar16) || (*(uint *)(lVar7 + 0x18) <= uVar16)) goto LAB_02a1002c;
																												lVar17 = *(long *)& SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[5] .offset;
																										pSVar9 = System_String.Concat(*(System_String_o **) (lVar6 + lVar18), " ", *(System_String_o **) (lVar7 + lVar18));
																										if (lVar17 == 0) goto LAB_02a10008;
																										if (*(uint *)(lVar17 + 0x18) <= uVar16) goto LAB_02a1002c;
																										*(System_String_o **)(lVar17 + lVar18) = pSVar9;
																										func_0x02614f88(lVar17 + lVar18,pSVar9);
																										uVar12 = (ulong)*(uint *)(lVar6 + 0x18);
																										uVar16 = uVar16 + 1;
																										lVar18 = lVar18 + 8;
																										} while ((long)uVar16 < (long)(int)*(uint *)(lVar6 + 0x18));
																										}
																										lVar7 = func_0x02614ff8(string___TypeInfo,5);
																										if (lVar7 == 0) goto LAB_02a10008;
																										if (*(int *)(lVar7 + 0x18) != 0) {
																											*(undefined8 *)(lVar7 + 0x20) = "TROPIC THUNDER";
																											func_0x02614f88((undefined8 *)(lVar7 + 0x20));
																											if ((*(uint *)(lVar7 + 0x18) & 0xfffffffe) != 0)
																											{
																												*(undefined8 *)(lVar7 + 0x28) = "SUNSET SWISH";
																												func_0x02614f88((undefined8 *)(lVar7 + 0x28));
																												if (2 < *(uint *)(lVar7 + 0x18)) {
																													*(undefined8 *)(lVar7 + 0x30) = "TIDAL WAVE";
																													func_0x02614f88((undefined8 *)(lVar7 + 0x30));
																													if ((*(uint *)(lVar7 + 0x18) & 0xfffffffc) != 0) {
																														*(undefined8 *)(lVar7 + 0x38) = "PALM BREEZE";
																														func_0x02614f88((undefined8 *) (lVar7 + 0x38));
																														if (4 < *(uint *)(lVar7 + 0x18)) {
																															*(System_String_o **)(lVar7 + 0x40) = "LAGOON LOB";
																															func_0x02614f88();
																															uVar16 = *(ulong *)(lVar6 + 0x18);
																															iVar5 = (int)uVar16;
																															if (iVar5 < 0x19) {
																																lVar17 = (long)iVar5 + -0x19;
																																lVar18 = (long)iVar5 * 8 + 0x20;
																																do {
																																	uVar11 = *(uint *)(lVar7 + 0x18);
																																	uVar15 = (uint)uVar16;
																																	iVar2 = uVar15 - *(int *)(lVar6 + 0x18);
																										iVar5 = 0;
																										if (uVar11 != 0) {
																											iVar5 = iVar2 / (int)uVar11;
																										}
																										uVar1 = iVar2 - iVar5 * uVar11;
																										if (uVar11 <= uVar1) goto LAB_02a1002c;
																										lVar13 = *(long *)&SunsetCourt_GameMaps_TypeInfo. interfaceOffsets[5].offset;
																										if (lVar13 == 0) goto LAB_02a10008;
																										if (*(uint *)(lVar13 + 0x18) <= uVar15) goto LAB_02a1002c;
																										*(undefined8 *)(lVar13 + lVar18) = *(undefined8 *) (lVar7 + (long)(int)uVar1 * 8 + 0x20);
																										func_0x02614f88(lVar13 + lVar18);
																										bVar4 = lVar17 != -1;
																										lVar17 = lVar17 + 1;
																										lVar18 = lVar18 + 8;
																										uVar16 = (ulong)(uVar15 + 1);
																										} while (bVar4);
																										}
																										lVar6 = func_0x02614ff8(string___TypeInfo,0x1e);
																										if (lVar6 == 0) goto LAB_02a10008;
																										if (*(int *)(lVar6 + 0x18) != 0) {
																											*(undefined8 *)(lVar6 + 0x20) = "TWIN";
																											func_0x02614f88((undefined8 *)(lVar6 + 0x20));
																											if ((*(uint *)(lVar6 + 0x18) & 0xfffffffe) != 0)
																											{
																												*(undefined8 *)(lVar6 + 0x28) = "DOUBLE";
																												func_0x02614f88((undefined8 *)(lVar6 + 0x28));
																												if (2 < *(uint *)(lVar6 + 0x18)) {
																													*(undefined8 *)(lVar6 + 0x30) = "TAG TEAM";
																													func_0x02614f88((undefined8 *)(lVar6 + 0x30));
																													if ((*(uint *)(lVar6 + 0x18) & 0xfffffffc) != 0) {
																														*(undefined8 *)(lVar6 + 0x38) = "TRIPLE";
																														func_0x02614f88((undefined8 *) (lVar6 + 0x38));
																														if (4 < *(uint *)(lVar6 + 0x18)) {
																															*(undefined8 *)(lVar6 + 0x40) = "THREE MAN";
																															func_0x02614f88((undefined8 *) (lVar6 + 0x40));
																															if (5 < *(uint *)(lVar6 + 0x18)) {
																																*(undefined8 *)(lVar6 + 0x48) = "SQUAD";
																																func_0x02614f88((undefined8 *) (lVar6 + 0x48));
																																if (6 < *(uint *)(lVar6 + 0x18)) {
																																	*(undefined8 *)(lVar6 + 0x50) = "CREW";
																																	func_0x02614f88((undefined8 *) (lVar6 + 0x50));
																																	if ((*(uint *)(lVar6 + 0x18) & 0xfffffff8) != 0) {
																																		*(undefined8 *)(lVar6 + 0x58) = "BLOCK";
																																		func_0x02614f88((undefined8 *) (lVar6 + 0x58));
																																		if (8 < *(uint *)(lVar6 + 0x18)) {
																																			*(undefined8 *)(lVar6 + 0x60) = "STREET";
																																			func_0x02614f88((undefined8 *) (lVar6 + 0x60));
																																			if (9 < *(uint *)(lVar6 + 0x18))
																																			{
																																				*(undefined8 *)(lVar6 + 0x68) = "CITY";
																																				func_0x02614f88((undefined8 *) (lVar6 + 0x68));
																																				if (10 < *(uint *)(lVar6 + 0x18)) {
																											*(undefined8 *)(lVar6 + 0x70) = "NIGHT";
																											func_0x02614f88((undefined8 *)(lVar6 + 0x70));
																											if (0xb < *(uint *)(lVar6 + 0x18)) {
																												*(undefined8 *)(lVar6 + 0x78) = "STEEL";
																												func_0x02614f88((undefined8 *)(lVar6 + 0x78));
																												if (0xc < *(uint *)(lVar6 + 0x18)) {
																													*(undefined8 *)(lVar6 + 0x80) = "THUNDER";
																													func_0x02614f88((undefined8 *)(lVar6 + 0x80));
																													if (0xd < *(uint *)(lVar6 + 0x18)) {
																														*(undefined8 *)(lVar6 + 0x88) = "BLAZE";
																														func_0x02614f88((undefined8 *) (lVar6 + 0x88));
																														if (0xe < *(uint *)(lVar6 + 0x18)) {
																															*(undefined8 *)(lVar6 + 0x90) = "DIAMOND";
																															func_0x02614f88((undefined8 *) (lVar6 + 0x90));
																															if ((*(uint *)(lVar6 + 0x18) & 0xfffffff0) != 0) {
																																*(undefined8 *)(lVar6 + 0x98) = "ATOMIC";
																																func_0x02614f88((undefined8 *) (lVar6 + 0x98));
																																if (0x10 < *(uint *)(lVar6 + 0x18)) {
																																	*(undefined8 *)(lVar6 + 0xa0) = "MAMBA";
																																	func_0x02614f88((undefined8 *) (lVar6 + 0xa0));
																																	if (0x11 < *(uint *)(lVar6 + 0x18))
																																	{
																																		*(undefined8 *)(lVar6 + 0xa8) = "HIGH";
																																		func_0x02614f88((undefined8 *) (lVar6 + 0xa8));
																																		if (0x12 < *(uint *)(lVar6 + 0x18)) {
																																			*(undefined8 *)(lVar6 + 0xb0) = "DEEP";
																																			func_0x02614f88((undefined8 *) (lVar6 + 0xb0));
																																			if (0x13 < *(uint *)(lVar6 + 0x18)) {
																											*(undefined8 *)(lVar6 + 0xb8) = "STORM";
																											func_0x02614f88((undefined8 *)(lVar6 + 0xb8));
																											if (0x14 < *(uint *)(lVar6 + 0x18)) {
																												*(undefined8 *)(lVar6 + 0xc0) = "LOCKED";
																												func_0x02614f88((undefined8 *)(lVar6 + 0xc0));
																												if (0x15 < *(uint *)(lVar6 + 0x18)) {
																													*(undefined8 *)(lVar6 + 200) = "CLUTCH";
																													func_0x02614f88((undefined8 *)(lVar6 + 200));
																													if (0x16 < *(uint *)(lVar6 + 0x18)) {
																														*(undefined8 *)(lVar6 + 0xd0) = "GLASS";
																														func_0x02614f88((undefined8 *) (lVar6 + 0xd0));
																														if (0x17 < *(uint *)(lVar6 + 0x18)) {
																															*(undefined8 *)(lVar6 + 0xd8) = "HYPER";
																															func_0x02614f88((undefined8 *) (lVar6 + 0xd8));
																															if (0x18 < *(uint *)(lVar6 + 0x18)) {
																																*(undefined8 *)(lVar6 + 0xe0) = "VENOM";
																																func_0x02614f88((undefined8 *) (lVar6 + 0xe0));
																																if (0x19 < *(uint *)(lVar6 + 0x18)) {
																																	*(undefined8 *)(lVar6 + 0xe8) = "NOVA";
																																	func_0x02614f88((undefined8 *) (lVar6 + 0xe8));
																																	if (0x1a < *(uint *)(lVar6 + 0x18))
																																	{
																																		*(undefined8 *)(lVar6 + 0xf0) = "ZERO";
																																		func_0x02614f88((undefined8 *) (lVar6 + 0xf0));
																																		if (0x1b < *(uint *)(lVar6 + 0x18)) {
																																			*(undefined8 *)(lVar6 + 0xf8) = "APEX";
																																			func_0x02614f88((undefined8 *) (lVar6 + 0xf8));
																																			if (0x1c < *(uint *)(lVar6 + 0x18)) {
																											*(System_String_o **)(lVar6 + 0x100) = "OUTLAW";
																											func_0x02614f88(lVar6 + 0x100);
																											if (0x1d < *(uint *)(lVar6 + 0x18)) {
																												*(System_String_o **)(lVar6 + 0x108) = "TITAN";
																												func_0x02614f88(lVar6 + 0x108);
																												lVar7 = func_0x02614ff8(string___TypeInfo,0x1e);
																												if (lVar7 == 0) goto LAB_02a10008;
																												if (*(int *)(lVar7 + 0x18) != 0) {
																													*(undefined8 *)(lVar7 + 0x20) = "TOWERS";
																													func_0x02614f88((undefined8 *)(lVar7 + 0x20));
																													if ((*(uint *)(lVar7 + 0x18) & 0xfffffffe) != 0) {
																														*(undefined8 *)(lVar7 + 0x28) = "THREAT";
																														func_0x02614f88((undefined8 *) (lVar7 + 0x28));
																														if (2 < *(uint *)(lVar7 + 0x18)) {
																															*(undefined8 *)(lVar7 + 0x30) = "TROUBLE";
																															func_0x02614f88((undefined8 *) (lVar7 + 0x30));
																															if ((*(uint *)(lVar7 + 0x18) & 0xfffffffc) != 0) {
																																*(undefined8 *)(lVar7 + 0x38) = "TEMPO";
																																func_0x02614f88((undefined8 *) (lVar7 + 0x38));
																																if (4 < *(uint *)(lVar7 + 0x18)) {
																																	*(undefined8 *)(lVar7 + 0x40) = "WEAVE";
																																	func_0x02614f88((undefined8 *) (lVar7 + 0x40));
																																	if (5 < *(uint *)(lVar7 + 0x18)) {
																																		*(undefined8 *)(lVar7 + 0x48) = "PARTY";
																																		func_0x02614f88((undefined8 *) (lVar7 + 0x48));
																																		if (6 < *(uint *)(lVar7 + 0x18)) {
																																			*(undefined8 *)(lVar7 + 0x50) = "RUN";
																																			func_0x02614f88((undefined8 *) (lVar7 + 0x50));
																																			if ((*(uint *)(lVar7 + 0x18) & 0xfffffff8) != 0) {
																																				*(undefined8 *)(lVar7 + 0x58) = "KINGS";
																																				func_0x02614f88((undefined8 *) (lVar7 + 0x58));
																																				if (8 < *(uint *)(lVar7 + 0x18)) {
																																					*(undefined8 *) (lVar7 + 0x60) = "LEGENDS";
																																					func_0x02614f88((undefined8 *)(lVar7 + 0x60));
																										if (9 < *(uint *)(lVar7 + 0x18)) {
																											*(undefined8 *)(lVar7 + 0x68) = "LIMITS";
																											func_0x02614f88((undefined8 *)(lVar7 + 0x68));
																											if (10 < *(uint *)(lVar7 + 0x18)) {
																												*(undefined8 *)(lVar7 + 0x70) = "LOBS";
																												func_0x02614f88((undefined8 *)(lVar7 + 0x70));
																												if (0xb < *(uint *)(lVar7 + 0x18)) {
																													*(undefined8 *)(lVar7 + 0x78) = "DIMES";
																													func_0x02614f88((undefined8 *)(lVar7 + 0x78));
																													if (0xc < *(uint *)(lVar7 + 0x18)) {
																														*(undefined8 *)(lVar7 + 0x80) = "DRIVE";
																														func_0x02614f88((undefined8 *) (lVar7 + 0x80));
																														if (0xd < *(uint *)(lVar7 + 0x18)) {
																															*(undefined8 *)(lVar7 + 0x88) = "SCREEN";
																															func_0x02614f88((undefined8 *) (lVar7 + 0x88));
																															if (0xe < *(uint *)(lVar7 + 0x18)) {
																																*(undefined8 *)(lVar7 + 0x90) = "BOARDS";
																																func_0x02614f88((undefined8 *) (lVar7 + 0x90));
																																if ((*(uint *)(lVar7 + 0x18) & 0xfffffff0) != 0) {
																																	*(undefined8 *)(lVar7 + 0x98) = "BLITZ";
																																	func_0x02614f88((undefined8 *) (lVar7 + 0x98));
																																	if (0x10 < *(uint *)(lVar7 + 0x18))
																																	{
																																		*(undefined8 *)(lVar7 + 0xa0) = "PICK";
																																		func_0x02614f88((undefined8 *) (lVar7 + 0xa0));
																																		if (0x11 < *(uint *)(lVar7 + 0x18)) {
																																			*(undefined8 *)(lVar7 + 0xa8) = "POST";
																																			func_0x02614f88((undefined8 *) (lVar7 + 0xa8));
																																			if (0x12 < *(uint *)(lVar7 + 0x18)) {
																											*(undefined8 *)(lVar7 + 0xb0) = "RANGE";
																											func_0x02614f88((undefined8 *)(lVar7 + 0xb0));
																											if (0x13 < *(uint *)(lVar7 + 0x18)) {
																												*(undefined8 *)(lVar7 + 0xb8) = "SURGE";
																												func_0x02614f88((undefined8 *)(lVar7 + 0xb8));
																												if (0x14 < *(uint *)(lVar7 + 0x18)) {
																													*(undefined8 *)(lVar7 + 0xc0) = "ZONE";
																													func_0x02614f88((undefined8 *)(lVar7 + 0xc0));
																													if (0x15 < *(uint *)(lVar7 + 0x18)) {
																														*(undefined8 *)(lVar7 + 200) = "TIME";
																														func_0x02614f88((undefined8 *) (lVar7 + 200));
																														if (0x16 < *(uint *)(lVar7 + 0x18)) {
																															*(undefined8 *)(lVar7 + 0xd0) = "CLEANERS";
																															func_0x02614f88((undefined8 *) (lVar7 + 0xd0));
																															if (0x17 < *(uint *)(lVar7 + 0x18)) {
																																*(undefined8 *)(lVar7 + 0xd8) = "LANE";
																																func_0x02614f88((undefined8 *) (lVar7 + 0xd8));
																																if (0x18 < *(uint *)(lVar7 + 0x18)) {
																																	*(undefined8 *)(lVar7 + 0xe0) = "STRIKE";
																																	func_0x02614f88((undefined8 *) (lVar7 + 0xe0));
																																	if (0x19 < *(uint *)(lVar7 + 0x18))
																																	{
																																		*(undefined8 *)(lVar7 + 0xe8) = "FLASH";
																																		func_0x02614f88((undefined8 *) (lVar7 + 0xe8));
																																		if (0x1a < *(uint *)(lVar7 + 0x18)) {
																																			*(undefined8 *)(lVar7 + 0xf0) = "GRAVITY";
																																			func_0x02614f88((undefined8 *) (lVar7 + 0xf0));
																																			if (0x1b < *(uint *)(lVar7 + 0x18)) {
																											*(undefined8 *)(lVar7 + 0xf8) = "PREDATORS";
																											func_0x02614f88((undefined8 *)(lVar7 + 0xf8));
																											if (0x1c < *(uint *)(lVar7 + 0x18)) {
																												*(System_String_o **)(lVar7 + 0x100) = "SYNDICATE";
																												func_0x02614f88(lVar7 + 0x100);
																												if (0x1d < *(uint *)(lVar7 + 0x18)) {
																													*(System_String_o **)(lVar7 + 0x108) = "SHIFT";
																													func_0x02614f88(lVar7 + 0x108);

																										SunsetCourt_GameMaps.<Generate>g__Shuffle_71_1(lVar6,aiStack_68 + 1);
																										SunsetCourt_GameMaps.<Generate>g__Shuffle_71_1(lVar7,aiStack_68 + 1);
																										uVar16 = *(ulong *)(lVar6 + 0x18);
																										if (0x19 < (int)uVar16 + 0x19) {
																											lVar18 = 0;
																											uVar12 = 0x19;
																											do {
																												if (((uVar16 & 0xffffffff) <= uVar12 - 0x19) || ((ulong)*(uint *)(lVar7 + 0x18) <= uVar12 - 0x19)) goto LAB_02a1002c;
																												lVar17 = *(long *)& SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[5] .offset;
																										pSVar9 = System_String.Concat(*(System_String_o **) (lVar6 + 0x20 + lVar18), " ", *(System_String_o **) (lVar7 + 0x20 + lVar18));
																										if (lVar17 == 0) goto LAB_02a10008;
																										if (*(uint *)(lVar17 + 0x18) <= uVar12) goto LAB_02a1002c;
																										*(System_String_o **)(lVar17 + lVar18 + 0xe8) = pSVar9;
																										func_0x02614f88();
																										uVar16 = *(ulong *)(lVar6 + 0x18);
																										uVar12 = uVar12 + 1;
																										lVar18 = lVar18 + 8;
																										} while ((long)uVar12 < (long)((int)uVar16 + 0x19));
																										}
																										lVar6 = func_0x02614ff8(string___TypeInfo,0xb);
																										if (lVar6 == 0) goto LAB_02a10008;
																										if (*(int *)(lVar6 + 0x18) != 0) {
																											*(undefined8 *)(lVar6 + 0x20) = "AFTERGLOW";
																											func_0x02614f88((undefined8 *)(lVar6 + 0x20));
																											if ((*(uint *)(lVar6 + 0x18) & 0xfffffffe) != 0)
																											{
																												*(undefined8 *)(lVar6 + 0x28) = "DUSK DUNKS";
																												func_0x02614f88((undefined8 *)(lVar6 + 0x28));
																												if (2 < *(uint *)(lVar6 + 0x18)) {
																													*(undefined8 *)(lVar6 + 0x30) = "PIER PRESSURE";
																													func_0x02614f88((undefined8 *)(lVar6 + 0x30));
																													if ((*(uint *)(lVar6 + 0x18) & 0xfffffffc) != 0) {
																														*(undefined8 *)(lVar6 + 0x38) = "SEA BREEZE";
																														func_0x02614f88((undefined8 *) (lVar6 + 0x38));
																														if (4 < *(uint *)(lVar6 + 0x18)) {
																															*(undefined8 *)(lVar6 + 0x40) = "LAST LIGHT";
																															func_0x02614f88((undefined8 *) (lVar6 + 0x40));
																															if (5 < *(uint *)(lVar6 + 0x18)) {
																																*(undefined8 *)(lVar6 + 0x48) = "TWILIGHT TWINS";
																																func_0x02614f88((undefined8 *) (lVar6 + 0x48));
																																if (6 < *(uint *)(lVar6 + 0x18)) {
																																	*(undefined8 *)(lVar6 + 0x50) = "HARBOR HOOPS";
																																	func_0x02614f88((undefined8 *) (lVar6 + 0x50));
																																	if ((*(uint *)(lVar6 + 0x18) & 0xfffffff8) != 0) {
																																		*(undefined8 *)(lVar6 + 0x58) = "SUNDOWN DUO";
																																		func_0x02614f88((undefined8 *) (lVar6 + 0x58));
																																		if (8 < *(uint *)(lVar6 + 0x18)) {
																																			*(undefined8 *)(lVar6 + 0x60) = "OCEAN DRIVE";
																																			func_0x02614f88((undefined8 *) (lVar6 + 0x60));
																																			if (9 < *(uint *)(lVar6 + 0x18))
																																			{
																																				*(undefined8 *)(lVar6 + 0x68) = "PURPLE REIGN";
																																				func_0x02614f88((undefined8 *) (lVar6 + 0x68));
																																				if (10 < *(uint *)(lVar6 + 0x18)) {
																											*(undefined8 *)(lVar6 + 0x70) = "HIGH TIDE";
																											pMVar10 =  func_0x02614f88((undefined8 *) (lVar6 + 0x70));
																											if (0 < *(int *)(lVar6 + 0x18)) {
																												lVar7 = 0x1d8;
																												uVar16 = 0x37;
																												do {
																													iVar5 = SunsetCourt_GameMaps.get_LobbyTotal(pMVar10);
																													if ((long)iVar5 <= (long)uVar16) break;
																													if ((ulong)*(uint *)(lVar6 + 0x18) <= uVar16 - 0x37) goto LAB_02a1002c;
																													lVar18 = *(long *)& SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[5] .offset;
																										if (lVar18 == 0) goto LAB_02a10008;
																										if (*(uint *)(lVar18 + 0x18) <= uVar16) goto LAB_02a1002c;
																										*(undefined8 *)(lVar18 + lVar7) = *(undefined8 *)(lVar6 + lVar7 + -0x1b8);
																										pMVar10 =  func_0x02614f88(lVar18 + lVar7);
																										lVar18 = uVar16 - 0x36;
																										uVar16 = uVar16 + 1;
																										lVar7 = lVar7 + 8;
																										} while (lVar18 < *(int *)(lVar6 + 0x18));
																										}
																										lVar6 = func_0x02614ff8(string___TypeInfo,0xb);
																										if (lVar6 == 0) goto LAB_02a10008;
																										if (*(int *)(lVar6 + 0x18) != 0) {
																											*(undefined8 *)(lVar6 + 0x20) = "TIMBERLINE";
																											func_0x02614f88((undefined8 *)(lVar6 + 0x20));
																											if ((*(uint *)(lVar6 + 0x18) & 0xfffffffe) != 0)
																											{
																												*(undefined8 *)(lVar6 + 0x28) = "CABIN FEVER";
																												func_0x02614f88((undefined8 *)(lVar6 + 0x28));
																												if (2 < *(uint *)(lVar6 + 0x18)) {
																													*(undefined8 *)(lVar6 + 0x30) = "PINE PRESSURE";
																													func_0x02614f88((undefined8 *)(lVar6 + 0x30));
																													if ((*(uint *)(lVar6 + 0x18) & 0xfffffffc) != 0) {
																														*(undefined8 *)(lVar6 + 0x38) = "CAMPFIRE CLUTCH";
																														func_0x02614f88((undefined8 *) (lVar6 + 0x38));
																														if (4 < *(uint *)(lVar6 + 0x18)) {
																															*(undefined8 *)(lVar6 + 0x40) = "LOG ROLL";
																															func_0x02614f88((undefined8 *) (lVar6 + 0x40));
																															if (5 < *(uint *)(lVar6 + 0x18)) {
																																*(undefined8 *)(lVar6 + 0x48) = "TWIN PINES";
																																func_0x02614f88((undefined8 *) (lVar6 + 0x48));
																																if (6 < *(uint *)(lVar6 + 0x18)) {
																																	*(undefined8 *)(lVar6 + 0x50) = "TRAILHEAD";
																																	func_0x02614f88((undefined8 *) (lVar6 + 0x50));
																																	if ((*(uint *)(lVar6 + 0x18) & 0xfffffff8) != 0) {
																																		*(undefined8 *)(lVar6 + 0x58) = "CANOE CREW";
																																		func_0x02614f88((undefined8 *) (lVar6 + 0x58));
																																		if (8 < *(uint *)(lVar6 + 0x18)) {
																																			*(undefined8 *)(lVar6 + 0x60) = "SMOKE SIGNAL";
																																			func_0x02614f88((undefined8 *) (lVar6 + 0x60));
																																			if (9 < *(uint *)(lVar6 + 0x18))
																																			{
																																				*(undefined8 *)(lVar6 + 0x68) = "FOREST FIRE";
																																				func_0x02614f88((undefined8 *) (lVar6 + 0x68));
																																				if (10 < *(uint *)(lVar6 + 0x18)) {
																											*(undefined8 *)(lVar6 + 0x70) = "BIG TIMBER";
																											pMVar10 =  func_0x02614f88((undefined8 *) (lVar6 + 0x70));
																											if (0 < *(int *)(lVar6 + 0x18)) {
																												lVar7 = 0x230;
																												uVar16 = 0x42;
																												do {
																													iVar5 = SunsetCourt_GameMaps.get_LobbyTotal(pMVar10);
																													if ((long)iVar5 <= (long)uVar16) break;
																													if ((ulong)*(uint *)(lVar6 + 0x18) <= uVar16 - 0x42) goto LAB_02a1002c;
																													lVar18 = *(long *)& SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[5] .offset;
																										if (lVar18 == 0) goto LAB_02a10008;
																										if (*(uint *)(lVar18 + 0x18) <= uVar16) goto LAB_02a1002c;
																										*(undefined8 *)(lVar18 + lVar7) = *(undefined8 *)(lVar6 + lVar7 + -0x210);
																										pMVar10 =  func_0x02614f88(lVar18 + lVar7);
																										lVar18 = uVar16 - 0x41;
																										uVar16 = uVar16 + 1;
																										lVar7 = lVar7 + 8;
																										} while (lVar18 < *(int *)(lVar6 + 0x18));
																										}
																										lVar6 = func_0x02614ff8(string___TypeInfo,0xb);
																										if (lVar6 == 0) goto LAB_02a10008;
																										if (*(int *)(lVar6 + 0x18) != 0) {
																											*(undefined8 *)(lVar6 + 0x20) = "POOLSIDE";
																											func_0x02614f88((undefined8 *)(lVar6 + 0x20));
																											if ((*(uint *)(lVar6 + 0x18) & 0xfffffffe) != 0)
																											{
																												*(undefined8 *)(lVar6 + 0x28) = "PRIVATE RUN";
																												func_0x02614f88((undefined8 *)(lVar6 + 0x28));
																												if (2 < *(uint *)(lVar6 + 0x18)) {
																													*(undefined8 *)(lVar6 + 0x30) = "DRIVEWAY DUEL";
																													func_0x02614f88((undefined8 *)(lVar6 + 0x30));
																													if ((*(uint *)(lVar6 + 0x18) & 0xfffffffc) != 0) {
																														*(undefined8 *)(lVar6 + 0x38) = "CANNONBALL";
																														func_0x02614f88((undefined8 *) (lVar6 + 0x38));
																														if (4 < *(uint *)(lVar6 + 0x18)) {
																															*(undefined8 *)(lVar6 + 0x40) = "GLASS HOUSE";
																															func_0x02614f88((undefined8 *) (lVar6 + 0x40));
																															if (5 < *(uint *)(lVar6 + 0x18)) {
																																*(undefined8 *)(lVar6 + 0x48) = "BACKYARD BROS";
																																func_0x02614f88((undefined8 *) (lVar6 + 0x48));
																																if (6 < *(uint *)(lVar6 + 0x18)) {
																																	*(undefined8 *)(lVar6 + 0x50) = "DEEP END";
																																	func_0x02614f88((undefined8 *) (lVar6 + 0x50));
																																	if ((*(uint *)(lVar6 + 0x18) & 0xfffffff8) != 0) {
																																		*(undefined8 *)(lVar6 + 0x58) = "PATIO PARTY";
																																		func_0x02614f88((undefined8 *) (lVar6 + 0x58));
																																		if (8 < *(uint *)(lVar6 + 0x18)) {
																																			*(undefined8 *)(lVar6 + 0x60) = "SPLASH ZONE";
																																			func_0x02614f88((undefined8 *) (lVar6 + 0x60));
																																			if (9 < *(uint *)(lVar6 + 0x18))
																																			{
																																				*(undefined8 *)(lVar6 + 0x68) = "HOME COURT";
																																				func_0x02614f88((undefined8 *) (lVar6 + 0x68));
																																				if (10 < *(uint *)(lVar6 + 0x18)) {
																											*(undefined8 *)(lVar6 + 0x70) = "BIG HOUSE";
																											pMVar10 =  func_0x02614f88((undefined8 *) (lVar6 + 0x70));
																											if (0 < *(int *)(lVar6 + 0x18)) {
																												lVar7 = 0x288;
																												uVar16 = 0x4d;
																												do {
																													iVar5 = SunsetCourt_GameMaps.get_LobbyTotal(pMVar10);
																													if ((long)iVar5 <= (long)uVar16) break;
																													if ((ulong)*(uint *)(lVar6 + 0x18) <= uVar16 - 0x4d) goto LAB_02a1002c;
																													lVar18 = *(long *)& SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[5] .offset;
																										if (lVar18 == 0) goto LAB_02a10008;
																										if (*(uint *)(lVar18 + 0x18) <= uVar16) goto LAB_02a1002c;
																										*(undefined8 *)(lVar18 + lVar7) = *(undefined8 *)(lVar6 + lVar7 + -0x268);
																										pMVar10 =  func_0x02614f88(lVar18 + lVar7);
																										lVar18 = uVar16 - 0x4c;
																										uVar16 = uVar16 + 1;
																										lVar7 = lVar7 + 8;
																										} while (lVar18 < *(int *)(lVar6 + 0x18));
																										}
																										lVar6 = func_0x02614ff8(string___TypeInfo,0xb);
																										if (lVar6 == 0) goto LAB_02a10008;
																										if (*(int *)(lVar6 + 0x18) != 0) {
																											*(undefined8 *)(lVar6 + 0x20) = "DEEP BLUE";
																											func_0x02614f88((undefined8 *)(lVar6 + 0x20));
																											if ((*(uint *)(lVar6 + 0x18) & 0xfffffffe) != 0)
																											{
																												*(undefined8 *)(lVar6 + 0x28) = "SUNKEN CITY";
																												func_0x02614f88((undefined8 *)(lVar6 + 0x28));
																												if (2 < *(uint *)(lVar6 + 0x18)) {
																													*(undefined8 *)(lVar6 + 0x30) = "TRIDENT";
																													func_0x02614f88((undefined8 *)(lVar6 + 0x30));
																													if ((*(uint *)(lVar6 + 0x18) & 0xfffffffc) != 0) {
																														*(undefined8 *)(lVar6 + 0x38) = "RIP CURRENT";
																														func_0x02614f88((undefined8 *) (lVar6 + 0x38));
																														if (4 < *(uint *)(lVar6 + 0x18)) {
																															*(undefined8 *)(lVar6 + 0x40) = "CORAL KING";
																															func_0x02614f88((undefined8 *) (lVar6 + 0x40));
																															if (5 < *(uint *)(lVar6 + 0x18)) {
																																*(undefined8 *)(lVar6 + 0x48) = "TWIN TIDES";
																																func_0x02614f88((undefined8 *) (lVar6 + 0x48));
																																if (6 < *(uint *)(lVar6 + 0x18)) {
																																	*(undefined8 *)(lVar6 + 0x50) = "MANTA RAY";
																																	func_0x02614f88((undefined8 *) (lVar6 + 0x50));
																																	if ((*(uint *)(lVar6 + 0x18) & 0xfffffff8) != 0) {
																																		*(undefined8 *)(lVar6 + 0x58) = "UNDERTOW";
																																		func_0x02614f88((undefined8 *) (lVar6 + 0x58));
																																		if (8 < *(uint *)(lVar6 + 0x18)) {
																																			*(undefined8 *)(lVar6 + 0x60) = "POSEIDON";
																																			func_0x02614f88((undefined8 *) (lVar6 + 0x60));
																																			if (9 < *(uint *)(lVar6 + 0x18))
																																			{
																																				*(undefined8 *)(lVar6 + 0x68) = "LOST EMPIRE";
																																				func_0x02614f88((undefined8 *) (lVar6 + 0x68));
																																				if (10 < *(uint *)(lVar6 + 0x18)) {
																											*(undefined8 *)(lVar6 + 0x70) = "SEA LEGENDS";
																											pMVar10 =  func_0x02614f88((undefined8 *) (lVar6 + 0x70));
																											if (0 < *(int *)(lVar6 + 0x18)) {
																												lVar7 = 0x2e0;
																												uVar16 = 0x58;
																												do {
																													iVar5 = SunsetCourt_GameMaps.get_LobbyTotal(pMVar10);
																													if ((long)iVar5 <= (long)uVar16) break;
																													if ((ulong)*(uint *)(lVar6 + 0x18) <= uVar16 - 0x58) goto LAB_02a1002c;
																													lVar18 = *(long *)& SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[5] .offset;
																										if (lVar18 == 0) goto LAB_02a10008;
																										if (*(uint *)(lVar18 + 0x18) <= uVar16) goto LAB_02a1002c;
																										*(undefined8 *)(lVar18 + lVar7) = *(undefined8 *)(lVar6 + lVar7 + -0x2c0);
																										pMVar10 =  func_0x02614f88(lVar18 + lVar7);
																										lVar18 = uVar16 - 0x57;
																										uVar16 = uVar16 + 1;
																										lVar7 = lVar7 + 8;
																										} while (lVar18 < *(int *)(lVar6 + 0x18));
																										}
																										lVar6 = func_0x02614ff8(string_____TypeInfo,0xd);
																										lVar7 = func_0x02614ff8(string___TypeInfo,0xb);
																										if (lVar7 == 0) goto LAB_02a10008;
																										if (*(int *)(lVar7 + 0x18) != 0) {
																											*(undefined8 *)(lVar7 + 0x20) = "WATERFALL";
																											func_0x02614f88((undefined8 *)(lVar7 + 0x20));
																											if ((*(uint *)(lVar7 + 0x18) & 0xfffffffe) != 0)
																											{
																												*(undefined8 *)(lVar7 + 0x28) = "MONKEY BARS";
																												func_0x02614f88((undefined8 *)(lVar7 + 0x28));
																												if (2 < *(uint *)(lVar7 + 0x18)) {
																													*(undefined8 *)(lVar7 + 0x30) = "VINE SWING";
																													func_0x02614f88((undefined8 *)(lVar7 + 0x30));
																													if ((*(uint *)(lVar7 + 0x18) & 0xfffffffc) != 0) {
																														*(undefined8 *)(lVar7 + 0x38) = "JUNGLE JUICE";
																														func_0x02614f88((undefined8 *) (lVar7 + 0x38));
																														if (4 < *(uint *)(lVar7 + 0x18)) {
																															*(undefined8 *)(lVar7 + 0x40) = "CANOPY";
																															func_0x02614f88((undefined8 *) (lVar7 + 0x40));
																															if (5 < *(uint *)(lVar7 + 0x18)) {
																																*(undefined8 *)(lVar7 + 0x48) = "TWIN TIGERS";
																																func_0x02614f88((undefined8 *) (lVar7 + 0x48));
																																if (6 < *(uint *)(lVar7 + 0x18)) {
																																	*(undefined8 *)(lVar7 + 0x50) = "PANTHER PAIR";
																																	func_0x02614f88((undefined8 *) (lVar7 + 0x50));
																																	if ((*(uint *)(lVar7 + 0x18) & 0xfffffff8) != 0) {
																																		*(undefined8 *)(lVar7 + 0x58) = "WILD DUO";
																																		func_0x02614f88((undefined8 *) (lVar7 + 0x58));
																																		if (8 < *(uint *)(lVar7 + 0x18)) {
																																			*(undefined8 *)(lVar7 + 0x60) = "RAINFOREST";
																																			func_0x02614f88((undefined8 *) (lVar7 + 0x60));
																																			if (9 < *(uint *)(lVar7 + 0x18))
																																			{
																																				*(undefined8 *)(lVar7 + 0x68) = "PREDATOR";
																																				func_0x02614f88((undefined8 *) (lVar7 + 0x68));
																																				if (10 < *(uint *)(lVar7 + 0x18)) {
																											*(System_String_o **)(lVar7 + 0x70) = "KING OF THE JUNGLE";
																											func_0x02614f88();
																											if (lVar6 == 0) {
		LAB_02a10008:
																												ThrowNullReferenceException();
																											}
																											if (*(int *)(lVar6 + 0x18) != 0) {
																												*(long *)(lVar6 + 0x20) = lVar7;
																												func_0x02614f88((long *)(lVar6 + 0x20),lVar7);
																												lVar7 = func_0x02614ff8(string___TypeInfo,0xb);
																												if (lVar7 == 0) goto LAB_02a10008;
																												if (*(int *)(lVar7 + 0x18) != 0) {
																													*(undefined8 *)(lVar7 + 0x20) = "SPHINX";
																													func_0x02614f88((undefined8 *)(lVar7 + 0x20));
																													if ((*(uint *)(lVar7 + 0x18) & 0xfffffffe) != 0) {
																														*(undefined8 *)(lVar7 + 0x28) = "PHARAOH";
																														func_0x02614f88((undefined8 *) (lVar7 + 0x28));
																														if (2 < *(uint *)(lVar7 + 0x18)) {
																															*(undefined8 *)(lVar7 + 0x30) = "SAND STORM";
																															func_0x02614f88((undefined8 *) (lVar7 + 0x30));
																															if ((*(uint *)(lVar7 + 0x18) & 0xfffffffc) != 0) {
																																*(undefined8 *)(lVar7 + 0x38) = "GOLDEN TOMB";
																																func_0x02614f88((undefined8 *) (lVar7 + 0x38));
																																if (4 < *(uint *)(lVar7 + 0x18)) {
																																	*(undefined8 *)(lVar7 + 0x40) = "HIEROGLYPH";
																																	func_0x02614f88((undefined8 *) (lVar7 + 0x40));
																																	if (5 < *(uint *)(lVar7 + 0x18)) {
																																		*(undefined8 *)(lVar7 + 0x48) = "TWIN PYRAMIDS";
																																		func_0x02614f88((undefined8 *) (lVar7 + 0x48));
																																		if (6 < *(uint *)(lVar7 + 0x18)) {
																																			*(undefined8 *)(lVar7 + 0x50) = "NILE RUN";
																																			func_0x02614f88((undefined8 *) (lVar7 + 0x50));
																																			if ((*(uint *)(lVar7 + 0x18) & 0xfffffff8) != 0) {
																																				*(undefined8 *)(lVar7 + 0x58) = "SCARAB DUO";
																																				func_0x02614f88((undefined8 *) (lVar7 + 0x58));
																																				if (8 < *(uint *)(lVar7 + 0x18)) {
																																					*(undefined8 *) (lVar7 + 0x60) = "DESERT KINGS";
																																					func_0x02614f88((undefined8 *)(lVar7 + 0x60));
																										if (9 < *(uint *)(lVar7 + 0x18)) {
																											*(undefined8 *)(lVar7 + 0x68) = "MUMMY MOB";
																											func_0x02614f88((undefined8 *)(lVar7 + 0x68));
																											if (10 < *(uint *)(lVar7 + 0x18)) {
																												*(System_String_o **)(lVar7 + 0x70) = "TEMPLE THREE";
																												func_0x02614f88();
																												if ((*(uint *)(lVar6 + 0x18) & 0xfffffffe) != 0) {
																													*(long *)(lVar6 + 0x28) = lVar7;
																													func_0x02614f88((long *)(lVar6 + 0x28),lVar7);
																													lVar7 = func_0x02614ff8(string___TypeInfo, 0xb);
																													if (lVar7 == 0) goto LAB_02a10008;
																													if (*(int *)(lVar7 + 0x18) != 0) {
																														*(undefined8 *)(lVar7 + 0x20) = "AMETHYST";
																														func_0x02614f88((undefined8 *) (lVar7 + 0x20));
																														if ((*(uint *)(lVar7 + 0x18) & 0xfffffffe) != 0) {
																															*(undefined8 *)(lVar7 + 0x28) = "GLOW UP";
																															func_0x02614f88((undefined8 *) (lVar7 + 0x28));
																															if (2 < *(uint *)(lVar7 + 0x18)) {
																																*(undefined8 *)(lVar7 + 0x30) = "GEODE";
																																func_0x02614f88((undefined8 *) (lVar7 + 0x30));
																																if ((*(uint *)(lVar7 + 0x18) & 0xfffffffc) != 0) {
																																	*(undefined8 *)(lVar7 + 0x38) = "SAPPHIRE";
																																	func_0x02614f88((undefined8 *) (lVar7 + 0x38));
																																	if (4 < *(uint *)(lVar7 + 0x18)) {
																																		*(undefined8 *)(lVar7 + 0x40) = "CRYSTAL CLEAR";
																																		func_0x02614f88((undefined8 *) (lVar7 + 0x40));
																																		if (5 < *(uint *)(lVar7 + 0x18)) {
																																			*(undefined8 *)(lVar7 + 0x48) = "DOUBLE SHINE";
																																			func_0x02614f88((undefined8 *) (lVar7 + 0x48));
																																			if (6 < *(uint *)(lVar7 + 0x18))
																																			{
																																				*(undefined8 *)(lVar7 + 0x50) = "PRISM PAIR";
																																				func_0x02614f88((undefined8 *) (lVar7 + 0x50));
																																				if ((*(uint *)(lVar7 + 0x18) & 0xfffffff8) != 0) {
																																					*(undefined8 *) (lVar7 + 0x58) = "DEEP GLOW";
																																					func_0x02614f88((undefined8 *)(lVar7 + 0x58));
																										if (8 < *(uint *)(lVar7 + 0x18)) {
																											*(undefined8 *)(lVar7 + 0x60) = "QUARTZ CREW";
																											func_0x02614f88((undefined8 *)(lVar7 + 0x60));
																											if (9 < *(uint *)(lVar7 + 0x18)) {
																												*(undefined8 *)(lVar7 + 0x68) = "CAVE KINGS";
																												func_0x02614f88((undefined8 *)(lVar7 + 0x68));
																												if (10 < *(uint *)(lVar7 + 0x18)) {
																													*(System_String_o **)(lVar7 + 0x70) = "FACET FORCE";
																													func_0x02614f88();
																													if (2 < *(uint *)(lVar6 + 0x18)) {
																														*(long *)(lVar6 + 0x30) = lVar7;
																														func_0x02614f88((long *)(lVar6 + 0x30), lVar7);
																														lVar7 = func_0x02614ff8(string___TypeInfo, 0xb);
																														if (lVar7 == 0) goto LAB_02a10008;
																														if (*(int *)(lVar7 + 0x18) != 0) {
																															*(undefined8 *)(lVar7 + 0x20) = "THRONE ROOM";
																															func_0x02614f88((undefined8 *) (lVar7 + 0x20));
																															if ((*(uint *)(lVar7 + 0x18) & 0xfffffffe) != 0) {
																																*(undefined8 *)(lVar7 + 0x28) = "DRAWBRIDGE";
																																func_0x02614f88((undefined8 *) (lVar7 + 0x28));
																																if (2 < *(uint *)(lVar7 + 0x18)) {
																																	*(undefined8 *)(lVar7 + 0x30) = "KNIGHT FALL";
																																	func_0x02614f88((undefined8 *) (lVar7 + 0x30));
																																	if ((*(uint *)(lVar7 + 0x18) & 0xfffffffc) != 0) {
																																		*(undefined8 *)(lVar7 + 0x38) = "ROYAL GUARD";
																																		func_0x02614f88((undefined8 *) (lVar7 + 0x38));
																																		if (4 < *(uint *)(lVar7 + 0x18)) {
																																			*(undefined8 *)(lVar7 + 0x40) = "MOAT";
																																			func_0x02614f88((undefined8 *) (lVar7 + 0x40));
																																			if (5 < *(uint *)(lVar7 + 0x18))
																																			{
																																				*(undefined8 *)(lVar7 + 0x48) = "TWIN TOWERS";
																																				func_0x02614f88((undefined8 *) (lVar7 + 0x48));
																																				if (6 < *(uint *)(lVar7 + 0x18)) {
																																					*(undefined8 *) (lVar7 + 0x50) = "SWORD & SHIELD";
																																					func_0x02614f88((undefined8 *)(lVar7 + 0x50));
																										if ((*(uint *)(lVar7 + 0x18) & 0xfffffff8) != 0) {
																											*(undefined8 *)(lVar7 + 0x58) = "CROWN DUO";
																											func_0x02614f88((undefined8 *)(lVar7 + 0x58));
																											if (8 < *(uint *)(lVar7 + 0x18)) {
																												*(undefined8 *)(lVar7 + 0x60) = "ROUND TABLE";
																												func_0x02614f88((undefined8 *)(lVar7 + 0x60));
																												if (9 < *(uint *)(lVar7 + 0x18)) {
																													*(undefined8 *)(lVar7 + 0x68) = "IRON KNIGHTS";
																													func_0x02614f88((undefined8 *)(lVar7 + 0x68));
																													if (10 < *(uint *)(lVar7 + 0x18)) {
																														*(System_String_o **)(lVar7 + 0x70) = "KINGDOM COME";
																														func_0x02614f88();
																														if ((*(uint *)(lVar6 + 0x18) & 0xfffffffc) != 0) {
																															*(long *)(lVar6 + 0x38) = lVar7;
																															func_0x02614f88((long *)(lVar6 + 0x38), lVar7);
																															lVar7 = func_0x02614ff8(string___TypeInfo,0xb);
																										if (lVar7 == 0) goto LAB_02a10008;
																										if (*(int *)(lVar7 + 0x18) != 0) {
																											*(undefined8 *)(lVar7 + 0x20) = "HIGH NOON";
																											func_0x02614f88((undefined8 *)(lVar7 + 0x20));
																											if ((*(uint *)(lVar7 + 0x18) & 0xfffffffe) != 0)
																											{
																												*(undefined8 *)(lVar7 + 0x28) = "SALOON";
																												func_0x02614f88((undefined8 *)(lVar7 + 0x28));
																												if (2 < *(uint *)(lVar7 + 0x18)) {
																													*(undefined8 *)(lVar7 + 0x30) = "TUMBLEWEED";
																													func_0x02614f88((undefined8 *)(lVar7 + 0x30));
																													if ((*(uint *)(lVar7 + 0x18) & 0xfffffffc) != 0) {
																														*(undefined8 *)(lVar7 + 0x38) = "DEAD EYE";
																														func_0x02614f88((undefined8 *) (lVar7 + 0x38));
																														if (4 < *(uint *)(lVar7 + 0x18)) {
																															*(undefined8 *)(lVar7 + 0x40) = "DUST DEVIL";
																															func_0x02614f88((undefined8 *) (lVar7 + 0x40));
																															if (5 < *(uint *)(lVar7 + 0x18)) {
																																*(undefined8 *)(lVar7 + 0x48) = "OUTLAW PAIR";
																																func_0x02614f88((undefined8 *) (lVar7 + 0x48));
																																if (6 < *(uint *)(lVar7 + 0x18)) {
																																	*(undefined8 *)(lVar7 + 0x50) = "QUICK DRAW";
																																	func_0x02614f88((undefined8 *) (lVar7 + 0x50));
																																	if ((*(uint *)(lVar7 + 0x18) & 0xfffffff8) != 0) {
																																		*(undefined8 *)(lVar7 + 0x58) = "BOUNTY DUO";
																																		func_0x02614f88((undefined8 *) (lVar7 + 0x58));
																																		if (8 < *(uint *)(lVar7 + 0x18)) {
																																			*(undefined8 *)(lVar7 + 0x60) = "WILD WEST";
																																			func_0x02614f88((undefined8 *) (lVar7 + 0x60));
																																			if (9 < *(uint *)(lVar7 + 0x18))
																																			{
																																				*(undefined8 *)(lVar7 + 0x68) = "SHERIFFS";
																																				func_0x02614f88((undefined8 *) (lVar7 + 0x68));
																																				if (10 < *(uint *)(lVar7 + 0x18)) {
																											*(System_String_o **)(lVar7 + 0x70) = "GHOST RIDERS";
																											func_0x02614f88();
																											if (4 < *(uint *)(lVar6 + 0x18)) {
																												*(long *)(lVar6 + 0x40) = lVar7;
																												func_0x02614f88((long *)(lVar6 + 0x40),lVar7);
																												lVar7 = func_0x02614ff8(string___TypeInfo,0xb);
																												if (lVar7 == 0) goto LAB_02a10008;
																												if (*(int *)(lVar7 + 0x18) != 0) {
																													*(undefined8 *)(lVar7 + 0x20) = "SUMMIT";
																													func_0x02614f88((undefined8 *)(lVar7 + 0x20));
																													if ((*(uint *)(lVar7 + 0x18) & 0xfffffffe) != 0) {
																														*(undefined8 *)(lVar7 + 0x28) = "RIDGELINE";
																														func_0x02614f88((undefined8 *) (lVar7 + 0x28));
																														if (2 < *(uint *)(lVar7 + 0x18)) {
																															*(undefined8 *)(lVar7 + 0x30) = "MOUNTAIN VIEW";
																															func_0x02614f88((undefined8 *) (lVar7 + 0x30));
																															if ((*(uint *)(lVar7 + 0x18) & 0xfffffffc) != 0) {
																																*(undefined8 *)(lVar7 + 0x38) = "VALLEY VIEW";
																																func_0x02614f88((undefined8 *) (lVar7 + 0x38));
																																if (4 < *(uint *)(lVar7 + 0x18)) {
																																	*(undefined8 *)(lVar7 + 0x40) = "HIGH COUNTRY";
																																	func_0x02614f88((undefined8 *) (lVar7 + 0x40));
																																	if (5 < *(uint *)(lVar7 + 0x18)) {
																																		*(undefined8 *)(lVar7 + 0x48) = "TWIN PEAKS";
																																		func_0x02614f88((undefined8 *) (lVar7 + 0x48));
																																		if (6 < *(uint *)(lVar7 + 0x18)) {
																																			*(undefined8 *)(lVar7 + 0x50) = "SKY HIGH";
																																			func_0x02614f88((undefined8 *) (lVar7 + 0x50));
																																			if ((*(uint *)(lVar7 + 0x18) & 0xfffffff8) != 0) {
																																				*(undefined8 *)(lVar7 + 0x58) = "ROCK STEADY";
																																				func_0x02614f88((undefined8 *) (lVar7 + 0x58));
																																				if (8 < *(uint *)(lVar7 + 0x18)) {
																																					*(undefined8 *) (lVar7 + 0x60) = "VISTA";
																																					func_0x02614f88((undefined8 *)(lVar7 + 0x60));
																										if (9 < *(uint *)(lVar7 + 0x18)) {
																											*(undefined8 *)(lVar7 + 0x68) = "MOUNTAIN MEN";
																											func_0x02614f88((undefined8 *)(lVar7 + 0x68));
																											if (10 < *(uint *)(lVar7 + 0x18)) {
																												*(System_String_o **)(lVar7 + 0x70) = "THIN AIR";
																												func_0x02614f88();
																												if (5 < *(uint *)(lVar6 + 0x18)) {
																													*(long *)(lVar6 + 0x48) = lVar7;
																													func_0x02614f88((long *)(lVar6 + 0x48),lVar7);
																													lVar7 = func_0x02614ff8(string___TypeInfo, 0xb);
																													if (lVar7 == 0) goto LAB_02a10008;
																													if (*(int *)(lVar7 + 0x18) != 0) {
																														*(undefined8 *)(lVar7 + 0x20) = "HOMEROOM";
																														func_0x02614f88((undefined8 *) (lVar7 + 0x20));
																														if ((*(uint *)(lVar7 + 0x18) & 0xfffffffe) != 0) {
																															*(undefined8 *)(lVar7 + 0x28) = "PEP RALLY";
																															func_0x02614f88((undefined8 *) (lVar7 + 0x28));
																															if (2 < *(uint *)(lVar7 + 0x18)) {
																																*(undefined8 *)(lVar7 + 0x30) = "HALL PASS";
																																func_0x02614f88((undefined8 *) (lVar7 + 0x30));
																																if ((*(uint *)(lVar7 + 0x18) & 0xfffffffc) != 0) {
																																	*(undefined8 *)(lVar7 + 0x38) = "VARSITY";
																																	func_0x02614f88((undefined8 *) (lVar7 + 0x38));
																																	if (4 < *(uint *)(lVar7 + 0x18)) {
																																		*(undefined8 *)(lVar7 + 0x40) = "RECESS";
																																		func_0x02614f88((undefined8 *) (lVar7 + 0x40));
																																		if (5 < *(uint *)(lVar7 + 0x18)) {
																																			*(undefined8 *)(lVar7 + 0x48) = "STUDY BUDDIES";
																																			func_0x02614f88((undefined8 *) (lVar7 + 0x48));
																																			if (6 < *(uint *)(lVar7 + 0x18))
																																			{
																																				*(undefined8 *)(lVar7 + 0x50) = "TEAM CAPTAINS";
																																				func_0x02614f88((undefined8 *) (lVar7 + 0x50));
																																				if ((*(uint *)(lVar7 + 0x18) & 0xfffffff8) != 0) {
																																					*(undefined8 *) (lVar7 + 0x58) = "LUNCH DUTY";
																																					func_0x02614f88((undefined8 *)(lVar7 + 0x58));
																										if (8 < *(uint *)(lVar7 + 0x18)) {
																											*(undefined8 *)(lVar7 + 0x60) = "SENIOR NIGHT";
																											func_0x02614f88((undefined8 *)(lVar7 + 0x60));
																											if (9 < *(uint *)(lVar7 + 0x18)) {
																												*(undefined8 *)(lVar7 + 0x68) = "STARTING FIVE";
																												func_0x02614f88((undefined8 *)(lVar7 + 0x68));
																												if (10 < *(uint *)(lVar7 + 0x18)) {
																													*(System_String_o **)(lVar7 + 0x70) = "STATE CHAMPS";
																													func_0x02614f88();
																													if (6 < *(uint *)(lVar6 + 0x18)) {
																														*(long *)(lVar6 + 0x50) = lVar7;
																														func_0x02614f88((long *)(lVar6 + 0x50), lVar7);
																														lVar7 = func_0x02614ff8(string___TypeInfo, 0xb);
																														if (lVar7 == 0) goto LAB_02a10008;
																														if (*(int *)(lVar7 + 0x18) != 0) {
																															*(undefined8 *)(lVar7 + 0x20) = "TOP FLOOR";
																															func_0x02614f88((undefined8 *) (lVar7 + 0x20));
																															if ((*(uint *)(lVar7 + 0x18) & 0xfffffffe) != 0) {
																																*(undefined8 *)(lVar7 + 0x28) = "CITY LIGHTS";
																																func_0x02614f88((undefined8 *) (lVar7 + 0x28));
																																if (2 < *(uint *)(lVar7 + 0x18)) {
																																	*(undefined8 *)(lVar7 + 0x30) = "PENTHOUSE";
																																	func_0x02614f88((undefined8 *) (lVar7 + 0x30));
																																	if ((*(uint *)(lVar7 + 0x18) & 0xfffffffc) != 0) {
																																		*(undefined8 *)(lVar7 + 0x38) = "SKYLIGHT";
																																		func_0x02614f88((undefined8 *) (lVar7 + 0x38));
																																		if (4 < *(uint *)(lVar7 + 0x18)) {
																																			*(undefined8 *)(lVar7 + 0x40) = "HIGH RISE";
																																			func_0x02614f88((undefined8 *) (lVar7 + 0x40));
																																			if (5 < *(uint *)(lVar7 + 0x18))
																																			{
																																				*(undefined8 *)(lVar7 + 0x48) = "VIP DUO";
																																				func_0x02614f88((undefined8 *) (lVar7 + 0x48));
																																				if (6 < *(uint *)(lVar7 + 0x18)) {
																																					*(undefined8 *) (lVar7 + 0x50) = "SKYBOX";
																																					func_0x02614f88((undefined8 *)(lVar7 + 0x50));
																										if ((*(uint *)(lVar7 + 0x18) & 0xfffffff8) != 0) {
																											*(undefined8 *)(lVar7 + 0x58) = "ROOFTOP PAIR";
																											func_0x02614f88((undefined8 *)(lVar7 + 0x58));
																											if (8 < *(uint *)(lVar7 + 0x18)) {
																												*(undefined8 *)(lVar7 + 0x60) = "MIDNIGHT VIEW";
																												func_0x02614f88((undefined8 *)(lVar7 + 0x60));
																												if (9 < *(uint *)(lVar7 + 0x18)) {
																													*(undefined8 *)(lVar7 + 0x68) = "SKYSCRAPERS";
																													func_0x02614f88((undefined8 *)(lVar7 + 0x68));
																													if (10 < *(uint *)(lVar7 + 0x18)) {
																														*(System_String_o **)(lVar7 + 0x70) = "PENT SQUAD";
																														func_0x02614f88();
																														if ((*(uint *)(lVar6 + 0x18) & 0xfffffff8) != 0) {
																															*(long *)(lVar6 + 0x58) = lVar7;
																															func_0x02614f88((long *)(lVar6 + 0x58), lVar7);
																															lVar7 = func_0x02614ff8(string___TypeInfo,0xb);
																										if (lVar7 == 0) goto LAB_02a10008;
																										if (*(int *)(lVar7 + 0x18) != 0) {
																											*(undefined8 *)(lVar7 + 0x20) = "INSERT COIN";
																											func_0x02614f88((undefined8 *)(lVar7 + 0x20));
																											if ((*(uint *)(lVar7 + 0x18) & 0xfffffffe) != 0)
																											{
																												*(undefined8 *)(lVar7 + 0x28) = "HIGH SCORE";
																												func_0x02614f88((undefined8 *)(lVar7 + 0x28));
																												if (2 < *(uint *)(lVar7 + 0x18)) {
																													*(undefined8 *)(lVar7 + 0x30) = "PLAYER ONE";
																													func_0x02614f88((undefined8 *)(lVar7 + 0x30));
																													if ((*(uint *)(lVar7 + 0x18) & 0xfffffffc) != 0) {
																														*(undefined8 *)(lVar7 + 0x38) = "BONUS ROUND";
																														func_0x02614f88((undefined8 *) (lVar7 + 0x38));
																														if (4 < *(uint *)(lVar7 + 0x18)) {
																															*(undefined8 *)(lVar7 + 0x40) = "GAME OVER";
																															func_0x02614f88((undefined8 *) (lVar7 + 0x40));
																															if (5 < *(uint *)(lVar7 + 0x18)) {
																																*(undefined8 *)(lVar7 + 0x48) = "TWO PLAYER";
																																func_0x02614f88((undefined8 *) (lVar7 + 0x48));
																																if (6 < *(uint *)(lVar7 + 0x18)) {
																																	*(undefined8 *)(lVar7 + 0x50) = "COMBO";
																																	func_0x02614f88((undefined8 *) (lVar7 + 0x50));
																																	if ((*(uint *)(lVar7 + 0x18) & 0xfffffff8) != 0) {
																																		*(undefined8 *)(lVar7 + 0x58) = "EXTRA LIFE";
																																		func_0x02614f88((undefined8 *) (lVar7 + 0x58));
																																		if (8 < *(uint *)(lVar7 + 0x18)) {
																																			*(undefined8 *)(lVar7 + 0x60) = "PIXEL PAIR";
																																			func_0x02614f88((undefined8 *) (lVar7 + 0x60));
																																			if (9 < *(uint *)(lVar7 + 0x18))
																																			{
																																				*(undefined8 *)(lVar7 + 0x68) = "BOSS LEVEL";
																																				func_0x02614f88((undefined8 *) (lVar7 + 0x68));
																																				if (10 < *(uint *)(lVar7 + 0x18)) {
																											*(System_String_o **)(lVar7 + 0x70) = "LEVEL UP";
																											func_0x02614f88();
																											if (8 < *(uint *)(lVar6 + 0x18)) {
																												*(long *)(lVar6 + 0x60) = lVar7;
																												func_0x02614f88((long *)(lVar6 + 0x60),lVar7);
																												lVar7 = func_0x02614ff8(string___TypeInfo,0xb);
																												if (lVar7 == 0) goto LAB_02a10008;
																												if (*(int *)(lVar7 + 0x18) != 0) {
																													*(undefined8 *)(lVar7 + 0x20) = "LEVEL B2";
																													func_0x02614f88((undefined8 *)(lVar7 + 0x20));
																													if ((*(uint *)(lVar7 + 0x18) & 0xfffffffe) != 0) {
																														*(undefined8 *)(lVar7 + 0x28) = "BLAST DOOR";
																														func_0x02614f88((undefined8 *) (lVar7 + 0x28));
																														if (2 < *(uint *)(lVar7 + 0x18)) {
																															*(undefined8 *)(lVar7 + 0x30) = "LOCKDOWN";
																															func_0x02614f88((undefined8 *) (lVar7 + 0x30));
																															if ((*(uint *)(lVar7 + 0x18) & 0xfffffffc) != 0) {
																																*(undefined8 *)(lVar7 + 0x38) = "CONCRETE";
																																func_0x02614f88((undefined8 *) (lVar7 + 0x38));
																																if (4 < *(uint *)(lVar7 + 0x18)) {
																																	*(undefined8 *)(lVar7 + 0x40) = "SAFE ROOM";
																																	func_0x02614f88((undefined8 *) (lVar7 + 0x40));
																																	if (5 < *(uint *)(lVar7 + 0x18)) {
																																		*(undefined8 *)(lVar7 + 0x48) = "UNDERGROUND";
																																		func_0x02614f88((undefined8 *) (lVar7 + 0x48));
																																		if (6 < *(uint *)(lVar7 + 0x18)) {
																																			*(undefined8 *)(lVar7 + 0x50) = "IRON DOME";
																																			func_0x02614f88((undefined8 *) (lVar7 + 0x50));
																																			if ((*(uint *)(lVar7 + 0x18) & 0xfffffff8) != 0) {
																																				*(undefined8 *)(lVar7 + 0x58) = "BACKUP";
																																				func_0x02614f88((undefined8 *) (lVar7 + 0x58));
																																				if (8 < *(uint *)(lVar7 + 0x18)) {
																																					*(undefined8 *) (lVar7 + 0x60) = "FALLOUT";
																																					func_0x02614f88((undefined8 *)(lVar7 + 0x60));
																										if (9 < *(uint *)(lVar7 + 0x18)) {
																											*(undefined8 *)(lVar7 + 0x68) = "SIGNAL";
																											func_0x02614f88((undefined8 *)(lVar7 + 0x68));
																											if (10 < *(uint *)(lVar7 + 0x18)) {
																												*(System_String_o **)(lVar7 + 0x70) = "DEEP CORE";
																												func_0x02614f88();
																												if (9 < *(uint *)(lVar6 + 0x18)) {
																													*(long *)(lVar6 + 0x68) = lVar7;
																													func_0x02614f88((long *)(lVar6 + 0x68),lVar7);
																													lVar7 = func_0x02614ff8(string___TypeInfo, 0xb);
																													if (lVar7 == 0) goto LAB_02a10008;
																													if (*(int *)(lVar7 + 0x18) != 0) {
																														*(undefined8 *)(lVar7 + 0x20) = "CANOPY CLUB";
																														func_0x02614f88((undefined8 *) (lVar7 + 0x20));
																														if ((*(uint *)(lVar7 + 0x18) & 0xfffffffe) != 0) {
																															*(undefined8 *)(lVar7 + 0x28) = "TREETOP";
																															func_0x02614f88((undefined8 *) (lVar7 + 0x28));
																															if (2 < *(uint *)(lVar7 + 0x18)) {
																																*(undefined8 *)(lVar7 + 0x30) = "BIRDS NEST";
																																func_0x02614f88((undefined8 *) (lVar7 + 0x30));
																																if ((*(uint *)(lVar7 + 0x18) & 0xfffffffc) != 0) {
																																	*(undefined8 *)(lVar7 + 0x38) = "BRANCHES";
																																	func_0x02614f88((undefined8 *) (lVar7 + 0x38));
																																	if (4 < *(uint *)(lVar7 + 0x18)) {
																																		*(undefined8 *)(lVar7 + 0x40) = "ACORN";
																																		func_0x02614f88((undefined8 *) (lVar7 + 0x40));
																																		if (5 < *(uint *)(lVar7 + 0x18)) {
																																			*(undefined8 *)(lVar7 + 0x48) = "TREE BUDDIES";
																																			func_0x02614f88((undefined8 *) (lVar7 + 0x48));
																																			if (6 < *(uint *)(lVar7 + 0x18))
																																			{
																																				*(undefined8 *)(lVar7 + 0x50) = "LANTERN LIGHT";
																																				func_0x02614f88((undefined8 *) (lVar7 + 0x50));
																																				if ((*(uint *)(lVar7 + 0x18) & 0xfffffff8) != 0) {
																																					*(undefined8 *) (lVar7 + 0x58) = "LOG CABIN";
																																					func_0x02614f88((undefined8 *)(lVar7 + 0x58));
																										if (8 < *(uint *)(lVar7 + 0x18)) {
																											*(undefined8 *)(lVar7 + 0x60) = "PINE NEEDLES";
																											func_0x02614f88((undefined8 *)(lVar7 + 0x60));
																											if (9 < *(uint *)(lVar7 + 0x18)) {
																												*(undefined8 *)(lVar7 + 0x68) = "SQUIRRELS";
																												func_0x02614f88((undefined8 *)(lVar7 + 0x68));
																												if (10 < *(uint *)(lVar7 + 0x18)) {
																													*(System_String_o **)(lVar7 + 0x70) = "OLD OAK";
																													func_0x02614f88();
																													if (10 < *(uint *)(lVar6 + 0x18)) {
																														*(long *)(lVar6 + 0x70) = lVar7;
																														func_0x02614f88((long *)(lVar6 + 0x70), lVar7);
																														lVar7 = func_0x02614ff8(string___TypeInfo, 0xb);
																														if (lVar7 == 0) goto LAB_02a10008;
																														if (*(int *)(lVar7 + 0x18) != 0) {
																															*(undefined8 *)(lVar7 + 0x20) = "LIFTOFF";
																															func_0x02614f88((undefined8 *) (lVar7 + 0x20));
																															if ((*(uint *)(lVar7 + 0x18) & 0xfffffffe) != 0) {
																																*(undefined8 *)(lVar7 + 0x28) = "ZERO G";
																																func_0x02614f88((undefined8 *) (lVar7 + 0x28));
																																if (2 < *(uint *)(lVar7 + 0x18)) {
																																	*(undefined8 *)(lVar7 + 0x30) = "MOONWALK";
																																	func_0x02614f88((undefined8 *) (lVar7 + 0x30));
																																	if ((*(uint *)(lVar7 + 0x18) & 0xfffffffc) != 0) {
																																		*(undefined8 *)(lVar7 + 0x38) = "ORBIT";
																																		func_0x02614f88((undefined8 *) (lVar7 + 0x38));
																																		if (4 < *(uint *)(lVar7 + 0x18)) {
																																			*(undefined8 *)(lVar7 + 0x40) = "STARGAZER";
																																			func_0x02614f88((undefined8 *) (lVar7 + 0x40));
																																			if (5 < *(uint *)(lVar7 + 0x18))
																																			{
																																				*(undefined8 *)(lVar7 + 0x48) = "DOCKING BAY";
																																				func_0x02614f88((undefined8 *) (lVar7 + 0x48));
																																				if (6 < *(uint *)(lVar7 + 0x18)) {
																																					*(undefined8 *) (lVar7 + 0x50) = "SPACEWALK";
																																					func_0x02614f88((undefined8 *)(lVar7 + 0x50));
																										if ((*(uint *)(lVar7 + 0x18) & 0xfffffff8) != 0) {
																											*(undefined8 *)(lVar7 + 0x58) = "MISSION CTRL";
																											func_0x02614f88((undefined8 *)(lVar7 + 0x58));
																											if (8 < *(uint *)(lVar7 + 0x18)) {
																												*(undefined8 *)(lVar7 + 0x60) = "LAUNCH PAD";
																												func_0x02614f88((undefined8 *)(lVar7 + 0x60));
																												if (9 < *(uint *)(lVar7 + 0x18)) {
																													*(undefined8 *)(lVar7 + 0x68) = "GALAXY";
																													func_0x02614f88((undefined8 *)(lVar7 + 0x68));
																													if (10 < *(uint *)(lVar7 + 0x18)) {
																														*(System_String_o **)(lVar7 + 0x70) = "SUPERNOVA";
																														func_0x02614f88();
																														if (0xb < *(uint *)(lVar6 + 0x18)) {
																															*(long *)(lVar6 + 0x78) = lVar7;
																															func_0x02614f88((long *)(lVar6 + 0x78), lVar7);
																															lVar7 = func_0x02614ff8(string___TypeInfo,0xb);
																										if (lVar7 == 0) goto LAB_02a10008;
																										if (*(int *)(lVar7 + 0x18) != 0) {
																											*(undefined8 *)(lVar7 + 0x20) = "SUNROOM";
																											func_0x02614f88((undefined8 *)(lVar7 + 0x20));
																											if ((*(uint *)(lVar7 + 0x18) & 0xfffffffe) != 0)
																											{
																												*(undefined8 *)(lVar7 + 0x28) = "IN BLOOM";
																												func_0x02614f88((undefined8 *)(lVar7 + 0x28));
																												if (2 < *(uint *)(lVar7 + 0x18)) {
																													*(undefined8 *)(lVar7 + 0x30) = "WILDFLOWER";
																													func_0x02614f88((undefined8 *)(lVar7 + 0x30));
																													if ((*(uint *)(lVar7 + 0x18) & 0xfffffffc) != 0) {
																														*(undefined8 *)(lVar7 + 0x38) = "FERN GULLY";
																														func_0x02614f88((undefined8 *) (lVar7 + 0x38));
																														if (4 < *(uint *)(lVar7 + 0x18)) {
																															*(undefined8 *)(lVar7 + 0x40) = "GREEN THUMB";
																															func_0x02614f88((undefined8 *) (lVar7 + 0x40));
																															if (5 < *(uint *)(lVar7 + 0x18)) {
																																*(undefined8 *)(lVar7 + 0x48) = "SEEDLINGS";
																																func_0x02614f88((undefined8 *) (lVar7 + 0x48));
																																if (6 < *(uint *)(lVar7 + 0x18)) {
																																	*(undefined8 *)(lVar7 + 0x50) = "GARDEN PARTY";
																																	func_0x02614f88((undefined8 *) (lVar7 + 0x50));
																																	if ((*(uint *)(lVar7 + 0x18) & 0xfffffff8) != 0) {
																																		*(undefined8 *)(lVar7 + 0x58) = "IVY LEAGUE";
																																		func_0x02614f88((undefined8 *) (lVar7 + 0x58));
																																		if (8 < *(uint *)(lVar7 + 0x18)) {
																																			*(undefined8 *)(lVar7 + 0x60) = "PETAL PUSHERS";
																																			func_0x02614f88((undefined8 *) (lVar7 + 0x60));
																																			if (9 < *(uint *)(lVar7 + 0x18))
																																			{
																																				*(undefined8 *)(lVar7 + 0x68) = "SPRING BREAK";
																																				func_0x02614f88((undefined8 *) (lVar7 + 0x68));
																																				if (10 < *(uint *)(lVar7 + 0x18)) {
																											*(System_String_o **)(lVar7 + 0x70) = "OVERGROWN";
																											func_0x02614f88();
																											if (0xc < *(uint *)(lVar6 + 0x18)) {
																												*(long *)(lVar6 + 0x80) = lVar7;
																												func_0x02614f88((long *)(lVar6 + 0x80),lVar7);
																												if (0 < *(int *)(lVar6 + 0x18)) {
																													uVar11 = 0;
																													do {
																														lVar7 = *(long *)& SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[1] .offset;
																										if (lVar7 == 0) goto LAB_02a10008;
																										if (*(uint *)(lVar7 + 0x18) <= uVar11 + 9) goto LAB_02a1002c;
																										lVar7 = lVar7 + (long)(int)(uVar11 + 9) * 0x58;
																										lVar18 = lVar6 + (ulong)uVar11 * 8;
																										uVar16 = 0;
																										uVar19 = (ulong)*(uint *)(lVar7 + 0x48);
																										uVar12 = (ulong)*(uint *)(lVar7 + 0x50);
																										lVar7 = uVar19 << 0x20;
																										do {
																											if (*(uint *)(lVar6 + 0x18) <= uVar11) goto LAB_02a1002c;
																											lVar17 = *(long *)(lVar18 + 0x20);
																											if (lVar17 == 0) goto LAB_02a10008;
																											if (*(uint *)(lVar17 + 0x18) <= uVar16) goto LAB_02a1002c;
																											lVar13 = *(long *)&SunsetCourt_GameMaps_TypeInfo .interfaceOffsets[5].offset;
																											if (lVar13 == 0) goto LAB_02a10008;
																											if ((ulong)*(uint *)(lVar13 + 0x18) <= uVar19 + uVar16) goto LAB_02a1002c;
																											*(undefined8 *)(lVar13 + (lVar7 >> 0x1d) + 0x20) = *(undefined8 *) (lVar17 + uVar16 * 8 + 0x20);
																											func_0x02614f88();
																											uVar16 = uVar16 + 1;
																											lVar7 = lVar7 + 0x100000000;
																										} while (uVar16 != 5);
																										lVar17 = uVar12 << 0x20;
																										lVar7 = 0;
																										do {
																											if (*(uint *)(lVar6 + 0x18) <= uVar11) goto LAB_02a1002c;
																											lVar13 = *(long *)(lVar18 + 0x20);
																											if (lVar13 == 0) goto LAB_02a10008;
																											if ((ulong)*(uint *)(lVar13 + 0x18) <= lVar7 + 5U) goto LAB_02a1002c;
																											lVar14 = *(long *)&SunsetCourt_GameMaps_TypeInfo .interfaceOffsets[5].offset;
																											if (lVar14 == 0) goto LAB_02a10008;
																											if ((ulong)*(uint *)(lVar14 + 0x18) <= uVar12 + lVar7) goto LAB_02a1002c;
																											*(undefined8 *) (lVar14 + (lVar17 >> 0x1d) + 0x20) = *(undefined8 *)(lVar13 + lVar7 * 8 + 0x48);
																											func_0x02614f88();
																											lVar7 = lVar7 + 1;
																											lVar17 = lVar17 + 0x100000000;
																										} while (lVar7 != 6);
																										uVar11 = uVar11 + 1;
																										} while ((int)uVar11 < *(int *)(lVar6 + 0x18));
																										}
																										lVar6 = func_0x02614ff8(string___TypeInfo,0xb);
																										if (lVar6 == 0) goto LAB_02a10008;
																										if (*(int *)(lVar6 + 0x18) != 0) {
																											*(undefined8 *)(lVar6 + 0x20) = "CHAIN LINK";
																											func_0x02614f88((undefined8 *)(lVar6 + 0x20));
																											if ((*(uint *)(lVar6 + 0x18) & 0xfffffffe) != 0)
																											{
																												*(undefined8 *)(lVar6 + 0x28) = "BLACKTOP";
																												func_0x02614f88((undefined8 *)(lVar6 + 0x28));
																												if (2 < *(uint *)(lVar6 + 0x18)) {
																													*(undefined8 *)(lVar6 + 0x30) = "STOOP KIDS";
																													func_0x02614f88((undefined8 *)(lVar6 + 0x30));
																													if ((*(uint *)(lVar6 + 0x18) & 0xfffffffc) != 0) {
																														*(undefined8 *)(lVar6 + 0x38) = "CORNER STORE";
																														func_0x02614f88((undefined8 *) (lVar6 + 0x38));
																														if (4 < *(uint *)(lVar6 + 0x18)) {
																															*(undefined8 *)(lVar6 + 0x40) = "FIRE ESCAPE";
																															func_0x02614f88((undefined8 *) (lVar6 + 0x40));
																															if (5 < *(uint *)(lVar6 + 0x18)) {
																																*(undefined8 *)(lVar6 + 0x48) = "DOUBLE DUTCH";
																																func_0x02614f88((undefined8 *) (lVar6 + 0x48));
																																if (6 < *(uint *)(lVar6 + 0x18)) {
																																	*(undefined8 *)(lVar6 + 0x50) = "PARK BENCH";
																																	func_0x02614f88((undefined8 *) (lVar6 + 0x50));
																																	if ((*(uint *)(lVar6 + 0x18) & 0xfffffff8) != 0) {
																																		*(undefined8 *)(lVar6 + 0x58) = "SIDE STREET";
																																		func_0x02614f88((undefined8 *) (lVar6 + 0x58));
																																		if (8 < *(uint *)(lVar6 + 0x18)) {
																																			*(undefined8 *)(lVar6 + 0x60) = "UPTOWN";
																																			func_0x02614f88((undefined8 *) (lVar6 + 0x60));
																																			if (9 < *(uint *)(lVar6 + 0x18))
																																			{
																																				*(undefined8 *)(lVar6 + 0x68) = "RUN IT BACK";
																																				func_0x02614f88((undefined8 *) (lVar6 + 0x68));
																																				if (10 < *(uint *)(lVar6 + 0x18)) {
																											*(undefined8 *)(lVar6 + 0x70) = "KINGS OF THE BLOCK";
																											pMVar10 =  func_0x02614f88((undefined8 *) (lVar6 + 0x70));
																											if (0 < *(int *)(lVar6 + 0x18)) {
																												lVar7 = 0x7b0;
																												uVar16 = 0xf2;
																												do {
																													iVar5 = SunsetCourt_GameMaps.get_LobbyTotal(pMVar10);
																													if ((long)iVar5 <= (long)uVar16) break;
																													if ((ulong)*(uint *)(lVar6 + 0x18) <= uVar16 - 0xf2) goto LAB_02a1002c;
																													lVar18 = *(long *)& SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[5] .offset;
																										if (lVar18 == 0) goto LAB_02a10008;
																										if (*(uint *)(lVar18 + 0x18) <= uVar16) goto LAB_02a1002c;
																										*(undefined8 *)(lVar18 + lVar7) = *(undefined8 *)(lVar6 + lVar7 + -0x790);
																										pMVar10 =  func_0x02614f88(lVar18 + lVar7);
																										lVar18 = uVar16 - 0xf1;
																										uVar16 = uVar16 + 1;
																										lVar7 = lVar7 + 8;
																										} while (lVar18 < *(int *)(lVar6 + 0x18));
																										}
																										lVar6 = func_0x02614ff8(string_____TypeInfo,0xb);
																										lVar7 = func_0x02614ff8(string___TypeInfo,0xb);
																										if (lVar7 == 0) goto LAB_02a10008;
																										if (*(int *)(lVar7 + 0x18) != 0) {
																											*(undefined8 *)(lVar7 + 0x20) = "OPEN GYM";
																											func_0x02614f88((undefined8 *)(lVar7 + 0x20));
																											if ((*(uint *)(lVar7 + 0x18) & 0xfffffffe) != 0)
																											{
																												*(undefined8 *)(lVar7 + 0x28) = "SUMMER LEAGUE";
																												func_0x02614f88((undefined8 *)(lVar7 + 0x28));
																												if (2 < *(uint *)(lVar7 + 0x18)) {
																													*(undefined8 *)(lVar7 + 0x30) = "SQUEAKY SHOES";
																													func_0x02614f88((undefined8 *)(lVar7 + 0x30));
																													if ((*(uint *)(lVar7 + 0x18) & 0xfffffffc) != 0) {
																														*(undefined8 *)(lVar7 + 0x38) = "BLEACHER SEATS";
																														func_0x02614f88((undefined8 *) (lVar7 + 0x38));
																														if (4 < *(uint *)(lVar7 + 0x18)) {
																															*(undefined8 *)(lVar7 + 0x40) = "WOOD FLOOR";
																															func_0x02614f88((undefined8 *) (lVar7 + 0x40));
																															if (5 < *(uint *)(lVar7 + 0x18)) {
																																*(undefined8 *)(lVar7 + 0x48) = "REC LEAGUE";
																																func_0x02614f88((undefined8 *) (lVar7 + 0x48));
																																if (6 < *(uint *)(lVar7 + 0x18)) {
																																	*(undefined8 *)(lVar7 + 0x50) = "TEAM PICKS";
																																	func_0x02614f88((undefined8 *) (lVar7 + 0x50));
																																	if ((*(uint *)(lVar7 + 0x18) & 0xfffffff8) != 0) {
																																		*(undefined8 *)(lVar7 + 0x58) = "BACK DOOR";
																																		func_0x02614f88((undefined8 *) (lVar7 + 0x58));
																																		if (8 < *(uint *)(lVar7 + 0x18)) {
																																			*(undefined8 *)(lVar7 + 0x60) = "NEXT UP";
																																			func_0x02614f88((undefined8 *) (lVar7 + 0x60));
																																			if (9 < *(uint *)(lVar7 + 0x18))
																																			{
																																				*(undefined8 *)(lVar7 + 0x68) = "GYM RATS";
																																				func_0x02614f88((undefined8 *) (lVar7 + 0x68));
																																				if (10 < *(uint *)(lVar7 + 0x18)) {
																											*(System_String_o **)(lVar7 + 0x70) = "FULL HOUSE";
																											func_0x02614f88();
																											if (lVar6 == 0) goto LAB_02a10008;
																											if (*(int *)(lVar6 + 0x18) != 0) {
																												*(long *)(lVar6 + 0x20) = lVar7;
																												func_0x02614f88((long *)(lVar6 + 0x20),lVar7);
																												lVar7 = func_0x02614ff8(string___TypeInfo,0xb);
																												if (lVar7 == 0) goto LAB_02a10008;
																												if (*(int *)(lVar7 + 0x18) != 0) {
																													*(undefined8 *)(lVar7 + 0x20) = "ROWHOUSE";
																													func_0x02614f88((undefined8 *)(lVar7 + 0x20));
																													if ((*(uint *)(lVar7 + 0x18) & 0xfffffffe) != 0) {
																														*(undefined8 *)(lVar7 + 0x28) = "FRONT STEPS";
																														func_0x02614f88((undefined8 *) (lVar7 + 0x28));
																														if (2 < *(uint *)(lVar7 + 0x18)) {
																															*(undefined8 *)(lVar7 + 0x30) = "MURAL WALL";
																															func_0x02614f88((undefined8 *) (lVar7 + 0x30));
																															if ((*(uint *)(lVar7 + 0x18) & 0xfffffffc) != 0) {
																																*(undefined8 *)(lVar7 + 0x38) = "CORNER MARKET";
																																func_0x02614f88((undefined8 *) (lVar7 + 0x38));
																																if (4 < *(uint *)(lVar7 + 0x18)) {
																																	*(undefined8 *)(lVar7 + 0x40) = "STOOP SEATS";
																																	func_0x02614f88((undefined8 *) (lVar7 + 0x40));
																																	if (5 < *(uint *)(lVar7 + 0x18)) {
																																		*(undefined8 *)(lVar7 + 0x48) = "BLOCK PARTY";
																																		func_0x02614f88((undefined8 *) (lVar7 + 0x48));
																																		if (6 < *(uint *)(lVar7 + 0x18)) {
																																			*(undefined8 *)(lVar7 + 0x50) = "DOUBLE DOOR";
																																			func_0x02614f88((undefined8 *) (lVar7 + 0x50));
																																			if ((*(uint *)(lVar7 + 0x18) & 0xfffffff8) != 0) {
																																				*(undefined8 *)(lVar7 + 0x58) = "HOAGIE RUN";
																																				func_0x02614f88((undefined8 *) (lVar7 + 0x58));
																																				if (8 < *(uint *)(lVar7 + 0x18)) {
																																					*(undefined8 *) (lVar7 + 0x60) = "PHONE LINES";
																																					func_0x02614f88((undefined8 *)(lVar7 + 0x60));
																										if (9 < *(uint *)(lVar7 + 0x18)) {
																											*(undefined8 *)(lVar7 + 0x68) = "BRICK CITY";
																											func_0x02614f88((undefined8 *)(lVar7 + 0x68));
																											if (10 < *(uint *)(lVar7 + 0x18)) {
																												*(System_String_o **)(lVar7 + 0x70) = "ROW KINGS";
																												func_0x02614f88();
																												if ((*(uint *)(lVar6 + 0x18) & 0xfffffffe) != 0) {
																													*(long *)(lVar6 + 0x28) = lVar7;
																													func_0x02614f88((long *)(lVar6 + 0x28),lVar7);
																													lVar7 = func_0x02614ff8(string___TypeInfo, 0xb);
																													if (lVar7 == 0) goto LAB_02a10008;
																													if (*(int *)(lVar7 + 0x18) != 0) {
																														*(undefined8 *)(lVar7 + 0x20) = "TOP DECK";
																														func_0x02614f88((undefined8 *) (lVar7 + 0x20));
																														if ((*(uint *)(lVar7 + 0x18) & 0xfffffffe) != 0) {
																															*(undefined8 *)(lVar7 + 0x28) = "WATER TOWER";
																															func_0x02614f88((undefined8 *) (lVar7 + 0x28));
																															if (2 < *(uint *)(lVar7 + 0x18)) {
																																*(undefined8 *)(lVar7 + 0x30) = "PARAPET";
																																func_0x02614f88((undefined8 *) (lVar7 + 0x30));
																																if ((*(uint *)(lVar7 + 0x18) & 0xfffffffc) != 0) {
																																	*(undefined8 *)(lVar7 + 0x38) = "ROOF ACCESS";
																																	func_0x02614f88((undefined8 *) (lVar7 + 0x38));
																																	if (4 < *(uint *)(lVar7 + 0x18)) {
																																		*(undefined8 *)(lVar7 + 0x40) = "HIGH ALTITUDE";
																																		func_0x02614f88((undefined8 *) (lVar7 + 0x40));
																																		if (5 < *(uint *)(lVar7 + 0x18)) {
																																			*(undefined8 *)(lVar7 + 0x48) = "CLOUD NINE";
																																			func_0x02614f88((undefined8 *) (lVar7 + 0x48));
																																			if (6 < *(uint *)(lVar7 + 0x18))
																																			{
																																				*(undefined8 *)(lVar7 + 0x50) = "HIGH WIRE";
																																				func_0x02614f88((undefined8 *) (lVar7 + 0x50));
																																				if ((*(uint *)(lVar7 + 0x18) & 0xfffffff8) != 0) {
																																					*(undefined8 *) (lVar7 + 0x58) = "SKY WALKERS";
																																					func_0x02614f88((undefined8 *)(lVar7 + 0x58));
																										if (8 < *(uint *)(lVar7 + 0x18)) {
																											*(undefined8 *)(lVar7 + 0x60) = "SKYLINE CREW";
																											func_0x02614f88((undefined8 *)(lVar7 + 0x60));
																											if (9 < *(uint *)(lVar7 + 0x18)) {
																												*(undefined8 *)(lVar7 + 0x68) = "ROOF RAIDERS";
																												func_0x02614f88((undefined8 *)(lVar7 + 0x68));
																												if (10 < *(uint *)(lVar7 + 0x18)) {
																													*(System_String_o **)(lVar7 + 0x70) = "STRATOSPHERE";
																													func_0x02614f88();
																													if (2 < *(uint *)(lVar6 + 0x18)) {
																														*(long *)(lVar6 + 0x30) = lVar7;
																														func_0x02614f88((long *)(lVar6 + 0x30), lVar7);
																														lVar7 = func_0x02614ff8(string___TypeInfo, 0xb);
																														if (lVar7 == 0) goto LAB_02a10008;
																														if (*(int *)(lVar7 + 0x18) != 0) {
																															*(undefined8 *)(lVar7 + 0x20) = "EL TRAIN";
																															func_0x02614f88((undefined8 *) (lVar7 + 0x20));
																															if ((*(uint *)(lVar7 + 0x18) & 0xfffffffe) != 0) {
																																*(undefined8 *)(lVar7 + 0x28) = "STAIRWELL";
																																func_0x02614f88((undefined8 *) (lVar7 + 0x28));
																																if (2 < *(uint *)(lVar7 + 0x18)) {
																																	*(undefined8 *)(lVar7 + 0x30) = "SUBWAY SERIES";
																																	func_0x02614f88((undefined8 *) (lVar7 + 0x30));
																																	if ((*(uint *)(lVar7 + 0x18) & 0xfffffffc) != 0) {
																																		*(undefined8 *)(lVar7 + 0x38) = "SPRAY PAINT";
																																		func_0x02614f88((undefined8 *) (lVar7 + 0x38));
																																		if (4 < *(uint *)(lVar7 + 0x18)) {
																																			*(undefined8 *)(lVar7 + 0x40) = "DOWN UNDER";
																																			func_0x02614f88((undefined8 *) (lVar7 + 0x40));
																																			if (5 < *(uint *)(lVar7 + 0x18))
																																			{
																																				*(undefined8 *)(lVar7 + 0x48) = "LAST STOP";
																																				func_0x02614f88((undefined8 *) (lVar7 + 0x48));
																																				if (6 < *(uint *)(lVar7 + 0x18)) {
																																					*(undefined8 *) (lVar7 + 0x50) = "THIRD RAIL";
																																					func_0x02614f88((undefined8 *)(lVar7 + 0x50));
																										if ((*(uint *)(lVar7 + 0x18) & 0xfffffff8) != 0) {
																											*(undefined8 *)(lVar7 + 0x58) = "STEEL BEAMS";
																											func_0x02614f88((undefined8 *)(lVar7 + 0x58));
																											if (8 < *(uint *)(lVar7 + 0x18)) {
																												*(undefined8 *)(lVar7 + 0x60) = "NIGHT TRAIN";
																												func_0x02614f88((undefined8 *)(lVar7 + 0x60));
																												if (9 < *(uint *)(lVar7 + 0x18)) {
																													*(undefined8 *)(lVar7 + 0x68) = "THE TRENCHES";
																													func_0x02614f88((undefined8 *)(lVar7 + 0x68));
																													if (10 < *(uint *)(lVar7 + 0x18)) {
																														*(System_String_o **)(lVar7 + 0x70) = "PIT BOSSES";
																														func_0x02614f88();
																														if ((*(uint *)(lVar6 + 0x18) & 0xfffffffc) != 0) {
																															*(long *)(lVar6 + 0x38) = lVar7;
																															func_0x02614f88((long *)(lVar6 + 0x38), lVar7);
																															lVar7 = func_0x02614ff8(string___TypeInfo,0xb);
																										if (lVar7 == 0) goto LAB_02a10008;
																										if (*(int *)(lVar7 + 0x18) != 0) {
																											*(undefined8 *)(lVar7 + 0x20) = "LOCKED IN";
																											func_0x02614f88((undefined8 *)(lVar7 + 0x20));
																											if ((*(uint *)(lVar7 + 0x18) & 0xfffffffe) != 0)
																											{
																												*(undefined8 *)(lVar7 + 0x28) = "CHAIN GANG";
																												func_0x02614f88((undefined8 *)(lVar7 + 0x28));
																												if (2 < *(uint *)(lVar7 + 0x18)) {
																													*(undefined8 *)(lVar7 + 0x30) = "THE AVENUE";
																													func_0x02614f88((undefined8 *)(lVar7 + 0x30));
																													if ((*(uint *)(lVar7 + 0x18) & 0xfffffffc) != 0) {
																														*(undefined8 *)(lVar7 + 0x38) = "NEWSSTAND";
																														func_0x02614f88((undefined8 *) (lVar7 + 0x38));
																														if (4 < *(uint *)(lVar7 + 0x18)) {
																															*(undefined8 *)(lVar7 + 0x40) = "TIGHT SPACE";
																															func_0x02614f88((undefined8 *) (lVar7 + 0x40));
																															if (5 < *(uint *)(lVar7 + 0x18)) {
																																*(undefined8 *)(lVar7 + 0x48) = "CAGE MATCH";
																																func_0x02614f88((undefined8 *) (lVar7 + 0x48));
																																if (6 < *(uint *)(lVar7 + 0x18)) {
																																	*(undefined8 *)(lVar7 + 0x50) = "PIZZA SLICE";
																																	func_0x02614f88((undefined8 *) (lVar7 + 0x50));
																																	if ((*(uint *)(lVar7 + 0x18) & 0xfffffff8) != 0) {
																																		*(undefined8 *)(lVar7 + 0x58) = "RUSH HOUR";
																																		func_0x02614f88((undefined8 *) (lVar7 + 0x58));
																																		if (8 < *(uint *)(lVar7 + 0x18)) {
																																			*(undefined8 *)(lVar7 + 0x60) = "SUBWAY STAIRS";
																																			func_0x02614f88((undefined8 *) (lVar7 + 0x60));
																																			if (9 < *(uint *)(lVar7 + 0x18))
																																			{
																																				*(undefined8 *)(lVar7 + 0x68) = "FULL COURT PRESS";
																																				func_0x02614f88((undefined8 *) (lVar7 + 0x68));
																																				if (10 < *(uint *)(lVar7 + 0x18)) {
																											*(System_String_o **)(lVar7 + 0x70) = "NO WAY OUT";
																											func_0x02614f88();
																											if (4 < *(uint *)(lVar6 + 0x18)) {
																												*(long *)(lVar6 + 0x40) = lVar7;
																												func_0x02614f88((long *)(lVar6 + 0x40),lVar7);
																												lVar7 = func_0x02614ff8(string___TypeInfo,0xb);
																												if (lVar7 == 0) goto LAB_02a10008;
																												if (*(int *)(lVar7 + 0x18) != 0) {
																													*(undefined8 *)(lVar7 + 0x20) = "OAK TREE";
																													func_0x02614f88((undefined8 *)(lVar7 + 0x20));
																													if ((*(uint *)(lVar7 + 0x18) & 0xfffffffe) != 0) {
																														*(undefined8 *)(lVar7 + 0x28) = "PICNIC TABLE";
																														func_0x02614f88((undefined8 *) (lVar7 + 0x28));
																														if (2 < *(uint *)(lVar7 + 0x18)) {
																															*(undefined8 *)(lVar7 + 0x30) = "SCHOOL BUS";
																															func_0x02614f88((undefined8 *) (lVar7 + 0x30));
																															if ((*(uint *)(lVar7 + 0x18) & 0xfffffffc) != 0) {
																																*(undefined8 *)(lVar7 + 0x38) = "FRONT PORCH";
																																func_0x02614f88((undefined8 *) (lVar7 + 0x38));
																																if (4 < *(uint *)(lVar7 + 0x18)) {
																																	*(undefined8 *)(lVar7 + 0x40) = "SUNNY SIDE";
																																	func_0x02614f88((undefined8 *) (lVar7 + 0x40));
																																	if (5 < *(uint *)(lVar7 + 0x18)) {
																																		*(undefined8 *)(lVar7 + 0x48) = "SUMMER CAMP";
																																		func_0x02614f88((undefined8 *) (lVar7 + 0x48));
																																		if (6 < *(uint *)(lVar7 + 0x18)) {
																																			*(undefined8 *)(lVar7 + 0x50) = "BACK FIELD";
																																			func_0x02614f88((undefined8 *) (lVar7 + 0x50));
																																			if ((*(uint *)(lVar7 + 0x18) & 0xfffffff8) != 0) {
																																				*(undefined8 *)(lVar7 + 0x58) = "LEMONADE";
																																				func_0x02614f88((undefined8 *) (lVar7 + 0x58));
																																				if (8 < *(uint *)(lVar7 + 0x18)) {
																																					*(undefined8 *) (lVar7 + 0x60) = "CUL-DE-SAC";
																																					func_0x02614f88((undefined8 *)(lVar7 + 0x60));
																										if (9 < *(uint *)(lVar7 + 0x18)) {
																											*(undefined8 *)(lVar7 + 0x68) = "PARK RANGERS";
																											func_0x02614f88((undefined8 *)(lVar7 + 0x68));
																											if (10 < *(uint *)(lVar7 + 0x18)) {
																												*(System_String_o **)(lVar7 + 0x70) = "HILLTOP";
																												func_0x02614f88();
																												if (5 < *(uint *)(lVar6 + 0x18)) {
																													*(long *)(lVar6 + 0x48) = lVar7;
																													func_0x02614f88((long *)(lVar6 + 0x48),lVar7);
																													lVar7 = func_0x02614ff8(string___TypeInfo, 0xb);
																													if (lVar7 == 0) goto LAB_02a10008;
																													if (*(int *)(lVar7 + 0x18) != 0) {
																														*(undefined8 *)(lVar7 + 0x20) = "LAKE BREEZE";
																														func_0x02614f88((undefined8 *) (lVar7 + 0x20));
																														if ((*(uint *)(lVar7 + 0x18) & 0xfffffffe) != 0) {
																															*(undefined8 *)(lVar7 + 0x28) = "BEACH HOUSE";
																															func_0x02614f88((undefined8 *) (lVar7 + 0x28));
																															if (2 < *(uint *)(lVar7 + 0x18)) {
																																*(undefined8 *)(lVar7 + 0x30) = "BOARDWALK";
																																func_0x02614f88((undefined8 *) (lVar7 + 0x30));
																																if ((*(uint *)(lVar7 + 0x18) & 0xfffffffc) != 0) {
																																	*(undefined8 *)(lVar7 + 0x38) = "LIFEGUARD";
																																	func_0x02614f88((undefined8 *) (lVar7 + 0x38));
																																	if (4 < *(uint *)(lVar7 + 0x18)) {
																																		*(undefined8 *)(lVar7 + 0x40) = "SANDBAR";
																																		func_0x02614f88((undefined8 *) (lVar7 + 0x40));
																																		if (5 < *(uint *)(lVar7 + 0x18)) {
																																			*(undefined8 *)(lVar7 + 0x48) = "SHORE LEAVE";
																																			func_0x02614f88((undefined8 *) (lVar7 + 0x48));
																																			if (6 < *(uint *)(lVar7 + 0x18))
																																			{
																																				*(undefined8 *)(lVar7 + 0x50) = "WINDY DAY";
																																				func_0x02614f88((undefined8 *) (lVar7 + 0x50));
																																				if ((*(uint *)(lVar7 + 0x18) & 0xfffffff8) != 0) {
																																					*(undefined8 *) (lVar7 + 0x58) = "PROMENADE";
																																					func_0x02614f88((undefined8 *)(lVar7 + 0x58));
																										if (8 < *(uint *)(lVar7 + 0x18)) {
																											*(undefined8 *)(lVar7 + 0x60) = "WAVE RUNNERS";
																											func_0x02614f88((undefined8 *)(lVar7 + 0x60));
																											if (9 < *(uint *)(lVar7 + 0x18)) {
																												*(undefined8 *)(lVar7 + 0x68) = "LIGHTHOUSE";
																												func_0x02614f88((undefined8 *)(lVar7 + 0x68));
																												if (10 < *(uint *)(lVar7 + 0x18)) {
																													*(System_String_o **)(lVar7 + 0x70) = "STORM FRONT";
																													func_0x02614f88();
																													if (6 < *(uint *)(lVar6 + 0x18)) {
																														*(long *)(lVar6 + 0x50) = lVar7;
																														func_0x02614f88((long *)(lVar6 + 0x50), lVar7);
																														lVar7 = func_0x02614ff8(string___TypeInfo, 0xb);
																														if (lVar7 == 0) goto LAB_02a10008;
																														if (*(int *)(lVar7 + 0x18) != 0) {
																															*(undefined8 *)(lVar7 + 0x20) = "EVERGREEN";
																															func_0x02614f88((undefined8 *) (lVar7 + 0x20));
																															if ((*(uint *)(lVar7 + 0x18) & 0xfffffffe) != 0) {
																																*(undefined8 *)(lVar7 + 0x28) = "BOATHOUSE";
																																func_0x02614f88((undefined8 *) (lVar7 + 0x28));
																																if (2 < *(uint *)(lVar7 + 0x18)) {
																																	*(undefined8 *)(lVar7 + 0x30) = "DOCK DIVE";
																																	func_0x02614f88((undefined8 *) (lVar7 + 0x30));
																																	if ((*(uint *)(lVar7 + 0x18) & 0xfffffffc) != 0) {
																																		*(undefined8 *)(lVar7 + 0x38) = "MOUNTAIN MIST";
																																		func_0x02614f88((undefined8 *) (lVar7 + 0x38));
																																		if (4 < *(uint *)(lVar7 + 0x18)) {
																																			*(undefined8 *)(lVar7 + 0x40) = "CEDAR";
																																			func_0x02614f88((undefined8 *) (lVar7 + 0x40));
																																			if (5 < *(uint *)(lVar7 + 0x18))
																																			{
																																				*(undefined8 *)(lVar7 + 0x48) = "TWIN CEDARS";
																																				func_0x02614f88((undefined8 *) (lVar7 + 0x48));
																																				if (6 < *(uint *)(lVar7 + 0x18)) {
																																					*(undefined8 *) (lVar7 + 0x50) = "PADDLE PAIR";
																																					func_0x02614f88((undefined8 *)(lVar7 + 0x50));
																										if ((*(uint *)(lVar7 + 0x18) & 0xfffffff8) != 0) {
																											*(undefined8 *)(lVar7 + 0x58) = "RAINY DAY";
																											func_0x02614f88((undefined8 *)(lVar7 + 0x58));
																											if (8 < *(uint *)(lVar7 + 0x18)) {
																												*(undefined8 *)(lVar7 + 0x60) = "TIMBER TEAM";
																												func_0x02614f88((undefined8 *)(lVar7 + 0x60));
																												if (9 < *(uint *)(lVar7 + 0x18)) {
																													*(undefined8 *)(lVar7 + 0x68) = "NORTHWEST";
																													func_0x02614f88((undefined8 *)(lVar7 + 0x68));
																													if (10 < *(uint *)(lVar7 + 0x18)) {
																														*(System_String_o **)(lVar7 + 0x70) = "LAKE MONSTERS";
																														func_0x02614f88();
																														if ((*(uint *)(lVar6 + 0x18) & 0xfffffff8) != 0) {
																															*(long *)(lVar6 + 0x58) = lVar7;
																															func_0x02614f88((long *)(lVar6 + 0x58), lVar7);
																															lVar7 = func_0x02614ff8(string___TypeInfo,0xb);
																										if (lVar7 == 0) goto LAB_02a10008;
																										if (*(int *)(lVar7 + 0x18) != 0) {
																											*(undefined8 *)(lVar7 + 0x20) = "BELL TOWER";
																											func_0x02614f88((undefined8 *)(lVar7 + 0x20));
																											if ((*(uint *)(lVar7 + 0x18) & 0xfffffffe) != 0)
																											{
																												*(undefined8 *)(lVar7 + 0x28) = "CAMPUS";
																												func_0x02614f88((undefined8 *)(lVar7 + 0x28));
																												if (2 < *(uint *)(lVar7 + 0x18)) {
																													*(undefined8 *)(lVar7 + 0x30) = "PALM ROW";
																													func_0x02614f88((undefined8 *)(lVar7 + 0x30));
																													if ((*(uint *)(lVar7 + 0x18) & 0xfffffffc) != 0) {
																														*(undefined8 *)(lVar7 + 0x38) = "FRESHMAN";
																														func_0x02614f88((undefined8 *) (lVar7 + 0x38));
																														if (4 < *(uint *)(lVar7 + 0x18)) {
																															*(undefined8 *)(lVar7 + 0x40) = "OFFICE HOURS";
																															func_0x02614f88((undefined8 *) (lVar7 + 0x40));
																															if (5 < *(uint *)(lVar7 + 0x18)) {
																																*(undefined8 *)(lVar7 + 0x48) = "DEAN'S LIST";
																																func_0x02614f88((undefined8 *) (lVar7 + 0x48));
																																if (6 < *(uint *)(lVar7 + 0x18)) {
																																	*(undefined8 *)(lVar7 + 0x50) = "LAB PARTNERS";
																																	func_0x02614f88((undefined8 *) (lVar7 + 0x50));
																																	if ((*(uint *)(lVar7 + 0x18) & 0xfffffff8) != 0) {
																																		*(undefined8 *)(lVar7 + 0x58) = "RED TILE";
																																		func_0x02614f88((undefined8 *) (lVar7 + 0x58));
																																		if (8 < *(uint *)(lVar7 + 0x18)) {
																																			*(undefined8 *)(lVar7 + 0x60) = "HONOR ROLL";
																																			func_0x02614f88((undefined8 *) (lVar7 + 0x60));
																																			if (9 < *(uint *)(lVar7 + 0x18))
																																			{
																																				*(undefined8 *)(lVar7 + 0x68) = "ALUMNI";
																																				func_0x02614f88((undefined8 *) (lVar7 + 0x68));
																																				if (10 < *(uint *)(lVar7 + 0x18)) {
																											*(System_String_o **)(lVar7 + 0x70) = "QUAD SQUAD";
																											func_0x02614f88();
																											if (8 < *(uint *)(lVar6 + 0x18)) {
																												*(long *)(lVar6 + 0x60) = lVar7;
																												func_0x02614f88((long *)(lVar6 + 0x60),lVar7);
																												lVar7 = func_0x02614ff8(string___TypeInfo,0xb);
																												if (lVar7 == 0) goto LAB_02a10008;
																												if (*(int *)(lVar7 + 0x18) != 0) {
																													*(undefined8 *)(lVar7 + 0x20) = "THE CROWN";
																													func_0x02614f88((undefined8 *)(lVar7 + 0x20));
																													if ((*(uint *)(lVar7 + 0x18) & 0xfffffffe) != 0) {
																														*(undefined8 *)(lVar7 + 0x28) = "BIG STAGE";
																														func_0x02614f88((undefined8 *) (lVar7 + 0x28));
																														if (2 < *(uint *)(lVar7 + 0x18)) {
																															*(undefined8 *)(lVar7 + 0x30) = "HEADLINER";
																															func_0x02614f88((undefined8 *) (lVar7 + 0x30));
																															if ((*(uint *)(lVar7 + 0x18) & 0xfffffffc) != 0) {
																																*(undefined8 *)(lVar7 + 0x38) = "SUMMER NIGHTS";
																																func_0x02614f88((undefined8 *) (lVar7 + 0x38));
																																if (4 < *(uint *)(lVar7 + 0x18)) {
																																	*(undefined8 *)(lVar7 + 0x40) = "FLOODLIGHTS";
																																	func_0x02614f88((undefined8 *) (lVar7 + 0x40));
																																	if (5 < *(uint *)(lVar7 + 0x18)) {
																																		*(undefined8 *)(lVar7 + 0x48) = "ROYAL FLUSH";
																																		func_0x02614f88((undefined8 *) (lVar7 + 0x48));
																																		if (6 < *(uint *)(lVar7 + 0x18)) {
																																			*(undefined8 *)(lVar7 + 0x50) = "HOLD COURT";
																																			func_0x02614f88((undefined8 *) (lVar7 + 0x50));
																																			if ((*(uint *)(lVar7 + 0x18) & 0xfffffff8) != 0) {
																																				*(undefined8 *)(lVar7 + 0x58) = "MAIN EVENT";
																																				func_0x02614f88((undefined8 *) (lVar7 + 0x58));
																																				if (8 < *(uint *)(lVar7 + 0x18)) {
																																					*(undefined8 *) (lVar7 + 0x60) = "PACKED HOUSE";
																																					func_0x02614f88((undefined8 *)(lVar7 + 0x60));
																										if (9 < *(uint *)(lVar7 + 0x18)) {
																											*(undefined8 *)(lVar7 + 0x68) = "KINGPINS";
																											func_0x02614f88((undefined8 *)(lVar7 + 0x68));
																											if (10 < *(uint *)(lVar7 + 0x18)) {
																												*(System_String_o **)(lVar7 + 0x70) = "THE THRONE";
																												func_0x02614f88();
																												if (9 < *(uint *)(lVar6 + 0x18)) {
																													*(long *)(lVar6 + 0x68) = lVar7;
																													func_0x02614f88((long *)(lVar6 + 0x68),lVar7);
																													lVar7 = func_0x02614ff8(string___TypeInfo, 0xb);
																													if (lVar7 == 0) goto LAB_02a10008;
																													if (*(int *)(lVar7 + 0x18) != 0) {
																														*(undefined8 *)(lVar7 + 0x20) = "BOOMBOX";
																														func_0x02614f88((undefined8 *) (lVar7 + 0x20));
																														if ((*(uint *)(lVar7 + 0x18) & 0xfffffffe) != 0) {
																															*(undefined8 *)(lVar7 + 0x28) = "HIGH TOPS";
																															func_0x02614f88((undefined8 *) (lVar7 + 0x28));
																															if (2 < *(uint *)(lVar7 + 0x18)) {
																																*(undefined8 *)(lVar7 + 0x30) = "TUBE SOCKS";
																																func_0x02614f88((undefined8 *) (lVar7 + 0x30));
																																if ((*(uint *)(lVar7 + 0x18) & 0xfffffffc) != 0) {
																																	*(undefined8 *)(lVar7 + 0x38) = "DISCO";
																																	func_0x02614f88((undefined8 *) (lVar7 + 0x38));
																																	if (4 < *(uint *)(lVar7 + 0x18)) {
																																		*(undefined8 *)(lVar7 + 0x40) = "VINYL";
																																		func_0x02614f88((undefined8 *) (lVar7 + 0x40));
																																		if (5 < *(uint *)(lVar7 + 0x18)) {
																																			*(undefined8 *)(lVar7 + 0x48) = "SHORT SHORTS";
																																			func_0x02614f88((undefined8 *) (lVar7 + 0x48));
																																			if (6 < *(uint *)(lVar7 + 0x18))
																																			{
																																				*(undefined8 *)(lVar7 + 0x50) = "BELL BOTTOMS";
																																				func_0x02614f88((undefined8 *) (lVar7 + 0x50));
																																				if ((*(uint *)(lVar7 + 0x18) & 0xfffffff8) != 0) {
																																					*(undefined8 *) (lVar7 + 0x58) = "AFRO PICK";
																																					func_0x02614f88((undefined8 *)(lVar7 + 0x58));
																										if (8 < *(uint *)(lVar7 + 0x18)) {
																											*(undefined8 *)(lVar7 + 0x60) = "FUNK FIVE";
																											func_0x02614f88((undefined8 *)(lVar7 + 0x60));
																											if (9 < *(uint *)(lVar7 + 0x18)) {
																												*(undefined8 *)(lVar7 + 0x68) = "GROOVE";
																												func_0x02614f88((undefined8 *)(lVar7 + 0x68));
																												if (10 < *(uint *)(lVar7 + 0x18)) {
																													*(System_String_o **)(lVar7 + 0x70) = "OLD SCHOOL";
																													func_0x02614f88();
																													if (10 < *(uint *)(lVar6 + 0x18)) {
																														*(long *)(lVar6 + 0x70) = lVar7;
																														func_0x02614f88((long *)(lVar6 + 0x70), lVar7);
																														if (0 < *(int *)(lVar6 + 0x18)) {
																															uVar11 = 0;
																															do {
																																lVar7 = *(long *)& SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[1] .offset;
																										if (lVar7 == 0) goto LAB_02a10008;
																										if (*(uint *)(lVar7 + 0x18) <= uVar11 + 0x17) goto LAB_02a1002c;
																										lVar7 = lVar7 + (long)(int)(uVar11 + 0x17) * 0x58;
																										lVar18 = lVar6 + (ulong)uVar11 * 8;
																										uVar16 = 0;
																										uVar19 = (ulong)*(uint *)(lVar7 + 0x48);
																										uVar12 = (ulong)*(uint *)(lVar7 + 0x50);
																										lVar7 = uVar19 << 0x20;
																										do {
																											if (*(uint *)(lVar6 + 0x18) <= uVar11) goto LAB_02a1002c;
																											lVar17 = *(long *)(lVar18 + 0x20);
																											if (lVar17 == 0) goto LAB_02a10008;
																											if (*(uint *)(lVar17 + 0x18) <= uVar16) goto LAB_02a1002c;
																											lVar13 = *(long *)&SunsetCourt_GameMaps_TypeInfo .interfaceOffsets[5].offset;
																											if (lVar13 == 0) goto LAB_02a10008;
																											if ((ulong)*(uint *)(lVar13 + 0x18) <= uVar19 + uVar16) goto LAB_02a1002c;
																											*(undefined8 *)(lVar13 + (lVar7 >> 0x1d) + 0x20) = *(undefined8 *) (lVar17 + uVar16 * 8 + 0x20);
																											func_0x02614f88();
																											uVar16 = uVar16 + 1;
																											lVar7 = lVar7 + 0x100000000;
																										} while (uVar16 != 5);
																										lVar17 = uVar12 << 0x20;
																										lVar7 = 0;
																										do {
																											if (*(uint *)(lVar6 + 0x18) <= uVar11) goto LAB_02a1002c;
																											lVar13 = *(long *)(lVar18 + 0x20);
																											if (lVar13 == 0) goto LAB_02a10008;
																											if ((ulong)*(uint *)(lVar13 + 0x18) <= lVar7 + 5U) goto LAB_02a1002c;
																											lVar14 = *(long *)&SunsetCourt_GameMaps_TypeInfo .interfaceOffsets[5].offset;
																											if (lVar14 == 0) goto LAB_02a10008;
																											if ((ulong)*(uint *)(lVar14 + 0x18) <= uVar12 + lVar7) goto LAB_02a1002c;
																											*(undefined8 *) (lVar14 + (lVar17 >> 0x1d) + 0x20) = *(undefined8 *)(lVar13 + lVar7 * 8 + 0x48);
																											func_0x02614f88();
																											lVar7 = lVar7 + 1;
																											lVar17 = lVar17 + 0x100000000;
																										} while (lVar7 != 6);
																										uVar11 = uVar11 + 1;
																										} while ((int)uVar11 < *(int *)(lVar6 + 0x18));
																										}
																										lVar6 = func_0x02614ff8(string___TypeInfo,0xb);
																										if (lVar6 == 0) goto LAB_02a10008;
																										if (*(int *)(lVar6 + 0x18) != 0) {
																											*(undefined8 *)(lVar6 + 0x20) = "BIG OPEN";
																											func_0x02614f88((undefined8 *)(lVar6 + 0x20));
																											if ((*(uint *)(lVar6 + 0x18) & 0xfffffffe) != 0)
																											{
																												*(undefined8 *)(lVar6 + 0x28) = "BIG WARMUP";
																												func_0x02614f88((undefined8 *)(lVar6 + 0x28));
																												if (2 < *(uint *)(lVar6 + 0x18)) {
																													*(undefined8 *)(lVar6 + 0x30) = "BIG SHOT";
																													func_0x02614f88((undefined8 *)(lVar6 + 0x30));
																													if ((*(uint *)(lVar6 + 0x18) & 0xfffffffc) != 0) {
																														*(undefined8 *)(lVar6 + 0x38) = "BIG SPLASH";
																														func_0x02614f88((undefined8 *) (lVar6 + 0x38));
																														if (4 < *(uint *)(lVar6 + 0x18)) {
																															*(undefined8 *)(lVar6 + 0x40) = "BIG BUCKETS";
																															func_0x02614f88((undefined8 *) (lVar6 + 0x40));
																															if (5 < *(uint *)(lVar6 + 0x18)) {
																																*(undefined8 *)(lVar6 + 0x48) = "BIG DUO";
																																func_0x02614f88((undefined8 *) (lVar6 + 0x48));
																																if (6 < *(uint *)(lVar6 + 0x18)) {
																																	*(undefined8 *)(lVar6 + 0x50) = "BIG PAIR";
																																	func_0x02614f88((undefined8 *) (lVar6 + 0x50));
																																	if ((*(uint *)(lVar6 + 0x18) & 0xfffffff8) != 0) {
																																		*(undefined8 *)(lVar6 + 0x58) = "BIG TWINS";
																																		func_0x02614f88((undefined8 *) (lVar6 + 0x58));
																																		if (8 < *(uint *)(lVar6 + 0x18)) {
																																			*(undefined8 *)(lVar6 + 0x60) = "BIG THREE";
																																			func_0x02614f88((undefined8 *) (lVar6 + 0x60));
																																			if (9 < *(uint *)(lVar6 + 0x18))
																																			{
																																				*(undefined8 *)(lVar6 + 0x68) = "BIG SQUAD";
																																				func_0x02614f88((undefined8 *) (lVar6 + 0x68));
																																				if (10 < *(uint *)(lVar6 + 0x18)) {
																											*(undefined8 *)(lVar6 + 0x70) = "BIG FOUR";
																											pMVar10 =  func_0x02614f88((undefined8 *) (lVar6 + 0x70));
																											if (0 < *(int *)(lVar6 + 0x18)) {
																												lVar7 = 0xbd0;
																												uVar16 = 0x176;
																												do {
																													iVar5 = SunsetCourt_GameMaps.get_LobbyTotal(pMVar10);
																													if ((long)iVar5 <= (long)uVar16) break;
																													if ((ulong)*(uint *)(lVar6 + 0x18) <= uVar16 - 0x176) goto LAB_02a1002c;
																													lVar18 = *(long *)& SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[5] .offset;
																										if (lVar18 == 0) goto LAB_02a10008;
																										if (*(uint *)(lVar18 + 0x18) <= uVar16) goto LAB_02a1002c;
																										*(undefined8 *)(lVar18 + lVar7) = *(undefined8 *)(lVar6 + lVar7 + -0xbb0);
																										pMVar10 =  func_0x02614f88(lVar18 + lVar7);
																										lVar18 = uVar16 - 0x175;
																										uVar16 = uVar16 + 1;
																										lVar7 = lVar7 + 8;
																										} while (lVar18 < *(int *)(lVar6 + 0x18));
																										}
																										lVar6 = func_0x02614ff8(string___TypeInfo,0xb);
																										if (lVar6 == 0) goto LAB_02a10008;
																										if (*(int *)(lVar6 + 0x18) != 0) {
																											*(undefined8 *)(lVar6 + 0x20) = "YARD TIME";
																											func_0x02614f88((undefined8 *)(lVar6 + 0x20));
																											if ((*(uint *)(lVar6 + 0x18) & 0xfffffffe) != 0)
																											{
																												*(undefined8 *)(lVar6 + 0x28) = "OPEN REC";
																												func_0x02614f88((undefined8 *)(lVar6 + 0x28));
																												if (2 < *(uint *)(lVar6 + 0x18)) {
																													*(undefined8 *)(lVar6 + 0x30) = "ROLL CALL";
																													func_0x02614f88((undefined8 *)(lVar6 + 0x30));
																													if ((*(uint *)(lVar6 + 0x18) & 0xfffffffc) != 0) {
																														*(undefined8 *)(lVar6 + 0x38) = "THE GATE";
																														func_0x02614f88((undefined8 *) (lVar6 + 0x38));
																														if (4 < *(uint *)(lVar6 + 0x18)) {
																															*(undefined8 *)(lVar6 + 0x40) = "LAST LIGHT";
																															func_0x02614f88((undefined8 *) (lVar6 + 0x40));
																															if (5 < *(uint *)(lVar6 + 0x18)) {
																																*(undefined8 *)(lVar6 + 0x48) = "IRON PAIR";
																																func_0x02614f88((undefined8 *) (lVar6 + 0x48));
																																if (6 < *(uint *)(lVar6 + 0x18)) {
																																	*(undefined8 *)(lVar6 + 0x50) = "DOUBLE SHIFT";
																																	func_0x02614f88((undefined8 *) (lVar6 + 0x50));
																																	if ((*(uint *)(lVar6 + 0x18) & 0xfffffff8) != 0) {
																																		*(undefined8 *)(lVar6 + 0x58) = "TWIN TOWERS";
																																		func_0x02614f88((undefined8 *) (lVar6 + 0x58));
																																		if (8 < *(uint *)(lVar6 + 0x18)) {
																																			*(undefined8 *)(lVar6 + 0x60) = "CELL BLOCK";
																																			func_0x02614f88((undefined8 *) (lVar6 + 0x60));
																																			if (9 < *(uint *)(lVar6 + 0x18))
																																			{
																																				*(undefined8 *)(lVar6 + 0x68) = "THE COUNT";
																																				func_0x02614f88((undefined8 *) (lVar6 + 0x68));
																																				if (10 < *(uint *)(lVar6 + 0x18)) {
																											*(undefined8 *)(lVar6 + 0x70) = "FULL YARD";
																											func_0x02614f88((undefined8 *)(lVar6 + 0x70));
																											if (0 < (int)*(ulong *)(lVar6 + 0x18)) {
																												uVar16 = 0;
																												uVar12 = *(ulong *)(lVar6 + 0x18) & 0xffffffff;
																												lVar7 = 0x18100000000;
																												do {
																													if (uVar12 <= uVar16) goto LAB_02a1002c;
																													lVar18 = *(long *)& SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[5] .offset;
																										if (lVar18 == 0) goto LAB_02a10008;
																										if ((ulong)*(uint *)(lVar18 + 0x18) <= uVar16 + 0x181) goto LAB_02a1002c;
																										*(undefined8 *)(lVar18 + (lVar7 >> 0x1d) + 0x20) = *(undefined8 *)(lVar6 + 0x20 + uVar16 * 8);
																										func_0x02614f88();
																										uVar12 = (ulong)*(uint *)(lVar6 + 0x18);
																										uVar16 = uVar16 + 1;
																										lVar7 = lVar7 + 0x100000000;
																										} while ((long)uVar16 < (long)(int)*(uint *)(lVar6 + 0x18));
																										}
																										lVar6 = *(long *)&SunsetCourt_GameMaps_TypeInfo. interfaceOffsets[1].offset;
																										if (lVar6 != 0) {
																											uVar16 = 0x24;
																											do {
																												if ((long)*(int *)(lVar6 + 0x18) <= (long)uVar16) {
																													return;
																												}
																												uVar12 = 0;
																												do {
																													lVar6 = *(long *)& SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[1] .offset;
																										if (lVar6 == 0) goto LAB_02a10008;
																										if (*(uint *)(lVar6 + 0x18) <= uVar16) goto LAB_02a1002c;
																										lVar7 = lVar6 + uVar16 * 0x58;
																										lVar17 = *(long *)&SunsetCourt_GameMaps_TypeInfo. interfaceOffsets[5].offset;
																										lVar18 = *(long *)(lVar7 + 0x60);
																										iVar5 = *(int *)(lVar7 + 0x48);
																										if ((lVar18 == 0) || ((long)(int)*(uint *)(lVar18 + 0x18) <= (long)uVar12)) {
		LAB_02a0ff64:
																											if (*(uint *)(lVar6 + 0x18) <= uVar16) goto LAB_02a1002c;
																											str0 = *(System_String_o **) (lVar6 + uVar16 * 0x58 + 0x28);
																											aiStack_68[0] = (int)uVar12 + 1;
																											pSVar9 = System_Int32.ToString((int)aiStack_68);
																											pSVar9 = System_String.Concat(str0," ", pSVar9);
																										}
																										else {
																											if (*(uint *)(lVar18 + 0x18) <= uVar12) goto LAB_02a1002c;
																											lVar6 = lVar18 + uVar12 * 8;
																											bVar4 = System_String.IsNullOrEmpty(*(System_String_o **) (lVar6 + 0x20));
																											if (bVar4) {
																												lVar6 = *(long *)& SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[1] .offset;
																										if (lVar6 != 0) goto LAB_02a0ff64;
																										goto LAB_02a10008;
																										}
																										if (*(uint *)(lVar18 + 0x18) <= uVar12) goto LAB_02a1002c;
																										pSVar9 = *(System_String_o **)(lVar6 + 0x20);
																										if (pSVar9 == null) goto LAB_02a10008;
																										pSVar9 = System_String.ToUpperInvariant(pSVar9);
																										}
																										if (lVar17 == 0) goto LAB_02a10008;
																										uVar11 = (int)uVar12 + iVar5;
																										if (*(uint *)(lVar17 + 0x18) <= uVar11) goto LAB_02a1002c;
																										*(System_String_o **) (lVar17 + (long)(int)uVar11 * 8 + 0x20) = pSVar9;
																										func_0x02614f88();
																										uVar12 = uVar12 + 1;
																										} while (uVar12 != 0xb);
																										uVar16 = uVar16 + 1;
																										lVar6 = *(long *)&SunsetCourt_GameMaps_TypeInfo. interfaceOffsets[1].offset;
																										} while (lVar6 != 0);
																										}
																										goto LAB_02a10008;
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
									}
								}
							}
						}
					}
				}
			}
		}
		LAB_02a1002c:
		ThrowIndexOutOfRangeException();
	}

	public static Texture2D LobbyShot(int lobby)
	{
		System_String_o **ppSVar1;
		int iVar2;
		bool bVar3;
		int iVar4;
		uint uVar5;
		SunsetCourt_GameMaps_c *pSVar6;
		UnityEngine_Texture2D_o *pUVar7;
		System_String_o *pSVar8;
		void **ppvVar9;
		System_Collections_Generic_HashSet_T__o *this;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		Il2CppClass *pIVar10;
		long lVar11;
		Il2CppRuntimeInterfaceOffsetPair *pIVar12;
		ulong uVar13;
		UnityEngine_Object_o *x;
		System_String_o *pSVar14;
		System_String_o *str1;
		int iStack_54;
		int iStack_48;
		int iStack_44;

		iStack_48 = 0;
		iStack_54 = 0;
		if (lobby < 0) {
			return 0x0;
		}
		pSVar6 = SunsetCourt_GameMaps_TypeInfo;
		if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
			pSVar6 = func_0x02615088(SunsetCourt_GameMaps_TypeInfo,method);
		}
		iVar4 = SunsetCourt_GameMaps.get_LobbyTotal(pSVar6);
		if (iVar4 <= lobby) {
			return 0x0;
		}
		pIVar10 = SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[6].interfaceType;
		if (pIVar10 == null) {
			pIVar10 = func_0x02614ff8(UnityEngine_Texture2D___TypeInfo,0x344);
			pSVar6 = SunsetCourt_GameMaps_TypeInfo;
			SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[6].interfaceType = pIVar10;
			pUVar7 = func_0x02614f88(pSVar6.interfaceOffsets + 6,pIVar10);
			pIVar10 = SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[6].interfaceType;
			if (pIVar10 == null) goto LAB_02a1071c;
		}
		if (*(uint *)&pIVar10.namespaze <= (uint)lobby) goto LAB_02a10718;
		uVar13 = (ulong)(uint)lobby;
		x = (&(pIVar10.byval_arg).data)[uVar13];
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar3 = UnityEngine_Object.op_Equality(x,null);
		pUVar7 = (ulong)bVar3;
		if (bVar3) {
			uVar5 = SunsetCourt_GameMaps.MapOfLobby(lobby,method_00);
			pUVar7 = (ulong)uVar5;
			lVar11 = *(long *)&SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[1].offset;
			if (lVar11 == 0) goto LAB_02a1071c;
			if (*(uint *)(lVar11 + 0x18) <= uVar5) goto LAB_02a10718;
			bVar3 = SunsetCourt_GameMaps_Info.get_Online((lVar11 + (long)(int)uVar5 * 0x58 + 0x20));
			pUVar7 = (ulong)bVar3;
			pIVar12 = SunsetCourt_GameMaps_TypeInfo.interfaceOffsets;
			lVar11 = *(long *)&pIVar12[1].offset;
			if (bVar3) {
				if (lVar11 == 0) goto LAB_02a1071c;
				if (uVar5 < *(uint *)(lVar11 + 0x18)) {
					lVar11 = lVar11 + 0x20;
					iVar4 = *(int *)(lVar11 + (long)(int)uVar5 * 0x58 + 0x30);
					iStack_44 = iVar4;
					if (lobby < iVar4) {
						iStack_44 = *(int *)(lVar11 + (long)(int)uVar5 * 0x58 + 0x28);
					}
					iStack_44 = lobby - iStack_44;
					ppSVar1 = &"_";
					if (iVar4 <= lobby) {
						ppSVar1 = &"_t";
					}
					pSVar14 = *(System_String_o **)(lVar11 + (long)(int)uVar5 * 0x58 + 0x20);
					str1 = *ppSVar1;
					pSVar8 = System_Int32.ToString((int)&iStack_44);
					pSVar8 = System_String.Concat(pSVar14,str1,pSVar8);
					if (*(int *)&SunsetCourt_OnlineContent_TypeInfo.field_0xdc == 0) {
						func_0x02615088(SunsetCourt_OnlineContent_TypeInfo);
					}
					pUVar7 = SunsetCourt_OnlineContent.Picture(pSVar8);
					if (pUVar7 == null) {
						lVar11 = *(long *)&SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[1].offset;
						if (lVar11 == 0) goto LAB_02a1071c;
						if (*(uint *)(lVar11 + 0x18) <= uVar5) goto LAB_02a10718;
						pSVar14 = *(System_String_o **)(lVar11 + (long)(int)uVar5 * 0x58 + 0x40);
						iStack_48 = iStack_44 % 5;
						pSVar8 = System_Int32.ToString((int)&iStack_48);
						pSVar8 = System_String.Concat(pSVar14,"_",pSVar8);
						pUVar7 = SunsetCourt_OnlineContent.Picture(pSVar8);
					}
					pIVar10 = SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[6].interfaceType;
					if (pIVar10 == null) goto LAB_02a1071c;
					if ((uint)lobby < *(uint *)&pIVar10.namespaze) {
						ppvVar9 = &(pIVar10.byval_arg).data + uVar13;
						*ppvVar9 = pUVar7;
						func_0x02614f88(ppvVar9,pUVar7);
						return pUVar7;
					}
				}
				goto LAB_02a10718;
			}
			if (lVar11 == 0) goto LAB_02a1071c;
			if (*(uint *)(lVar11 + 0x18) <= uVar5) goto LAB_02a10718;
			lVar11 = lVar11 + 0x20;
			iVar4 = *(int *)(lVar11 + (long)(int)uVar5 * 0x58 + 0x30);
			if ((lobby < iVar4) || (iVar4 + 6 <= lobby)) {
				pIVar10 = pIVar12[6].interfaceType;
				lVar11 = lVar11 + (long)(int)uVar5 * 0x58;
				pSVar14 = *(System_String_o **)(lVar11 + 0x20);
				iStack_48 = lobby - *(int *)(lVar11 + 0x28);
				pSVar8 = System_Int32.ToString((int)&iStack_48);
				pSVar8 = System_String.Concat("MapShots/",pSVar14,"_",pSVar8);
				pUVar7 =  UnityEngine_Resources.Load<__Canon>(pSVar8, Method_UnityEngine_Resources_Load<Texture2D>__);
				if (pIVar10 == null) goto LAB_02a1071c;
				if (*(uint *)&pIVar10.namespaze <= (uint)lobby) goto LAB_02a10718;
				(&(pIVar10.byval_arg).data)[uVar13] = pUVar7;
				pUVar7 = func_0x02614f88();
			}
			else {
				pIVar10 = pIVar12[6].interfaceType;
				pSVar14 = *(System_String_o **)(lVar11 + (long)(int)uVar5 * 0x58 + 0x20);
				iStack_54 = lobby - iVar4;
				pSVar8 = System_Int32.ToString((int)&iStack_54);
				pSVar8 = System_String.Concat("MapShots/",pSVar14,"_t",pSVar8);
				pUVar7 =  UnityEngine_Resources.Load<__Canon>(pSVar8, Method_UnityEngine_Resources_Load<Texture2D>__);
				if (pIVar10 == null) goto LAB_02a1071c;
				pUVar7 = func_0x022edd4c(pIVar10,uVar13,pUVar7);
				pIVar10 = SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[6].interfaceType;
				if (pIVar10 == null) goto LAB_02a1071c;
				if (*(uint *)&pIVar10.namespaze <= (uint)lobby) goto LAB_02a10718;
				bVar3 = UnityEngine_Object.op_Equality((&(pIVar10.byval_arg).data)[uVar13],null);
				pUVar7 = (ulong)bVar3;
				if (bVar3) {
					lVar11 = *(long *)&SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[1].offset;
					if (lVar11 == 0) goto LAB_02a1071c;
					if (*(uint *)(lVar11 + 0x18) <= uVar5) goto LAB_02a10718;
					pIVar10 = SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[6].interfaceType;
					lVar11 = lVar11 + (long)(int)uVar5 * 0x58;
					iVar4 = *(int *)(lVar11 + 0x4c);
					pSVar8 = *(System_String_o **)(lVar11 + 0x40);
					iVar2 = 0;
					if (iVar4 != 0) {
						iVar2 = (iStack_54 + 2) / iVar4;
					}
					iStack_48 = (iStack_54 + 2) - iVar2 * iVar4;
					pSVar14 = System_Int32.ToString((int)&iStack_48);
					pSVar8 = System_String.Concat("MapShots/",pSVar8,"_",pSVar14);
					pUVar7 =  UnityEngine_Resources.Load<__Canon>(pSVar8, Method_UnityEngine_Resources_Load<Texture2D>__);
					if (pIVar10 == null) goto LAB_02a1071c;
					pUVar7 = func_0x022edd4c(pIVar10,uVar13,pUVar7);
				}
			}
			pIVar10 = SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[6].interfaceType;
			if (pIVar10 == null) goto LAB_02a1071c;
			if (*(uint *)&pIVar10.namespaze <= (uint)lobby) goto LAB_02a10718;
			bVar3 = UnityEngine_Object.op_Inequality((&(pIVar10.byval_arg).data)[uVar13],null);
			pUVar7 = (ulong)bVar3;
			if (bVar3) {
				pIVar10 = SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[6].interfaceType;
				if (pIVar10 == null) goto LAB_02a1071c;
				if (*(uint *)&pIVar10.namespaze <= (uint)lobby) goto LAB_02a10718;
				this = *(System_Collections_Generic_HashSet_T__o **) &SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[6].offset;
				pUVar7 = 0x0;
				if (this == null) goto LAB_02a1071c;
				bVar3 = System_Collections_Generic_HashSet<__Canon>.Add(this,(&(pIVar10.byval_arg).data)[uVar13],  Method_System_Collections_Generic_HashSet<Texture>_Add__);
				pUVar7 = (ulong)bVar3;
			}
		}
		pIVar10 = SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[6].interfaceType;
		if (pIVar10 == null) {
		LAB_02a1071c:
			ThrowNullReferenceException(pUVar7);
		}
		if ((uint)lobby < *(uint *)&pIVar10.namespaze) {
			return (&(pIVar10.byval_arg).data)[uVar13];
		}
		LAB_02a10718:
		ThrowIndexOutOfRangeException();
	}

	public static float PictureAspect(Texture t)
	{
		bool bVar1;
		int iVar2;
		int iVar3;
		System_Collections_Generic_HashSet_T__o *this;
		MethodInfo *extraout_x1;
		float fVar4;

		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088(UnityEngine_Object_TypeInfo,method);
		}
		bVar1 = UnityEngine_Object.op_Equality(t,null);
		fVar4 = 1.7777778;
		if (!bVar1) {
			if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
				func_0x02615088();
			}
			this = *(System_Collections_Generic_HashSet_T__o **) &SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[6].offset;
			if (this == null) {
		LAB_02a10828:
				ThrowNullReferenceException();
			}
			bVar1 = System_Collections_Generic_HashSet<__Canon>.Contains(this,t,  Method_System_Collections_Generic_HashSet<Texture>_Contains__);
			if (!bVar1) {
				if (t == null) goto LAB_02a10828;
				iVar2 = (*(code *)(t.klass.vtable)._4_get_graphicsFormat.method) (t,(t.klass.vtable)._5_get_width.methodPtr);
				iVar3 = (*(code *)(t.klass.vtable)._6_set_width.method) (t,(t.klass.vtable)._7_get_height.methodPtr);
				if (iVar3 < 2) {
					iVar3 = 1;
				}
				fVar4 = (float)iVar2 / (float)iVar3;
			}
		}
		return fVar4;
	}

	public static Texture2D MapShot(int map)
	{
		System_String_o **ppSVar1;
		uint uVar2;
		int iVar3;
		bool bVar4;
		int iVar5;
		uint uVar6;
		SunsetCourt_GameMaps_c *pSVar7;
		UnityEngine_Texture2D_o *pUVar8;
		System_String_o *pSVar9;
		void **ppvVar10;
		System_Collections_Generic_HashSet_T__o *this;
		MethodInfo *extraout_x1;
		MethodInfo *method_00;
		MethodInfo *extraout_x1_00;
		MethodInfo *extraout_x1_01;
		Il2CppClass *pIVar11;
		Il2CppRuntimeInterfaceOffsetPair *pIVar12;
		long lVar13;
		ulong uVar14;
		UnityEngine_Object_o *x;
		System_String_o *pSVar15;
		System_String_o *str1;
		int aiStack_54 [3];
		int iStack_48;
		int iStack_44;

		if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
			func_0x02615088(SunsetCourt_GameMaps_TypeInfo,method);
			method = extraout_x1_01;
		}
		lVar13 = *(long *)&SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[1].offset;
		uVar6 = *(uint *)(lVar13 + 0x18) - 1;
		uVar2 = map;
		if ((int)uVar6 <= map) {
			uVar2 = uVar6;
		}
		uVar6 = 0;
		if (-1 < map) {
			uVar6 = uVar2;
		}
		uVar2 = *(uint *)(lVar13 + (long)(int)uVar6 * 0x58 + 0x48);
		iStack_48 = 0;
		aiStack_54[0] = 0;
		if ((int)uVar2 < 0) {
			return 0x0;
		}
		pSVar7 = SunsetCourt_GameMaps_TypeInfo;
		if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
			pSVar7 = func_0x02615088(SunsetCourt_GameMaps_TypeInfo,method);
		}
		iVar5 = SunsetCourt_GameMaps.get_LobbyTotal(pSVar7);
		if (iVar5 <= (int)uVar2) {
			return 0x0;
		}
		pIVar11 = SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[6].interfaceType;
		if (pIVar11 == null) {
			pIVar11 = func_0x02614ff8(UnityEngine_Texture2D___TypeInfo,0x344);
			pSVar7 = SunsetCourt_GameMaps_TypeInfo;
			SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[6].interfaceType = pIVar11;
			pUVar8 = func_0x02614f88(pSVar7.interfaceOffsets + 6,pIVar11);
			pIVar11 = SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[6].interfaceType;
			if (pIVar11 == null) goto LAB_02a1071c;
		}
		if (*(uint *)&pIVar11.namespaze <= uVar2) goto LAB_02a10718;
		uVar14 = (ulong)uVar2;
		x = (&(pIVar11.byval_arg).data)[uVar14];
		if (*(int *)&UnityEngine_Object_TypeInfo.field_0xdc == 0) {
			func_0x02615088();
		}
		bVar4 = UnityEngine_Object.op_Equality(x,null);
		pUVar8 = (ulong)bVar4;
		if (bVar4) {
			uVar6 = SunsetCourt_GameMaps.MapOfLobby(uVar2,method_00);
			pUVar8 = (ulong)uVar6;
			lVar13 = *(long *)&SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[1].offset;
			if (lVar13 == 0) goto LAB_02a1071c;
			if (*(uint *)(lVar13 + 0x18) <= uVar6) goto LAB_02a10718;
			bVar4 = SunsetCourt_GameMaps_Info.get_Online((lVar13 + (long)(int)uVar6 * 0x58 + 0x20));
			pUVar8 = (ulong)bVar4;
			pIVar12 = SunsetCourt_GameMaps_TypeInfo.interfaceOffsets;
			lVar13 = *(long *)&pIVar12[1].offset;
			if (bVar4) {
				if (lVar13 == 0) goto LAB_02a1071c;
				if (uVar6 < *(uint *)(lVar13 + 0x18)) {
					lVar13 = lVar13 + 0x20;
					iVar5 = *(int *)(lVar13 + (long)(int)uVar6 * 0x58 + 0x30);
					iStack_44 = iVar5;
					if ((int)uVar2 < iVar5) {
						iStack_44 = *(int *)(lVar13 + (long)(int)uVar6 * 0x58 + 0x28);
					}
					iStack_44 = uVar2 - iStack_44;
					ppSVar1 = &"_";
					if (iVar5 <= (int)uVar2) {
						ppSVar1 = &"_t";
					}
					pSVar15 = *(System_String_o **)(lVar13 + (long)(int)uVar6 * 0x58 + 0x20);
					str1 = *ppSVar1;
					pSVar9 = System_Int32.ToString((int)&iStack_44);
					pSVar9 = System_String.Concat(pSVar15,str1,pSVar9);
					if (*(int *)&SunsetCourt_OnlineContent_TypeInfo.field_0xdc == 0) {
						func_0x02615088(SunsetCourt_OnlineContent_TypeInfo);
					}
					pUVar8 = SunsetCourt_OnlineContent.Picture(pSVar9);
					if (pUVar8 == null) {
						lVar13 = *(long *)&SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[1].offset;
						if (lVar13 == 0) goto LAB_02a1071c;
						if (*(uint *)(lVar13 + 0x18) <= uVar6) goto LAB_02a10718;
						pSVar15 = *(System_String_o **)(lVar13 + (long)(int)uVar6 * 0x58 + 0x40);
						iStack_48 = iStack_44 % 5;
						pSVar9 = System_Int32.ToString((int)&iStack_48);
						pSVar9 = System_String.Concat(pSVar15,"_",pSVar9);
						pUVar8 = SunsetCourt_OnlineContent.Picture(pSVar9);
					}
					pIVar11 = SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[6].interfaceType;
					if (pIVar11 == null) goto LAB_02a1071c;
					if (uVar2 < *(uint *)&pIVar11.namespaze) {
						ppvVar10 = &(pIVar11.byval_arg).data + uVar14;
						*ppvVar10 = pUVar8;
						func_0x02614f88(ppvVar10,pUVar8);
						return pUVar8;
					}
				}
				goto LAB_02a10718;
			}
			if (lVar13 == 0) goto LAB_02a1071c;
			if (*(uint *)(lVar13 + 0x18) <= uVar6) goto LAB_02a10718;
			lVar13 = lVar13 + 0x20;
			iVar5 = *(int *)(lVar13 + (long)(int)uVar6 * 0x58 + 0x30);
			if (((int)uVar2 < iVar5) || (iVar5 + 6 <= (int)uVar2)) {
				pIVar11 = pIVar12[6].interfaceType;
				lVar13 = lVar13 + (long)(int)uVar6 * 0x58;
				pSVar15 = *(System_String_o **)(lVar13 + 0x20);
				iStack_48 = uVar2 - *(int *)(lVar13 + 0x28);
				pSVar9 = System_Int32.ToString((int)&iStack_48);
				pSVar9 = System_String.Concat("MapShots/",pSVar15,"_",pSVar9);
				pUVar8 =  UnityEngine_Resources.Load<__Canon>(pSVar9, Method_UnityEngine_Resources_Load<Texture2D>__);
				if (pIVar11 == null) goto LAB_02a1071c;
				if (*(uint *)&pIVar11.namespaze <= uVar2) goto LAB_02a10718;
				(&(pIVar11.byval_arg).data)[uVar14] = pUVar8;
				pUVar8 = func_0x02614f88();
			}
			else {
				pIVar11 = pIVar12[6].interfaceType;
				pSVar15 = *(System_String_o **)(lVar13 + (long)(int)uVar6 * 0x58 + 0x20);
				aiStack_54[0] = uVar2 - iVar5;
				pSVar9 = System_Int32.ToString((int)aiStack_54);
				pSVar9 = System_String.Concat("MapShots/",pSVar15,"_t",pSVar9);
				pUVar8 =  UnityEngine_Resources.Load<__Canon>(pSVar9, Method_UnityEngine_Resources_Load<Texture2D>__);
				if (pIVar11 == null) goto LAB_02a1071c;
				pUVar8 = func_0x022edd4c(pIVar11,uVar14,pUVar8);
				pIVar11 = SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[6].interfaceType;
				if (pIVar11 == null) goto LAB_02a1071c;
				if (*(uint *)&pIVar11.namespaze <= uVar2) goto LAB_02a10718;
				bVar4 = UnityEngine_Object.op_Equality((&(pIVar11.byval_arg).data)[uVar14],null);
				pUVar8 = (ulong)bVar4;
				if (bVar4) {
					lVar13 = *(long *)&SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[1].offset;
					if (lVar13 == 0) goto LAB_02a1071c;
					if (*(uint *)(lVar13 + 0x18) <= uVar6) goto LAB_02a10718;
					pIVar11 = SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[6].interfaceType;
					lVar13 = lVar13 + (long)(int)uVar6 * 0x58;
					iVar5 = *(int *)(lVar13 + 0x4c);
					pSVar9 = *(System_String_o **)(lVar13 + 0x40);
					iVar3 = 0;
					if (iVar5 != 0) {
						iVar3 = (aiStack_54[0] + 2) / iVar5;
					}
					iStack_48 = (aiStack_54[0] + 2) - iVar3 * iVar5;
					pSVar15 = System_Int32.ToString((int)&iStack_48);
					pSVar9 = System_String.Concat("MapShots/",pSVar9,"_",pSVar15);
					pUVar8 =  UnityEngine_Resources.Load<__Canon>(pSVar9, Method_UnityEngine_Resources_Load<Texture2D>__);
					if (pIVar11 == null) goto LAB_02a1071c;
					pUVar8 = func_0x022edd4c(pIVar11,uVar14,pUVar8);
				}
			}
			pIVar11 = SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[6].interfaceType;
			if (pIVar11 == null) goto LAB_02a1071c;
			if (*(uint *)&pIVar11.namespaze <= uVar2) goto LAB_02a10718;
			bVar4 = UnityEngine_Object.op_Inequality((&(pIVar11.byval_arg).data)[uVar14],null);
			pUVar8 = (ulong)bVar4;
			if (bVar4) {
				pIVar11 = SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[6].interfaceType;
				if (pIVar11 == null) goto LAB_02a1071c;
				if (*(uint *)&pIVar11.namespaze <= uVar2) goto LAB_02a10718;
				this = *(System_Collections_Generic_HashSet_T__o **) &SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[6].offset;
				pUVar8 = 0x0;
				if (this == null) goto LAB_02a1071c;
				bVar4 = System_Collections_Generic_HashSet<__Canon>.Add(this,(&(pIVar11.byval_arg).data)[uVar14],  Method_System_Collections_Generic_HashSet<Texture>_Add__);
				pUVar8 = (ulong)bVar4;
			}
		}
		pIVar11 = SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[6].interfaceType;
		if (pIVar11 == null) {
		LAB_02a1071c:
			ThrowNullReferenceException(pUVar8);
		}
		if (uVar2 < *(uint *)&pIVar11.namespaze) {
			return (&(pIVar11.byval_arg).data)[uVar14];
		}
		LAB_02a10718:
		ThrowIndexOutOfRangeException();
	}

	private static void .cctor()
	{
		System_Collections_Generic_HashSet_Texture__c *pSVar1;
		SunsetCourt_GameMaps_c *pSVar2;
		Il2CppClass *pIVar3;
		long lVar4;
		long *plVar5;
		System_Collections_Generic_HashSet_T__o *this;
		undefined8 uVar6;
		uint *puVar7;
		System_String_o *pSStack_c0;
		System_String_o *pSStack_b8;
		System_String_o *pSStack_b0;
		System_String_o *pSStack_a8;
		System_String_o *pSStack_a0;
		undefined8 uStack_98;
		undefined8 uStack_90;
		undefined8 uStack_88;
		undefined8 uStack_80;
		undefined8 uStack_78;
		undefined8 uStack_70;

		uStack_70 = 0;
		pSStack_a8 = 0x0;
		pSStack_b0 = 0x0;
		uStack_98 = 0;
		pSStack_a0 = 0x0;
		uStack_88 = 0;
		uStack_90 = 0;
		uStack_78 = 0;
		uStack_80 = 0;
		pSStack_b8 = 0x0;
		pSStack_c0 = 0x0;
		pIVar3 = func_0x02614ff8(string___TypeInfo,2);
		if (pIVar3 == null) {
		LAB_02a132e0:
			ThrowNullReferenceException();
		}
		if (*(int *)&pIVar3.namespaze == 0) {
		LAB_02a132dc:
			ThrowIndexOutOfRangeException();
		}
		(pIVar3.byval_arg).data = "STREETBALL";
		func_0x02614f88(&pIVar3.byval_arg);
		if (((ulong)pIVar3.namespaze & 0xfffffffe) == 0) goto LAB_02a132dc;
		*(System_String_o **)&(pIVar3.byval_arg).bits = "BASKETBALL";
		func_0x02614f88();
		SunsetCourt_GameMaps_TypeInfo.interfaceOffsets.interfaceType = pIVar3;
		func_0x02614f88(SunsetCourt_GameMaps_TypeInfo.interfaceOffsets,pIVar3);
		pIVar3 = func_0x02614ff8(SunsetCourt_GameMaps_Info___TypeInfo,0x24);
		pSStack_c0 = "BRICKYARD GYM";
		pSStack_b0 = 0x0;
		pSStack_b8 = 0x0;
		pSStack_a0 = 0x0;
		pSStack_a8 = 0x0;
		uStack_90 = 0;
		uStack_98 = 0;
		uStack_80 = 0;
		uStack_88 = 0;
		uStack_70 = 0;
		uStack_78 = 0;
		func_0x02614f88(&pSStack_c0);
		pSStack_b8 = "BRICKYARD";
		func_0x02614f88((ulong)&pSStack_c0 | 8);
		pSStack_b0 = "A BRICK WAREHOUSE TURNED INDOOR GYM";
		func_0x02614f88(&pSStack_b0);
		pSStack_a8 = "Warehouse";
		func_0x02614f88(&pSStack_a8);
		pSStack_a0 = "warehouse";
		func_0x02614f88(&pSStack_a0);
		uStack_90 = CONCAT44(uStack_90._4_4_,0x19);
		uStack_78 = CONCAT71(uStack_78._1_7_,1);
		uStack_98 = 0x500000000;
		if (pIVar3 == null) goto LAB_02a132e0;
		if (*(int *)&pIVar3.namespaze == 0) goto LAB_02a132dc;
		func_0x05c33a70(&pIVar3.byval_arg,&pSStack_c0,0x58);
		func_0x02614f88(&pIVar3.byval_arg,0);
		pSStack_c0 = "NEON SHRINE";
		uStack_70 = 0;
		uStack_78 = 0;
		uStack_80 = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		uStack_98 = 0;
		pSStack_a0 = 0x0;
		pSStack_a8 = 0x0;
		pSStack_b0 = 0x0;
		pSStack_b8 = 0x0;
		func_0x02614f88(&pSStack_c0);
		pSStack_b8 = "SHRINE";
		func_0x02614f88((ulong)&pSStack_c0 | 8);
		pSStack_b0 = "A TOKYO NIGHT COURT UNDER THE SHRINE GATE";
		func_0x02614f88(&pSStack_b0);
		pSStack_a8 = "Tokyo";
		func_0x02614f88(&pSStack_a8);
		pSStack_a0 = "tokyo";
		func_0x02614f88(&pSStack_a0);
		uStack_90 = CONCAT44(uStack_90._4_4_,0x1f);
		uStack_78 = CONCAT71(uStack_78._1_7_,1);
		uStack_98 = 0x500000005;
		if (((ulong)pIVar3.namespaze & 0xfffffffe) == 0) goto LAB_02a132dc;
		func_0x05c33a70(&pIVar3.field_0x78,&pSStack_c0,0x58);
		func_0x02614f88(&pIVar3.field_0x78,0);
		pSStack_c0 = "SKYLINE CAGE";
		uStack_70 = 0;
		uStack_78 = 0;
		uStack_80 = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		uStack_98 = 0;
		pSStack_a0 = 0x0;
		pSStack_a8 = 0x0;
		pSStack_b0 = 0x0;
		pSStack_b8 = 0x0;
		func_0x02614f88(&pSStack_c0);
		pSStack_b8 = "SKYLINE";
		func_0x02614f88((ulong)&pSStack_c0 | 8);
		pSStack_b0 = "A CAGED ROOFTOP COURT ABOVE THE CITY LIGHTS";
		func_0x02614f88(&pSStack_b0);
		pSStack_a8 = "Rooftop";
		func_0x02614f88(&pSStack_a8);
		pSStack_a0 = "rooftop";
		func_0x02614f88(&pSStack_a0);
		uStack_78 = CONCAT71(uStack_78._1_7_,1);
		uStack_90 = CONCAT44(uStack_90._4_4_,0x25);
		uStack_98 = 0x50000000a;
		if (*(uint *)&pIVar3.namespaze < 3) goto LAB_02a132dc;
		func_0x05c33a70(&pIVar3.field_0xd0,&pSStack_c0,0x58);
		func_0x02614f88(&pIVar3.field_0xd0,0);
		pSStack_c0 = "CENTER STAGE";
		uStack_70 = 0;
		uStack_78 = 0;
		uStack_80 = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		uStack_98 = 0;
		pSStack_a0 = 0x0;
		pSStack_a8 = 0x0;
		pSStack_b0 = 0x0;
		pSStack_b8 = 0x0;
		func_0x02614f88(&pSStack_c0);
		pSStack_b8 = "CENTER";
		func_0x02614f88((ulong)&pSStack_c0 | 8);
		pSStack_b0 = "A PRO ARENA UNDER THE BIG LIGHTS";
		func_0x02614f88(&pSStack_b0);
		pSStack_a8 = "Arena";
		func_0x02614f88(&pSStack_a8);
		pSStack_a0 = "arena";
		func_0x02614f88(&pSStack_a0);
		uStack_90 = CONCAT44(uStack_90._4_4_,0x2b);
		uStack_78 = CONCAT71(uStack_78._1_7_,1);
		uStack_98 = 0x50000000f;
		if (((ulong)pIVar3.namespaze & 0xfffffffc) == 0) goto LAB_02a132dc;
		func_0x05c33a70(&pIVar3.field_0x128,&pSStack_c0,0x58);
		func_0x02614f88(&pIVar3.field_0x128,0);
		pSStack_c0 = "PALM COVE";
		uStack_70 = 0;
		uStack_78 = 0;
		uStack_80 = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		uStack_98 = 0;
		pSStack_a0 = 0x0;
		pSStack_a8 = 0x0;
		pSStack_b0 = 0x0;
		pSStack_b8 = 0x0;
		func_0x02614f88(&pSStack_c0);
		pSStack_b8 = "PALM COVE";
		func_0x02614f88((ulong)&pSStack_c0 | 8);
		pSStack_b0 = "A SUNSET COURT ON A TROPICAL ISLAND";
		func_0x02614f88(&pSStack_b0);
		pSStack_a8 = "Island";
		func_0x02614f88(&pSStack_a8);
		pSStack_a0 = "island";
		func_0x02614f88(&pSStack_a0);
		uStack_78 = CONCAT71(uStack_78._1_7_,1);
		uStack_90 = CONCAT44(uStack_90._4_4_,0x31);
		uStack_98 = 0x500000014;
		if (*(uint *)&pIVar3.namespaze < 5) goto LAB_02a132dc;
		func_0x05c33a70(&pIVar3.vtable[4].method,&pSStack_c0,0x58);
		func_0x02614f88(&pIVar3.vtable[4].method,0);
		pSStack_c0 = "SUNSET PIER";
		uStack_70 = 0;
		uStack_78 = 0;
		uStack_80 = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		uStack_98 = 0;
		pSStack_a0 = 0x0;
		pSStack_a8 = 0x0;
		pSStack_b0 = 0x0;
		pSStack_b8 = 0x0;
		func_0x02614f88(&pSStack_c0);
		pSStack_b8 = "PIER";
		func_0x02614f88((ulong)&pSStack_c0 | 8);
		pSStack_b0 = "A CAGED PIER COURT OVER THE SEA AT SUNSET";
		func_0x02614f88(&pSStack_b0);
		pSStack_a8 = "Golden";
		func_0x02614f88(&pSStack_a8);
		pSStack_a0 = "golden";
		func_0x02614f88(&pSStack_a0);
		uStack_90 = CONCAT44(uStack_90._4_4_,0x3c);
		uStack_78 = CONCAT71(uStack_78._1_7_,1);
		uStack_98 = 0x500000037;
		if (*(uint *)&pIVar3.namespaze < 6) goto LAB_02a132dc;
		func_0x05c33a70(pIVar3.vtable + 10,&pSStack_c0,0x58);
		func_0x02614f88(pIVar3.vtable + 10,0);
		pSStack_c0 = "TIMBER CABIN";
		uStack_70 = 0;
		uStack_78 = 0;
		uStack_80 = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		uStack_98 = 0;
		pSStack_a0 = 0x0;
		pSStack_a8 = 0x0;
		pSStack_b0 = 0x0;
		pSStack_b8 = 0x0;
		func_0x02614f88(&pSStack_c0);
		pSStack_b8 = "CABIN";
		func_0x02614f88((ulong)&pSStack_c0 | 8);
		pSStack_b0 = "A FOREST COURT BY THE LOG CABIN";
		func_0x02614f88(&pSStack_b0);
		pSStack_a8 = "Pines";
		func_0x02614f88(&pSStack_a8);
		pSStack_a0 = "pines";
		func_0x02614f88(&pSStack_a0);
		uStack_78 = CONCAT71(uStack_78._1_7_,1);
		uStack_90 = CONCAT44(uStack_90._4_4_,0x47);
		uStack_98 = 0x500000042;
		if (*(uint *)&pIVar3.namespaze < 7) goto LAB_02a132dc;
		func_0x05c33a70(&pIVar3.vtable[0xf].method,&pSStack_c0,0x58);
		func_0x02614f88(&pIVar3.vtable[0xf].method,0);
		pSStack_c0 = "POOLSIDE ESTATE";
		uStack_70 = 0;
		uStack_78 = 0;
		uStack_80 = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		uStack_98 = 0;
		pSStack_a0 = 0x0;
		pSStack_a8 = 0x0;
		pSStack_b0 = 0x0;
		pSStack_b8 = 0x0;
		func_0x02614f88(&pSStack_c0);
		pSStack_b8 = "POOLSIDE";
		func_0x02614f88((ulong)&pSStack_c0 | 8);
		pSStack_b0 = "A PRIVATE COURT BY THE MANSION AND THE POOL";
		func_0x02614f88(&pSStack_b0);
		pSStack_a8 = "Backyard";
		func_0x02614f88(&pSStack_a8);
		pSStack_a0 = "backyard";
		func_0x02614f88(&pSStack_a0);
		uStack_90 = CONCAT44(uStack_90._4_4_,0x52);
		uStack_78 = CONCAT71(uStack_78._1_7_,1);
		uStack_98 = 0x50000004d;
		if (((ulong)pIVar3.namespaze & 0xfffffff8) == 0) goto LAB_02a132dc;
		func_0x05c33a70(pIVar3.vtable + 0x15,&pSStack_c0,0x58);
		func_0x02614f88(pIVar3.vtable + 0x15,0);
		pSStack_c0 = "SUNKEN PALACE";
		uStack_70 = 0;
		uStack_78 = 0;
		uStack_80 = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		uStack_98 = 0;
		pSStack_a0 = 0x0;
		pSStack_a8 = 0x0;
		pSStack_b0 = 0x0;
		pSStack_b8 = 0x0;
		func_0x02614f88(&pSStack_c0);
		pSStack_b8 = "PALACE";
		func_0x02614f88((ulong)&pSStack_c0 | 8);
		pSStack_b0 = "ATLANTIS: A PALACE COURT ON THE SEA FLOOR";
		func_0x02614f88(&pSStack_b0);
		pSStack_a8 = "Atlantis";
		func_0x02614f88(&pSStack_a8);
		pSStack_a0 = "atlantis";
		func_0x02614f88(&pSStack_a0);
		uStack_78 = CONCAT71(uStack_78._1_7_,1);
		uStack_90 = CONCAT44(uStack_90._4_4_,0x5d);
		uStack_98 = 0x500000058;
		if (*(uint *)&pIVar3.namespaze < 9) goto LAB_02a132dc;
		func_0x05c33a70(&pIVar3.vtable[0x1a].method,&pSStack_c0,0x58);
		func_0x02614f88(&pIVar3.vtable[0x1a].method,0);
		pSStack_c0 = "JUNGLE FALLS";
		uStack_70 = 0;
		uStack_78 = 0;
		uStack_80 = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		uStack_98 = 0;
		pSStack_a0 = 0x0;
		pSStack_a8 = 0x0;
		pSStack_b0 = 0x0;
		pSStack_b8 = 0x0;
		func_0x02614f88(&pSStack_c0);
		pSStack_b8 = "FALLS";
		func_0x02614f88((ulong)&pSStack_c0 | 8);
		pSStack_b0 = "A NIGHT COURT BY THE JUNGLE WATERFALL";
		func_0x02614f88(&pSStack_b0);
		pSStack_a8 = "Jungle";
		func_0x02614f88(&pSStack_a8);
		pSStack_a0 = "jungle";
		func_0x02614f88(&pSStack_a0);
		uStack_90 = CONCAT44(uStack_90._4_4_,0x68);
		uStack_78 = CONCAT71(uStack_78._1_7_,1);
		uStack_98 = 0x500000063;
		if (*(uint *)&pIVar3.namespaze < 10) goto LAB_02a132dc;
		func_0x05c33a70(pIVar3 + 1,&pSStack_c0,0x58);
		func_0x02614f88(pIVar3 + 1,0);
		pSStack_c0 = "PHARAOH'S TEMPLE";
		uStack_70 = 0;
		uStack_78 = 0;
		uStack_80 = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		uStack_98 = 0;
		pSStack_a0 = 0x0;
		pSStack_a8 = 0x0;
		pSStack_b0 = 0x0;
		pSStack_b8 = 0x0;
		func_0x02614f88(&pSStack_c0);
		pSStack_b8 = "TEMPLE";
		func_0x02614f88((ulong)&pSStack_c0 | 8);
		pSStack_b0 = "A TEMPLE COURT BY THE PYRAMIDS AT SUNSET";
		func_0x02614f88(&pSStack_b0);
		pSStack_a8 = "Ruins";
		func_0x02614f88(&pSStack_a8);
		pSStack_a0 = "ruins";
		func_0x02614f88(&pSStack_a0);
		uStack_78 = CONCAT71(uStack_78._1_7_,1);
		uStack_90 = CONCAT44(uStack_90._4_4_,0x73);
		uStack_98 = 0x50000006e;
		if (*(uint *)&pIVar3.namespaze < 0xb) goto LAB_02a132dc;
		func_0x05c33a70(&pIVar3[1].field_0x58,&pSStack_c0,0x58);
		func_0x02614f88(&pIVar3[1].field_0x58,0);
		pSStack_c0 = "CRYSTAL CAVERN";
		uStack_70 = 0;
		uStack_78 = 0;
		uStack_80 = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		uStack_98 = 0;
		pSStack_a0 = 0x0;
		pSStack_a8 = 0x0;
		pSStack_b0 = 0x0;
		pSStack_b8 = 0x0;
		func_0x02614f88(&pSStack_c0);
		pSStack_b8 = "CAVERN";
		func_0x02614f88((ulong)&pSStack_c0 | 8);
		pSStack_b0 = "A GLOWING COURT DEEP UNDERGROUND";
		func_0x02614f88(&pSStack_b0);
		pSStack_a8 = "Crystal";
		func_0x02614f88(&pSStack_a8);
		pSStack_a0 = "crystal";
		func_0x02614f88(&pSStack_a0);
		uStack_90 = CONCAT44(uStack_90._4_4_,0x7e);
		uStack_78 = CONCAT71(uStack_78._1_7_,1);
		uStack_98 = 0x500000079;
		if (*(uint *)&pIVar3.namespaze < 0xc) goto LAB_02a132dc;
		func_0x05c33a70(&pIVar3[1].typeHierarchy,&pSStack_c0,0x58);
		func_0x02614f88(&pIVar3[1].typeHierarchy,0);
		pSStack_c0 = "MOONLIT CASTLE";
		uStack_70 = 0;
		uStack_78 = 0;
		uStack_80 = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		uStack_98 = 0;
		pSStack_a0 = 0x0;
		pSStack_a8 = 0x0;
		pSStack_b0 = 0x0;
		pSStack_b8 = 0x0;
		func_0x02614f88(&pSStack_c0);
		pSStack_b8 = "CASTLE";
		func_0x02614f88((ulong)&pSStack_c0 | 8);
		pSStack_b0 = "A ROYAL COURT BELOW THE CASTLE WALLS BY MOONLIGHT";
		func_0x02614f88(&pSStack_b0);
		pSStack_a8 = "Castle";
		func_0x02614f88(&pSStack_a8);
		pSStack_a0 = "castle";
		func_0x02614f88(&pSStack_a0);
		uStack_78 = CONCAT71(uStack_78._1_7_,1);
		uStack_90 = CONCAT44(uStack_90._4_4_,0x89);
		uStack_98 = 0x500000084;
		if (*(uint *)&pIVar3.namespaze < 0xd) goto LAB_02a132dc;
		func_0x05c33a70(&pIVar3[1].field_0x108,&pSStack_c0,0x58);
		func_0x02614f88(&pIVar3[1].field_0x108,0);
		pSStack_c0 = "OUTLAW CANYON";
		uStack_70 = 0;
		uStack_78 = 0;
		uStack_80 = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		uStack_98 = 0;
		pSStack_a0 = 0x0;
		pSStack_a8 = 0x0;
		pSStack_b0 = 0x0;
		pSStack_b8 = 0x0;
		func_0x02614f88(&pSStack_c0);
		pSStack_b8 = "CANYON";
		func_0x02614f88((ulong)&pSStack_c0 | 8);
		pSStack_b0 = "A DUSTY COURT IN A WILD WEST TOWN BELOW THE MESAS";
		func_0x02614f88(&pSStack_b0);
		pSStack_a8 = "Ghost";
		func_0x02614f88(&pSStack_a8);
		pSStack_a0 = "ghost";
		func_0x02614f88(&pSStack_a0);
		uStack_90 = CONCAT44(uStack_90._4_4_,0x94);
		uStack_78 = CONCAT71(uStack_78._1_7_,1);
		uStack_98 = 0x50000008f;
		if (*(uint *)&pIVar3.namespaze < 0xe) goto LAB_02a132dc;
		func_0x05c33a70(&pIVar3[1].vtable[2].method,&pSStack_c0,0x58);
		func_0x02614f88(&pIVar3[1].vtable[2].method,0);
		pSStack_c0 = "GLASS RIDGE";
		uStack_70 = 0;
		uStack_78 = 0;
		uStack_80 = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		uStack_98 = 0;
		pSStack_a0 = 0x0;
		pSStack_a8 = 0x0;
		pSStack_b0 = 0x0;
		pSStack_b8 = 0x0;
		func_0x02614f88(&pSStack_c0);
		pSStack_b8 = "RIDGE";
		func_0x02614f88((ulong)&pSStack_c0 | 8);
		pSStack_b0 = "A GLASS PAVILION HIGH IN THE MOUNTAINS";
		func_0x02614f88(&pSStack_b0);
		pSStack_a8 = "Pavilion";
		func_0x02614f88(&pSStack_a8);
		pSStack_a0 = "pavilion";
		func_0x02614f88(&pSStack_a0);
		uStack_90 = CONCAT44(uStack_90._4_4_,0x9f);
		uStack_78 = CONCAT62(uStack_78._2_6_,0x101);
		uStack_98 = 0x50000009a;
		if (*(uint *)&pIVar3.namespaze < 0xf) goto LAB_02a132dc;
		func_0x05c33a70(pIVar3[1].vtable + 8,&pSStack_c0,0x58);
		func_0x02614f88(pIVar3[1].vtable + 8,0);
		pSStack_c0 = "OLD SCHOOL GYM";
		uStack_70 = 0;
		uStack_78 = 0;
		uStack_80 = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		uStack_98 = 0;
		pSStack_a0 = 0x0;
		pSStack_a8 = 0x0;
		pSStack_b0 = 0x0;
		pSStack_b8 = 0x0;
		func_0x02614f88(&pSStack_c0);
		pSStack_b8 = "OLD SCHOOL";
		func_0x02614f88((ulong)&pSStack_c0 | 8);
		pSStack_b0 = "A CLASSIC SCHOOL GYM WITH WOOD BLEACHERS AND BANNERS";
		func_0x02614f88(&pSStack_b0);
		pSStack_a8 = "SchoolGym";
		func_0x02614f88(&pSStack_a8);
		pSStack_a0 = "schoolgym";
		func_0x02614f88(&pSStack_a0);
		uStack_78 = CONCAT62(uStack_78._2_6_,0x101);
		uStack_90 = CONCAT44(uStack_90._4_4_,0xaa);
		uStack_98 = 0x5000000a5;
		if (((ulong)pIVar3.namespaze & 0xfffffff0) == 0) goto LAB_02a132dc;
		func_0x05c33a70(&pIVar3[1].vtable[0xd].method,&pSStack_c0,0x58);
		func_0x02614f88(&pIVar3[1].vtable[0xd].method,0);
		pSStack_c0 = "SKY PENTHOUSE";
		uStack_70 = 0;
		uStack_78 = 0;
		uStack_80 = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		uStack_98 = 0;
		pSStack_a0 = 0x0;
		pSStack_a8 = 0x0;
		pSStack_b0 = 0x0;
		pSStack_b8 = 0x0;
		func_0x02614f88(&pSStack_c0);
		pSStack_b8 = "PENTHOUSE";
		func_0x02614f88((ulong)&pSStack_c0 | 8);
		pSStack_b0 = "A GLASS PENTHOUSE COURT HIGH OVER THE CITY AT NIGHT";
		func_0x02614f88(&pSStack_b0);
		pSStack_a8 = "Penthouse";
		func_0x02614f88(&pSStack_a8);
		pSStack_a0 = "penthouse";
		func_0x02614f88(&pSStack_a0);
		uStack_90 = CONCAT44(uStack_90._4_4_,0xb5);
		uStack_78 = CONCAT62(uStack_78._2_6_,0x101);
		uStack_98 = 0x5000000b0;
		if (*(uint *)&pIVar3.namespaze < 0x11) goto LAB_02a132dc;
		func_0x05c33a70(pIVar3[1].vtable + 0x13,&pSStack_c0,0x58);
		func_0x02614f88(pIVar3[1].vtable + 0x13,0);
		pSStack_c0 = "NEON ARCADE";
		uStack_70 = 0;
		uStack_78 = 0;
		uStack_80 = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		uStack_98 = 0;
		pSStack_a0 = 0x0;
		pSStack_a8 = 0x0;
		pSStack_b0 = 0x0;
		pSStack_b8 = 0x0;
		func_0x02614f88(&pSStack_c0);
		pSStack_b8 = "ARCADE";
		func_0x02614f88((ulong)&pSStack_c0 | 8);
		pSStack_b0 = "A NEON ARCADE COURT WITH RETRO CABINETS";
		func_0x02614f88(&pSStack_b0);
		pSStack_a8 = "Arcade";
		func_0x02614f88(&pSStack_a8);
		pSStack_a0 = "arcade";
		func_0x02614f88(&pSStack_a0);
		uStack_78 = CONCAT62(uStack_78._2_6_,0x101);
		uStack_90 = CONCAT44(uStack_90._4_4_,0xc0);
		uStack_98 = 0x5000000bb;
		if (*(uint *)&pIVar3.namespaze < 0x12) goto LAB_02a132dc;
		func_0x05c33a70(&pIVar3[1].vtable[0x18].method,&pSStack_c0,0x58);
		func_0x02614f88(&pIVar3[1].vtable[0x18].method,0);
		pSStack_c0 = "THE BUNKER";
		uStack_70 = 0;
		uStack_78 = 0;
		uStack_80 = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		uStack_98 = 0;
		pSStack_a0 = 0x0;
		pSStack_a8 = 0x0;
		pSStack_b0 = 0x0;
		pSStack_b8 = 0x0;
		func_0x02614f88(&pSStack_c0);
		pSStack_b8 = "BUNKER";
		func_0x02614f88((ulong)&pSStack_c0 | 8);
		pSStack_b0 = "A CONCRETE COURT TWO LEVELS UNDERGROUND";
		func_0x02614f88(&pSStack_b0);
		pSStack_a8 = "Bunker";
		func_0x02614f88(&pSStack_a8);
		pSStack_a0 = "bunker";
		func_0x02614f88(&pSStack_a0);
		uStack_90 = CONCAT44(uStack_90._4_4_,0xcb);
		uStack_78 = CONCAT62(uStack_78._2_6_,0x101);
		uStack_98 = 0x5000000c6;
		if (*(uint *)&pIVar3.namespaze < 0x13) goto LAB_02a132dc;
		func_0x05c33a70(pIVar3[1].vtable + 0x1e,&pSStack_c0,0x58);
		func_0x02614f88(pIVar3[1].vtable + 0x1e,0);
		pSStack_c0 = "TREEHOUSE";
		uStack_70 = 0;
		uStack_78 = 0;
		uStack_80 = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		uStack_98 = 0;
		pSStack_a0 = 0x0;
		pSStack_a8 = 0x0;
		pSStack_b0 = 0x0;
		pSStack_b8 = 0x0;
		func_0x02614f88(&pSStack_c0);
		pSStack_b8 = "TREEHOUSE";
		func_0x02614f88((ulong)&pSStack_c0 | 8);
		pSStack_b0 = "A LOG TREEHOUSE COURT UP IN THE FOREST";
		func_0x02614f88(&pSStack_b0);
		pSStack_a8 = "Treehouse";
		func_0x02614f88(&pSStack_a8);
		pSStack_a0 = "treehouse";
		func_0x02614f88(&pSStack_a0);
		uStack_78 = CONCAT62(uStack_78._2_6_,0x101);
		uStack_90 = CONCAT44(uStack_90._4_4_,0xd6);
		uStack_98 = 0x5000000d1;
		if (*(uint *)&pIVar3.namespaze < 0x14) goto LAB_02a132dc;
		func_0x05c33a70(&pIVar3[2].this_arg.bits,&pSStack_c0,0x58);
		func_0x02614f88(&pIVar3[2].this_arg.bits,0);
		pSStack_c0 = "ORBIT STATION";
		uStack_70 = 0;
		uStack_78 = 0;
		uStack_80 = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		uStack_98 = 0;
		pSStack_a0 = 0x0;
		pSStack_a8 = 0x0;
		pSStack_b0 = 0x0;
		pSStack_b8 = 0x0;
		func_0x02614f88(&pSStack_c0);
		pSStack_b8 = "ORBIT";
		func_0x02614f88((ulong)&pSStack_c0 | 8);
		pSStack_b0 = "A SPACE STATION COURT ABOVE THE EARTH";
		func_0x02614f88(&pSStack_b0);
		pSStack_a8 = "Orbit";
		func_0x02614f88(&pSStack_a8);
		pSStack_a0 = "orbit";
		func_0x02614f88(&pSStack_a0);
		uStack_90 = CONCAT44(uStack_90._4_4_,0xe1);
		uStack_78 = CONCAT62(uStack_78._2_6_,0x101);
		uStack_98 = 0x5000000dc;
		if (*(uint *)&pIVar3.namespaze < 0x15) goto LAB_02a132dc;
		func_0x05c33a70(&pIVar3[2].field_0x90,&pSStack_c0,0x58);
		func_0x02614f88(&pIVar3[2].field_0x90,0);
		pSStack_c0 = "GREENHOUSE";
		uStack_70 = 0;
		uStack_78 = 0;
		uStack_80 = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		uStack_98 = 0;
		pSStack_a0 = 0x0;
		pSStack_a8 = 0x0;
		pSStack_b0 = 0x0;
		pSStack_b8 = 0x0;
		func_0x02614f88(&pSStack_c0);
		pSStack_b8 = "GREENHOUSE";
		func_0x02614f88((ulong)&pSStack_c0 | 8);
		pSStack_b0 = "A GLASS GREENHOUSE COURT FULL OF PLANTS";
		func_0x02614f88(&pSStack_b0);
		pSStack_a8 = "Greenhouse";
		func_0x02614f88(&pSStack_a8);
		pSStack_a0 = "greenhouse";
		func_0x02614f88(&pSStack_a0);
		uStack_78 = CONCAT62(uStack_78._2_6_,0x101);
		uStack_90 = CONCAT44(uStack_90._4_4_,0xec);
		uStack_98 = 0x5000000e7;
		if (*(uint *)&pIVar3.namespaze < 0x16) goto LAB_02a132dc;
		func_0x05c33a70(&pIVar3[2].field_0xe8,&pSStack_c0,0x58);
		func_0x02614f88(&pIVar3[2].field_0xe8,0);
		pSStack_c0 = "THE BLOCK";
		uStack_70 = 0;
		uStack_78 = 0;
		uStack_80 = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		uStack_98 = 0;
		pSStack_a0 = 0x0;
		pSStack_a8 = 0x0;
		pSStack_b0 = 0x0;
		pSStack_b8 = 0x0;
		func_0x02614f88(&pSStack_c0);
		pSStack_b8 = "BLOCK";
		func_0x02614f88((ulong)&pSStack_c0 | 8);
		pSStack_b0 = "A FENCED STREET COURT BETWEEN THE BRICK APARTMENT BLOCKS";
		func_0x02614f88(&pSStack_b0);
		pSStack_a8 = "Block";
		func_0x02614f88(&pSStack_a8);
		pSStack_a0 = "block";
		func_0x02614f88(&pSStack_a0);
		uStack_90 = CONCAT44(uStack_90._4_4_,0xf7);
		uStack_78 = CONCAT71(uStack_78._1_7_,1);
		uStack_98 = 0x5000000f2;
		if (*(uint *)&pIVar3.namespaze < 0x17) goto LAB_02a132dc;
		func_0x05c33a70(&pIVar3[2].vtable[0].method,&pSStack_c0,0x58);
		func_0x02614f88(&pIVar3[2].vtable[0].method,0);
		pSStack_c0 = "EASTSIDE REC";
		uStack_70 = 0;
		uStack_78 = 0;
		uStack_80 = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		uStack_98 = 0;
		pSStack_a0 = 0x0;
		pSStack_a8 = 0x0;
		pSStack_b0 = 0x0;
		pSStack_b8 = 0x0;
		func_0x02614f88(&pSStack_c0);
		pSStack_b8 = "REC";
		func_0x02614f88((ulong)&pSStack_c0 | 8);
		pSStack_b0 = "A NEIGHBORHOOD REC CENTER GYM WITH WOOD BLEACHERS";
		func_0x02614f88(&pSStack_b0);
		pSStack_a8 = "Rec";
		func_0x02614f88(&pSStack_a8);
		pSStack_a0 = "rec";
		func_0x02614f88(&pSStack_a0);
		uStack_78 = CONCAT44(1,(undefined4)uStack_78);
		uStack_90 = CONCAT44(uStack_90._4_4_,0x102);
		uStack_98 = 0x5000000fd;
		if (*(uint *)&pIVar3.namespaze < 0x18) goto LAB_02a132dc;
		func_0x05c33a70(pIVar3[2].vtable + 6,&pSStack_c0,0x58);
		func_0x02614f88(pIVar3[2].vtable + 6,0);
		pSStack_c0 = "BRICK ROW";
		uStack_70 = 0;
		uStack_78 = 0;
		uStack_80 = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		uStack_98 = 0;
		pSStack_a0 = 0x0;
		pSStack_a8 = 0x0;
		pSStack_b0 = 0x0;
		pSStack_b8 = 0x0;
		func_0x02614f88(&pSStack_c0);
		pSStack_b8 = "BRICK ROW";
		func_0x02614f88((ulong)&pSStack_c0 | 8);
		pSStack_b0 = "A ROWHOUSE BLOCK COURT UNDER THE PHONE WIRES";
		func_0x02614f88(&pSStack_b0);
		pSStack_a8 = "BrickRow";
		func_0x02614f88(&pSStack_a8);
		pSStack_a0 = "brickrow";
		func_0x02614f88(&pSStack_a0);
		uStack_90 = CONCAT44(uStack_90._4_4_,0x10d);
		uStack_98 = 0x500000108;
		if (*(uint *)&pIVar3.namespaze < 0x19) goto LAB_02a132dc;
		func_0x05c33a70(&pIVar3[2].vtable[0xb].method,&pSStack_c0,0x58);
		func_0x02614f88(&pIVar3[2].vtable[0xb].method,0);
		pSStack_c0 = "SKY DECK";
		uStack_70 = 0;
		uStack_78 = 0;
		uStack_80 = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		uStack_98 = 0;
		pSStack_a0 = 0x0;
		pSStack_a8 = 0x0;
		pSStack_b0 = 0x0;
		pSStack_b8 = 0x0;
		func_0x02614f88(&pSStack_c0);
		pSStack_b8 = "SKY DECK";
		func_0x02614f88((ulong)&pSStack_c0 | 8);
		pSStack_b0 = "A CAGED COURT ON A ROOF HIGH OVER THE CITY";
		func_0x02614f88(&pSStack_b0);
		pSStack_a8 = "SkyDeck";
		func_0x02614f88(&pSStack_a8);
		pSStack_a0 = "skydeck";
		func_0x02614f88(&pSStack_a0);
		uStack_90 = CONCAT44(uStack_90._4_4_,0x118);
		uStack_98 = 0x500000113;
		if (*(uint *)&pIVar3.namespaze < 0x1a) goto LAB_02a132dc;
		func_0x05c33a70(pIVar3[2].vtable + 0x11,&pSStack_c0,0x58);
		func_0x02614f88(pIVar3[2].vtable + 0x11,0);
		pSStack_c0 = "THE PIT";
		uStack_70 = 0;
		uStack_78 = 0;
		uStack_80 = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		uStack_98 = 0;
		pSStack_a0 = 0x0;
		pSStack_a8 = 0x0;
		pSStack_b0 = 0x0;
		pSStack_b8 = 0x0;
		func_0x02614f88(&pSStack_c0);
		pSStack_b8 = "PIT";
		func_0x02614f88((ulong)&pSStack_c0 | 8);
		pSStack_b0 = "A SUNKEN NIGHT COURT UNDER THE ELEVATED TRAIN";
		func_0x02614f88(&pSStack_b0);
		pSStack_a8 = "Pit";
		func_0x02614f88(&pSStack_a8);
		pSStack_a0 = "pit";
		func_0x02614f88(&pSStack_a0);
		uStack_90 = CONCAT44(uStack_90._4_4_,0x123);
		uStack_98 = 0x50000011e;
		if (*(uint *)&pIVar3.namespaze < 0x1b) goto LAB_02a132dc;
		func_0x05c33a70(&pIVar3[2].vtable[0x16].method,&pSStack_c0,0x58);
		func_0x02614f88(&pIVar3[2].vtable[0x16].method,0);
		pSStack_c0 = "THE PEN";
		uStack_70 = 0;
		uStack_78 = 0;
		uStack_80 = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		uStack_98 = 0;
		pSStack_a0 = 0x0;
		pSStack_a8 = 0x0;
		pSStack_b0 = 0x0;
		pSStack_b8 = 0x0;
		func_0x02614f88(&pSStack_c0);
		pSStack_b8 = "PEN";
		func_0x02614f88((ulong)&pSStack_c0 | 8);
		pSStack_b0 = "A TALL CAGE COURT ON A BUSY AVENUE";
		func_0x02614f88(&pSStack_b0);
		pSStack_a8 = "Pen";
		func_0x02614f88(&pSStack_a8);
		pSStack_a0 = "pen";
		func_0x02614f88(&pSStack_a0);
		uStack_90 = CONCAT44(uStack_90._4_4_,0x12e);
		uStack_98 = 0x500000129;
		if (*(uint *)&pIVar3.namespaze < 0x1c) goto LAB_02a132dc;
		func_0x05c33a70(pIVar3[2].vtable + 0x1c,&pSStack_c0,0x58);
		func_0x02614f88(pIVar3[2].vtable + 0x1c,0);
		pSStack_c0 = "HILLCREST PARK";
		uStack_70 = 0;
		uStack_78 = 0;
		uStack_80 = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		uStack_98 = 0;
		pSStack_a0 = 0x0;
		pSStack_a8 = 0x0;
		pSStack_b0 = 0x0;
		pSStack_b8 = 0x0;
		func_0x02614f88(&pSStack_c0);
		pSStack_b8 = "HILLCREST";
		func_0x02614f88((ulong)&pSStack_c0 | 8);
		pSStack_b0 = "A NEIGHBORHOOD PARK COURT UNDER THE BIG OAKS";
		func_0x02614f88(&pSStack_b0);
		pSStack_a8 = "Hillcrest";
		func_0x02614f88(&pSStack_a8);
		pSStack_a0 = "hillcrest";
		func_0x02614f88(&pSStack_a0);
		uStack_90 = CONCAT44(uStack_90._4_4_,0x139);
		uStack_98 = 0x500000134;
		if (*(uint *)&pIVar3.namespaze < 0x1d) goto LAB_02a132dc;
		func_0x05c33a70(&pIVar3[3].namespaze,&pSStack_c0,0x58);
		func_0x02614f88(&pIVar3[3].namespaze,0);
		pSStack_c0 = "LAKESHORE";
		uStack_70 = 0;
		uStack_78 = 0;
		uStack_80 = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		uStack_98 = 0;
		pSStack_a0 = 0x0;
		pSStack_a8 = 0x0;
		pSStack_b0 = 0x0;
		pSStack_b8 = 0x0;
		func_0x02614f88(&pSStack_c0);
		pSStack_b8 = "LAKESHORE";
		func_0x02614f88((ulong)&pSStack_c0 | 8);
		pSStack_b0 = "A LAKEFRONT COURT BY THE BEACH HOUSE";
		func_0x02614f88(&pSStack_b0);
		pSStack_a8 = "Lakeshore";
		func_0x02614f88(&pSStack_a8);
		pSStack_a0 = "lakeshore";
		func_0x02614f88(&pSStack_a0);
		uStack_78 = CONCAT44(1,(undefined4)uStack_78);
		uStack_90 = CONCAT44(uStack_90._4_4_,0x144);
		uStack_98 = 0x50000013f;
		if (*(uint *)&pIVar3.namespaze < 0x1e) goto LAB_02a132dc;
		func_0x05c33a70(&pIVar3[3].field_0x70,&pSStack_c0,0x58);
		func_0x02614f88(&pIVar3[3].field_0x70,0);
		pSStack_c0 = "CEDAR LAKE";
		uStack_70 = 0;
		uStack_78 = 0;
		uStack_80 = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		uStack_98 = 0;
		pSStack_a0 = 0x0;
		pSStack_a8 = 0x0;
		pSStack_b0 = 0x0;
		pSStack_b8 = 0x0;
		func_0x02614f88(&pSStack_c0);
		pSStack_b8 = "CEDAR";
		func_0x02614f88((ulong)&pSStack_c0 | 8);
		pSStack_b0 = "AN EVERGREEN PARK COURT BY THE LAKE AND THE MOUNTAINS";
		func_0x02614f88(&pSStack_b0);
		pSStack_a8 = "CedarLake";
		func_0x02614f88(&pSStack_a8);
		pSStack_a0 = "cedarlake";
		func_0x02614f88(&pSStack_a0);
		uStack_90 = CONCAT44(uStack_90._4_4_,0x14f);
		uStack_98 = 0x50000014a;
		if (*(uint *)&pIVar3.namespaze < 0x1f) goto LAB_02a132dc;
		func_0x05c33a70(&pIVar3[3].field_0xc8,&pSStack_c0,0x58);
		func_0x02614f88(&pIVar3[3].field_0xc8,0);
		pSStack_c0 = "MISSION HALL";
		uStack_70 = 0;
		uStack_78 = 0;
		uStack_80 = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		uStack_98 = 0;
		pSStack_a0 = 0x0;
		pSStack_a8 = 0x0;
		pSStack_b0 = 0x0;
		pSStack_b8 = 0x0;
		func_0x02614f88(&pSStack_c0);
		pSStack_b8 = "MISSION";
		func_0x02614f88((ulong)&pSStack_c0 | 8);
		pSStack_b0 = "A SUNNY CAMPUS COURT BY THE OLD BELL TOWER";
		func_0x02614f88(&pSStack_b0);
		pSStack_a8 = "Mission";
		func_0x02614f88(&pSStack_a8);
		pSStack_a0 = "mission";
		func_0x02614f88(&pSStack_a0);
		uStack_78 = CONCAT44(1,(undefined4)uStack_78);
		uStack_90 = CONCAT44(uStack_90._4_4_,0x15a);
		uStack_98 = 0x500000155;
		if (((ulong)pIVar3.namespaze & 0xffffffe0) == 0) goto LAB_02a132dc;
		func_0x05c33a70(&pIVar3[3].field_0x120,&pSStack_c0,0x58);
		func_0x02614f88(&pIVar3[3].field_0x120,0);
		pSStack_c0 = "KINGS COURT";
		uStack_70 = 0;
		uStack_78 = 0;
		uStack_80 = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		uStack_98 = 0;
		pSStack_a0 = 0x0;
		pSStack_a8 = 0x0;
		pSStack_b0 = 0x0;
		pSStack_b8 = 0x0;
		func_0x02614f88(&pSStack_c0);
		pSStack_b8 = "KINGS";
		func_0x02614f88((ulong)&pSStack_c0 | 8);
		pSStack_b0 = "THE BIG NIGHT COURT BETWEEN THE TOWERS, BLEACHERS PACKED BOTH SIDES";
		func_0x02614f88(&pSStack_b0);
		pSStack_a8 = "Kings";
		func_0x02614f88(&pSStack_a8);
		pSStack_a0 = "kings";
		func_0x02614f88(&pSStack_a0);
		uStack_78 = CONCAT44(1,(undefined4)uStack_78);
		uStack_90 = CONCAT44(uStack_90._4_4_,0x165);
		uStack_98 = 0x500000160;
		if (*(uint *)&pIVar3.namespaze < 0x21) goto LAB_02a132dc;
		func_0x05c33a70(pIVar3[3].vtable + 4,&pSStack_c0,0x58);
		func_0x02614f88(pIVar3[3].vtable + 4,0);
		pSStack_c0 = "KINGS COURT '78";
		uStack_70 = 0;
		uStack_78 = 0;
		uStack_80 = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		uStack_98 = 0;
		pSStack_a0 = 0x0;
		pSStack_a8 = 0x0;
		pSStack_b0 = 0x0;
		pSStack_b8 = 0x0;
		func_0x02614f88(&pSStack_c0);
		pSStack_b8 = "KINGS '78";
		func_0x02614f88((ulong)&pSStack_c0 | 8);
		pSStack_b0 = "THE SAME COURT ON A SUMMER DAY IN 1978";
		func_0x02614f88(&pSStack_b0);
		pSStack_a8 = "Kings78";
		func_0x02614f88(&pSStack_a8);
		pSStack_a0 = "kings78";
		func_0x02614f88(&pSStack_a0);
		uStack_90 = CONCAT44(uStack_90._4_4_,0x170);
		uStack_98 = 0x50000016b;
		if (*(uint *)&pIVar3.namespaze < 0x22) goto LAB_02a132dc;
		func_0x05c33a70(&pIVar3[3].vtable[9].method,&pSStack_c0,0x58);
		func_0x02614f88(&pIVar3[3].vtable[9].method,0);
		pSStack_c0 = "BIG HOOPS";
		uStack_70 = 0;
		uStack_78 = 0;
		uStack_80 = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		uStack_98 = 0;
		pSStack_a0 = 0x0;
		pSStack_a8 = 0x0;
		pSStack_b0 = 0x0;
		pSStack_b8 = 0x0;
		func_0x02614f88(&pSStack_c0);
		pSStack_b8 = "BIG HOOPS";
		func_0x02614f88((ulong)&pSStack_c0 | 8);
		pSStack_b0 = "BIGGER HOOPS AND RIMS: 1V1, 2V2 AND 3V3";
		func_0x02614f88(&pSStack_b0);
		pSStack_a8 = "HoopTest";
		func_0x02614f88(&pSStack_a8);
		pSStack_a0 = "hooptest";
		func_0x02614f88(&pSStack_a0);
		uStack_90 = CONCAT44(uStack_90._4_4_,0x17b);
		uStack_70 = CONCAT71(uStack_70._1_7_,1);
		uStack_98 = 0x500000176;
		if (*(uint *)&pIVar3.namespaze < 0x23) goto LAB_02a132dc;
		func_0x05c33a70(pIVar3[3].vtable + 0xf,&pSStack_c0,0x58);
		func_0x02614f88(pIVar3[3].vtable + 0xf,0);
		pSStack_c0 = "THE YARD";
		uStack_70 = 0;
		uStack_78 = 0;
		uStack_80 = 0;
		uStack_88 = 0;
		uStack_90 = 0;
		uStack_98 = 0;
		pSStack_a0 = 0x0;
		pSStack_a8 = 0x0;
		pSStack_b0 = 0x0;
		pSStack_b8 = 0x0;
		func_0x02614f88(&pSStack_c0);
		pSStack_b8 = "YARD";
		func_0x02614f88((ulong)&pSStack_c0 | 8);
		pSStack_b0 = "A PRISON REC COURT BETWEEN THE CELLBLOCKS AND WATCHTOWERS";
		func_0x02614f88(&pSStack_b0);
		pSStack_a8 = "Yard";
		func_0x02614f88(&pSStack_a8);
		pSStack_a0 = "yard";
		func_0x02614f88(&pSStack_a0);
		uStack_90 = CONCAT44(uStack_90._4_4_,0x186);
		uStack_98 = 0x500000181;
		if (*(uint *)&pIVar3.namespaze < 0x24) goto LAB_02a132dc;
		func_0x05c33a70(&pIVar3[3].vtable[0x14].method,&pSStack_c0,0x58);
		func_0x02614f88(&pIVar3[3].vtable[0x14].method,0);
		pSVar2 = SunsetCourt_GameMaps_TypeInfo;
		SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[1].interfaceType = pIVar3;
		func_0x02614f88(pSVar2.interfaceOffsets + 1,pIVar3);
		pSVar2 = SunsetCourt_GameMaps_TypeInfo;
		*(Il2CppClass **)&SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[1].offset = SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[1].interfaceType;
		func_0x02614f88(&pSVar2.interfaceOffsets[1].offset);
		pIVar3 = func_0x02614ff8(string___TypeInfo,5);
		if (pIVar3 == null) goto LAB_02a132e0;
		if (*(int *)&pIVar3.namespaze == 0) goto LAB_02a132dc;
		(pIVar3.byval_arg).data = "FREE PLAY";
		func_0x02614f88(&pIVar3.byval_arg);
		if (((ulong)pIVar3.namespaze & 0xfffffffe) == 0) goto LAB_02a132dc;
		puVar7 = &(pIVar3.byval_arg).bits;
		*(System_String_o **)puVar7 = "1V1";
		func_0x02614f88(puVar7);
		if (*(uint *)&pIVar3.namespaze < 3) goto LAB_02a132dc;
		(pIVar3.this_arg).data = "2V2";
		func_0x02614f88(&pIVar3.this_arg);
		if (((ulong)pIVar3.namespaze & 0xfffffffc) == 0) goto LAB_02a132dc;
		puVar7 = &(pIVar3.this_arg).bits;
		*(System_String_o **)puVar7 = "3V3";
		func_0x02614f88(puVar7);
		if (*(uint *)&pIVar3.namespaze < 5) goto LAB_02a132dc;
		pIVar3.element_class = "4V4";
		func_0x02614f88();
		pSVar2 = SunsetCourt_GameMaps_TypeInfo;
		SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[2].interfaceType = pIVar3;
		func_0x02614f88(pSVar2.interfaceOffsets + 2,pIVar3);
		lVar4 = func_0x02614ff8(string___TypeInfo,5);
		if (lVar4 == 0) goto LAB_02a132e0;
		if (*(int *)(lVar4 + 0x18) == 0) goto LAB_02a132dc;
		*(undefined8 *)(lVar4 + 0x20) = "FREE";
		func_0x02614f88((undefined8 *)(lVar4 + 0x20));
		if ((*(uint *)(lVar4 + 0x18) & 0xfffffffe) == 0) goto LAB_02a132dc;
		*(undefined8 *)(lVar4 + 0x28) = "1V1";
		func_0x02614f88((undefined8 *)(lVar4 + 0x28));
		if (*(uint *)(lVar4 + 0x18) < 3) goto LAB_02a132dc;
		*(undefined8 *)(lVar4 + 0x30) = "2V2";
		func_0x02614f88((undefined8 *)(lVar4 + 0x30));
		if ((*(uint *)(lVar4 + 0x18) & 0xfffffffc) == 0) goto LAB_02a132dc;
		*(undefined8 *)(lVar4 + 0x38) = "3V3";
		func_0x02614f88((undefined8 *)(lVar4 + 0x38));
		if (*(uint *)(lVar4 + 0x18) < 5) goto LAB_02a132dc;
		*(System_String_o **)(lVar4 + 0x40) = "4V4";
		func_0x02614f88();
		pSVar2 = SunsetCourt_GameMaps_TypeInfo;
		*(long *)&SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[2].offset = lVar4;
		func_0x02614f88(&pSVar2.interfaceOffsets[2].offset,lVar4);
		pIVar3 = func_0x02614ff8(int___TypeInfo,4);
		if (pIVar3 == null) {
		LAB_02a132e4:
			uVar6 = func_0x02615498(&UNK_0118a677 /* constant table: int[] {1634890337, 1699151993, 1751336308, 1718960751} */);
		}
		else {
			if ((long)pIVar3.namespaze * (ulong)*(uint *)(pIVar3.image + 0xfc) < 0x11) {
				func_0x05c33a00(&pIVar3.byval_arg,_DAT_06081e88);
				pSVar2 = SunsetCourt_GameMaps_TypeInfo;
				SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[3].interfaceType = pIVar3;
				func_0x02614f88(pSVar2.interfaceOffsets + 3,pIVar3);
				plVar5 = (long *)func_0x02614ff8(int___TypeInfo,5);
				if (plVar5 == (long *)0x0) goto LAB_02a132e4;
				if (plVar5[3] * (ulong)*(uint *)(*plVar5 + 0xfc) < 0x15) {
					func_0x05c33a00(plVar5 + 4,_DAT_06081f20);
					pSVar2 = SunsetCourt_GameMaps_TypeInfo;
					*(long **)&SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[3].offset = plVar5;
					func_0x02614f88(&pSVar2.interfaceOffsets[3].offset,plVar5);
					pSVar2 = SunsetCourt_GameMaps_TypeInfo;
					pSVar1 = System_Collections_Generic_HashSet<Texture>_TypeInfo;
					*(undefined4 *)&SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[4].field_0xc = 0xffffffff;
					*(undefined4 *)&pSVar2.interfaceOffsets[5].interfaceType = 0xffffffff;
					this = func_0x02615454(pSVar1);
					System_Collections_Generic_HashSet<__Canon>.ctor(this, Method_System_Collections_Generic_HashSet<Texture>__ctor__);
					pSVar2 = SunsetCourt_GameMaps_TypeInfo;
					*(System_Collections_Generic_HashSet_T__o **) &SunsetCourt_GameMaps_TypeInfo.interfaceOffsets[6].offset = this;
					func_0x02614f88(&pSVar2.interfaceOffsets[6].offset,this);
					return;
				}
			}
			uVar6 = func_0x02615494(&UNK_011247a7 /* constant table: int[] {1818585446, 1634230116, 1701602414, 1851867904} */,&UNK_0111ef14 /* constant table: int[] {1818585414, 1869488228, 1634476148, 543516530} */);
		}
		FUN_02615078(uVar6,0);
	}

	[CompilerGenerated]
	internal static int <Generate>g__Next|71_0(int n, ref GameMaps.<>c__DisplayClass71_0 )
	{
		uint uVar1;
		uint uVar2;

		uVar2 = *param_2 * 0x19660d + 0x3c6ef35f;
		uVar1 = uVar2 >> 8;
		*param_2 = uVar2;
		uVar2 = 0;
		if (param_1 != 0) {
			uVar2 = uVar1 / param_1;
		}
		return uVar1 - uVar2 * param_1;
	}

	[CompilerGenerated]
	internal static void <Generate>g__Shuffle|71_1(string[] a, ref GameMaps.<>c__DisplayClass71_0 )
	{
		bool bVar1;
		long lVar2;
		undefined8 *puVar3;
		uint uVar4;
		ulong uVar5;
		uint uVar6;
		bool bVar7;
		undefined8 uVar8;
		uint uVar9;
		ulong uVar10;
		long lVar11;

		uVar9 = *(uint *)(param_1 + 0x18);
		uVar4 = uVar9 - 1;
		if (0 < (int)uVar4) {
			lVar11 = (ulong)uVar4 << 3;
			bVar7 = false;
			lVar2 = param_1 + 0x20;
			uVar10 = (ulong)uVar4;
			do {
				if (!bVar7) {
					if (*(int *)&SunsetCourt_GameMaps_TypeInfo.field_0xdc == 0) {
						func_0x02615088();
					}
					bVar7 = true;
				}
				uVar4 = *param_2 * 0x19660d + 0x3c6ef35f;
				*param_2 = uVar4;
				if (*(uint *)(param_1 + 0x18) <= uVar10) {
		LAB_02a1014c:
					ThrowIndexOutOfRangeException();
				}
				uVar4 = uVar4 >> 8;
				uVar6 = 0;
				if (uVar9 != 0) {
					uVar6 = uVar4 / uVar9;
				}
				uVar4 = uVar4 - uVar6 * uVar9;
				if (*(uint *)(param_1 + 0x18) <= uVar4) goto LAB_02a1014c;
				uVar8 = *(undefined8 *)(lVar2 + uVar10 * 8);
				*(undefined8 *)(lVar2 + uVar10 * 8) = *(undefined8 *)(param_1 + (ulong)uVar4 * 8 + 0x20);
				func_0x02614f88(lVar2 + lVar11);
				if (*(uint *)(param_1 + 0x18) <= uVar4) goto LAB_02a1014c;
				puVar3 = (undefined8 *)(lVar2 + (ulong)uVar4 * 8);
				*puVar3 = uVar8;
				func_0x02614f88(puVar3,uVar8);
				uVar5 = uVar10 - 1;
				uVar9 = uVar9 - 1;
				lVar11 = lVar11 + -8;
				bVar1 = 0 < (long)uVar10;
				uVar10 = uVar5;
			} while (uVar5 != 0 && bVar1);
		}
		return;
	}
}

