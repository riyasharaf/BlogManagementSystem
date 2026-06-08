import { inject, Injectable, InputSignal } from '@angular/core';
import { AddBlogpost } from '../add-blogpost/add-blogpost';
import { AddBlogPostRequest, BlogPost, EditBlogPostRequest } from '../models/blogpost.model';
import { HttpClient, httpResource, HttpResourceRef } from '@angular/common/http';
import { environment } from '../../../../environments/environment';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class BlogPostService {
  http = inject(HttpClient);
  apiBaseUrl = environment.apiBaseUrl;
  
  createBlogPost(data : AddBlogPostRequest) : Observable<BlogPost>{
   return this.http.post<BlogPost>(`${this.apiBaseUrl}/api/BlogPost` , data , {
    withCredentials: true
   })
  }

  getAllBlogPosts(): HttpResourceRef<BlogPost[] | undefined>{
    return httpResource<BlogPost[]>(() => `${this.apiBaseUrl}/api/BlogPost`
    )
  }

  getBlogPostById(id: InputSignal<string | undefined >): HttpResourceRef<BlogPost | undefined>{
   return  httpResource<BlogPost>(() => `${this.apiBaseUrl}/api/BlogPost/${id()}`);
  }

  getBlogPostByUrlHandle(urlHandle: InputSignal<string | undefined >): HttpResourceRef<BlogPost | undefined>{
    return  httpResource<BlogPost>(() => `${this.apiBaseUrl}/api/BlogPost/${urlHandle()}`);
  }

  EditBlogPost(id: string , body: EditBlogPostRequest) : Observable<BlogPost>{
   return this.http.put<BlogPost>(`${this.apiBaseUrl}/api/BlogPost/${id}` ,  body ,{
    withCredentials: true
   });
  }

  DeleteBlogPost(id: string): Observable<BlogPost>{
  return this.http.delete<BlogPost>(`${this.apiBaseUrl}/api/BlogPost/${id}` , {
    withCredentials: true
  });
  }
  }
