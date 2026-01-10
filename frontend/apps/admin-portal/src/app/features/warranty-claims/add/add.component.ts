import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AssetService, Asset } from '../../../services/asset.service';
import { DialogModule } from 'primeng/dialog';
import { InputTextModule } from 'primeng/inputtext';
import { TextareaModule } from 'primeng/textarea';
import { SelectModule } from 'primeng/select';
import { ButtonModule } from 'primeng/button';
import { ToastModule } from 'primeng/toast';
import { MessageService } from 'primeng/api';

@Component({
    selector: 'app-warranty-add', standalone: true,
    imports: [CommonModule, FormsModule, DialogModule, InputTextModule, TextareaModule, SelectModule, ButtonModule, ToastModule],
    providers: [MessageService], templateUrl: './add.component.html', styleUrl: './add.component.css'
})
export class WarrantyAddComponent implements OnInit {
    @Output() saved = new EventEmitter<void>();
    visible = false; saving = false;
    assets: Asset[] = [];
    formData = { assetId: '', issueDescription: '', serviceProvider: '', notes: '' };

    constructor(private service: AssetService, private messageService: MessageService) { }

    ngOnInit() {
        this.service.getAssets(1, 500).subscribe(res => this.assets = res.assets);
    }

    isValid() { return !!this.formData.assetId && !!this.formData.issueDescription; }

    show() {
        this.formData = { assetId: '', issueDescription: '', serviceProvider: '', notes: '' };
        this.visible = true;
    }
    hide() { this.visible = false; }
    onCancel() { this.hide(); }
    onSave() {
        if (!this.isValid()) return; this.saving = true;
        this.service.createWarrantyClaim(this.formData).subscribe({
            next: () => { this.messageService.add({ severity: 'success', detail: 'Đã tạo yêu cầu bảo hành' }); this.saving = false; this.hide(); this.saved.emit(); },
            error: () => { this.messageService.add({ severity: 'error', detail: 'Không thể tạo yêu cầu' }); this.saving = false; }
        });
    }
}
