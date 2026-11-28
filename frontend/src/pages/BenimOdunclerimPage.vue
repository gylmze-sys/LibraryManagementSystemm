<template>
  <q-layout view="lHh Lpr lFf">

    <!-- ÜST MENÜ (HEADER) -->
    <q-header elevated class="bg-primary text-white">
      <q-toolbar>
        <q-btn
          flat
          dense
          round
          icon="menu"
          aria-label="Menu"
          @click="leftDrawerOpen = !leftDrawerOpen"
        />

        <q-toolbar-title class="text-weight-bold">
          KGM Kütüphane Bilgi Sistemi
        </q-toolbar-title>

        <q-chip
          clickable
          color="white"
          text-color="primary"
          icon="account_circle"
          class="q-mr-sm text-weight-medium desktop-only"
        >
          {{ kullanici.ad || kullanici.kullaniciAdi }} ({{ kullanici.rol || 'Genel' }})
        </q-chip>

        <q-btn
          flat
          round
          dense
          :icon="$q.dark.isActive ? 'light_mode' : 'dark_mode'"
          @click="toggleDarkMode"
          class="q-mr-sm"
        >
          <q-tooltip>{{ $q.dark.isActive ? 'Aydınlık Mod' : 'Karanlık Mod' }}</q-tooltip>
        </q-btn>

        <q-btn
          flat
          round
          dense
          icon="logout"
          @click="cikisYap"
        >
          <q-tooltip>Çıkış Yap</q-tooltip>
        </q-btn>
      </q-toolbar>
    </q-header>

    <!-- SOL YAN MENÜ (DRAWER SIDEBAR) -->
    <q-drawer
      v-model="leftDrawerOpen"
      show-if-above
      bordered
      :width="280"
    >
      <!-- Kullanıcı Banner -->
      <div class="q-pa-md bg-primary text-white text-center">
        <q-avatar size="64px" class="q-mb-sm shadow-2">
          <q-icon name="person" size="48px" color="primary" class="bg-white rounded-borders" />
        </q-avatar>
        <div class="text-weight-bold text-subtitle1">
          {{ kullanici.ad && kullanici.soyad ? `${kullanici.ad} ${kullanici.soyad}` : kullanici.kullaniciAdi }}
        </div>
        <div class="text-caption opacity-8">
          {{ kullanici.birim || 'Karayolları Genel Müdürlüğü' }}
        </div>
        <q-chip
          dense
          size="sm"
          color="blue-grey-8"
          text-color="white"
          class="q-mt-xs"
        >
          {{ kullanici.rol || 'Genel Okuyucu' }}
        </q-chip>
      </div>

      <!-- Menü Listesi -->
      <q-list padding class="menu-list">
        <q-item-label header class="text-overline text-grey-7">
          NAVİGASYON
        </q-item-label>

        <q-item
          clickable
          v-ripple
          to="/KitapPage"
          active-class="bg-red-1 text-primary text-weight-bold"
        >
          <q-item-section avatar>
            <q-icon name="menu_book" color="primary" />
          </q-item-section>
          <q-item-section>
            <q-item-label>Kitap Kataloğu</q-item-label>
            <q-item-label caption>Tüm kitapları inceleyin</q-item-label>
          </q-item-section>
        </q-item>

        <q-item
          clickable
          v-ripple
          to="/BenimOdunclerimPage"
          active-class="bg-teal-1 text-teal-9 text-weight-bold"
        >
          <q-item-section avatar>
            <q-icon name="bookmark" color="teal" />
          </q-item-section>
          <q-item-section>
            <q-item-label>Ödünç Aldıklarım</q-item-label>
            <q-item-label caption>Aktif ve geçmiş ödünçleriniz</q-item-label>
          </q-item-section>
        </q-item>

        <q-item
          v-if="canSeeAllBorrows"
          clickable
          v-ripple
          to="/OdunclerPage"
          active-class="bg-orange-1 text-orange-9 text-weight-bold"
        >
          <q-item-section avatar>
            <q-icon name="swap_horiz" color="orange" />
          </q-item-section>
          <q-item-section>
            <q-item-label>Tüm Ödünçler</q-item-label>
            <q-item-label caption>Tüm personel ödünç takibi</q-item-label>
          </q-item-section>
        </q-item>

        <q-separator class="q-my-md" />

        <q-item-label v-if="isSysAdmin" header class="text-overline text-grey-7">
          YÖNETİM
        </q-item-label>

        <q-item
          v-if="isSysAdmin"
          clickable
          v-ripple
          to="/KullaniciPage"
          active-class="bg-red-1 text-red-10 text-weight-bold"
        >
          <q-item-section avatar>
            <q-icon name="people" color="red-10" />
          </q-item-section>
          <q-item-section>
            <q-item-label>Kullanıcı Yönetimi</q-item-label>
            <q-item-label caption>Personel ve rol yetkileri</q-item-label>
          </q-item-section>
        </q-item>

        <q-item
          v-if="isSysAdmin"
          clickable
          v-ripple
          to="/LogPage"
          active-class="bg-amber-1 text-amber-10 text-weight-bold"
        >
          <q-item-section avatar>
            <q-icon name="history" color="amber-10" />
          </q-item-section>
          <q-item-section>
            <q-item-label>Log Kayıtları</q-item-label>
            <q-item-label caption>İzleme ve Sistem Logları</q-item-label>
          </q-item-section>
        </q-item>
      </q-list>

      <div class="absolute-bottom text-center q-pa-sm text-caption text-grey-6 border-top">
        KGM Kütüphane v1.0
      </div>
    </q-drawer>

    <!-- SAYFA İÇERİĞİ -->
    <q-page-container>
      <q-page class="q-pa-lg">

        <div class="row items-center justify-between q-mb-lg">
          <div>
            <div class="text-h4 text-weight-bold text-primary">
              Ödünç Aldığım Kitaplar
            </div>
            <div class="text-subtitle2 text-grey-7">
              Kütüphaneden ödünç aldığınız aktif kitapları ve geçmiş iadelerinizi takip edin.
            </div>
          </div>
        </div>

        <q-card flat bordered class="shadow-1">
          <q-table
            title="Ödünç Geçmişim ve Aktif Ödünçler"
            :rows="benimOdunclerim"
            :columns="columns"
            row-key="id"
            :loading="loading"
            :filter="filter"
            flat
          >
            <template v-slot:top-right>
              <q-input
                outlined
                dense
                debounce="300"
                v-model="filter"
                placeholder="Ara..."
                class="bg-white"
                style="min-width: 250px"
              >
                <template v-slot:append>
                  <q-icon name="search" />
                </template>
              </q-input>
            </template>

            <template v-slot:body-cell-durum="props">
              <q-td :props="props">

                <q-badge
                  v-if="props.row.iadeTarihi"
                  color="positive"
                  label="İade Edildi"
                  class="q-pa-xs"
                />

                <q-badge
                  v-else-if="props.row.gecikmisMi"
                  color="negative"
                  label="Gecikmiş"
                  class="q-pa-xs"
                />

                <q-badge
                  v-else
                  color="orange"
                  label="Ödünçte"
                  class="q-pa-xs"
                />

              </q-td>
            </template>

            <template v-slot:body-cell-actions="props">
              <q-td :props="props">

                <q-btn
                  v-if="!props.row.iadeTarihi"
                  label="İade Et"
                  color="positive"
                  icon="assignment_return"
                  size="sm"
                  unelevated
                  @click="iadeEt(props.row)"
                />

                <span v-else class="text-grey text-caption">Tamamlandı</span>

              </q-td>
            </template>
          </q-table>
        </q-card>

      </q-page>
    </q-page-container>

  </q-layout>
