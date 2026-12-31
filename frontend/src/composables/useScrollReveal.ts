import { onMounted, onUnmounted } from "vue";

export function useScrollReveal(selector: string) {
  let observer: IntersectionObserver | null = null;

  onMounted(() => {
    const els = document.querySelectorAll<HTMLElement>(selector);
    if (!els.length) return;

    observer = new IntersectionObserver(
      (entries) => {
        for (const entry of entries) {
          if (entry.isIntersecting) {
            entry.target.classList.add("is-visible");
            observer?.unobserve(entry.target);
          }
        }
      },
      { threshold: 0.15, rootMargin: "0px 0px -40px 0px" }
    );

    els.forEach((el, i) => {
      el.style.transitionDelay = `${Math.min(i % 4, 3) * 0.08}s`;
      observer?.observe(el);
    });
  });

  onUnmounted(() => observer?.disconnect());
}
