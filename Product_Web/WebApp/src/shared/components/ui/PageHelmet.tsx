import { useEffect } from 'react';

export interface PageHelmetProps {
  title: string;
  description?: string;
  keywords?: string;
}

export const PageHelmet = ({ 
  title, 
  description, 
  keywords 
}: PageHelmetProps) => {
  useEffect(() => {
    // Set document title
    const originalTitle = document.title;
    document.title = `${title} - HD Product`;

    // Set meta description
    if (description) {
      let metaDescription = document.querySelector('meta[name="description"]');
      if (!metaDescription) {
        metaDescription = document.createElement('meta');
        metaDescription.setAttribute('name', 'description');
        document.head.appendChild(metaDescription);
      }
      metaDescription.setAttribute('content', description);
    }

    // Set meta keywords
    if (keywords) {
      let metaKeywords = document.querySelector('meta[name="keywords"]');
      if (!metaKeywords) {
        metaKeywords = document.createElement('meta');
        metaKeywords.setAttribute('name', 'keywords');
        document.head.appendChild(metaKeywords);
      }
      metaKeywords.setAttribute('content', keywords);
    }

    // Cleanup function to restore original title
    return () => {
      document.title = originalTitle;
    };
  }, [title, description, keywords]);

  // This component doesn't render anything
  return null;
};
