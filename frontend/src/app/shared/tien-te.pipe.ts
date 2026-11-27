import { Pipe, PipeTransform } from '@angular/core';

@Pipe({ name: 'tienTe', standalone: true })
export class TienTePipe implements PipeTransform {
  transform(value: number | null | undefined): string {
    if (value == null || Number.isNaN(value)) return '0 ₫';
    return `${Math.round(value).toLocaleString('vi-VN')} ₫`;
  }
}

@Pipe({ name: 'ngayVn', standalone: true })
export class NgayVnPipe implements PipeTransform {
  transform(value: string | null | undefined, gomGio = false): string {
    if (!value) return '–';
    // DateOnly format: yyyy-MM-dd
    if (/^\d{4}-\d{2}-\d{2}$/.test(value)) {
      const [y, m, d] = value.split('-');
      return `${d}/${m}/${y}`;
    }
    const dt = new Date(value);
    if (Number.isNaN(dt.getTime())) return value;
    const d = String(dt.getDate()).padStart(2, '0');
    const m = String(dt.getMonth() + 1).padStart(2, '0');
    const y = dt.getFullYear();
    if (!gomGio) return `${d}/${m}/${y}`;
    const hh = String(dt.getHours()).padStart(2, '0');
    const mm = String(dt.getMinutes()).padStart(2, '0');
    return `${d}/${m}/${y} ${hh}:${mm}`;
  }
}
