// Rebuilt from the game's compiled code. Class, field and method declarations are exact
// (they come from the game's metadata). Method bodies are decompiled machine code: the
// logic is the game's, but it reads like C rather than the original C#.

// Namespace: Courtwork.FX
public interface ICourtFX // TypeDefIndex: 2695
{
	// Properties
	public abstract bool IsFinished { get; }

	// Methods

	public abstract void PlayEditorPreview();

	public abstract void Tick(float dt);

	public abstract void Collapse();

	public abstract bool get_IsFinished();
}

