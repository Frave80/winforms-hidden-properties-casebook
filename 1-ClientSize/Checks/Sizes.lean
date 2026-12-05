/-
  Sizes.lean - the numbers of case 1 (ClientSize), checked with Lean 4 (core only, no Mathlib).
  Run:  lean Sizes.lean      (exit code 0 = every theorem holds)

  Measured on Windows 11, display scale 100%, FormBorderStyle = Sizable:
  border = Size - ClientSize = 16 x 39.
-/

/-- Inner width: left margin + text box width + right margin. -/
theorem client_width : 12 + 200 + 12 = 224 := by decide

/-- Inner height: label top + label height + bottom margin. -/
theorem client_height : 44 + 40 + 12 = 96 := by decide

/-- Outer size = inner size + border (16 x 39), as measured on the running window. -/
theorem size_width : 224 + 16 = 240 := by decide
theorem size_height : 96 + 39 = 135 := by decide

/-- Right margin shown by the program: ClientSize.Width - (Left + Width). -/
theorem right_margin : (224 : Int) - (12 + 200) = 12 := by decide

/-- Writing 224 in Size.Width instead of ClientSize.Width leaves 224 - 16 = 208 inside
    (measured with SizeOnly.cs: GetClientRect 208 x 96):
    the text box (12 + 200 = 212) sticks out by 4 px and the right margin disappears. -/
theorem wrong_property : (224 - 16 : Int) - (12 + 200) = -4 := by decide

/-- General rule: whatever the border, ClientSize keeps the margin; Size does not. -/
theorem client_keeps_margin (m w b : Int) :
    ((m + w + m + b) - b) - (m + w) = m := by omega
