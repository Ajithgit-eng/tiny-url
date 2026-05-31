import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})
export class AppService {
  private api = 'http://localhost:5046';

  constructor(private http: HttpClient) {}

  getPublicUrls(search: string = '') {
    return this.http.get<any[]>(`${this.api}/api/public?search=${search}`);
  }

  addUrl(originalUrl: string, isPrivate: boolean) {
    return this.http.post(`${this.api}/api/add`, { originalUrl, isPrivate });
  }

  deleteUrl(code: string) {
    return this.http.delete(`${this.api}/api/delete/${code}`);
  }
}