</template>

<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import { useQuasar } from 'quasar'
import type { QTableColumn } from 'quasar'
import { api } from '../boot/axios'
import { useRouter } from 'vue-router'

const $q = useQuasar()
const router = useRouter()
const leftDrawerOpen = ref(true)

function toggleDarkMode() {
  $q.dark.toggle()
  localStorage.setItem('darkMode', $q.dark.isActive ? 'true' : 'false')
}

function cikisYap() {
  localStorage.removeItem('token')
  localStorage.removeItem('kullanici')
  void router.push('/LoginPage')
}

const kullanici = JSON.parse(
  localStorage.getItem('kullanici') || '{}'
)

const isSysAdmin = kullanici.rol === 'SysAdmin'
const isKutuphaneci = kullanici.rol === 'Kutuphaneci'
const canSeeAllBorrows = isSysAdmin || isKutuphaneci

const filter = ref('')
const tumOduncler = ref<any[]>([])
const loading = ref(false)

const benimOdunclerim = computed(() => {
  if (!kullanici || (!kullanici.id && !kullanici.kullaniciAdi)) return []
  return tumOduncler.value.filter(o =>
    (o.kullaniciID && o.kullaniciID === kullanici.id) ||
    (o.kullaniciId && o.kullaniciId === kullanici.id) ||
    (o.kullaniciAdi && o.kullaniciAdi === kullanici.kullaniciAdi)
  )
})

