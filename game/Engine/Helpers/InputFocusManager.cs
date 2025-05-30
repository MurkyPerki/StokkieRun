using Blok3Game.Engine.UI;

public static class InputFocusManager
{
    private static TextInput _focusedInput;

    public static TextInput FocusedInput => _focusedInput;

    public static void SetFocus(TextInput input)
    {
        if (_focusedInput != null)
            _focusedInput.SetFocus(false);

        _focusedInput = input;

        if (_focusedInput != null)
            _focusedInput.SetFocus(true);
    }

    public static void ClearFocus()
    {
        if (_focusedInput != null)
        {
            _focusedInput.SetFocus(false);
            _focusedInput = null;
        }
    }
}
