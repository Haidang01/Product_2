// Migrated from @types/enums.ts
export enum ACTIONS {
    View = "View",
    Add = "Add", 
    Edit = "Edit",
    Delete = "Delete",
    Permission = "Permission",
    UpdateData = "UpdateData",
    DownloadTemplate = "DownloadTemplate",
    UploadData = "UploadData",
    ExportData = "ExportData",
    Print = "Print",
    Group = "Group",
    ViewDetailQA = "ViewDetailQA",
    TransferByCommand = "TransferByCommand",
    HistoryProduce = "HistoryProduce",
}

// Screen action permissions
export type ActionType = keyof typeof ACTIONS;

// Permission check type
export interface Permission {
  action: ACTIONS;
  allowed: boolean;
  reason?: string;
}