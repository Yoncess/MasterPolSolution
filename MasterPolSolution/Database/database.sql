--
-- PostgreSQL database dump
--

\restrict 12M72ZJeS0QtzclXg0oto9akSvSVucLYck5VYnMZVjFuFGS7hwVAoUTNENjOotB

-- Dumped from database version 18.3
-- Dumped by pg_dump version 18.3

-- Started on 2026-06-11 16:53:42

SET statement_timeout = 0;
SET lock_timeout = 0;
SET idle_in_transaction_session_timeout = 0;
SET transaction_timeout = 0;
SET client_encoding = 'UTF8';
SET standard_conforming_strings = on;
SELECT pg_catalog.set_config('search_path', '', false);
SET check_function_bodies = false;
SET xmloption = content;
SET client_min_messages = warning;
SET row_security = off;

SET default_tablespace = '';

SET default_table_access_method = heap;

--
-- TOC entry 221 (class 1259 OID 16853)
-- Name: material_types; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.material_types (
    id integer NOT NULL,
    name character varying(100) NOT NULL,
    defect_percentage numeric(10,2) NOT NULL,
    CONSTRAINT material_types_defect_percentage_check CHECK ((defect_percentage >= (0)::numeric))
);


ALTER TABLE public.material_types OWNER TO postgres;

--
-- TOC entry 224 (class 1259 OID 16911)
-- Name: partner_products; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.partner_products (
    id integer NOT NULL,
    product_id integer NOT NULL,
    partner_id integer NOT NULL,
    quantity integer NOT NULL,
    sale_date date NOT NULL,
    CONSTRAINT partner_products_quantity_check CHECK ((quantity > 0))
);


ALTER TABLE public.partner_products OWNER TO postgres;

--
-- TOC entry 219 (class 1259 OID 16833)
-- Name: partner_types; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.partner_types (
    id integer NOT NULL,
    name character varying(50) NOT NULL
);


ALTER TABLE public.partner_types OWNER TO postgres;

--
-- TOC entry 222 (class 1259 OID 16864)
-- Name: partners; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.partners (
    id integer NOT NULL,
    partner_type_id integer NOT NULL,
    name character varying(255) NOT NULL,
    director_last_name character varying(100) NOT NULL,
    director_first_name character varying(100) NOT NULL,
    director_middle_name character varying(100),
    email character varying(255) NOT NULL,
    phone character varying(50) NOT NULL,
    postal_code character varying(20) NOT NULL,
    region character varying(150) NOT NULL,
    city character varying(150) NOT NULL,
    street character varying(150) NOT NULL,
    house character varying(50) NOT NULL,
    inn character varying(12) NOT NULL,
    rating integer NOT NULL,
    CONSTRAINT partners_rating_check CHECK ((rating >= 0))
);


ALTER TABLE public.partners OWNER TO postgres;

--
-- TOC entry 220 (class 1259 OID 16842)
-- Name: product_types; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.product_types (
    id integer NOT NULL,
    name character varying(100) NOT NULL,
    coefficient numeric(10,2) NOT NULL,
    CONSTRAINT product_types_coefficient_check CHECK ((coefficient > (0)::numeric))
);


ALTER TABLE public.product_types OWNER TO postgres;

--
-- TOC entry 223 (class 1259 OID 16893)
-- Name: products; Type: TABLE; Schema: public; Owner: postgres
--

CREATE TABLE public.products (
    id integer NOT NULL,
    product_type_id integer NOT NULL,
    name character varying(255) NOT NULL,
    article integer NOT NULL,
    min_partner_price numeric(12,2) NOT NULL,
    CONSTRAINT products_min_partner_price_check CHECK ((min_partner_price >= (0)::numeric))
);


ALTER TABLE public.products OWNER TO postgres;

--
-- TOC entry 5055 (class 0 OID 16853)
-- Dependencies: 221
-- Data for Name: material_types; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.material_types VALUES (1, 'Тип материала 1', 0.10);
INSERT INTO public.material_types VALUES (2, 'Тип материала 2', 0.95);
INSERT INTO public.material_types VALUES (3, 'Тип материала 3', 0.28);
INSERT INTO public.material_types VALUES (4, 'Тип материала 4', 0.55);
INSERT INTO public.material_types VALUES (5, 'Тип материала 5', 0.34);