const columns: QTableColumn[] = [
  {
    name: 'kitapAdi',
    label: 'Kitap Adı',
    field: 'kitapAdi',
    align: 'left',
    sortable: true
  },
  {
    name: 'oduncAlmaTarihi',
    label: 'Ödünç Alma Tarihi',
    field: row => row.oduncAlmaTarihi ? new Date(row.oduncAlmaTarihi).toLocaleDateString('tr-TR') : '-',
    align: 'left',
    sortable: true
  },
  {
    name: 'iadeSonTarihi',
    label: 'Son İade Tarihi',
    field: row => row.iadeSonTarihi ? new Date(row.iadeSonTarihi).toLocaleDateString('tr-TR') : '-',
    align: 'left',
    sortable: true
  },
  {
    name: 'iadeTarihi',
    label: 'İade Edilme Tarihi',
    field: row => row.iadeTarihi ? new Date(row.iadeTarihi).toLocaleDateString('tr-TR') : '-',
    align: 'left'
  },
  {
    name: 'durum',
    label: 'Durum',
    field: 'durum',
    align: 'center'
  },
  {
    name: 'actions',
    label: 'İşlem',
    field: 'actions',
    align: 'center'
  }
]

async function oduncleriGetir() {
  loading.value = true
  try {
    const response = await api.get('/OduncAlma')
    tumOduncler.value = response.data
  } catch (error) {
    console.error('Ödünçler alınamadı:', error)
    $q.notify({
      type: 'negative',
      message: 'Ödünç aldığınız kitaplar yüklenirken bir hata oluştu.'
    })
  } finally {
    loading.value = false
  }
}

function iadeEt(odunc: any) {
  const oduncId = odunc.id ?? odunc.ID ?? odunc.Id

  if (!oduncId) {
    $q.notify({
      type: 'negative',
      message: 'Ödünç kaydı ID bilgisi bulunamadı.'
    })
    return
  }

  $q.dialog({
    title: 'İade Onayı',
    message: `"${odunc.kitapAdi}" kitabını iade etmek istediğinize emin misiniz?`,
    cancel: { label: 'Vazgeç', color: 'grey' },
    ok: { label: 'İade Et', color: 'positive' },
    persistent: true
  }).onOk(async () => {
    try {
      await api.put(`/OduncAlma/iade/${oduncId}`)

      $q.notify({
        type: 'positive',
        message: 'Kitap başarıyla iade edildi.'
      })

      await oduncleriGetir()
    } catch (error: any) {
      console.error('Kitap iade edilemedi:', error)

      let detayliHata = 'İade işlemi sırasında bir hata oluştu.'
      if (error.response?.status === 403) {
        detayliHata = 'Bu kitabı sadece ödünç alan kullanıcı veya yetkili (SysAdmin) iade edebilir.'
      } else if (error.response?.data) {
        detayliHata = typeof error.response.data === 'string' ? error.response.data : JSON.stringify(error.response.data)
      }

      $q.notify({
        type: 'negative',
        message: detayliHata
      })
    }
  })
}

onMounted(() => {
  if (localStorage.getItem('darkMode') === 'true') {
    $q.dark.set(true)
  }
  oduncleriGetir()
})
</script>
