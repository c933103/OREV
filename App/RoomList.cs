// Copyright (c) 2026 c933103 and contributors.
// SPDX-License-Identifier: LicenseRef-OREV-Community-1.1
// See LICENSE, including Section 10 and Schedule A.

using System.Runtime.InteropServices;

namespace ExportViewer;

internal sealed class RoomList : ListView
{
    const int SetItemState = 0x1000 + 43, GetSelectionMark = 0x1000 + 66, SetSelectionMark = 0x1000 + 67;
    const uint Selected = 0x0002;

    [StructLayout(LayoutKind.Sequential)]
    struct ListItem
    {
        public uint Mask;
        public int Item, SubItem;
        public uint State, StateMask;
        public nint Text;
        public int TextCapacity, Image;
        public nint Param;
        public int Indent, Group;
        public uint ColumnCount;
        public nint Columns, ColumnFormats;
        public int GroupIndex;
    }

    [DllImport("user32.dll", ExactSpelling = true)]
    static extern nint SendMessageW(nint window, int message, nint wParam, ref ListItem item);

    [DllImport("user32.dll", ExactSpelling = true)]
    static extern nint SendMessageW(nint window, int message, nint wParam, nint lParam);

    public ListViewItem? SelectionAnchor
    {
        get
        {
            int index = (int)SendMessageW(Handle, GetSelectionMark, 0, 0);
            return (uint)index < (uint)Items.Count ? Items[index] : null;
        }
        set => SendMessageW(Handle, SetSelectionMark, 0, value?.Index ?? -1);
    }

    public void SelectAllRows()
    {
        if (Items.Count == 0 || SelectedIndices.Count == Items.Count) return;
        // ListViewItem.Selected moves the Shift anchor on every assignment.
        // Change only the selection bits in one operation, keeping focus and checks.
        var state = new ListItem { State = Selected, StateMask = Selected };
        BeginUpdate();
        try { SendMessageW(Handle, SetItemState, -1, ref state); }
        finally { EndUpdate(); }
    }
}
