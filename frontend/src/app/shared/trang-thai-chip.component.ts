import { Component, Input } from '@angular/core';

type Tone = 'success' | 'warning' | 'danger' | 'info' | 'neutral' | 'brand';

const TRANG_THAI_MAP: Record<string, { nhan: string; tone: Tone }> = {
  MoiTao: { nhan: 'Mới tạo', tone: 'neutral' },
  MoiLap: { nhan: 'Mới lập', tone: 'neutral' },
  DaDoiChieu: { nhan: 'Đã đối chiếu', tone: 'brand' },
  DaGuiNCC: { nhan: 'Đã gửi NCC', tone: 'brand' },
  ChoDuyet: { nhan: 'Chờ duyệt', tone: 'warning' },
  DaDuyet: { nhan: 'Đã duyệt', tone: 'info' },
  DaXacNhan: { nhan: 'Đã xác nhận', tone: 'info' },
  DaNhanMotPhan: { nhan: 'Đã nhận một phần', tone: 'info' },
  HoatDong: { nhan: 'Hoạt động', tone: 'success' },
  DangKinhDoanh: { nhan: 'Đang kinh doanh', tone: 'success' },
  DaThanhToan: { nhan: 'Đã thanh toán', tone: 'success' },
  DaNhanDu: { nhan: 'Đã nhận đủ', tone: 'success' },
  DaCapNhatTon: { nhan: 'Đã cập nhật tồn', tone: 'success' },
  DaXuLyChenhLech: { nhan: 'Đã xử lý chênh lệch', tone: 'success' },
  KhongXacNhan: { nhan: 'Không xác nhận', tone: 'warning' },
  BiTuChoi: { nhan: 'Bị từ chối', tone: 'danger' },
  BiKhoa: { nhan: 'Bị khóa', tone: 'danger' },
  DaHuy: { nhan: 'Đã hủy', tone: 'danger' },
  NgungKinhDoanh: { nhan: 'Ngừng kinh doanh', tone: 'neutral' }
};

@Component({
  selector: 'app-trang-thai-chip',
  standalone: true,
  template: `
    <span class="mt-chip" [class]="'mt-chip mt-chip--' + info.tone">
      <span class="mt-chip__dot"></span>
      {{ nhanTuyChinh || info.nhan }}
    </span>
  `,
  styles: [`
    .mt-chip {
      display: inline-flex;
      align-items: center;
      gap: 6px;
      padding: 4px 11px;
      border-radius: var(--radius-chip);
      font-size: 12px;
      font-weight: 600;
      white-space: nowrap;
      line-height: 1.4;
    }
    .mt-chip__dot {
      width: 6px;
      height: 6px;
      border-radius: var(--radius-chip);
      background: currentColor;
    }
    .mt-chip--success {
      background: var(--success-bg);
      color: var(--success);
    }
    .mt-chip--warning {
      background: var(--warning-bg);
      color: var(--warning);
    }
    .mt-chip--danger {
      background: var(--danger-bg);
      color: var(--danger);
    }
    .mt-chip--info {
      background: var(--info-bg);
      color: var(--info);
    }
    .mt-chip--neutral {
      background: var(--neutral-bg);
      color: var(--neutral);
    }
    .mt-chip--brand {
      background: var(--brand-100);
      color: var(--brand-700);
    }
  `]
})
export class TrangThaiChipComponent {
  @Input() trangThai = '';
  @Input() nhanTuyChinh = '';

  get info(): { nhan: string; tone: Tone } {
    return TRANG_THAI_MAP[this.trangThai] ?? {
      nhan: this.trangThai,
      tone: 'neutral'
    };
  }
}
