import { Component, EventEmitter, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AssetService, WarrantyClaim } from '../../../services/asset.service';
import { DialogModule } from 'primeng/dialog';
import { InputTextModule } from 'primeng/inputtext';
import { TextareaModule } from 'primeng/textarea';
import { InputNumberModule } from 'primeng/inputnumber';
import { SelectModule } from 'primeng/select';
import { ButtonModule } from 'primeng/button';
import { ToastModule } from 'primeng/toast';
import { MessageService } from 'primeng/api';

@Component({
    selector: 'app-warranty-edit', standalone: true,
    imports: [CommonModule, FormsModule, DialogModule, InputTextModule, TextareaModule, InputNumberModule, SelectModule, ButtonModule, ToastModule],
    providers: [MessageService], templateUrl: './edit.component.html', styleUrl: './edit.component.css'
})
export class WarrantyEditComponent {
    @Output() saved = new EventEmitter<void>();
    visible = false; saving = false; claimId = '';
    formData = { status: 0, resolution: '', cost: 0, notes: '' };
    statusOptions = [
        { label: 'Đang xử lý', value: 0 }, { label: 'Đã hoàn thành', value: 1 }, { label: 'Từ chối', value: 2 }
    ];

    constructor(private service: AssetService, private messageService: MessageService) { }

    show(claim: WarrantyClaim) {
        this.claimId = claim.id;
        this.formData = { status: claim.status, resolution: claim.resolution || '', cost: claim.cost, notes: claim.notes || '' };
        this.visible = true;
    }
    hide() { this.visible = false; }
    onCancel() { this.hide(); }
    onSave() {
        this.saving = true;
        this.service.updateWarrantyClaim(this.claimId, this.formData).subscribe({
            next: () => { this.messageService.add({ severity: 'success', detail: 'Đã cập nhật yêu cầu' }); this.saving = false; this.hide(); this.saved.emit(); },
            error: () => { this.messageService.add({ severity: 'error', detail: 'Không thể cập nhật' }); this.saving = false; }
        });
    }
}
