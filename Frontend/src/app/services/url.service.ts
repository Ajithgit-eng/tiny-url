import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { UrlModel } from '../models/url.model';

@Injectable({
  providedIn: 'root'
})
export class UrlService {
  private api = 'http://localhost:5046';

  constructor(private http: HttpClient) {}

  getPublicUrls(search: string = '') {
    return this.http.get<UrlModel[]>(`${this.api}/api/public?search=${search}`);
  }

  addUrl(originalUrl: string, isPrivate: boolean) {
    return this.http.post<UrlModel>(`${this.api}/api/add`, { originalUrl, isPrivate });
  }

  deleteUrl(code: string) {
    return this.http.delete(`${this.api}/api/delete/${code}`);
  }

  updateUrl(code: string, originalUrl: string, isPrivate: boolean) {
    return this.http.put<UrlModel>(`${this.api}/api/update/${code}`, { originalUrl, isPrivate });
  }
}