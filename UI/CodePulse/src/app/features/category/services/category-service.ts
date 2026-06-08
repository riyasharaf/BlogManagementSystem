import { HttpClient, httpResource } from '@angular/common/http';
import { inject, Injectable, InputSignal, signal } from '@angular/core';
import {AddCategoryRequest, Category, EditCategoryRequest} from '../models/category.model'
import { environment } from '../../../../environments/environment';
import { EditCategory } from '../edit-category/edit-category';
import { Observable } from 'rxjs';
@Injectable({
  providedIn: 'root',
})
export class CategoryService {
  private http = inject(HttpClient);
  private apiBaseUrl = environment.apiBaseUrl;

  addCategoryStatus = signal<'idle' | 'loading' | 'error' |'success' >('idle');
  UpdateCategoryStatus = signal<'idle' | 'loading' | 'error' |'success' >('idle');

  addCategory(category: AddCategoryRequest){
    this.addCategoryStatus.set('loading');
    this.http.post<void>(`${this.apiBaseUrl}/api/Category` , category , {
      withCredentials: true,
    }).subscribe({
      next : () => {
        this.addCategoryStatus.set('success');
      },
      error : () => {
        this.addCategoryStatus.set('error');
      },
    });
    }


    getAllCategories(){
   return  httpResource<Category[]>(() => `${this.apiBaseUrl}/api/Category` );

    }

    getCategoryById(id: InputSignal<string |undefined>){
     return httpResource<Category>(()=> `${this.apiBaseUrl}/api/Category/${id()}`);
    }

    updateCategory( id: string, updateCategoryDto: EditCategoryRequest){
     this.UpdateCategoryStatus.set('loading');
      this.http.put<void>(`${this.apiBaseUrl}/api/Category/${id}` , updateCategoryDto , {
        withCredentials: true
      }).subscribe({
        next: () =>{
          this.UpdateCategoryStatus.set('success');
        },
        error: () => {
          this.UpdateCategoryStatus.set('error');
        },
      })
    }

    deleteCategory(id : string): Observable<void>{
    return this.http.delete<void>(`${this.apiBaseUrl}/api/Category/${id}` , {
      withCredentials: true
    });
    }
  }