--
-- TOC entry 5058 (class 0 OID 16911)
-- Dependencies: 224
-- Data for Name: partner_products; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.partner_products VALUES (1, 1, 1, 15500, '2023-03-23');
INSERT INTO public.partner_products VALUES (2, 2, 1, 12350, '2023-12-18');
INSERT INTO public.partner_products VALUES (3, 3, 1, 37400, '2024-06-07');
INSERT INTO public.partner_products VALUES (4, 4, 2, 35000, '2022-12-02');
INSERT INTO public.partner_products VALUES (5, 5, 2, 1250, '2023-05-17');
INSERT INTO public.partner_products VALUES (6, 2, 2, 1000, '2024-06-07');
INSERT INTO public.partner_products VALUES (7, 1, 2, 7550, '2024-07-01');
INSERT INTO public.partner_products VALUES (8, 1, 3, 7250, '2023-01-22');
INSERT INTO public.partner_products VALUES (9, 4, 3, 2500, '2024-07-05');
INSERT INTO public.partner_products VALUES (10, 3, 4, 59050, '2023-03-20');
INSERT INTO public.partner_products VALUES (11, 2, 4, 37200, '2024-03-12');
INSERT INTO public.partner_products VALUES (12, 5, 4, 4500, '2024-05-14');
INSERT INTO public.partner_products VALUES (13, 2, 5, 50000, '2023-09-19');
INSERT INTO public.partner_products VALUES (14, 3, 5, 670000, '2023-11-10');
INSERT INTO public.partner_products VALUES (15, 1, 5, 35000, '2024-04-15');
INSERT INTO public.partner_products VALUES (16, 4, 5, 25000, '2024-06-12');


--
-- TOC entry 5053 (class 0 OID 16833)
-- Dependencies: 219
-- Data for Name: partner_types; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.partner_types VALUES (1, 'ЗАО');
INSERT INTO public.partner_types VALUES (2, 'ООО');
INSERT INTO public.partner_types VALUES (3, 'ПАО');
INSERT INTO public.partner_types VALUES (4, 'ОАО');


--
-- TOC entry 5056 (class 0 OID 16864)
-- Dependencies: 222
-- Data for Name: partners; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.partners VALUES (1, 1, 'База Строитель', 'Иванова', 'Александра', 'Ивановна', 'aleksandraivanova@ml.ru', '493 123 45 67', '652050', 'Кемеровская область', 'Юрга', 'Лесная', '15', '2222455179', 7);
INSERT INTO public.partners VALUES (2, 2, 'Паркет 29', 'Петров', 'Василий', 'Петрович', 'vppetrov@vl.ru', '987 123 56 78', '164500', 'Архангельская область', 'Северодвинск', 'Строителей', '18', '3333888520', 7);
INSERT INTO public.partners VALUES (3, 3, 'Стройсервис', 'Соловьев', 'Андрей', 'Николаевич', 'ansolovev@st.ru', '812 223 32 00', '188910', 'Ленинградская область', 'Приморск', 'Парковая', '21', '4440391035', 7);
INSERT INTO public.partners VALUES (4, 4, 'Ремонт и отделка', 'Воробьева', 'Екатерина', 'Валерьевна', 'ekaterina.vorobeva@ml.ru', '444 222 33 11', '143960', 'Московская область', 'Реутов', 'Свободы', '51', '1111520857', 5);
INSERT INTO public.partners VALUES (5, 1, 'МонтажПро', 'Степанов', 'Степан', 'Сергеевич', 'stepanov@stepan.ru', '912 888 33 33', '309500', 'Белгородская область', 'Старый Оскол', 'Рабочая', '122', '5552431140', 10);


--
-- TOC entry 5054 (class 0 OID 16842)
-- Dependencies: 220
-- Data for Name: product_types; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.product_types VALUES (1, 'Ламинат', 2.35);
INSERT INTO public.product_types VALUES (2, 'Массивная доска', 5.15);
INSERT INTO public.product_types VALUES (3, 'Паркетная доска', 4.34);
INSERT INTO public.product_types VALUES (4, 'Пробковое покрытие', 1.50);


--
-- TOC entry 5057 (class 0 OID 16893)
-- Dependencies: 223
-- Data for Name: products; Type: TABLE DATA; Schema: public; Owner: postgres
--

