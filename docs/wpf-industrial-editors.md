# WPF industrial editors — preview

These additions are WPF-only. Existing InputNumber (double?) and date-only DatePicker remain compatible.

## DecimalInput

```xml
<antd:DecimalInput Value="{Binding AlarmHigh, Mode=TwoWay}"
                   Minimum="-1000" Maximum="1000" Step="0.01"
                   Precision="2" Placeholder="留空不检测"/>
```

Value, bounds and step are decimal (Value is nullable). No binary floating-point conversion. Precision=-1 accepts the precision of decimal; 0–28 restricts accepted fractional digits. Fixed-point input is accepted in current or invariant culture; scientific notation and unrepresentable extra digits are rejected. Invalid or out-of-range text retains the last committed value, exposes HasInputError and highlights the field. Empty text commits null. Commit on Enter or focus loss, or explicitly call TryCommit before a form save. Bind save eligibility to HasInputError (and required-value rules where appropriate). The bounds are validated rather than silently rewriting externally supplied values. Stepping is decimal arithmetic with saturation at the configured bounds.

## DateTimePicker

```xml
<antd:DateTimePicker Value="{Binding StartTime, Mode=TwoWay}" AllowClear="False"/>
```

Select a date and enter time as HH:mm, HH:mm:ss, or HH:mm:ss.fraction. Existing time is retained when the date changes. Value is DateTime? with optional Minimum/Maximum constraints; HasInputError and TryCommit allow the host to block invalid form saves. New dates without a prior value default to midnight. No timezone conversion or DST policy is implied. DateTime.Kind is retained from the existing value when composing an edit. This is a date selector plus a keyboard time editor, not an animated time-wheel picker.

## Drawer

IsOpen uses two-way metadata; Open/Close preserve binding expressions. Close button, mask (when enabled) and Escape inside the drawer request close via Closing (CancelEventArgs). A caller may cancel to preserve unsaved input. Programmatic Close remains unconditional; host can use RequestClose for a cancelable request. Use as a full-size grid overlay and keep existing save/cancel commands. MaskOpacity is honored. This is not a complete modal keyboard-focus trap or push animation; those remain separate acceptance items. Custom MaskColor and other pre-existing layout/animation options are not expanded by this change.

## Validation

IndustrialEditorTests exercises decimal precision, null, invalid values, stepping, date/time range, clearing and drawer cancellation with bound source models. Windows CI and manual keyboard, DPI, popup, focus and production-form acceptance are required before downstream replacement.
