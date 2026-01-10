import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AssetService, AssetDashboard } from '../../services/asset.service';
import { Card } from 'primeng/card';
import { ChartModule } from 'primeng/chart';
import { ButtonModule } from 'primeng/button';
import { TableModule } from 'primeng/table';
import { TagModule } from 'primeng/tag';
import { ProgressSpinnerModule } from 'primeng/progressspinner';

@Component({
    selector: 'app-asset-reports',
    standalone: true,
    imports: [CommonModule, Card, ChartModule, ButtonModule, TableModule, TagModule, ProgressSpinnerModule],
    templateUrl: './asset-reports.component.html',
    styleUrl: './asset-reports.component.css'
})
export class AssetReportsComponent implements OnInit {
    dashboard: AssetDashboard | null = null;
    depreciationData: { assetCode: string; assetName: string; originalValue: number; accumulatedDepreciation: number; currentValue: number; depreciationRate: number }[] = [];
    isLoading = true;
    categoryChartData: { labels: string[]; datasets: { data: number[]; backgroundColor: string[] }[] } | null = null;
    departmentChartData: { labels: string[]; datasets: { data: number[]; backgroundColor: string[] }[] } | null = null;
    statusChartData: { labels: string[]; datasets: { data: number[]; backgroundColor: string[] }[] } | null = null;
    chartOptions = {
        plugins: { legend: { position: 'bottom' as const } },
        responsive: true,
        maintainAspectRatio: false
    };

    constructor(private service: AssetService) { }

    ngOnInit() {
        this.loadDashboard();
        this.loadDepreciation();
    }

    loadDashboard() {
        this.service.getDashboard().subscribe({
            next: (data: AssetDashboard) => {
                this.dashboard = data;
                this.buildCharts(data);
                this.isLoading = false;
            },
            error: () => { this.isLoading = false; }
        });
    }

    loadDepreciation() {
        this.service.getDepreciationReport().subscribe({
            next: (data: { assetCode: string; assetName: string; originalValue: number; accumulatedDepreciation: number; currentValue: number; depreciationRate: number }[]) => { this.depreciationData = data.slice(0, 10); },
            error: () => { }
        });
    }

    buildCharts(data: AssetDashboard) {
        const colors = ['#3b82f6', '#10b981', '#f59e0b', '#ef4444', '#8b5cf6', '#ec4899'];

        // Category Chart
        this.categoryChartData = {
            labels: data.topCategories?.map((c: { id: string; name: string; assetCount: number; totalValue: number }) => c.name) || [],
            datasets: [{
                data: data.topCategories?.map((c: { id: string; name: string; assetCount: number; totalValue: number }) => c.assetCount) || [],
                backgroundColor: colors
            }]
        };

        // Department Chart
        this.departmentChartData = {
            labels: data.topDepartments?.map((d: { id: string; name: string; assetCount: number; totalValue: number }) => d.name) || [],
            datasets: [{
                data: data.topDepartments?.map((d: { id: string; name: string; assetCount: number; totalValue: number }) => d.totalValue) || [],
                backgroundColor: colors
            }]
        };

        // Status Chart
        this.statusChartData = {
            labels: ['Đang sử dụng', 'Sửa chữa', 'Thanh lý'],
            datasets: [{
                data: [data.activeAssets, data.underRepairAssets, data.disposedAssets],
                backgroundColor: ['#10b981', '#f59e0b', '#ef4444']
            }]
        };
    }

    formatCurrency(value: number) { return new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(value); }
}