INSERT INTO public.products VALUES (1, 3, 'Паркетная доска Ясень темный однополосная 14 мм', 8758385, 4456.90);
INSERT INTO public.products VALUES (2, 1, 'Ламинат Дуб дымчато-белый 33 класс 12 мм', 7750282, 1799.33);
INSERT INTO public.products VALUES (3, 1, 'Ламинат Дуб серый 32 класс 8 мм с фаской', 7028748, 3890.41);
INSERT INTO public.products VALUES (4, 2, 'Инженерная доска Дуб Французская елка однополосная 12 мм', 8858958, 7330.99);
INSERT INTO public.products VALUES (5, 4, 'Пробковое напольное клеевое покрытие 32 класс 4 мм', 5012543, 5450.59);


--
-- TOC entry 4889 (class 2606 OID 16863)
-- Name: material_types material_types_name_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.material_types
    ADD CONSTRAINT material_types_name_key UNIQUE (name);


--
-- TOC entry 4891 (class 2606 OID 16861)
-- Name: material_types material_types_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.material_types
    ADD CONSTRAINT material_types_pkey PRIMARY KEY (id);


--
-- TOC entry 4901 (class 2606 OID 16921)
-- Name: partner_products partner_products_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.partner_products
    ADD CONSTRAINT partner_products_pkey PRIMARY KEY (id);


--
-- TOC entry 4881 (class 2606 OID 16841)
-- Name: partner_types partner_types_name_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.partner_types
    ADD CONSTRAINT partner_types_name_key UNIQUE (name);


--
-- TOC entry 4883 (class 2606 OID 16839)
-- Name: partner_types partner_types_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.partner_types
    ADD CONSTRAINT partner_types_pkey PRIMARY KEY (id);


--
-- TOC entry 4893 (class 2606 OID 16887)
-- Name: partners partners_inn_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.partners
    ADD CONSTRAINT partners_inn_key UNIQUE (inn);


--
-- TOC entry 4895 (class 2606 OID 16885)
-- Name: partners partners_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.partners
    ADD CONSTRAINT partners_pkey PRIMARY KEY (id);


--
-- TOC entry 4885 (class 2606 OID 16852)
-- Name: product_types product_types_name_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.product_types
    ADD CONSTRAINT product_types_name_key UNIQUE (name);


--
-- TOC entry 4887 (class 2606 OID 16850)
-- Name: product_types product_types_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.product_types
    ADD CONSTRAINT product_types_pkey PRIMARY KEY (id);


--
-- TOC entry 4897 (class 2606 OID 16905)
-- Name: products products_article_key; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.products
    ADD CONSTRAINT products_article_key UNIQUE (article);


--
-- TOC entry 4899 (class 2606 OID 16903)
-- Name: products products_pkey; Type: CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.products
    ADD CONSTRAINT products_pkey PRIMARY KEY (id);


--
-- TOC entry 4904 (class 2606 OID 16927)
-- Name: partner_products fk_partner_products_partner; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.partner_products
    ADD CONSTRAINT fk_partner_products_partner FOREIGN KEY (partner_id) REFERENCES public.partners(id);


--
-- TOC entry 4905 (class 2606 OID 16922)
-- Name: partner_products fk_partner_products_product; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.partner_products
    ADD CONSTRAINT fk_partner_products_product FOREIGN KEY (product_id) REFERENCES public.products(id);


--
-- TOC entry 4902 (class 2606 OID 16888)
-- Name: partners fk_partners_partner_type; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.partners
    ADD CONSTRAINT fk_partners_partner_type FOREIGN KEY (partner_type_id) REFERENCES public.partner_types(id);


--
-- TOC entry 4903 (class 2606 OID 16906)
-- Name: products fk_products_product_type; Type: FK CONSTRAINT; Schema: public; Owner: postgres
--

ALTER TABLE ONLY public.products
    ADD CONSTRAINT fk_products_product_type FOREIGN KEY (product_type_id) REFERENCES public.product_types(id);


-- Completed on 2026-06-11 16:53:43

--
-- PostgreSQL database dump complete
--

\unrestrict 12M72ZJeS0QtzclXg0oto9akSvSVucLYck5VYnMZVjFuFGS7hwVAoUTNENjOotB

