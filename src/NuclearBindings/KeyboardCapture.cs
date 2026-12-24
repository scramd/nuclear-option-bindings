#nullable enable
using System.Collections.Generic;
using UnityEngine;

namespace NuclearBindings
{
    // IMGUI can deliver a complete press between two layout samples. Remember modifier
    // events too: the main key's event flags alone need not include them.
    internal sealed class KeyboardCapture
    {
        private readonly HashSet<KeyCode> held = new HashSet<KeyCode>();
        private KeyCode pendingModifier;

        internal void AlreadyHeld(KeyCode key) => held.Add(key);

        internal KeyModifiers Modifiers
        {
            get
            {
                var result = KeyModifiers.None;
                foreach (var key in held) result |= BindingText.ModifierOf(key);
                return result;
            }
        }

        internal BindingRow? Observe(KeyCode key, bool down, KeyModifiers flags)
        {
            // Text input also sends character-only events with no physical key.
            if (key == KeyCode.None || key == KeyCode.Escape || key >= KeyCode.Mouse0) return null;
            var own = BindingText.ModifierOf(key);
            if (down)
            {
                if (!held.Add(key)) return null;
                if (own != KeyModifiers.None)
                {
                    if (pendingModifier == KeyCode.None) pendingModifier = key;
                    return null;
                }
            }
            else if (!held.Remove(key) || key != pendingModifier) return null;

            pendingModifier = KeyCode.None;
            return new BindingRow { Kind = RowKind.Key, Key = key, Modifiers = (Modifiers | flags) & ~own };
        }

        internal void Clear()
        {
            held.Clear();
            pendingModifier = KeyCode.None;
        }
    }
}
