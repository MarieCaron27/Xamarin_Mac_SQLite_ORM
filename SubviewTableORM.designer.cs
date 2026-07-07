// WARNING
//
// This file has been generated automatically by Rider IDE
//   to store outlets and actions made in Xcode.
// If it is removed, they will be lost.
// Manual changes to this file may not be handled correctly.
//
using Foundation;
using System.CodeDom.Compiler;

namespace sqlit_ORM
{
	[Register ("SubviewTableORM")]
	partial class SubviewTableORM
	{
		[Outlet]
		AppKit.NSTableColumn DescriptionColumn { get; set; }

		[Outlet]
		AppKit.NSTableView DescriptionTable { get; set; }

		[Outlet]
		AppKit.NSTableColumn OccupationColumn { get; set; }

		void ReleaseDesignerOutlets ()
		{
			if (DescriptionTable != null) {
				DescriptionTable.Dispose ();
				DescriptionTable = null;
			}

			if (OccupationColumn != null) {
				OccupationColumn.Dispose ();
				OccupationColumn = null;
			}

			if (DescriptionColumn != null) {
				DescriptionColumn.Dispose ();
				DescriptionColumn = null;
			}

		}
	}
}
