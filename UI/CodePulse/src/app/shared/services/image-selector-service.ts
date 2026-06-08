import { HttpClient, httpResource, HttpResourceRef } from '@angular/common/http';
import { inject, Injectable, signal, WritableSignal } from '@angular/core';
import { BlogImage } from '../models/image.model';
import { environment } from '../../../environments/environment';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root',
})
export class ImageSelectorService {
 showImageSelector = signal<boolean>(false); 
 http = inject(HttpClient);
 selectedImage = signal<string | null>(null);

 displayImageSelector(){
  this.showImageSelector.set(true);
 }

 hideImageSelector(){
  this.showImageSelector.set(false);
 }

 uploadImage(file : File ,  filename: string ,title: string): Observable<BlogImage>{
  const formData =new FormData();
  formData.append('File' , file);
  formData.append('FileName' , filename );
  formData.append('Title' , title);
  
  return this.http.post<BlogImage>(`${environment.apiBaseUrl}/api/Images` , formData )
 }

 onselectImage(imageUrl: string){
this.selectedImage.set(imageUrl);
this.hideImageSelector();
} 

 getAllImages(id: WritableSignal<string | undefined>) : HttpResourceRef<BlogImage[] | undefined>{
 return httpResource<BlogImage[]>(() => {
   id();
    return `${environment.apiBaseUrl}/api/Images`;
  })
 }
}
