import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { UrlService } from './services/url.service';
import { UrlModel } from './models/url.model';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.css']
})
export class AppComponent implements OnInit {
  originalUrl = '';
  isPrivate = false;
  searchText = '';
  urls: UrlModel[] = [];
  apiBase = 'http://localhost:5046';
  copied = '';

  constructor(private urlService: UrlService) {}

  ngOnInit() {
    this.loadUrls();
  }

  loadUrls() {
    this.urlService.getPublicUrls(this.searchText).subscribe(data => {
      this.urls = data;
    });
  }

  generate() {
    if (!this.originalUrl) return;
    this.urlService.addUrl(this.originalUrl, this.isPrivate).subscribe(() => {
      this.originalUrl = '';
      this.isPrivate = false;
      this.loadUrls();
    });
  }

  delete(code: string) {
    if (!confirm('Are you sure you want to delete this URL?')) {
      this.urlService.deleteUrl(code).subscribe(() => {
        this.loadUrls();
      });
    }
  }

  copy(code: string) {
    const shortUrl = `${this.apiBase}/${code}`;
    navigator.clipboard.writeText(shortUrl);
    this.copied = code;
    setTimeout(() => this.copied = '', 2000);
  }

  search() {
    this.loadUrls();
  }

  getShortUrl(code: string) {
    return `${this.apiBase}/${code}`;
  }
}