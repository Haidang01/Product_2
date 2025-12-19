import React from 'react';
import { HdsDialogWrapper, HdsViewTable } from '@/components/ui';

interface BomDetailModalProps {
  open: boolean;
  dataSource: Record<string, unknown>[];
  title?: string;
  onClose: () => void;
  columns: Record<string, unknown>[];
}

const TraceabilityDetailModal: React.FC<BomDetailModalProps> = ({ open, dataSource, columns, title = '', onClose }) => {
  return (
    <HdsDialogWrapper open={open} title={title} onClose={onClose} okText="Lưu" cancelText="Đóng" maxWidth="xl">
      <HdsViewTable columns={columns} dataSource={dataSource} />
    </HdsDialogWrapper>
  );
};

export default React.memo(TraceabilityDetailModal);
